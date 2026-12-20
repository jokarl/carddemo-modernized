// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-authorization-ims-db2-mq/jcl/DBPAUTP0.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Dbpautp0Job : JclJob
    {
        public Dbpautp0Job() : base("DBPAUTP0", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
        ];

        private static JclStepDefinition Step1() => new("STEPDEL", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Dds =
            [
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSUT1")
                {
                    Dataset = "AWS.M2.CARDDEMO.IMSDATA.DBPAUTP0",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("UNLOAD", JclStepKind.Program)
        {
            Program = "DFSRRC00",
            Parm = "(ULU,DFSURGU0,DBPAUTP0)",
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
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("DFSURGU1")
                {
                    Dataset = "AWS.M2.CARDDEMO.IMSDATA.DBPAUTP0",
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
                new("DFSCTL")
                {
                    InStream =
                    [
                        "SBPARM ACTIV=COND",
                    ],
                },
                new("SYSUDUMP")
                {
                    SysOut = "*",
                },
                new("RECON1")
                {
                    Dataset = "OEM.IMS.IMSP.RECON1",
                    Status = "SHR",
                },
                new("RECON2")
                {
                    Dataset = "OEM.IMS.IMSP.RECON2",
                    Status = "SHR",
                },
                new("RECON3")
                {
                    Dataset = "OEM.IMS.IMSP.RECON3",
                    Status = "SHR",
                },
                new("DFSWRK01")
                {
                    Dummy = true,
                },
                new("DFSSRT01")
                {
                    Dummy = true,
                },
            ],
        };
    }
}
