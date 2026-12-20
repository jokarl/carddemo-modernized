// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/CREASTMT.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class CreastmtJob : JclJob
    {
        public CreastmtJob() : base("CREASTMT", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
        ];

        private static JclStepDefinition Step1() => new("DELDEF01", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  DELETE    AWS.M2.CARDDEMO.TRXFL.SEQ",
                        "  DELETE    AWS.M2.CARDDEMO.TRXFL.VSAM.KSDS                     -",
                        "            CLUSTER",
                        "  SET       MAXCC = 0",
                        "  DEFINE    CLUSTER  (NAME(AWS.M2.CARDDEMO.TRXFL.VSAM.KSDS)     -",
                        "                      KEYS(32 0)                                -",
                        "                      VOLUMES(TSU023)                           -",
                        "                      RECORDSIZE(350 350)                       -",
                        "                      SHAREOPTIONS(2 3)                         -",
                        "                      ERASE                                     -",
                        "                      INDEXED                                   -",
                        "                      CYL(1 5))                                 -",
                        "            DATA      (NAME(AWS.M2.CARDDEMO.TRXFL.DATA)         -",
                        "                      CISZ(4096))                               -",
                        "            INDEX     (NAME(AWS.M2.CARDDEMO.TRXFL.INDEX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE    AWS.M2.CARDDEMO.TRXFL.SEQ",
                "DELETE    AWS.M2.CARDDEMO.TRXFL.VSAM.KSDS CLUSTER",
                "SET       MAXCC = 0",
                "DEFINE    CLUSTER  (NAME(AWS.M2.CARDDEMO.TRXFL.VSAM.KSDS) KEYS(32 0) VOLUMES(TSU023) RECORDSIZE(350 350) SHAREOPTIONS(2 3) ERASE INDEXED CYL(1 5)) DATA      (NAME(AWS.M2.CARDDEMO.TRXFL.DATA) CISZ(4096)) INDEX     (NAME(AWS.M2.CARDDEMO.TRXFL.INDEX))",
            ],
        };

        private static JclStepDefinition Step2() => new("STEP010", JclStepKind.Utility)
        {
            Program = "SORT",
            Dds =
            [
                new("SORTIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SORTOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRXFL.SEQ",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  SORT FIELDS=(263,16,CH,A,1,16,CH,A)",
                        "  OUTREC FIELDS=(1:263,16,17:1,262,279:279,50)",
                    ],
                },
            ],
            ControlStatements =
            [
                "  SORT FIELDS=(263,16,CH,A,1,16,CH,A)",
                "  OUTREC FIELDS=(1:263,16,17:1,262,279:279,50)",
            ],
        };

        private static JclStepDefinition Step3() => new("STEP020", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("INFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRXFL.SEQ",
                    Status = "SHR",
                },
                new("OUTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRXFL.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  REPRO INFILE(INFILE) OUTFILE(OUTFILE)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(INFILE) OUTFILE(OUTFILE)",
            ],
        };

        private static JclStepDefinition Step4() => new("STEP030", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("HTMLFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.STATEMNT.HTML",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
                new("STMTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.STATEMNT.PS",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step5() => new("STEP040", JclStepKind.Program)
        {
            Program = "CBSTM03A",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("TRNXFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRXFL.VSAM.KSDS",
                    Status = "SHR",
                },
                new("XREFFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("ACCTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("CUSTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("STMTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.STATEMNT.PS",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("HTMLFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.STATEMNT.HTML",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };
    }
}
