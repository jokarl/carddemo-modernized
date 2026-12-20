// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-authorization-ims-db2-mq/jcl/LOADPADB.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class LoadpadbJob : JclJob
    {
        public LoadpadbJob() : base("LOADPADB", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP01", JclStepKind.Program)
        {
            Program = "DFSRRC00",
            Parm = "BMP,PAUDBLOD,PSBPAUTB",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "OEMA.IMS.IMSP.SDFSRESL",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("STEPLIB")
                        {
                            Dataset = "OEMA.IMS.IMSP.SDFSRESL.V151",
                            Status = "SHR",
                        },
                        new("STEPLIB")
                        {
                            Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                            Status = "SHR",
                        },
                    ],
                },
                new("DFSRESLB")
                {
                    Dataset = "OEMA.IMS.IMSP.SDFSRESL",
                    Status = "SHR",
                },
                new("IMS")
                {
                    Dataset = "OEM.IMS.IMSP.PSBLIB",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("IMS")
                        {
                            Dataset = "OEM.IMS.IMSP.DBDLIB",
                            Status = "SHR",
                        },
                    ],
                },
                new("INFILE1")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.ROOT.FILEO",
                    Status = "SHR",
                },
                new("INFILE2")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.CHILD.FILEO",
                    Status = "SHR",
                },
                new("DFSVSAMP")
                {
                    Dataset = "OEMPP.IMS.V15R01MB.PROCLIB",
                    Member = "DFSVSMDB",
                    Status = "SHR",
                },
                new("IMSLOGR")
                {
                    Dummy = true,
                },
                new("IEFRDER")
                {
                    Dummy = true,
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("IMSERR")
                {
                    SysOut = "*",
                },
            ],
        };
    }
}
