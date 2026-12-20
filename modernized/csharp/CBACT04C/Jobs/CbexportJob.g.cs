// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/CBEXPORT.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class CbexportJob : JclJob
    {
        public CbexportJob() : base("CBEXPORT", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
        ];

        private static JclStepDefinition Step1() => new("STEP01", JclStepKind.Utility)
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
                        "  DELETE AWS.M2.CARDDEMO.EXPORT.DATA CLUSTER PURGE",
                        "  SET MAXCC = 0",
                        "",
                        "  DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.EXPORT.DATA) -",
                        "                  INDEXED -",
                        "                  KEYS(4 28) -",
                        "                  RECORDSIZE(500 500) -",
                        "                  CYLINDERS(10 5) -",
                        "                  FREESPACE(10 10) -",
                        "                  SHAREOPTIONS(2 3)) -",
                        "         DATA (NAME(AWS.M2.CARDDEMO.EXPORT.DATA.DATA)) -",
                        "         INDEX (NAME(AWS.M2.CARDDEMO.EXPORT.DATA.INDEX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.EXPORT.DATA CLUSTER PURGE",
                "SET MAXCC = 0",
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.EXPORT.DATA) INDEXED KEYS(4 28) RECORDSIZE(500 500) CYLINDERS(10 5) FREESPACE(10 10) SHAREOPTIONS(2 3)) DATA (NAME(AWS.M2.CARDDEMO.EXPORT.DATA.DATA)) INDEX (NAME(AWS.M2.CARDDEMO.EXPORT.DATA.INDEX))",
            ],
        };

        private static JclStepDefinition Step2() => new("STEP02", JclStepKind.Program)
        {
            Program = "CBEXPORT",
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
                new("ACCTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("XREFFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("TRANSACT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS",
                    Status = "SHR",
                },
                new("CARDFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("EXPFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.EXPORT.DATA",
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
