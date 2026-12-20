namespace Modernized.Carddemo;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Modernized.Jobs;
using Modernized.Shared;

public sealed class Cbact04cService : IBatchProgram
{
    public string ProgramId => "CBACT04C";

    private const int TcatbalRecordLength = 50;
    private const int XrefRecordLength = 50;
    private const int DiscgrpRecordLength = 50;
    private const int AccountRecordLength = 300;
    private const int TransactRecordLength = 350;

    private FdTranCatBalRecord fdTranCatBalRecord = new();
    private FdXreffileRec fdXreffileRec = new();
    private FdDiscgrpRec fdDiscgrpRec = new();
    private FdAcctfileRec fdAcctfileRec = new();
    private FdTranfileRec fdTranfileRec = new();

    private Cvtra01y tranCatBalRecord = new();
    private Cvact03y cardXrefRecord = new();
    private Cvtra02y disGroupRecord = new();
    private Cvact01y accountRecord = new();
    private Cvtra05y tranRecord = new();

    private FileStatus tcatbalfStatus = new();
    private FileStatus xreffileStatus = new();
    private FileStatus discgrpStatus = new();
    private FileStatus acctfileStatus = new();
    private FileStatus tranfileStatus = new();
    private FileStatus ioStatus = new();

    private int twoBytesBinary;
    private TwoBytesAlpha twoBytesAlpha = new();
    private IoStatus04 ioStatus04 = new();

    private int applResult = 8;
    private string endOfFile = "N";
    private int abcode;
    private int timing;

    private CobolTs cobolTs = new();
    private string db2FormatTs = new(' ', 26);

    private WsMiscVars wsMiscVars = new();
    private WsCounters wsCounters = new();
    private ExternalParms externalParms = new();

    private readonly List<string> tcatbalRecords = [];
    private int tcatbalReadIndex;

    private readonly Dictionary<long, string> xrefRecordsByAccountId = [];
    private readonly Dictionary<string, string> discgrpRecordsByKey = [];
    private readonly SortedDictionary<long, string> accountRecordsByAccountId = [];

    private Stream? transactOutputStream;

    public async Task<int> RunAsync(BatchStepContext context, CancellationToken cancellationToken = default)
    {
        var parmText = context.Parm ?? string.Empty;
        externalParms = new ExternalParms
        {
            ParmLength = Math.Min(short.MaxValue, parmText.Length),
            ParmDate = PadRight(parmText, 10)
        };

        Console.WriteLine("START OF EXECUTION OF PROGRAM CBACT04C");

        await _0000TcatbalfOpen(context, cancellationToken);
        await _0100XreffileOpen(context, cancellationToken);
        await _0200DiscgrpOpen(context, cancellationToken);
        await _0300AcctfileOpen(context, cancellationToken);
        await _0400TranfileOpen(context, cancellationToken);

        while (endOfFile != "Y")
        {
            if (endOfFile == "N")
            {
                await _1000TcatbalfGetNext(cancellationToken);

                if (endOfFile == "N")
                {
                    wsCounters.WsRecordCount += 1;
                    Console.WriteLine(tranCatBalRecord.ToImage());

                    if (tranCatBalRecord.TrancatAcctId.ToString("D11", CultureInfo.InvariantCulture) != wsMiscVars.WsLastAcctNum)
                    {
                        if (wsMiscVars.WsFirstTime != "Y")
                        {
                            await _1050UpdateAccount(context, cancellationToken);
                        }
                        else
                        {
                            wsMiscVars.WsFirstTime = "N";
                        }

                        wsMiscVars.WsTotalInt = 0m;
                        wsMiscVars.WsLastAcctNum = tranCatBalRecord.TrancatAcctId.ToString("D11", CultureInfo.InvariantCulture);

                        fdAcctfileRec.FdAcctId = tranCatBalRecord.TrancatAcctId;
                        await _1100GetAcctData(cancellationToken);

                        fdXreffileRec.FdXrefAcctId = tranCatBalRecord.TrancatAcctId;
                        await _1110GetXrefData(cancellationToken);
                    }

                    fdDiscgrpRec.FdDisAcctGroupId = accountRecord.AcctGroupId;
                    fdDiscgrpRec.FdDisTranCatCd = tranCatBalRecord.TrancatCd;
                    fdDiscgrpRec.FdDisTranTypeCd = tranCatBalRecord.TrancatTypeCd;

                    await _1200GetInterestRate(cancellationToken);

                    if (disGroupRecord.DisIntRate != 0m)
                    {
                        await _1300ComputeInterest(context, cancellationToken);
                        await _1400ComputeFees(cancellationToken);
                    }
                }
            }
            else
            {
                await _1050UpdateAccount(context, cancellationToken);
            }
        }

        await _9000TcatbalfClose(cancellationToken);
        await _9100XreffileClose(cancellationToken);
        await _9200DiscgrpClose(cancellationToken);
        await _9300AcctfileClose(context, cancellationToken);
        await _9400TranfileClose(cancellationToken);

        Console.WriteLine("END OF EXECUTION OF PROGRAM CBACT04C");

        return 0;
    }

