// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-transaction-type-db2/jcl/TRANEXTR.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TranextrJob : JclJob
    {
        public TranextrJob() : base("TRANEXTR", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
        ];

        private static JclStepDefinition Step1() => new("STEP10", JclStepKind.Utility)
        {
            Program = "IEBGENER",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    Dummy = true,
                },
                new("SYSUT1")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANTYPE.PS",
                    Status = "SHR",
                },
                new("SYSUT2")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANTYPE.BKUP",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("STEP20", JclStepKind.Utility)
        {
            Program = "IEBGENER",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    Dummy = true,
                },
                new("SYSUT1")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.PS",
                    Status = "SHR",
                },
                new("SYSUT2")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.PS.BKUP",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                },
            ],
        };

        private static JclStepDefinition Step3() => new("STEP30", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("DD01")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANTYPE.PS",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
                new("DD02")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.PS",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step4() => new("STEP40", JclStepKind.Tso)
        {
            Program = "IKJEFT01",
            Runs =
            [
                new("DSNTIAUL", "DSNTIAUL", "DAZ1", "SQL"),
            ],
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
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("SYSPUNCH")
                {
                    Dummy = true,
                },
                new("SYSREC00")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANTYPE.PS",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        " SELECT CAST(CONCAT(CONCAT(",
                        "   TR_TYPE",
                        "  ,CAST(TR_DESCRIPTION AS CHAR(50))",
                        "   )",
                        "  ,REPEAT('0',8)",
                        " ) AS CHAR(60))",
                        "  FROM",
                        "  CARDDEMO.TRANSACTION_TYPE",
                        "  ORDER BY TR_TYPE;",
                    ],
                },
                new("SYSTSIN")
                {
                    InStream =
                    [
                        "  DSN SYSTEM(DAZ1)",
                        "  RUN PROGRAM(DSNTIAUL) -",
                        "  PLAN(DSNTIAUL) -",
                        "  PARMS('SQL')",
                    ],
                },
            ],
            ControlStatements =
            [
                "DSN SYSTEM(DAZ1)",
                "RUN PROGRAM(DSNTIAUL) PLAN(DSNTIAUL) PARMS('SQL')",
            ],
        };

        private static JclStepDefinition Step5() => new("STEP50", JclStepKind.Tso)
        {
            Program = "IKJEFT01",
            Runs =
            [
                new("DSNTIAUL", "DSNTIAUL", "DAZ1", "SQL"),
            ],
            Cond = new([new(4, JclCompare.Lt, null)]),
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
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("SYSPUNCH")
                {
                    Dummy = true,
                },
                new("SYSREC00")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.PS",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  SELECT CAST(",
                        "        TRC_TYPE_CODE",
                        "     || TRC_TYPE_CATEGORY",
                        "     || CAST(TRC_CAT_DATA AS CHAR(50))",
                        "     || REPEAT('0',4)",
                        "                      AS CHAR(60))",
                        "  FROM  CARDDEMO.TRANSACTION_TYPE_CATEGORY",
                        "  ORDER BY",
                        "        TRC_TYPE_CODE",
                        "      , TRC_TYPE_CATEGORY;",
                    ],
                },
                new("SYSTSIN")
                {
                    InStream =
                    [
                        "  DSN SYSTEM(DAZ1)",
                        "  RUN PROGRAM(DSNTIAUL) -",
                        "  PLAN(DSNTIAUL) -",
                        "  PARMS('SQL')",
                    ],
                },
            ],
            ControlStatements =
            [
                "DSN SYSTEM(DAZ1)",
                "RUN PROGRAM(DSNTIAUL) PLAN(DSNTIAUL) PARMS('SQL')",
            ],
        };
    }
}
