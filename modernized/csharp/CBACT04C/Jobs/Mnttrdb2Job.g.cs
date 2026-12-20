// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-transaction-type-db2/jcl/MNTTRDB2.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Mnttrdb2Job : JclJob
    {
        public Mnttrdb2Job() : base("MNTTRDB2", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP1", JclStepKind.Tso)
        {
            Program = "IKJEFT01",
            Runs =
            [
                new("COBTUPDT", "CARDDEMO", "DAZ1", null),
            ],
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
                        new("STEPLIB")
                        {
                            Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                            Status = "SHR",
                        },
                    ],
                },
                new("DBRMLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.DBRMLIB",
                    Status = "SHR",
                },
                new("SYSTSPRT")
                {
                    SysOut = "*",
                },
                new("INPFILE")
                {
                    Dataset = "INPFILE",
                    Status = "SHR",
                },
                new("SYSTSIN")
                {
                    InStream =
                    [
                        "     DSN SYSTEM(DAZ1)",
                        "          RUN PROGRAM(COBTUPDT) PLAN(CARDDEMO)",
                    ],
                },
            ],
            ControlStatements =
            [
                "DSN SYSTEM(DAZ1)",
                "RUN PROGRAM(COBTUPDT) PLAN(CARDDEMO)",
            ],
        };
    }
}
