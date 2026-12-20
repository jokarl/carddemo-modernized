// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/DEFCUST.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class DefcustJob : JclJob
    {
        public DefcustJob() : base("DEFCUST", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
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
                        "   DELETE AWS.CCDA.CUSTDATA.CLUSTER -",
                        "          CLUSTER",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.CCDA.CUSTDATA.CLUSTER CLUSTER",
            ],
        };

        private static JclStepDefinition Step2() => new("STEP05", JclStepKind.Utility)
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
                        "   DEFINE CLUSTER (NAME(AWS.CUSTDATA.CLUSTER) -",
                        "          CYLINDERS(1 5) -",
                        "          KEYS(10 0) -",
                        "          RECORDSIZE(500 500) -",
                        "          SHAREOPTIONS(1 4) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.CUSTDATA.CLUSTER.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.CUSTDATA.CLUSTER.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.CUSTDATA.CLUSTER) CYLINDERS(1 5) KEYS(10 0) RECORDSIZE(500 500) SHAREOPTIONS(1 4) ERASE INDEXED ) DATA (NAME(AWS.CUSTDATA.CLUSTER.DATA) ) INDEX (NAME(AWS.CUSTDATA.CLUSTER.INDEX) )",
            ],
        };
    }
}
