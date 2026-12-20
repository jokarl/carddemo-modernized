// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/CARDFILE.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class CardfileJob : JclJob
    {
        public CardfileJob() : base("CARDFILE", null) { }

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
                        " /F CICSAWSA,'CEMT SET FIL(CARDDAT ) CLO'",
                        " /F CICSAWSA,'CEMT SET FIL(CARDAIX ) CLO'",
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
                        "   DELETE AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS -",
                        "          CLUSTER",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                        "   DELETE AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX -",
                        "          ALTERNATEINDEX",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS CLUSTER",
                "IF MAXCC LE 08 THEN SET MAXCC = 0",
                "DELETE AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX ALTERNATEINDEX",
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(16 0) -",
                        "          RECORDSIZE(150 150) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(16 0) RECORDSIZE(150 150) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS.INDEX) )",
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
                new("CARDDATA")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDDATA.PS",
                    Status = "SHR",
                },
                new("CARDVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(CARDDATA) OUTFILE(CARDVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(CARDDATA) OUTFILE(CARDVSAM)",
            ],
        };

        private static JclStepDefinition Step5() => new("STEP40", JclStepKind.Utility)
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
                        "   DEFINE ALTERNATEINDEX (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX)-",
                        "   RELATE(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS)                    -",
                        "   KEYS(11 16)                                                   -",
                        "   NONUNIQUEKEY                                                  -",
                        "   UPGRADE                                                       -",
                        "   RECORDSIZE(150,150)                                           -",
                        "   VOLUMES(AWSHJ1)                                               -",
                        "   CYLINDERS(5,1))                                               -",
                        "   DATA (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX.DATA))           -",
                        "   INDEX (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX.INDEX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE ALTERNATEINDEX (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX) RELATE(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS) KEYS(11 16) NONUNIQUEKEY UPGRADE RECORDSIZE(150,150) VOLUMES(AWSHJ1) CYLINDERS(5,1)) DATA (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX.DATA)) INDEX (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX.INDEX))",
            ],
        };

        private static JclStepDefinition Step6() => new("STEP50", JclStepKind.Utility)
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
                        "   (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX.PATH)        -",
                        "    PATHENTRY(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE PATH (NAME(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX.PATH) PATHENTRY(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX))",
            ],
        };

        private static JclStepDefinition Step7() => new("STEP60", JclStepKind.Utility)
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
                        "   INDATASET(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS)                 -",
                        "   OUTDATASET(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX)",
                    ],
                },
            ],
            ControlStatements =
            [
                "BLDINDEX INDATASET(AWS.M2.CARDDEMO.CARDDATA.VSAM.KSDS) OUTDATASET(AWS.M2.CARDDEMO.CARDDATA.VSAM.AIX)",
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
                        " /F CICSAWSA,'CEMT SET FIL(CARDDAT ) OPE'",
                        " /F CICSAWSA,'CEMT SET FIL(CARDAIX ) OPE'",
                    ],
                },
            ],
        };
    }
}
