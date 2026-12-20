// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/DEFGDGD.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class DefgdgdJob : JclJob
    {
        public DefgdgdJob() : base("DEFGDGD", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
            Step6(),
        ];

        private static JclStepDefinition Step1() => new("STEP10", JclStepKind.Utility)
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
                        "   (NAME(AWS.M2.CARDDEMO.TRANTYPE.BKUP) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANTYPE.BKUP) LIMIT(5) SCRATCH )",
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

        private static JclStepDefinition Step3() => new("STEP30", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Cond = new([new(0, JclCompare.Ne, null)]),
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
                        "   (NAME(AWS.M2.CARDDEMO.TRANCATG.PS.BKUP) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANCATG.PS.BKUP) LIMIT(5) SCRATCH )",
            ],
        };

        private static JclStepDefinition Step4() => new("STEP40", JclStepKind.Utility)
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

        private static JclStepDefinition Step5() => new("STEP50", JclStepKind.Utility)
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
                        "   (NAME(AWS.M2.CARDDEMO.DISCGRP.BKUP) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.DISCGRP.BKUP) LIMIT(5) SCRATCH )",
            ],
        };

        private static JclStepDefinition Step6() => new("STEP60", JclStepKind.Utility)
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
                    Dataset = "AWS.M2.CARDDEMO.DISCGRP.PS",
                    Status = "SHR",
                },
                new("SYSUT2")
                {
                    Dataset = "AWS.M2.CARDDEMO.DISCGRP.BKUP",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                },
            ],
        };
    }
}
