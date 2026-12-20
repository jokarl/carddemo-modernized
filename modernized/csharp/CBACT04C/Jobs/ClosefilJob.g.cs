// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/CLOSEFIL.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class ClosefilJob : JclJob
    {
        public ClosefilJob() : base("CLOSEFIL", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("CLCIFIL", JclStepKind.Program)
        {
            Program = "SDSF",
            Dds =
            [
                new("ISFOUT")
                {
                    SysOut = "*",
                },
                new("CMDOUT")
                {
                    SysOut = "*",
                },
                new("ISFIN")
                {
                    InStream =
                    [
                        " /F CICSAWSA,'CEMT SET FIL(TRANSACT ) CLO'",
                        " /F CICSAWSA,'CEMT SET FIL(CCXREF ) CLO'",
                        " /F CICSAWSA,'CEMT SET FIL(ACCTDAT ) CLO'",
                        " /F CICSAWSA,'CEMT SET FIL(CXACAIX ) CLO'",
                        " /F CICSAWSA,'CEMT SET FIL(USRSEC ) CLO'",
                    ],
                },
            ],
        };
    }
}
