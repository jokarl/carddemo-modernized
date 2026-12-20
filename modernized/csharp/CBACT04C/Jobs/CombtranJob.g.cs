// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/COMBTRAN.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class CombtranJob : JclJob
    {
        public CombtranJob() : base("COMBTRAN", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
        ];

        private static JclStepDefinition Step1() => new("STEP05R", JclStepKind.Utility)
        {
            Program = "SORT",
            Dds =
            [
                new("SORTIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.BKUP",
                    Generation = "0",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("SORTIN")
                        {
                            Dataset = "AWS.M2.CARDDEMO.SYSTRAN",
                            Generation = "0",
                            Status = "SHR",
                        },
                    ],
                },
                new("SYMNAMES")
                {
                    InStream =
                    [
                        "TRAN-ID,1,16,CH",
                    ],
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        " SORT FIELDS=(TRAN-ID,A)",
                    ],
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SORTOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.COMBINED",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
            ],
            ControlStatements =
            [
                " SORT FIELDS=(TRAN-ID,A)",
            ],
        };

        private static JclStepDefinition Step2() => new("STEP10", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("TRANSACT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.COMBINED",
                    Generation = "+1",
                    Status = "SHR",
                },
                new("TRANVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(TRANSACT) OUTFILE(TRANVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(TRANSACT) OUTFILE(TRANVSAM)",
            ],
        };
    }
}
