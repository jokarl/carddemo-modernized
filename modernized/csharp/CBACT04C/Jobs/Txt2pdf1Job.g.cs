// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/TXT2PDF1.JCL
#nullable enable
namespace Modernized.Jobs
{
    public sealed class Txt2pdf1Job : JclJob
    {
        public Txt2pdf1Job() : base("TXT2PDF1", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("TXT2PDF", JclStepKind.Utility)
        {
            Program = "IKJEFT1B",
            Parm = "('')",
            Cond = new([new(0, JclCompare.Ne, null)]),
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.LBD.TXT2PDF.LOAD",
                    Status = "SHR",
                },
                new("SYSEXEC")
                {
                    Dataset = "AWS.M2.LBD.TXT2PDF.EXEC",
                    Status = "SHR",
                },
                new("INDD")
                {
                    Dataset = "AWS.M2.CARDDEMO.STATEMNT.PS",
                    Status = "SHR",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSTSPRT")
                {
                    SysOut = "*",
                },
                new("SYSTSIN")
                {
                    InStream =
                    [
                        " %TXT2PDF BROWSE Y IN DD:INDD +",
                        " OUT 'AWS.M2.CARDDEMO.STATEMNT.PS.PDF'",
                    ],
                },
            ],
            ControlStatements =
            [
                "%TXT2PDF BROWSE Y IN DD:INDD OUT 'AWS.M2.CARDDEMO.STATEMNT.PS.PDF'",
            ],
        };
    }
}
