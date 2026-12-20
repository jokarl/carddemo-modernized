// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/DUSRSECJ.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class DusrsecjJob : JclJob
    {
        public DusrsecjJob() : base("DUSRSECJ", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
        ];

        private static JclStepDefinition Step1() => new("PREDEL", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Dds =
            [
                new("DD01")
                {
                    Dataset = "AWS.M2.CARDDEMO.USRSEC.PS",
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
                    Dataset = "AWS.M2.CARDDEMO.USRSEC.PS",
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
                        " DELETE                  AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS",
                        " SET       MAXCC = 0",
                        " DEFINE    CLUSTER (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS)    -",
                        "                    KEYS(8,0)                                 -",
                        "                    RECORDSIZE(80,80)                         -",
                        "                    REUSE                                     -",
                        "                    INDEXED                                   -",
                        "                    TRACKS(45,15)                             -",
                        "                    FREESPACE(10,15)                          -",
                        "                    CISZ(8192))                               -",
                        "           DATA    (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS.DAT)) -",
                        "           INDEX   (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS.IDX))",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE                  AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS",
                "SET       MAXCC = 0",
                "DEFINE    CLUSTER (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS) KEYS(8,0) RECORDSIZE(80,80) REUSE INDEXED TRACKS(45,15) FREESPACE(10,15) CISZ(8192)) DATA    (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS.DAT)) INDEX   (NAME(AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS.IDX))",
            ],
        };

        private static JclStepDefinition Step4() => new("STEP03", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Dds =
            [
                new("IN")
                {
                    Dataset = "AWS.M2.CARDDEMO.USRSEC.PS",
                    Status = "SHR",
                },
                new("OUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.USRSEC.VSAM.KSDS",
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
