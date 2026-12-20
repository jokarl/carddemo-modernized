// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TRANCATG.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TrancatgJob : JclJob
    {
        public TrancatgJob() : base("TRANCATG", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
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
                        "   DELETE AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS -",
                        "          CLUSTER",
                        "   SET    MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS CLUSTER",
                "SET    MAXCC = 0",
            ],
        };

        private static JclStepDefinition Step2() => new("STEP10", JclStepKind.Utility)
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(6 0) -",
                        "          RECORDSIZE(60 60) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(6 0) RECORDSIZE(60 60) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS.INDEX) )",
            ],
        };

        private static JclStepDefinition Step3() => new("STEP15", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("TRANCATG")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.PS",
                    Status = "SHR",
                },
                new("TCATVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS",
                    Status = "OLD",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(TRANCATG) OUTFILE(TCATVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(TRANCATG) OUTFILE(TCATVSAM)",
            ],
        };
    }
}
