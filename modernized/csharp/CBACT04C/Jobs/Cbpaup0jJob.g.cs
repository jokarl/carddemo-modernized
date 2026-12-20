// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: app-authorization-ims-db2-mq/jcl/CBPAUP0J.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Cbpaup0jJob : JclJob
    {
        public Cbpaup0jJob() : base("CBPAUP0J", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP01", JclStepKind.Program)
        {
            Program = "DFSRRC00",
            Parm = "BMP,CBPAUP0C,PSBPAUTB",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "IMS.SDFSRESL",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("STEPLIB")
                        {
                            Dataset = "XXXXXXXX.PROD.LOADLIB",
                            Status = "SHR",
                        },
                    ],
                },
                new("DFSRESLB")
                {
                    Dataset = "IMS.SDFSRESL",
                    Status = "SHR",
                },
                new("PROCLIB")
                {
                    Dataset = "IMS.PROCLIB",
                    Status = "SHR",
                },
                new("DFSSEL")
                {
                    Dataset = "IMS.SDFSRESL",
                    Status = "SHR",
                },
                new("IMS")
                {
                    Dataset = "IMS.PSBLIB",
                    Status = "SHR",
                    Concatenated =
                    [
                        new("IMS")
                        {
                            Dataset = "IMS.DBDLIB",
                            Status = "SHR",
                        },
                    ],
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        "00,00001,00001,Y",
                    ],
                },
                new("SYSOUX")
                {
                    SysOut = "*",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SYSABOUT")
                {
                    SysOut = "*",
                },
                new("ABENDAID")
                {
                    SysOut = "*",
                },
                new("IEFRDER")
                {
                    Dummy = true,
                },
                new("IMSLOGR")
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
