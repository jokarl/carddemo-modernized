// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/REPTFILE.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class ReptfileJob : JclJob
    {
        public ReptfileJob() : base("REPTFILE", null) { }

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
                        "   (NAME(AWS.M2.CARDDEMO.TRANREPT) -",
                        "    LIMIT(10) -",
                        "   )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.TRANREPT) LIMIT(10) )",
            ],
        };
    }
}
