// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/DEFGDGB.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class DefgdgbJob : JclJob
    {
        public DefgdgbJob() : base("DEFGDGB", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP05", JclStepKind.Utility)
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
                        "   DEFINE GENERATIONDATAGROUP -",
                        "   (NAME(AWS.M2.CARDDEMO.TRANSACT.BKUP) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                        "   IF LASTCC=12 THEN SET MAXCC=0",
                        "   DEFINE GENERATIONDATAGROUP -",
                        "   (NAME(AWS.M2.CARDDEMO.TRANSACT.DALY) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                        "   IF LASTCC=12 THEN SET MAXCC=0",
                        "   DEFINE GENERATIONDATAGROUP -",
                        "   (NAME(AWS.M2.CARDDEMO.TRANREPT) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                        "   IF LASTCC=12 THEN SET MAXCC=0",
                        "   DEFINE GENERATIONDATAGROUP -",
                        "   (NAME(AWS.M2.CARDDEMO.TCATBALF.BKUP) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                        "   IF LASTCC=12 THEN SET MAXCC=0",
                        "   DEFINE GENERATIONDATAGROUP -",
                        "   (NAME(AWS.M2.CARDDEMO.SYSTRAN) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                        "   IF LASTCC=12 THEN SET MAXCC=0",
                        "   DEFINE GENERATIONDATAGROUP -",
                        "   (NAME(AWS.M2.CARDDEMO.TRANSACT.COMBINED) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                        "   IF LASTCC=12 THEN SET MAXCC=0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANSACT.BKUP) LIMIT(5) SCRATCH )",
                "IF LASTCC=12 THEN SET MAXCC=0",
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANSACT.DALY) LIMIT(5) SCRATCH )",
                "IF LASTCC=12 THEN SET MAXCC=0",
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANREPT) LIMIT(5) SCRATCH )",
                "IF LASTCC=12 THEN SET MAXCC=0",
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TCATBALF.BKUP) LIMIT(5) SCRATCH )",
                "IF LASTCC=12 THEN SET MAXCC=0",
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.SYSTRAN) LIMIT(5) SCRATCH )",
                "IF LASTCC=12 THEN SET MAXCC=0",
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANSACT.COMBINED) LIMIT(5) SCRATCH )",
                "IF LASTCC=12 THEN SET MAXCC=0",
            ],
        };
    }
}
