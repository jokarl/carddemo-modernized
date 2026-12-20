// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/CUSTFILE.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class CustfileJob : JclJob
    {
        public CustfileJob() : base("CUSTFILE", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
            Step4(),
            Step5(),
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
                        " /F CICSAWSA,'CEMT SET FIL(CUSTDAT ) CLO'",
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
                        "   DELETE AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS -",
                        "          CLUSTER",
                        "   IF MAXCC LE 08 THEN SET MAXCC = 0",
                    ],
                },
            ],
            ControlStatements =
            [
                "DELETE AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS CLUSTER",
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
                        "   DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS) -",
                        "          CYLINDERS(1 5) -",
                        "          VOLUMES(AWSHJ1 -",
                        "          ) -",
                        "          KEYS(9 0) -",
                        "          RECORDSIZE(500 500) -",
                        "          SHAREOPTIONS(2 3) -",
                        "          ERASE -",
                        "          INDEXED -",
                        "          ) -",
                        "          DATA (NAME(AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS.DATA) -",
                        "          ) -",
                        "          INDEX (NAME(AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS.INDEX) -",
                        "          )",
                    ],
                },
            ],
            ControlStatements =
            [
                "DEFINE CLUSTER (NAME(AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS) CYLINDERS(1 5) VOLUMES(AWSHJ1 ) KEYS(9 0) RECORDSIZE(500 500) SHAREOPTIONS(2 3) ERASE INDEXED ) DATA (NAME(AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS.DATA) ) INDEX (NAME(AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS.INDEX) )",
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
                new("CUSTDATA")
                {
                    Dataset = "AWS.M2.CARDDEMO.CUSTDATA.PS",
                    Status = "SHR",
                },
                new("CUSTVSAM")
                {
                    Dataset = "AWS.M2.CARDDEMO.CUSTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "   REPRO INFILE(CUSTDATA) OUTFILE(CUSTVSAM)",
                    ],
                },
            ],
            ControlStatements =
            [
                "REPRO INFILE(CUSTDATA) OUTFILE(CUSTVSAM)",
            ],
        };

        private static JclStepDefinition Step5() => new("OPCIFIL", JclStepKind.Program)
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
                        " /F CICSAWSA,'CEMT SET FIL(CUSTDAT ) OPE'",
                    ],
                },
            ],
        };
    }
}
