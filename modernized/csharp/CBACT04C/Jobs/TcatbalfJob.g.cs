// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TCATBALF.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TcatbalfJob : JclJob
    {
        public TcatbalfJob() : base("TCATBALF", null) { }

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
                        "   DELETE AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS -",
                        "          CLUSTER",
                        "   SET    MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS CLUSTER",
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(17 0) -",
                        "          RECORDSIZE(50 50) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(17 0) RECORDSIZE(50 50) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS.INDEX) )",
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
                new("TCATBAL")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.PS",
                    Status = "SHR",
                },
                new("TCATBALV")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS",
                    Status = "OLD",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(TCATBAL) OUTFILE(TCATBALV)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(TCATBAL) OUTFILE(TCATBALV)",
            ],
        };
    }
}
