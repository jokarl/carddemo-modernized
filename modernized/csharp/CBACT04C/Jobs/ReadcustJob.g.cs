// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/READCUST.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class ReadcustJob : JclJob
    {
        public ReadcustJob() : base("READCUST", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP05", JclStepKind.Program)
        {
            Program = "CBCUS01C",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("CUSTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS",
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
