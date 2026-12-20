namespace Modernized.Carddemo;

using System;
using System.Collections.Generic;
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

    private static readonly Encoding DatasetEncoding = Encoding.ASCII;

    private Stream? _tcatbalFile;
    private Stream? _transactFile;
    private BatchStepContext? _context;

    private readonly Dictionary<string, string> _xrefByAcctId = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _discgrpByKey = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, string> _accountByAcctId = new(StringComparer.Ordinal);

    private readonly FdTranCatBalRecord _fdTranCatBalRecord = new();
    private readonly FdXreffileRec _fdXreffileRec = new();
    private readonly FdDiscgrpRec _fdDiscgrpRec = new();
    private readonly FdAcctfileRec _fdAcctfileRec = new();
    private readonly FdTranfileRec _fdTranfileRec = new();

    private Cvtra01y _tranCatBalRecord = new();
    private readonly TcatbalfStatus _tcatbalfStatus = new();

    private Cvact03y _cardXrefRecord = new();
    private readonly XreffileStatus _xreffileStatus = new();

    private Cvtra02y _disGroupRecord = new();
    private readonly DiscgrpStatus _discgrpStatus = new();

    private Cvact01y _accountRecord = new();
    private readonly AcctfileStatus _acctfileStatus = new();

    private Cvtra05y _tranRecord = new();
    private readonly TranfileStatus _tranfileStatus = new();

    private readonly IoStatus _ioStatus = new();
    private readonly TwoBytesBinary _twoBytesBinary = new();
    private readonly TwoBytesAlpha _twoBytesAlpha = new();
    private readonly IoStatus04 _ioStatus04 = new();

    private int _applResult = 0;
    private string _endOfFile = "N";
    private int _abcode = 0;
    private int _timing = 0;

    private readonly CobolTs _cobolTs = new();
    private string _db2FormatTs = new string(' ', 26);

    private readonly WsMiscVars _wsMiscVars = new();
    private readonly WsCounters _wsCounters = new();
    private readonly ExternalParms _externalParms = new();

    public async Task<int> RunAsync(BatchStepContext context, CancellationToken cancellationToken = default)
    {
        _context = context;

        var parm = context.Parm ?? string.Empty;
        _externalParms.ParmLength = Math.Min(parm.Length, 10);
        _externalParms.ParmDate = (parm + new string(' ', 10))[..10];

        Console.WriteLine("START OF EXECUTION OF PROGRAM CBACT04C");

        await C0000TcatbalfOpen(cancellationToken);
        await C0100XreffileOpen(cancellationToken);
        await C0200DiscgrpOpen(cancellationToken);
        await C0300AcctfileOpen(cancellationToken);
        await C0400TranfileOpen(cancellationToken);

        while (_endOfFile != "Y")
        {
            if (_endOfFile == "N")
            {
                await C1000TcatbalfGetNext(cancellationToken);

                if (_endOfFile == "N")
                {
                    _wsCounters.WsRecordCount += 1;
                    Console.WriteLine(_tranCatBalRecord.ToImage());

                    if (_tranCatBalRecord.TrancatAcctId.ToString("D11") != _wsMiscVars.WsLastAcctNum)
                    {
                        if (_wsMiscVars.WsFirstTime != "Y")
                        {
                            await C1050UpdateAccount(cancellationToken);
                        }
                        else
                        {
                            _wsMiscVars.WsFirstTime = "N";
                        }

                        _wsMiscVars.WsTotalInt = 0m;
                        _wsMiscVars.WsLastAcctNum = _tranCatBalRecord.TrancatAcctId.ToString("D11");

                        _fdAcctfileRec.FdAcctId = _tranCatBalRecord.TrancatAcctId;
                        await C1100GetAcctData(cancellationToken);

                        _fdXreffileRec.FdXrefAcctId = _tranCatBalRecord.TrancatAcctId;
                        await C1110GetXrefData(cancellationToken);
                    }

                    _fdDiscgrpRec.FdDisAcctGroupId = (_accountRecord.AcctGroupId + new string(' ', 10))[..10];
                    _fdDiscgrpRec.FdDisTranCatCd = _tranCatBalRecord.TrancatCd;
                    _fdDiscgrpRec.FdDisTranTypeCd = (_tranCatBalRecord.TrancatTypeCd + "  ")[..2];

                    await C1200GetInterestRate(cancellationToken);

                    if (_disGroupRecord.DisIntRate != 0m)
                    {
                        await C1300ComputeInterest(cancellationToken);
                        await C1400ComputeFees(cancellationToken);
                    }
                }
            }
            else
            {
                await C1050UpdateAccount(cancellationToken);
            }
        }

        await C9000TcatbalfClose(cancellationToken);
        await C9100XreffileClose(cancellationToken);
        await C9200DiscgrpClose(cancellationToken);
        await C9300AcctfileClose(cancellationToken);
        await C9400TranfileClose(cancellationToken);

        Console.WriteLine("END OF EXECUTION OF PROGRAM CBACT04C");
        return 0;
    }

    private async Task C0000TcatbalfOpen(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            _tcatbalFile = _context!.OpenRead("TCATBALF");
            _tcatbalfStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _tcatbalfStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR OPENING TRANSACTION CATEGORY BALANCE");
            _ioStatus.Value = _tcatbalfStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C0100XreffileOpen(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            await using var stream = _context!.OpenRead("XREFFILE");
            var buffer = new byte[XrefRecordLength];

            while (true)
            {
                var offset = 0;
                while (offset < XrefRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(offset, XrefRecordLength - offset), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    offset += read;
                }

                if (offset == 0)
                {
                    break;
                }

                if (offset != XrefRecordLength)
                {
                    _xreffileStatus.Value = "90";
                    _applResult = 12;
                    break;
                }

                var image = DatasetEncoding.GetString(buffer);
                var acctKey = image.Substring(25, 11);
                _xrefByAcctId[acctKey] = string.Copy(image);
            }

            if (_applResult != 12)
            {
                _xreffileStatus.Value = "00";
                _applResult = 0;
            }
        }
        catch
        {
            _xreffileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR OPENING CROSS REF FILE" + _xreffileStatus.Value);
            _ioStatus.Value = _xreffileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C0200DiscgrpOpen(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            await using var stream = _context!.OpenRead("DISCGRP");
            var buffer = new byte[DiscgrpRecordLength];

            while (true)
            {
                var offset = 0;
                while (offset < DiscgrpRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(offset, DiscgrpRecordLength - offset), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    offset += read;
                }

                if (offset == 0)
                {
                    break;
                }

                if (offset != DiscgrpRecordLength)
                {
                    _discgrpStatus.Value = "90";
                    _applResult = 12;
                    break;
                }

                var image = DatasetEncoding.GetString(buffer);
                var key = image[..16];
                _discgrpByKey[key] = string.Copy(image);
            }

            if (_applResult != 12)
            {
                _discgrpStatus.Value = "00";
                _applResult = 0;
            }
        }
        catch
        {
            _discgrpStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR OPENING DALY REJECTS FILE");
            _ioStatus.Value = _discgrpStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C0300AcctfileOpen(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            await using var stream = _context!.OpenRead("ACCTFILE");
            var buffer = new byte[AccountRecordLength];

            while (true)
            {
                var offset = 0;
                while (offset < AccountRecordLength)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(offset, AccountRecordLength - offset), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    offset += read;
                }

                if (offset == 0)
                {
                    break;
                }

                if (offset != AccountRecordLength)
                {
                    _acctfileStatus.Value = "90";
                    _applResult = 12;
                    break;
                }

                var image = DatasetEncoding.GetString(buffer);
                var key = image[..11];
                _accountByAcctId[key] = string.Copy(image);
            }

            if (_applResult != 12)
            {
                _acctfileStatus.Value = "00";
                _applResult = 0;
            }
        }
        catch
        {
            _acctfileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR OPENING ACCOUNT MASTER FILE");
            _ioStatus.Value = _acctfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C0400TranfileOpen(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            _transactFile = _context!.OpenWrite("TRANSACT");
            _tranfileStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _tranfileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR OPENING TRANSACTION FILE");
            _ioStatus.Value = _tranfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C1000TcatbalfGetNext(CancellationToken cancellationToken)
    {
        var buffer = new byte[TcatbalRecordLength];
        var offset = 0;

        try
        {
            while (offset < TcatbalRecordLength)
            {
                var read = await _tcatbalFile!.ReadAsync(buffer.AsMemory(offset, TcatbalRecordLength - offset), cancellationToken);
                if (read == 0)
                {
                    break;
                }

                offset += read;
            }

            if (offset == TcatbalRecordLength)
            {
                var image = DatasetEncoding.GetString(buffer);
                _tranCatBalRecord = Cvtra01y.FromImage(image);
                _fdTranCatBalRecord.FromImage(image);
                _tcatbalfStatus.Value = "00";
                _applResult = 0;
            }
            else if (offset == 0)
            {
                _tcatbalfStatus.Value = "10";
                _applResult = 16;
            }
            else
            {
                _tcatbalfStatus.Value = "90";
                _applResult = 12;
            }
        }
        catch
        {
            _tcatbalfStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            if (_applResult == 16)
            {
                _endOfFile = "Y";
            }
            else
            {
                Console.WriteLine("ERROR READING TRANSACTION CATEGORY FILE");
                _ioStatus.Value = _tcatbalfStatus.Value;
                await C9910DisplayIoStatus(cancellationToken);
                await C9999AbendProgram(cancellationToken);
            }
        }
    }

    private async Task C1050UpdateAccount(CancellationToken cancellationToken)
    {
        _accountRecord.AcctCurrBal += _wsMiscVars.WsTotalInt;
        _accountRecord.AcctCurrCycCredit = 0m;
        _accountRecord.AcctCurrCycDebit = 0m;

        try
        {
            var key = _accountRecord.AcctId.ToString("D11");
            var image = _accountRecord.ToImage();
            image = image.Length >= AccountRecordLength ? image[..AccountRecordLength] : image.PadRight(AccountRecordLength);
            _accountByAcctId[key] = string.Copy(image);
            _acctfileStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _acctfileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR RE-WRITING ACCOUNT FILE");
            _ioStatus.Value = _acctfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C1100GetAcctData(CancellationToken cancellationToken)
    {
        var key = _fdAcctfileRec.FdAcctId.ToString("D11");

        if (_accountByAcctId.TryGetValue(key, out var image))
        {
            _accountRecord = Cvact01y.FromImage(image);
            _fdAcctfileRec.FromImage(image);
            _acctfileStatus.Value = "00";
            _applResult = 0;
        }
        else
        {
            Console.WriteLine("ACCOUNT NOT FOUND: " + _fdAcctfileRec.FdAcctId.ToString("D11"));
            _acctfileStatus.Value = "23";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR READING ACCOUNT FILE");
            _ioStatus.Value = _acctfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C1110GetXrefData(CancellationToken cancellationToken)
    {
        var key = _fdXreffileRec.FdXrefAcctId.ToString("D11");

        if (_xrefByAcctId.TryGetValue(key, out var image))
        {
            _cardXrefRecord = Cvact03y.FromImage(image);
            _fdXreffileRec.FromImage(image);
            _xreffileStatus.Value = "00";
            _applResult = 0;
        }
        else
        {
            Console.WriteLine("ACCOUNT NOT FOUND: " + _fdXreffileRec.FdXrefAcctId.ToString("D11"));
            _xreffileStatus.Value = "23";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR READING XREF FILE");
            _ioStatus.Value = _xreffileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C1200GetInterestRate(CancellationToken cancellationToken)
    {
        var key = (_fdDiscgrpRec.FdDisAcctGroupId + new string(' ', 10))[..10]
                + (_fdDiscgrpRec.FdDisTranTypeCd + "  ")[..2]
                + _fdDiscgrpRec.FdDisTranCatCd.ToString("D4");

        if (_discgrpByKey.TryGetValue(key, out var image))
        {
            _disGroupRecord = Cvtra02y.FromImage(image);
            _fdDiscgrpRec.FromImage(image);
            _discgrpStatus.Value = "00";
        }
        else
        {
            Console.WriteLine("DISCLOSURE GROUP RECORD MISSING");
            Console.WriteLine("TRY WITH DEFAULT GROUP CODE");
            _discgrpStatus.Value = "23";
        }

        if (_discgrpStatus.Value is "00" or "23")
        {
            _applResult = 0;
        }
        else
        {
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR READING DISCLOSURE GROUP FILE");
            _ioStatus.Value = _discgrpStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }

        if (_discgrpStatus.Value == "23")
        {
            _fdDiscgrpRec.FdDisAcctGroupId = ("DEFAULT" + new string(' ', 10))[..10];
            await C1200AGetDefaultIntRate(cancellationToken);
        }
    }

    private async Task C1200AGetDefaultIntRate(CancellationToken cancellationToken)
    {
        var key = (_fdDiscgrpRec.FdDisAcctGroupId + new string(' ', 10))[..10]
                + (_fdDiscgrpRec.FdDisTranTypeCd + "  ")[..2]
                + _fdDiscgrpRec.FdDisTranCatCd.ToString("D4");

        if (_discgrpByKey.TryGetValue(key, out var image))
        {
            _disGroupRecord = Cvtra02y.FromImage(image);
            _fdDiscgrpRec.FromImage(image);
            _discgrpStatus.Value = "00";
            _applResult = 0;
        }
        else
        {
            _discgrpStatus.Value = "23";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR READING DEFAULT DISCLOSURE GROUP");
            _ioStatus.Value = _discgrpStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C1300ComputeInterest(CancellationToken cancellationToken)
    {
        _wsMiscVars.WsMonthlyInt = decimal.Truncate(((_tranCatBalRecord.TranCatBal * _disGroupRecord.DisIntRate) / 1200m) * 100m) / 100m;
        _wsMiscVars.WsTotalInt += _wsMiscVars.WsMonthlyInt;
        await C1300BWriteTx(cancellationToken);
    }

    private async Task C1300BWriteTx(CancellationToken cancellationToken)
    {
        _wsCounters.WsTranidSuffix += 1;

        _tranRecord.TranId = ((_externalParms.ParmDate + _wsCounters.WsTranidSuffix.ToString("D6")) + new string(' ', 16))[..16];
        _tranRecord.TranTypeCd = "01";
        _tranRecord.TranCatCd = 5;
        _tranRecord.TranSource = ("System" + new string(' ', 10))[..10];
        _tranRecord.TranDesc = (("Int. for a/c " + _accountRecord.AcctId.ToString("D11")) + new string(' ', 100))[..100];
        _tranRecord.TranAmt = _wsMiscVars.WsMonthlyInt;
        _tranRecord.TranMerchantId = 0;
        _tranRecord.TranMerchantName = new string(' ', 50);
        _tranRecord.TranMerchantCity = new string(' ', 50);
        _tranRecord.TranMerchantZip = new string(' ', 10);
        _tranRecord.TranCardNum = (_cardXrefRecord.XrefCardNum + new string(' ', 16))[..16];

        await CZGetDb2FormatTimestamp(cancellationToken);
        _tranRecord.TranOrigTs = _db2FormatTs;
        _tranRecord.TranProcTs = _db2FormatTs;

        try
        {
            var image = _tranRecord.ToImage();
            image = image.Length >= TransactRecordLength ? image[..TransactRecordLength] : image.PadRight(TransactRecordLength);
            var bytes = DatasetEncoding.GetBytes(image);
            await _transactFile!.WriteAsync(bytes.AsMemory(0, bytes.Length), cancellationToken);

            _fdTranfileRec.FromImage(image);
            _tranfileStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _tranfileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR WRITING TRANSACTION RECORD");
            _ioStatus.Value = _tranfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private Task C1400ComputeFees(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private async Task C9000TcatbalfClose(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            _tcatbalFile?.Dispose();
            _tcatbalfStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _tcatbalfStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING TRANSACTION BALANCE FILE");
            _ioStatus.Value = _tcatbalfStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C9100XreffileClose(CancellationToken cancellationToken)
    {
        _applResult = 8;
        _xreffileStatus.Value = "00";
        _applResult = 0;

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING CROSS REF FILE");
            _ioStatus.Value = _xreffileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }

        await Task.CompletedTask;
    }

    private async Task C9200DiscgrpClose(CancellationToken cancellationToken)
    {
        _applResult = 8;
        _discgrpStatus.Value = "00";
        _applResult = 0;

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING DISCLOSURE GROUP FILE");
            _ioStatus.Value = _discgrpStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }

        await Task.CompletedTask;
    }

    private async Task C9300AcctfileClose(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            await using var output = _context!.OpenWrite("ACCTFILE");
            foreach (var image in _accountByAcctId.Values)
            {
                var recordImage = image.Length >= AccountRecordLength ? image[..AccountRecordLength] : image.PadRight(AccountRecordLength);
                var bytes = DatasetEncoding.GetBytes(recordImage);
                await output.WriteAsync(bytes.AsMemory(0, bytes.Length), cancellationToken);
            }

            _acctfileStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _acctfileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING ACCOUNT FILE");
            _ioStatus.Value = _acctfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private async Task C9400TranfileClose(CancellationToken cancellationToken)
    {
        _applResult = 8;
        try
        {
            if (_transactFile is not null)
            {
                await _transactFile.FlushAsync(cancellationToken);
                await _transactFile.DisposeAsync();
            }

            _tranfileStatus.Value = "00";
            _applResult = 0;
        }
        catch
        {
            _tranfileStatus.Value = "90";
            _applResult = 12;
        }

        if (_applResult != 0)
        {
            Console.WriteLine("ERROR CLOSING TRANSACTION FILE");
            _ioStatus.Value = _tranfileStatus.Value;
            await C9910DisplayIoStatus(cancellationToken);
            await C9999AbendProgram(cancellationToken);
        }
    }

    private Task CZGetDb2FormatTimestamp(CancellationToken cancellationToken)
    {
        var now = DateTime.Now;

        _cobolTs.CobYyyy = now.Year.ToString("D4");
        _cobolTs.CobMm = now.Month.ToString("D2");
        _cobolTs.CobDd = now.Day.ToString("D2");
        _cobolTs.CobHh = now.Hour.ToString("D2");
        _cobolTs.CobMin = now.Minute.ToString("D2");
        _cobolTs.CobSs = now.Second.ToString("D2");
        _cobolTs.CobMil = (now.Millisecond / 10).ToString("D2");
        _cobolTs.CobRest = new string(' ', 5);

        _db2FormatTs =
            _cobolTs.CobYyyy + "-" +
            _cobolTs.CobMm + "-" +
            _cobolTs.CobDd + "-" +
            _cobolTs.CobHh + "." +
            _cobolTs.CobMin + "." +
            _cobolTs.CobSs + "." +
            _cobolTs.CobMil + "0000";

        return Task.CompletedTask;
    }

    private Task C9999AbendProgram(CancellationToken cancellationToken)
    {
        Console.WriteLine("ABENDING PROGRAM");
        _timing = 0;
        _abcode = 999;
        throw new BatchAbendException("U0999", "CBACT04C called CEE3ABD with abend code 999 and timing 0.");
    }

    private Task C9910DisplayIoStatus(CancellationToken cancellationToken)
    {
        if (!_ioStatus.Value.All(char.IsDigit) || _ioStatus.IoStat1 == "9")
        {
            _ioStatus04.IoStatus0401 = char.IsDigit(_ioStatus.IoStat1[0]) ? _ioStatus.IoStat1[0] - '0' : 0;
            _twoBytesBinary.Value = 0;
            _twoBytesAlpha.TwoBytesRight = _ioStatus.IoStat2;
            _ioStatus04.IoStatus0403 = _ioStatus.IoStat2.Length > 0 ? _ioStatus.IoStat2[0] : 0;
            Console.WriteLine("FILE STATUS IS: NNNN" + _ioStatus04.ToImage());
        }
        else
        {
            _ioStatus04.IoStatus0401 = 0;
            _ioStatus04.IoStatus0403 = int.Parse(_ioStatus.Value);
            Console.WriteLine("FILE STATUS IS: NNNN" + _ioStatus04.ToImage());
        }

        return Task.CompletedTask;
    }

    public sealed class FdTranCatBalRecord
    {
        public long FdTrancatAcctId { get; set; }
        public string FdTrancatTypeCd { get; set; } = "  ";
        public int FdTrancatCd { get; set; }
        public string FdFdTranCatData { get; set; } = new(' ', 33);

        public string FdTranCatKey
        {
            get => FdTrancatAcctId.ToString("D11") + (FdTrancatTypeCd + "  ")[..2] + FdTrancatCd.ToString("D4");
            set
            {
                var image = (value + new string(' ', 17))[..17];
                FdTrancatAcctId = long.Parse(image[..11]);
                FdTrancatTypeCd = image.Substring(11, 2);
                FdTrancatCd = int.Parse(image.Substring(13, 4));
            }
        }

        public void FromImage(string image)
        {
            image = (image + new string(' ', TcatbalRecordLength))[..TcatbalRecordLength];
            FdTranCatKey = image[..17];
            FdFdTranCatData = image.Substring(17, 33);
        }

        public string ToImage() => FdTranCatKey + (FdFdTranCatData + new string(' ', 33))[..33];
    }

    public sealed class FdXreffileRec
    {
        public string FdXrefCardNum { get; set; } = new(' ', 16);
        public int FdXrefCustNum { get; set; }
        public long FdXrefAcctId { get; set; }
        public string FdXrefFiller { get; set; } = new(' ', 14);

        public void FromImage(string image)
        {
            image = (image + new string(' ', XrefRecordLength))[..XrefRecordLength];
            FdXrefCardNum = image[..16];
            FdXrefCustNum = int.Parse(image.Substring(16, 9));
            FdXrefAcctId = long.Parse(image.Substring(25, 11));
            FdXrefFiller = image.Substring(36, 14);
        }

        public string ToImage() =>
            (FdXrefCardNum + new string(' ', 16))[..16] +
            FdXrefCustNum.ToString("D9") +
            FdXrefAcctId.ToString("D11") +
            (FdXrefFiller + new string(' ', 14))[..14];
    }

    public sealed class FdDiscgrpRec
    {
        public string FdDisAcctGroupId { get; set; } = new(' ', 10);
        public string FdDisTranTypeCd { get; set; } = "  ";
        public int FdDisTranCatCd { get; set; }
        public string FdDiscgrpData { get; set; } = new(' ', 34);

        public string FdDiscgrpKey
        {
            get => (FdDisAcctGroupId + new string(' ', 10))[..10] + (FdDisTranTypeCd + "  ")[..2] + FdDisTranCatCd.ToString("D4");
            set
            {
                var image = (value + new string(' ', 16))[..16];
                FdDisAcctGroupId = image[..10];
                FdDisTranTypeCd = image.Substring(10, 2);
                FdDisTranCatCd = int.Parse(image.Substring(12, 4));
            }
        }

        public void FromImage(string image)
        {
            image = (image + new string(' ', DiscgrpRecordLength))[..DiscgrpRecordLength];
            FdDiscgrpKey = image[..16];
            FdDiscgrpData = image.Substring(16, 34);
        }

        public string ToImage() => FdDiscgrpKey + (FdDiscgrpData + new string(' ', 34))[..34];
    }

    public sealed class FdAcctfileRec
    {
        public long FdAcctId { get; set; }
        public string FdAcctData { get; set; } = new(' ', 289);

        public void FromImage(string image)
        {
            image = (image + new string(' ', AccountRecordLength))[..AccountRecordLength];
            FdAcctId = long.Parse(image[..11]);
            FdAcctData = image.Substring(11, 289);
        }

        public string ToImage() => FdAcctId.ToString("D11") + (FdAcctData + new string(' ', 289))[..289];
    }

    public sealed class FdTranfileRec
    {
        public string FdTransId { get; set; } = new(' ', 16);
        public string FdAcctData { get; set; } = new(' ', 334);

        public void FromImage(string image)
        {
            image = (image + new string(' ', TransactRecordLength))[..TransactRecordLength];
            FdTransId = image[..16];
            FdAcctData = image.Substring(16, 334);
        }

        public string ToImage() => (FdTransId + new string(' ', 16))[..16] + (FdAcctData + new string(' ', 334))[..334];
    }

    public sealed class TcatbalfStatus
    {
        public string TcatbalfStat1 { get; set; } = " ";
        public string TcatbalfStat2 { get; set; } = " ";

        public string Value
        {
            get => TcatbalfStat1 + TcatbalfStat2;
            set
            {
                value = (value + "  ")[..2];
                TcatbalfStat1 = value[..1];
                TcatbalfStat2 = value.Substring(1, 1);
            }
        }
    }

    public sealed class XreffileStatus
    {
        public string XreffileStat1 { get; set; } = " ";
        public string XreffileStat2 { get; set; } = " ";

        public string Value
        {
            get => XreffileStat1 + XreffileStat2;
            set
            {
                value = (value + "  ")[..2];
                XreffileStat1 = value[..1];
                XreffileStat2 = value.Substring(1, 1);
            }
        }
    }

    public sealed class DiscgrpStatus
    {
        public string DiscgrpStat1 { get; set; } = " ";
        public string DiscgrpStat2 { get; set; } = " ";

        public string Value
        {
            get => DiscgrpStat1 + DiscgrpStat2;
            set
            {
                value = (value + "  ")[..2];
                DiscgrpStat1 = value[..1];
                DiscgrpStat2 = value.Substring(1, 1);
            }
        }
    }

    public sealed class AcctfileStatus
    {
        public string AcctfileStat1 { get; set; } = " ";
        public string AcctfileStat2 { get; set; } = " ";

        public string Value
        {
            get => AcctfileStat1 + AcctfileStat2;
            set
            {
                value = (value + "  ")[..2];
                AcctfileStat1 = value[..1];
                AcctfileStat2 = value.Substring(1, 1);
            }
        }
    }

    public sealed class TranfileStatus
    {
        public string TranfileStat1 { get; set; } = " ";
        public string TranfileStat2 { get; set; } = " ";

        public string Value
        {
            get => TranfileStat1 + TranfileStat2;
            set
            {
                value = (value + "  ")[..2];
                TranfileStat1 = value[..1];
                TranfileStat2 = value.Substring(1, 1);
            }
        }
    }

    public sealed class IoStatus
    {
        public string IoStat1 { get; set; } = " ";
        public string IoStat2 { get; set; } = " ";

        public string Value
        {
            get => IoStat1 + IoStat2;
            set
            {
                value = (value + "  ")[..2];
                IoStat1 = value[..1];
                IoStat2 = value.Substring(1, 1);
            }
        }
    }

    public sealed class TwoBytesBinary
    {
        public int Value { get; set; }
    }

    public sealed class TwoBytesAlpha
    {
        public string TwoBytesLeft { get; set; } = " ";
        public string TwoBytesRight { get; set; } = " ";
    }

    public sealed class IoStatus04
    {
        public int IoStatus0401 { get; set; }
        public int IoStatus0403 { get; set; }

        public string ToImage() => IoStatus0401.ToString("D1") + IoStatus0403.ToString("D3");
    }

    public sealed class CobolTs
    {
        public string CobYyyy { get; set; } = new(' ', 4);
        public string CobMm { get; set; } = new(' ', 2);
        public string CobDd { get; set; } = new(' ', 2);
        public string CobHh { get; set; } = new(' ', 2);
        public string CobMin { get; set; } = new(' ', 2);
        public string CobSs { get; set; } = new(' ', 2);
        public string CobMil { get; set; } = new(' ', 2);
        public string CobRest { get; set; } = new(' ', 5);
    }

    public sealed class WsMiscVars
    {
        public string WsLastAcctNum { get; set; } = new(' ', 11);
        public decimal WsMonthlyInt { get; set; }
        public decimal WsTotalInt { get; set; }
        public string WsFirstTime { get; set; } = "Y";
    }

    public sealed class WsCounters
    {
        public int WsRecordCount { get; set; }
        public int WsTranidSuffix { get; set; }
    }

    public sealed class ExternalParms
    {
        public int ParmLength { get; set; }
        public string ParmDate { get; set; } = new(' ', 10);
    }
}