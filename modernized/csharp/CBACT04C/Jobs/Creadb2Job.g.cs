// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-transaction-type-db2/jcl/CREADB21.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Creadb2Job : JclJob
    {
        public Creadb2Job() : base("CREADB2", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
        ];

        private static JclStepDefinition Step1() => new("FREEPLN", JclStepKind.Utility)
        {
            Program = "IKJEFT01",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "OEM.DB2.DAZ1.SDSNEXIT",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("STEPLIB")
                        {
                            Dataset = "OEMA.DB2.VERSIONA.SDSNLOAD",
                            Status = "SHR",
                        },
                    ],
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSTSPRT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("SYSTSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2FREE",
                    Status = "SHR",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("CRCRDDB", JclStepKind.Utility)
        {
            Program = "IKJEFT01",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "OEM.DB2.DAZ1.RUNLIB.LOAD",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("STEPLIB")
                        {
                            Dataset = "OEMA.DB2.VERSIONA.SDSNLOAD",
                            Status = "SHR",
                        },
                    ],
                },
                new("SYSTSPRT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSTSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2TIAD1",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2CREAT",
                    Status = "SHR",
                },
            ],
        };

        private static JclStepDefinition Step3() => new("LDTTYPE", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Cond = new([new(0, JclCompare.Ne, null)]),
        };

        private static JclStepDefinition Step4() => new("RUNTEP2", JclStepKind.Utility)
        {
            Program = "IKJEFT01",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "OEM.DB2.DAZ1.RUNLIB.LOAD",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("STEPLIB")
                        {
                            Dataset = "OEMA.DB2.VERSIONA.SDSNLOAD",
                            Status = "SHR",
                        },
                    ],
                },
                new("SYSTSPRT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSTSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2TEP41",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2LTTYP",
                    Status = "SHR",
                },
            ],
        };

        private static JclStepDefinition Step5() => new("LDTCCAT", JclStepKind.Utility)
        {
            Program = "IKJEFT01",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "OEM.DB2.DAZ1.RUNLIB.LOAD",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("STEPLIB")
                        {
                            Dataset = "OEMA.DB2.VERSIONA.SDSNLOAD",
                            Status = "SHR",
                        },
                    ],
                },
                new("SYSTSPRT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSTSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2TEP41",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "DB2LTCAT",
                    Status = "SHR",
                },
            ],
        };
    }
}
