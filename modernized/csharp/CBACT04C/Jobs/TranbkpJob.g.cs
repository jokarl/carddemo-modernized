// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TRANBKP.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TranbkpJob : JclJob
    {
        public TranbkpJob() : base("TRANBKP", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
        ];

        private static JclStepDefinition Step1() => new("STEP05R.PRC001", JclStepKind.Utility)
        {
            Program = "IDCAMS",
            Procedure = "REPROC",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("FILEIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.VSAM.KSDS",
                    Status = "SHR",
                },
                new("FILEOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.BKUP",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("SYSIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.CNTL",
                    Member = "REPROCT",
                    Status = "SHR",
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
            Cond = new([new(4, JclCompare.Lt, null)]),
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
    }
}
