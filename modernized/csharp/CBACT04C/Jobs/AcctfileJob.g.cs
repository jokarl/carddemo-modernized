// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/ACCTFILE.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class AcctfileJob : JclJob
    {
        public AcctfileJob() : base("ACCTFILE", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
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
                        "   DELETE AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS -",
                        "          CLUSTER",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS CLUSTER",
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(11 0) -",
                        "          RECORDSIZE(300 300) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(11 0) RECORDSIZE(300 300) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS.INDEX) )",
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
                new("ACCTDATA")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.PS",
                    Status = "SHR",
                },
                new("ACCTVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(ACCTDATA) OUTFILE(ACCTVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(ACCTDATA) OUTFILE(ACCTVSAM)",
            ],
        };
    }
}
