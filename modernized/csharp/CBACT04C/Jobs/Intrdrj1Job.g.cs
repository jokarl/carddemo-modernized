// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/INTRDRJ1.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Intrdrj1Job : JclJob
    {
        public Intrdrj1Job() : base("INTRDRJ1", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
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
                    Dataset = "AWS.M2.CARDEMO.FTP.TEST",
                    Status = "SHR",
                },
                new("OUT")
                {
                    Dataset = "AWS.M2.CARDEMO.FTP.TEST.BKUP",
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

        private static JclStepDefinition Step2() => new("STEP01", JclStepKind.Utility)
        {
            Program = "IEBGENER",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    Dummy = true,
                },
                new("SYSUT1")
                {
                    Dataset = "AWS.M2.CARDDEMO.JCL",
                    Member = "INTRDRJ2",
                    Status = "SHR",
                },
                new("SYSUT2")
                {
                    SysOut = "(A,INTRDR)",
                },
            ],
        };
    }
}
