// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TRANFILE.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TranfileJob : JclJob
    {
        public TranfileJob() : base("TRANFILE", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
            Step6(),
            Step7(),
            Step8(),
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
                        " /F CICSAWSA,'CEMT SET FIL(CXACAIX ) CLO'",
                    ],
                },
            ],
        };

        private static JclStepDefinition Step2() => new("STEP05", JclStepKind.Utility)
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
                        "   DELETE AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS -",
                        "          CLUSTER",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                        "   DELETE AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX -",
                        "          ALTERNATEINDEX",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS CLUSTER",
                "IF MAXCC LE 08 THEN SET MAXCC = 0",
                "DELETE AWS.M2.CARDDEMO.TRANSACT.VSAM.AIX ALTERNATEINDEX",
                "IF MAXCC LE 08 THEN SET MAXCC = 0",
            ],
        };

        private static JclStepDefinition Step3() => new("STEP10", JclStepKind.Utility)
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(16 0) -",
                        "          RECORDSIZE(350 350) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(16 0) RECORDSIZE(350 350) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS.INDEX) )",
            ],
        };

        private static JclStepDefinition Step4() => new("STEP15", JclStepKind.Utility)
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
                    Dataset = "AWS.M2.CARDDEMO.DALYTRAN.PS.INIT",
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

        private static JclStepDefinition Step5() => new("STEP20", JclStepKind.Utility)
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

        private static JclStepDefinition Step6() => new("STEP25", JclStepKind.Utility)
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

        private static JclStepDefinition Step7() => new("STEP30", JclStepKind.Utility)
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

        private static JclStepDefinition Step8() => new("OPCIFIL", JclStepKind.Program)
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
                        " /F CICSAWSA,'CEMT SET FIL(CXACAIX ) OPE'",
                    ],
                },
            ],
        };
    }
}
