// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/CBIMPORT.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class CbimportJob : JclJob
    {
        public CbimportJob() : base("CBIMPORT", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP01", JclStepKind.Program)
        {
            Program = "CBIMPORT",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("EXPFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.EXPORT.DATA",
                    Status = "SHR",
                },
                new("CUSTOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.CUSTDATA.IMPORT",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("ACCTOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.IMPORT",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("XREFOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.IMPORT",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("TRNXOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.IMPORT",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("ERROUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.IMPORT.ERRORS",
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
