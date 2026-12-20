// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/POSTTRAN.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class PosttranJob : JclJob
    {
        public PosttranJob() : base("POSTTRAN", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP15", JclStepKind.Program)
        {
            Program = "CBTRN02C",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("TRANFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS",
                    Status = "SHR",
                },
                new("DALYTRAN")
                {
                    Dataset = "AWS.M2.CARDDEMO.DALYTRAN.PS",
                    Status = "SHR",
                },
                new("XREFFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("DALYREJS")
                {
                    Dataset = "AWS.M2.CARDDEMO.DALYREJS",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("ACCTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("TCATBALF")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS",
                    Status = "SHR",
                },
            ],
        };
    }
}
