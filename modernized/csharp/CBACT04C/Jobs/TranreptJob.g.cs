// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TRANREPT.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class TranreptJob : JclJob
    {
        public TranreptJob() : base("TRANREPT", null) { }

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

        private static JclStepDefinition Step2() => new("STEP05R", JclStepKind.Utility)
        {
            Program = "SORT",
            Dds =
            [
                new("SORTIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.BKUP",
                    Generation = "+1",
                    Status = "SHR",
                },
                new("SYMNAMES")
                {
                    InStream =
                    [
                        "TRAN-CARD-NUM,263,16,ZD",
                        "TRAN-PROC-DT,305,10,CH",
                        "PARM-START-DATE,C'2022-01-01'                                      //Dat",
                        "PARM-END-DATE,C'2022-07-06'                                        //Dat",
                    ],
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        " SORT FIELDS=(TRAN-CARD-NUM,A)",
                        " INCLUDE COND=(TRAN-PROC-DT,GE,PARM-START-DATE,AND,",
                        "         TRAN-PROC-DT,LE,PARM-END-DATE)",
                    ],
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SORTOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.DALY",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
            ],
            ControlStatements =
            [
                " SORT FIELDS=(TRAN-CARD-NUM,A)",
                " INCLUDE COND=(TRAN-PROC-DT,GE,PARM-START-DATE,AND,",
                "         TRAN-PROC-DT,LE,PARM-END-DATE)",
            ],
        };

        private static JclStepDefinition Step3() => new("STEP10R", JclStepKind.Program)
        {
            Program = "CBTRN03C",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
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
                new("TRANFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANSACT.DALY",
                    Generation = "+1",
                    Status = "SHR",
                },
                new("CARDXREF")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("TRANTYPE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANTYPE.VSAM.KSDS",
                    Status = "SHR",
                },
                new("TRANCATG")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANCATG.VSAM.KSDS",
                    Status = "SHR",
                },
                new("DATEPARM")
                {
                    Dataset = "AWS.M2.CARDDEMO.DATEPARM",
                    Status = "SHR",
                },
                new("TRANREPT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TRANREPT",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };
    }
}
