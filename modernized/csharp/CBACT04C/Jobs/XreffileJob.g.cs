// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/XREFFILE.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class XreffileJob : JclJob
    {
        public XreffileJob() : base("XREFFILE", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
            Step6(),
        ];

        private static JclStepDefinition Step1() => new("STEP05", JclStepKind.Utility)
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
                        "   DELETE AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS -",
                        "          CLUSTER",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                        "   DELETE  AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX  -",
                        "          ALTERNATEINDEX",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS CLUSTER",
                "IF MAXCC LE 08 THEN SET MAXCC = 0",
                "DELETE  AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX ALTERNATEINDEX",
                "IF MAXCC LE 08 THEN SET MAXCC = 0",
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
                new("SYSIN")
                {
                    InStream =
                    [
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(16 0) -",
                        "          RECORDSIZE(50 50) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(16 0) RECORDSIZE(50 50) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS.INDEX) )",
            ],
        };

        private static JclStepDefinition Step3() => new("STEP15", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("XREFDATA")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.PS",
                    Status = "SHR",
                },
                new("XREFVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(XREFDATA) OUTFILE(XREFVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(XREFDATA) OUTFILE(XREFVSAM)",
            ],
        };

        private static JclStepDefinition Step4() => new("STEP20", JclStepKind.Utility)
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
                        "   DEFINE ALTERNATEINDEX (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX)-",
                        "   RELATE(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS)                    -",
                        "   KEYS(11,25)                                                   -",
                        "   NONUNIQUEKEY                                                  -",
                        "   UPGRADE                                                       -",
                        "   RECORDSIZE(50,50)                                             -",
                        "   FREESPACE(10,20)                                              -",
                        "   VOLUMES(AWSHJ1)                                               -",
                        "   CYLINDERS(5,1))                                               -",
                        "   DATA (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.DATA))           -",
                        "   INDEX (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.INDEX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE ALTERNATEINDEX (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX) RELATE(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS) KEYS(11,25) NONUNIQUEKEY UPGRADE RECORDSIZE(50,50) FREESPACE(10,20) VOLUMES(AWSHJ1) CYLINDERS(5,1)) DATA (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.DATA)) INDEX (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.INDEX))",
            ],
        };

        private static JclStepDefinition Step5() => new("STEP25", JclStepKind.Utility)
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
                        "   (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.PATH)        -",
                        "    PATHENTRY(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE PATH (NAME(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.PATH) PATHENTRY(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX))",
            ],
        };

        private static JclStepDefinition Step6() => new("STEP30", JclStepKind.Utility)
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
                        "   INDATASET(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS)                 -",
                        "   OUTDATASET(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX)",
                    ],
                },
            ],
            ControlStatements =
            [
                "BLDINDEX INDATASET(AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS) OUTDATASET(AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX)",
            ],
        };
    }
}
