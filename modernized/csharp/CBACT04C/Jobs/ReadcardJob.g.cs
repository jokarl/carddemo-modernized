// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/READCARD.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class ReadcardJob : JclJob
    {
        public ReadcardJob() : base("READCARD", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP05", JclStepKind.Program)
        {
            Program = "CBACT02C",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("CARDFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
            ],
        };
    }
}
