// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/ESDSRRDS.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class EsdsrrdsJob : JclJob
    {
        public EsdsrrdsJob() : base("ESDSRRDS", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
            Step6(),
        ];

        private static JclStepDefinition Step1() => new("PREDEL", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Dds =
            [
                new("DD01")
                {
                    Dataset = "AWS.M2.CARDDEMO.ESDSRRDS.PS",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("STEP01", JclStepKind.Utility)
        {
            Program = "IEBGENER",
            Dds =
            [
                new("SYSUT1")
                {
                    InStream =
                    [
                        "ADMIN001MARGARET            GOLD                PASSWORDA",
                        "ADMIN002RUSSELL             RUSSELL             PASSWORDA",
                        "ADMIN003RAYMOND             WHITMORE            PASSWORDA",
                        "ADMIN004EMMANUEL            CASGRAIN            PASSWORDA",
                        "ADMIN005GRANVILLE           LACHAPELLE          PASSWORDA",
                        "USER0001LAWRENCE            THOMAS              PASSWORDU",
                        "USER0002AJITH               KUMAR               PASSWORDU",
                        "USER0003LAURITZ             ALME                PASSWORDU",
                        "USER0004AVERARDO            MAZZI               PASSWORDU",
                        "USER0005LEE                 TING                PASSWORDU",
                    ],
                },
                new("SYSUT2")
                {
                    Dataset = "AWS.M2.CARDDEMO.ESDSRRDS.PS",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    Dummy = true,
                },
            ],
        };

        private static JclStepDefinition Step3() => new("STEP02", JclStepKind.Utility)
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
                        " DELETE                  AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS",
                        " SET       MAXCC = 0",
                        " DEFINE    CLUSTER (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS)    -",
                        "                    RECORDSIZE(80,80)                         -",
                        "                    REUSE                                     -",
                        "                    NONINDEXED                                -",
                        "                    TRACKS(45,15)                             -",
                        "                    FREESPACE(10,15)                          -",
                        "                    CISZ(8192))                               -",
                        "           DATA    (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS.DAT))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE                  AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS",
                "SET       MAXCC = 0",
                "DEFINE    CLUSTER (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS) RECORDSIZE(80,80) REUSE NONINDEXED TRACKS(45,15) FREESPACE(10,15) CISZ(8192)) DATA    (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS.DAT))",
            ],
        };

        private static JclStepDefinition Step4() => new("STEP03", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("IN")
                {
                    Dataset = "AWS.M2.CARDDEMO.ESDSRRDS.PS",
                    Status = "SHR",
                },
                new("OUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.USRSEC.VSAM.ESDS",
                    Status = "SHR",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  REPRO INFILE(IN) OUTFILE(OUT)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(IN) OUTFILE(OUT)",
            ],
        };

        private static JclStepDefinition Step5() => new("STEP04", JclStepKind.Utility)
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
                        " DELETE                  AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS",
                        " SET       MAXCC = 0",
                        " DEFINE    CLUSTER (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS)    -",
                        "                    RECORDSIZE(80,80)                         -",
                        "                    REUSE                                     -",
                        "                    NUMBERED                                  -",
                        "                    TRACKS(45,15)                             -",
                        "                    FREESPACE(10,15)                          -",
                        "                    CISZ(8192))                               -",
                        "           DATA    (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS.DAT))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE                  AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS",
                "SET       MAXCC = 0",
                "DEFINE    CLUSTER (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS) RECORDSIZE(80,80) REUSE NUMBERED TRACKS(45,15) FREESPACE(10,15) CISZ(8192)) DATA    (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS.DAT))",
            ],
        };

        private static JclStepDefinition Step6() => new("STEP05", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("IN")
                {
                    Dataset = "AWS.M2.CARDDEMO.ESDSRRDS.PS",
                    Status = "SHR",
                },
                new("OUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.USRSEC.VSAM.RRDS",
                    Status = "SHR",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "  REPRO INFILE(IN) OUTFILE(OUT)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(IN) OUTFILE(OUT)",
            ],
        };
    }
}
