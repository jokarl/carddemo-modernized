// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/INTRDRJ2.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Intrdrj2Job : JclJob
    {
        public Intrdrj2Job() : base("INTRDRJ2", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("IDCAMS", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("IN")
                {
                    Dataset = "AWS.M2.CARDEMO.FTP.TEST.BKUP",
                    Status = "SHR",
                },
                new("OUT")
                {
                    Dataset = "AWS.M2.CARDEMO.FTP.TEST.BKUP.INTRDR",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  REPRO IFILE(IN) OFILE(OUT)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO IFILE(IN) OFILE(OUT)",
            ],
        };
    }
}
