// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/PRTCATBL.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class PrtcatblJob : JclJob
    {
        public PrtcatblJob() : base("PRTCATBL", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
            Step2(),
            Step3(),
        ];

        private static JclStepDefinition Step1() => new("DELDEF", JclStepKind.Utility)
        {
            Program = "IEFBR14",
            Dds =
            [
                new("THEFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.REPT",
                    Status = "MOD",
                    NormalDisposition = "DELETE",
                },
            ],
        };

        private static JclStepDefinition Step2() => new("STEP05R.PRC001", JclStepKind.Utility)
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
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("FILEOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.BKUP",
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

        private static JclStepDefinition Step3() => new("STEP10R", JclStepKind.Utility)
        {
            Program = "SORT",
            Dds =
            [
                new("SORTIN")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.BKUP",
                    Generation = "+1",
                    Status = "SHR",
                },
                new("SYMNAMES")
                {
                    InStream =
                    [
                        "TRANCAT-ACCT-ID,1,11,ZD",
                        "TRANCAT-TYPE-CD,12,2,CH",
                        "TRANCAT-CD,14,4,ZD",
                        "TRAN-CAT-BAL,18,11,ZD",
                    ],
                },
                new("SYSIN")
                {
                    InStream =
                    [
                        " SORT FIELDS=(TRANCAT-ACCT-ID,A,TRANCAT-TYPE-CD,A,TRANCAT-CD,A)",
                        " OUTREC FIELDS=(TRANCAT-ACCT-ID,X,",
                        "     TRANCAT-TYPE-CD,X,",
                        "     TRANCAT-CD,X,",
                        "     TRAN-CAT-BAL,EDIT=(TTTTTTTTT.TT),9X)",
                    ],
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("SORTOUT")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.REPT",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
            ],
            ControlStatements =
            [
                " SORT FIELDS=(TRANCAT-ACCT-ID,A,TRANCAT-TYPE-CD,A,TRANCAT-CD,A)",
                " OUTREC FIELDS=(TRANCAT-ACCT-ID,X,",
                "     TRANCAT-TYPE-CD,X,",
                "     TRANCAT-CD,X,",
                "     TRAN-CAT-BAL,EDIT=(TTTTTTTTT.TT),9X)",
            ],
        };
    }
}
