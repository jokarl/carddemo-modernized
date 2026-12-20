// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/READACCT.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class ReadacctJob : JclJob
    {
        public ReadacctJob() : base("READACCT", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
        ];

        private static JclStepDefinition Step1() => new("PREDEL", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Dds =
            [
                new("DD01")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.PSCOMP",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
                new("DD02")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.ARRYPS",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
                new("DD03")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VBPS",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("STEP05", JclStepKind.Program)
        {
            Program = "CBACT01C",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("ACCTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("OUTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.PSCOMP",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("ARRYFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.ARRYPS",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("VBRCFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VBPS",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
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
