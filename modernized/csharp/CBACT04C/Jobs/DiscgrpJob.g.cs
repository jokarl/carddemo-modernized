// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/DISCGRP.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class DiscgrpJob : JclJob
    {
        public DiscgrpJob() : base("DISCGRP", null) { }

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
                        "   DELETE AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS -",
                        "          CLUSTER",
                        "   SET    MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS CLUSTER",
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(16 0) -",
                        "          RECORDSIZE(50 50) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(16 0) RECORDSIZE(50 50) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS.INDEX) )",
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
                new("DISCGRP")
                {
                    Dataset = "AWS.M2.CARDDEMO.DISCGRP.PS",
                    Status = "SHR",
                },
                new("DISCVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS",
                    Status = "OLD",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(DISCGRP) OUTFILE(DISCVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(DISCGRP) OUTFILE(DISCVSAM)",
            ],
        };
    }
}
