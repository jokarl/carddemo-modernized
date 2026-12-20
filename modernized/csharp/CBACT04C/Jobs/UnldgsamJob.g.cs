// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-authorization-ims-db2-mq/jcl/UNLDGSAM.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class UnldgsamJob : JclJob
    {
        public UnldgsamJob() : base("UNLDGSAM", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP01", JclStepKind.Program)
        {
            Program = "DFSRRC00",
            Parm = "DLI,DBUNLDGS,DLIGSAMP,,,,,,,,,,,N",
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
                new("PASFILOP")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.ROOT.GSAM",
                    Status = "OLD",
                    NormalDisposition = "KEEP",
                    AbnormalDisposition = "KEEP",
                },
                new("PADFILOP")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.CHILD.GSAM",
                    Status = "OLD",
                    NormalDisposition = "KEEP",
                    AbnormalDisposition = "KEEP",
                },
                new("DDPAUTP0")
                {
                    Dataset = "OEM.IMS.IMSP.PAUTHDB",
                    Status = "SHR",
                },
                new("DDPAUTX0")
                {
                    Dataset = "OEM.IMS.IMSP.PAUTHDBX",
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
