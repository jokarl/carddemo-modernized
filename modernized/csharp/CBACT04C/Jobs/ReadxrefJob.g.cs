// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/READXREF.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class ReadxrefJob : JclJob
    {
        public ReadxrefJob() : base("READXREF", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP05", JclStepKind.Program)
        {
            Program = "CBACT03C",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("XREFFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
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
