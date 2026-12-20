// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/WAITSTEP.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class WaitstepJob : JclJob
    {
        public WaitstepJob() : base("WAITSTEP", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("WAIT", JclStepKind.Program)
        {
            Program = "COBSWAIT",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "00003600      VALUE IN CENTISECONDS",
                    ],
                },
            ],
        };
    }
}
