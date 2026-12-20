// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-authorization-ims-db2-mq/jcl/UNLDPADB.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class UnldpadbJob : JclJob
    {
        public UnldpadbJob() : base("UNLDPADB", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
        ];

        private static JclStepDefinition Step1() => new("STEP0", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SYSDUMP")
                {
                    SysOut = "*",
                },
                new("DD1")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.ROOT.FILEO",
                    Status = "OLD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
                new("DD2")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.CHILD.FILEO",
                    Status = "OLD",
                    NormalDisposition = "DELETE",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("STEP01", JclStepKind.Program)
        {
            Program = "DFSRRC00",
            Parm = "DLI,PAUDBUNL,PAUTBUNL,,,,,,,,,,,N",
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
                new("OUTFIL1")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.ROOT.FILEO",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
                new("OUTFIL2")
                {
                    Dataset = "AWS.M2.CARDDEMO.PAUTDB.CHILD.FILEO",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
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
