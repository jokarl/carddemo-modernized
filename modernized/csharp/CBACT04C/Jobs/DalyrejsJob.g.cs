// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/DALYREJS.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class DalyrejsJob : JclJob
    {
        public DalyrejsJob() : base("DALYREJS", null) { }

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
                        "   (NAME(AWS.M2.CARDDEMO.DALYREJS) -",
                        "    LIMIT(5) -",
                        "    SCRATCH -",
                        "   )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE GENERATIONDATAGROUP (NAME(AWS.M2.CARDDEMO.DALYREJS) LIMIT(5) SCRATCH )",
            ],
        };
    }
}
