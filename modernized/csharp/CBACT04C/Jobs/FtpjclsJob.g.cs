// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/FTPJCL.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class FtpjclsJob : JclJob
    {
        public FtpjclsJob() : base("FTPJCLS", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP1", JclStepKind.Program)
        {
            Program = "FTP",
            Dds =
            [
                new("SYSIN")
                {
                    InStream =
                    [
                        " 172.31.21.124",
                        " carddemousr",
                        " ftpdemo1",
                        " ASCII",
                        " pwd",
                        " dir",
                        " cd /ftpfolder",
                        " PUT 'AWS.M2.CARDEMO.FTP.TEST' welcome.txt",
                        " QUIT",
                    ],
                },
            ],
        };
    }
}