    private async Task _0000TcatbalfOpen(BatchStepContext context, CancellationToken cancellationToken)
    {
        applResult = 8;
        tcatbalRecords.Clear();
        tcatbalReadIndex = 0;

        try
        {
            using var stream = context.OpenRead("TCATBALF");
            var buffer = new byte[TcatbalRecordLength];

            while (true)
            {
                var totalRead = 0;
                while (totalRead < TcatbalRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(totalRead, TcatbalRecordLength - totalRead), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    totalRead += read;
                }

                if (totalRead == 0)
                {
                    break;
                }

                if (totalRead != TcatbalRecordLength)
                {
                    tcatbalfStatus.Value = "39";
                    break;
                }

                tcatbalRecords.Add(Encoding.ASCII.GetString(buffer, 0, TcatbalRecordLength));
            }

            if (tcatbalfStatus.Value != "39")
            {
                tcatbalfStatus.Value = "00";
            }
        }
        catch
        {
            tcatbalfStatus.Value = "35";
        }

        if (tcatbalfStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR OPENING TRANSACTION CATEGORY BALANCE");
            ioStatus.Value = tcatbalfStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private async Task _0100XreffileOpen(BatchStepContext context, CancellationToken cancellationToken)
    {
        applResult = 8;
        xrefRecordsByAccountId.Clear();

        try
        {
            using var stream = context.OpenRead("XREFFILE");
            var buffer = new byte[XrefRecordLength];

            while (true)
            {
                var totalRead = 0;
                while (totalRead < XrefRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(totalRead, XrefRecordLength - totalRead), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    totalRead += read;
                }

                if (totalRead == 0)
                {
                    break;
                }

                if (totalRead != XrefRecordLength)
                {
                    xreffileStatus.Value = "39";
                    break;
                }

                var image = Encoding.ASCII.GetString(buffer, 0, XrefRecordLength);
                var rec = FdXreffileRec.FromImage(image);
                xrefRecordsByAccountId[rec.FdXrefAcctId] = image;
            }

            if (xreffileStatus.Value != "39")
            {
                xreffileStatus.Value = "00";
            }
        }
        catch
        {
            xreffileStatus.Value = "35";
        }

        if (xreffileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR OPENING CROSS REF FILE" + xreffileStatus.Value);
            ioStatus.Value = xreffileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private async Task _0200DiscgrpOpen(BatchStepContext context, CancellationToken cancellationToken)
    {
        applResult = 8;
        discgrpRecordsByKey.Clear();

        try
        {
            using var stream = context.OpenRead("DISCGRP");
            var buffer = new byte[DiscgrpRecordLength];

            while (true)
            {
                var totalRead = 0;
                while (totalRead < DiscgrpRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(totalRead, DiscgrpRecordLength - totalRead), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    totalRead += read;
                }

                if (totalRead == 0)
                {
                    break;
                }

                if (totalRead != DiscgrpRecordLength)
                {
                    discgrpStatus.Value = "39";
                    break;
                }

                var image = Encoding.ASCII.GetString(buffer, 0, DiscgrpRecordLength);
                var rec = FdDiscgrpRec.FromImage(image);
                discgrpRecordsByKey[rec.FdDiscgrpKey] = image;
            }

            if (discgrpStatus.Value != "39")
            {
                discgrpStatus.Value = "00";
            }
        }
        catch
        {
            discgrpStatus.Value = "35";
        }

        if (discgrpStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR OPENING DALY REJECTS FILE");
            ioStatus.Value = discgrpStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private async Task _0300AcctfileOpen(BatchStepContext context, CancellationToken cancellationToken)
    {
        applResult = 8;
        accountRecordsByAccountId.Clear();

        try
        {
            using var stream = context.OpenRead("ACCTFILE");
            var buffer = new byte[AccountRecordLength];

            while (true)
            {
                var totalRead = 0;
                while (totalRead < AccountRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(totalRead, AccountRecordLength - totalRead), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    totalRead += read;
                }

                if (totalRead == 0)
                {
                    break;
                }

                if (totalRead != AccountRecordLength)
                {
                    acctfileStatus.Value = "39";
                    break;
                }

                var image = Encoding.ASCII.GetString(buffer, 0, AccountRecordLength);
                var rec = FdAcctfileRec.FromImage(image);
                accountRecordsByAccountId[rec.FdAcctId] = image;
            }

            if (acctfileStatus.Value != "39")
            {
                acctfileStatus.Value = "00";
            }
        }
        catch
        {
            acctfileStatus.Value = "35";
        }

        if (acctfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR OPENING ACCOUNT MASTER FILE");
            ioStatus.Value = acctfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private Task _0400TranfileOpen(BatchStepContext context, CancellationToken cancellationToken)
    {
        applResult = 8;

        try
        {
            transactOutputStream = context.OpenWrite("TRANSACT");
            tranfileStatus.Value = "00";
        }
        catch
        {
            tranfileStatus.Value = "35";
        }

        if (tranfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR OPENING TRANSACTION FILE");
            ioStatus.Value = tranfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private Task _1000TcatbalfGetNext(CancellationToken cancellationToken)
    {
        if (tcatbalReadIndex < tcatbalRecords.Count)
        {
            var image = tcatbalRecords[tcatbalReadIndex++];
            fdTranCatBalRecord = FdTranCatBalRecord.FromImage(image);
            tranCatBalRecord = Cvtra01y.FromImage(image);
            tcatbalfStatus.Value = "00";
        }
        else
        {
            tcatbalfStatus.Value = "10";
        }

        if (tcatbalfStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            if (tcatbalfStatus.Value == "10")
            {
                applResult = 16;
            }
            else
            {
                applResult = 12;
            }
        }

        if (applResult != 0)
        {
            if (applResult == 16)
            {
                endOfFile = "Y";
            }
            else
            {
                Console.WriteLine("ERROR READING TRANSACTION CATEGORY FILE");
                ioStatus.Value = tcatbalfStatus.Value;
                _9910DisplayIoStatus();
                _9999AbendProgram();
            }
        }

        return Task.CompletedTask;
    }

    private Task _1050UpdateAccount(BatchStepContext context, CancellationToken cancellationToken)
    {
        accountRecord.AcctCurrBal = TruncateToCents(accountRecord.AcctCurrBal + wsMiscVars.WsTotalInt);
        accountRecord.AcctCurrCycCredit = 0m;
        accountRecord.AcctCurrCycDebit = 0m;

        var image = PadRight(accountRecord.ToImage(), AccountRecordLength);
        accountRecordsByAccountId[accountRecord.AcctId] = image[..AccountRecordLength];
        fdAcctfileRec = FdAcctfileRec.FromImage(image);
        acctfileStatus.Value = "00";

        if (acctfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR RE-WRITING ACCOUNT FILE");
            ioStatus.Value = acctfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private Task _1100GetAcctData(CancellationToken cancellationToken)
    {
        if (accountRecordsByAccountId.TryGetValue(fdAcctfileRec.FdAcctId, out var image))
        {
            accountRecord = Cvact01y.FromImage(image);
            fdAcctfileRec = FdAcctfileRec.FromImage(image);
            acctfileStatus.Value = "00";
        }
        else
        {
            Console.WriteLine("ACCOUNT NOT FOUND: " + fdAcctfileRec.FdAcctId.ToString("D11", CultureInfo.InvariantCulture));
            acctfileStatus.Value = "23";
        }

        if (acctfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR READING ACCOUNT FILE");
            ioStatus.Value = acctfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private Task _1110GetXrefData(CancellationToken cancellationToken)
    {
        if (xrefRecordsByAccountId.TryGetValue(fdXreffileRec.FdXrefAcctId, out var image))
        {
            cardXrefRecord = Cvact03y.FromImage(image);
            fdXreffileRec = FdXreffileRec.FromImage(image);
            xreffileStatus.Value = "00";
        }
        else
        {
            Console.WriteLine("ACCOUNT NOT FOUND: " + fdXreffileRec.FdXrefAcctId.ToString("D11", CultureInfo.InvariantCulture));
            xreffileStatus.Value = "23";
        }

        if (xreffileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR READING XREF FILE");
            ioStatus.Value = xreffileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private Task _1200GetInterestRate(CancellationToken cancellationToken)
    {
        var key = fdDiscgrpRec.FdDiscgrpKey;

        if (discgrpRecordsByKey.TryGetValue(key, out var image))
        {
            disGroupRecord = Cvtra02y.FromImage(image);
            fdDiscgrpRec = FdDiscgrpRec.FromImage(image);
            discgrpStatus.Value = "00";
        }
        else
        {
            Console.WriteLine("DISCLOSURE GROUP RECORD MISSING");
            Console.WriteLine("TRY WITH DEFAULT GROUP CODE");
            discgrpStatus.Value = "23";
        }

        if (discgrpStatus.Value == "00" || discgrpStatus.Value == "23")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR READING DISCLOSURE GROUP FILE");
            ioStatus.Value = discgrpStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        if (discgrpStatus.Value == "23")
        {
            fdDiscgrpRec.FdDisAcctGroupId = "DEFAULT";
            return _1200AGetDefaultIntRate(cancellationToken);
        }

        return Task.CompletedTask;
    }

    private Task _1200AGetDefaultIntRate(CancellationToken cancellationToken)
    {
        var key = fdDiscgrpRec.FdDiscgrpKey;

        if (discgrpRecordsByKey.TryGetValue(key, out var image))
        {
            disGroupRecord = Cvtra02y.FromImage(image);
            fdDiscgrpRec = FdDiscgrpRec.FromImage(image);
            discgrpStatus.Value = "00";
        }
        else
        {
            discgrpStatus.Value = "23";
        }

        if (discgrpStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR READING DEFAULT DISCLOSURE GROUP");
            ioStatus.Value = discgrpStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private async Task _1300ComputeInterest(BatchStepContext context, CancellationToken cancellationToken)
    {
        wsMiscVars.WsMonthlyInt = TruncateToCents((tranCatBalRecord.TranCatBal * disGroupRecord.DisIntRate) / 1200m);
        wsMiscVars.WsTotalInt = TruncateToCents(wsMiscVars.WsTotalInt + wsMiscVars.WsMonthlyInt);

        await _1300BWriteTx(context, cancellationToken);
    }

    private async Task _1300BWriteTx(BatchStepContext context, CancellationToken cancellationToken)
    {
        wsCounters.WsTranidSuffix += 1;

        tranRecord.TranId = PadRight(externalParms.ParmDate, 10)[..10] +
                            wsCounters.WsTranidSuffix.ToString("D6", CultureInfo.InvariantCulture);

        tranRecord.TranTypeCd = "01";
        tranRecord.TranCatCd = 5;
        tranRecord.TranSource = "System";
        tranRecord.TranDesc = "Int. for a/c " + accountRecord.AcctId.ToString("D11", CultureInfo.InvariantCulture);
        tranRecord.TranAmt = wsMiscVars.WsMonthlyInt;
        tranRecord.TranMerchantId = 0;
        tranRecord.TranMerchantName = string.Empty;
        tranRecord.TranMerchantCity = string.Empty;
        tranRecord.TranMerchantZip = string.Empty;
        tranRecord.TranCardNum = cardXrefRecord.XrefCardNum;

        _ZGetDb2FormatTimestamp();

        tranRecord.TranOrigTs = db2FormatTs;
        tranRecord.TranProcTs = db2FormatTs;

        if (transactOutputStream is null)
        {
            tranfileStatus.Value = "42";
        }
        else
        {
            try
            {
                var image = PadRight(tranRecord.ToImage(), TransactRecordLength)[..TransactRecordLength];
                fdTranfileRec = FdTranfileRec.FromImage(image);
                var bytes = Encoding.ASCII.GetBytes(image);
                await transactOutputStream.WriteAsync(bytes.AsMemory(0, bytes.Length), cancellationToken);
                tranfileStatus.Value = "00";
            }
            catch
            {
                tranfileStatus.Value = "30";
            }
        }

        if (tranfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR WRITING TRANSACTION RECORD");
            ioStatus.Value = tranfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private Task _1400ComputeFees(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private Task _9000TcatbalfClose(CancellationToken cancellationToken)
    {
        applResult = 8;
        tcatbalfStatus.Value = "00";

        if (tcatbalfStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING TRANSACTION BALANCE FILE");
            ioStatus.Value = tcatbalfStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private Task _9100XreffileClose(CancellationToken cancellationToken)
    {
        applResult = 8;
        xreffileStatus.Value = "00";

        if (xreffileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING CROSS REF FILE");
            ioStatus.Value = xreffileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private Task _9200DiscgrpClose(CancellationToken cancellationToken)
    {
        applResult = 8;
        discgrpStatus.Value = "00";

        if (discgrpStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING DISCLOSURE GROUP FILE");
            ioStatus.Value = discgrpStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }

        return Task.CompletedTask;
    }

    private async Task _9300AcctfileClose(BatchStepContext context, CancellationToken cancellationToken)
    {
        applResult = 8;

        try
        {
            using var stream = context.OpenWrite("ACCTFILE");
            foreach (var image in accountRecordsByAccountId.Values)
            {
                var fixedImage = PadRight(image, AccountRecordLength)[..AccountRecordLength];
                var bytes = Encoding.ASCII.GetBytes(fixedImage);
                await stream.WriteAsync(bytes.AsMemory(0, bytes.Length), cancellationToken);
            }

            acctfileStatus.Value = "00";
        }
        catch
        {
            acctfileStatus.Value = "30";
        }

        if (acctfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING ACCOUNT FILE");
            ioStatus.Value = acctfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private async Task _9400TranfileClose(CancellationToken cancellationToken)
    {
        applResult = 8;

        try
        {
            if (transactOutputStream is not null)
            {
                await transactOutputStream.FlushAsync(cancellationToken);
                transactOutputStream.Dispose();
                transactOutputStream = null;
            }

            tranfileStatus.Value = "00";
        }
        catch
        {
            tranfileStatus.Value = "30";
        }

        if (tranfileStatus.Value == "00")
        {
            applResult = 0;
        }
        else
        {
            applResult = 12;
        }

        if (applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING TRANSACTION FILE");
            ioStatus.Value = tranfileStatus.Value;
            _9910DisplayIoStatus();
            _9999AbendProgram();
        }
    }

    private void _ZGetDb2FormatTimestamp()
    {
        var now = DateTime.Now;

        cobolTs.CobYyyy = now.ToString("yyyy", CultureInfo.InvariantCulture);
        cobolTs.CobMm = now.ToString("MM", CultureInfo.InvariantCulture);
        cobolTs.CobDd = now.ToString("dd", CultureInfo.InvariantCulture);
        cobolTs.CobHh = now.ToString("HH", CultureInfo.InvariantCulture);
        cobolTs.CobMin = now.ToString("mm", CultureInfo.InvariantCulture);
        cobolTs.CobSs = now.ToString("ss", CultureInfo.InvariantCulture);
        cobolTs.CobMil = (now.Millisecond / 10).ToString("D2", CultureInfo.InvariantCulture);
        cobolTs.CobRest = "00000";

        db2FormatTs = cobolTs.CobYyyy + "-" +
                      cobolTs.CobMm + "-" +
                      cobolTs.CobDd + "-" +
                      cobolTs.CobHh + "." +
                      cobolTs.CobMin + "." +
                      cobolTs.CobSs + "." +
                      cobolTs.CobMil +
                      "0000";
    }

    private void _9999AbendProgram()
    {
        Console.WriteLine("ABENDING PROGRAM");
        timing = 0;
        abcode = 999;
        CEE3ABD(ref abcode, ref timing);
    }

    private static void CEE3ABD(ref int abcode, ref int timing)
    {
        throw new BatchAbendException("U" + Math.Clamp(abcode, 0, 4095).ToString("D4", CultureInfo.InvariantCulture), "ABENDING PROGRAM");
    }

    private void _9910DisplayIoStatus()
    {
        var status = PadRight(ioStatus.Value, 2)[..2];

        if (!status.All(char.IsDigit) || status[0] == '9')
        {
            ioStatus04.IoStatus0401 = char.IsDigit(status[0]) ? status[0] - '0' : 0;
            twoBytesBinary = 0;
            twoBytesAlpha.TwoBytesLeft = "\0";
            twoBytesAlpha.TwoBytesRight = status[1].ToString();
            twoBytesBinary = status[1];
            ioStatus04.IoStatus0403 = twoBytesBinary;
            Console.WriteLine("FILE STATUS IS: NNNN" + ioStatus04.ToImage());
        }
        else
        {
            ioStatus04.FromImage("00" + status);
            Console.WriteLine("FILE STATUS IS: NNNN" + ioStatus04.ToImage());
        }
    }

    private static decimal TruncateToCents(decimal value) => Math.Truncate(value * 100m) / 100m;

    private static string PadRight(string? value, int length)
    {
        value ??= string.Empty;
        return value.Length >= length ? value[..length] : value.PadRight(length);
    }

    private static string PadLeftZero(long value, int length) =>
        value.ToString(CultureInfo.InvariantCulture).PadLeft(length, '0')[^length..];

    private static string PadLeftZero(int value, int length) =>
        value.ToString(CultureInfo.InvariantCulture).PadLeft(length, '0')[^length..];

    private sealed class FdTranCatBalRecord
    {
        public long FdTrancatAcctId { get; set; }
        public string FdTrancatTypeCd { get; set; } = new(' ', 2);
        public int FdTrancatCd { get; set; }
        public string FdFdTranCatData { get; set; } = new(' ', 33);

        public string FdTranCatKey
        {
            get => PadLeftZero(FdTrancatAcctId, 11) + PadRight(FdTrancatTypeCd, 2) + PadLeftZero(FdTrancatCd, 4);
            set
            {
                var image = PadRight(value, 17);
                FdTrancatAcctId = long.Parse(image[..11], CultureInfo.InvariantCulture);
                FdTrancatTypeCd = image.Substring(11, 2);
                FdTrancatCd = int.Parse(image.Substring(13, 4), CultureInfo.InvariantCulture);
            }
        }

        public string ToImage() => FdTranCatKey + PadRight(FdFdTranCatData, 33);

        public static FdTranCatBalRecord FromImage(string image)
        {
            image = PadRight(image, TcatbalRecordLength);
            return new FdTranCatBalRecord
            {
                FdTrancatAcctId = long.Parse(image[..11], CultureInfo.InvariantCulture),
                FdTrancatTypeCd = image.Substring(11, 2),
                FdTrancatCd = int.Parse(image.Substring(13, 4), CultureInfo.InvariantCulture),
                FdFdTranCatData = image.Substring(17, 33)
            };
        }
    }

    private sealed class FdXreffileRec
    {
        public string FdXrefCardNum { get; set; } = new(' ', 16);
        public int FdXrefCustNum { get; set; }
        public long FdXrefAcctId { get; set; }
        public string FdXrefFiller { get; set; } = new(' ', 14);

        public string ToImage() =>
            PadRight(FdXrefCardNum, 16) +
            PadLeftZero(FdXrefCustNum, 9) +
            PadLeftZero(FdXrefAcctId, 11) +
            PadRight(FdXrefFiller, 14);

        public static FdXreffileRec FromImage(string image)
        {
            image = PadRight(image, XrefRecordLength);
            return new FdXreffileRec
            {
                FdXrefCardNum = image[..16],
                FdXrefCustNum = int.Parse(image.Substring(16, 9), CultureInfo.InvariantCulture),
                FdXrefAcctId = long.Parse(image.Substring(25, 11), CultureInfo.InvariantCulture),
                FdXrefFiller = image.Substring(36, 14)
            };
        }
    }

    private sealed class FdDiscgrpRec
    {
        public string FdDisAcctGroupId { get; set; } = new(' ', 10);
        public string FdDisTranTypeCd { get; set; } = new(' ', 2);
        public int FdDisTranCatCd { get; set; }
        public string FdDiscgrpData { get; set; } = new(' ', 34);

        public string FdDiscgrpKey
        {
            get => PadRight(FdDisAcctGroupId, 10) + PadRight(FdDisTranTypeCd, 2) + PadLeftZero(FdDisTranCatCd, 4);
            set
            {
                var image = PadRight(value, 16);
                FdDisAcctGroupId = image[..10];
                FdDisTranTypeCd = image.Substring(10, 2);
                FdDisTranCatCd = int.Parse(image.Substring(12, 4), CultureInfo.InvariantCulture);
            }
        }

        public string ToImage() => FdDiscgrpKey + PadRight(FdDiscgrpData, 34);

        public static FdDiscgrpRec FromImage(string image)
        {
            image = PadRight(image, DiscgrpRecordLength);
            return new FdDiscgrpRec
            {
                FdDisAcctGroupId = image[..10],
                FdDisTranTypeCd = image.Substring(10, 2),
                FdDisTranCatCd = int.Parse(image.Substring(12, 4), CultureInfo.InvariantCulture),
                FdDiscgrpData = image.Substring(16, 34)
            };
        }
    }

    private sealed class FdAcctfileRec
    {
        public long FdAcctId { get; set; }
        public string FdAcctData { get; set; } = new(' ', 289);

        public string ToImage() => PadLeftZero(FdAcctId, 11) + PadRight(FdAcctData, 289);

        public static FdAcctfileRec FromImage(string image)
        {
            image = PadRight(image, AccountRecordLength);
            return new FdAcctfileRec
            {
                FdAcctId = long.Parse(image[..11], CultureInfo.InvariantCulture),
                FdAcctData = image.Substring(11, 289)
            };
        }
    }

    private sealed class FdTranfileRec
    {
        public string FdTransId { get; set; } = new(' ', 16);
        public string FdAcctData { get; set; } = new(' ', 334);

        public string ToImage() => PadRight(FdTransId, 16) + PadRight(FdAcctData, 334);

        public static FdTranfileRec FromImage(string image)
        {
            image = PadRight(image, TransactRecordLength);
            return new FdTranfileRec
            {
                FdTransId = image[..16],
                FdAcctData = image.Substring(16, 334)
            };
        }
    }

    private sealed class FileStatus
    {
        public string Stat1 { get; set; } = "0";
        public string Stat2 { get; set; } = "0";

        public string Value
        {
            get => PadRight(Stat1, 1)[..1] + PadRight(Stat2, 1)[..1];
            set
            {
                value = PadRight(value, 2);
                Stat1 = value[..1];
                Stat2 = value.Substring(1, 1);
            }
        }

        public string ToImage() => Value;

        public static FileStatus FromImage(string image)
        {
            var status = new FileStatus();
            status.Value = image;
            return status;
        }
    }

    private sealed class TwoBytesAlpha
    {
        public string TwoBytesLeft { get; set; } = " ";
        public string TwoBytesRight { get; set; } = " ";

        public string ToImage() => PadRight(TwoBytesLeft, 1)[..1] + PadRight(TwoBytesRight, 1)[..1];

        public static TwoBytesAlpha FromImage(string image)
        {
            image = PadRight(image, 2);
            return new TwoBytesAlpha
            {
                TwoBytesLeft = image[..1],
                TwoBytesRight = image.Substring(1, 1)
            };
        }
    }

    private sealed class IoStatus04
    {
        public int IoStatus0401 { get; set; }
        public int IoStatus0403 { get; set; }

        public string ToImage() =>
            IoStatus0401.ToString("D1", CultureInfo.InvariantCulture) +
            Math.Clamp(IoStatus0403, 0, 999).ToString("D3", CultureInfo.InvariantCulture);

        public void FromImage(string image)
        {
            image = PadRight(image, 4);
            IoStatus0401 = char.IsDigit(image[0]) ? image[0] - '0' : 0;
            IoStatus0403 = int.TryParse(image.Substring(1, 3), NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : 0;
        }

        public static IoStatus04 FromImageStatic(string image)
        {
            var result = new IoStatus04();
            result.FromImage(image);
            return result;
        }
    }

    private sealed class CobolTs
    {
        public string CobYyyy { get; set; } = new(' ', 4);
        public string CobMm { get; set; } = new(' ', 2);
        public string CobDd { get; set; } = new(' ', 2);
        public string CobHh { get; set; } = new(' ', 2);
        public string CobMin { get; set; } = new(' ', 2);
        public string CobSs { get; set; } = new(' ', 2);
        public string CobMil { get; set; } = new(' ', 2);
        public string CobRest { get; set; } = new(' ', 5);

        public string ToImage() =>
            PadRight(CobYyyy, 4) +
            PadRight(CobMm, 2) +
            PadRight(CobDd, 2) +
            PadRight(CobHh, 2) +
            PadRight(CobMin, 2) +
            PadRight(CobSs, 2) +
            PadRight(CobMil, 2) +
            PadRight(CobRest, 5);

        public static CobolTs FromImage(string image)
        {
            image = PadRight(image, 21);
            return new CobolTs
            {
                CobYyyy = image[..4],
                CobMm = image.Substring(4, 2),
                CobDd = image.Substring(6, 2),
                CobHh = image.Substring(8, 2),
                CobMin = image.Substring(10, 2),
                CobSs = image.Substring(12, 2),
                CobMil = image.Substring(14, 2),
                CobRest = image.Substring(16, 5)
            };
        }
    }

    private sealed class WsMiscVars
    {
        public string WsLastAcctNum { get; set; } = new(' ', 11);
        public decimal WsMonthlyInt { get; set; }
        public decimal WsTotalInt { get; set; }
        public string WsFirstTime { get; set; } = "Y";

        public string ToImage() =>
            PadRight(WsLastAcctNum, 11) +
            DecimalToDisplay(WsMonthlyInt, 11) +
            DecimalToDisplay(WsTotalInt, 11) +
            PadRight(WsFirstTime, 1);

        public static WsMiscVars FromImage(string image)
        {
            image = PadRight(image, 34);
            return new WsMiscVars
            {
                WsLastAcctNum = image[..11],
                WsMonthlyInt = DisplayToDecimal(image.Substring(11, 11), 2),
                WsTotalInt = DisplayToDecimal(image.Substring(22, 11), 2),
                WsFirstTime = image.Substring(33, 1)
            };
        }
    }

    private sealed class WsCounters
    {
        public int WsRecordCount { get; set; }
        public int WsTranidSuffix { get; set; }

        public string ToImage() =>
            WsRecordCount.ToString("D9", CultureInfo.InvariantCulture) +
            WsTranidSuffix.ToString("D6", CultureInfo.InvariantCulture);

        public static WsCounters FromImage(string image)
        {
            image = PadRight(image, 15);
            return new WsCounters
            {
                WsRecordCount = int.Parse(image[..9], CultureInfo.InvariantCulture),
                WsTranidSuffix = int.Parse(image.Substring(9, 6), CultureInfo.InvariantCulture)
            };
        }
    }

    private sealed class ExternalParms
    {
        public int ParmLength { get; set; }
        public string ParmDate { get; set; } = new(' ', 10);

        public string ToImage() => ParmLength.ToString(CultureInfo.InvariantCulture) + PadRight(ParmDate, 10);

        public static ExternalParms FromImage(string image)
        {
            image = PadRight(image, 12);
            return new ExternalParms
            {
                ParmLength = int.TryParse(image[..2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var len) ? len : 0,
                ParmDate = image.Substring(2, 10)
            };
        }
    }

    private static string DecimalToDisplay(decimal value, int totalDigitsWithScale)
    {
        var scaled = Math.Abs((long)TruncateToCents(value * 100m));
        return scaled.ToString(new string('0', totalDigitsWithScale), CultureInfo.InvariantCulture);
    }

    private static decimal DisplayToDecimal(string image, int scale)
    {
        image = image.Trim();
        if (image.Length == 0)
        {
            return 0m;
        }

        var negative = image[0] == '-';
        image = image.TrimStart('+', '-');
        if (!long.TryParse(image, NumberStyles.None, CultureInfo.InvariantCulture, out var raw))
        {
            return 0m;
        }

        var divisor = (decimal)Math.Pow(10, scale);
        var value = raw / divisor;
        return negative ? -value : value;
    }
}