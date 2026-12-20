// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TRANIDX.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TranidxJob : JclJob
    {
        public TranidxJob() : base("TRANIDX", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
        ];

        private static JclStepDefinition Step1() => new("STEP20", JclStepKind.Utility)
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
                        "   DEFINE ALTERNATEINDEX (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX)-",
                        "   RELATE(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS)                    -",
                        "   KEYS(26 304)                                                  -",
                        "   NONUNIQUEKEY                                                  -",
                        "   UPGRADE                                                       -",
                        "   RECORDSIZE(350,350)                                           -",
                        "   VOLUMES(AWSHJ1)                                               -",
                        "   CYLINDERS(5,1))                                               -",
                        "   DATA (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX.DATA))           -",
                        "   INDEX (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX.INDEX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE ALTERNATEINDEX (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX) RELATE(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS) KEYS(26 304) NONUNIQUEKEY UPGRADE RECORDSIZE(350,350) VOLUMES(AWSHJ1) CYLINDERS(5,1)) DATA (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX.DATA)) INDEX (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX.INDEX))",
            ],
        };

        private static JclStepDefinition Step2() => new("STEP25", JclStepKind.Utility)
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
                        "  DEFINE PATH                                           -",
                        "   (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX.PATH)        -",
                        "    PATHENTRY(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE PATH (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX.PATH) PATHENTRY(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX))",
            ],
        };

        private static JclStepDefinition Step3() => new("STEP30", JclStepKind.Utility)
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
                        "   BLDINDEX                                                      -",
                        "   INDATASET(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS)                 -",
                        "   OUTDATASET(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX)",
                    ],
                },
            ],
            ControlStatements =
            [
                "BLDINDEX INDATASET(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS) OUTDATASET(AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX)",
            ],
        };
    }
}
