// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/OPENFIL.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class OpenfilJob : JclJob
    {
        public OpenfilJob() : base("OPENFIL", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("OPCIFIL", JclStepKind.Program)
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
                        " /F CICSAWSA,'CEMT SET FIL(TRANSACT ) OPE'",
                        " /F CICSAWSA,'CEMT SET FIL(CCXREF ) OPE'",
                        " /F CICSAWSA,'CEMT SET FIL(ACCTDAT ) OPE'",
                        " /F CICSAWSA,'CEMT SET FIL(CXACAIX ) OPE'",
                        " /F CICSAWSA,'CEMT SET FIL(USRSEC ) OPE'",
                    ],
                },
            ],
        };
    }
}
