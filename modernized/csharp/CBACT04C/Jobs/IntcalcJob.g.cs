// Generated from the estate's JCL. Rewritten on every run; do not edit.
// Source: jcl/INTCALC.jcl
#nullable enable
namespace Modernized.Jobs
{
    public sealed class IntcalcJob : JclJob
    {
        public IntcalcJob() : base("INTCALC", null) { }

        public override IReadOnlyList<JclStepDefinition> Steps { get; } =
        [
            Step1(),
        ];

        private static JclStepDefinition Step1() => new("STEP15", JclStepKind.Program)
        {
            Program = "CBACT04C",
            Parm = "2022071800",
            Dds =
            [
                new("STEPLIB")
                {
                    Dataset = "AWS.M2.CARDDEMO.LOADLIB",
                    Status = "SHR",
                },
                new("SYSPRINT")
                {
                    SysOut = "*",
                },
                new("SYSOUT")
                {
                    SysOut = "*",
                },
                new("TCATBALF")
                {
                    Dataset = "AWS.M2.CARDDEMO.TCATBALF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("XREFFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.KSDS",
                    Status = "SHR",
                },
                new("XREFFIL1")
                {
                    Dataset = "AWS.M2.CARDDEMO.CARDXREF.VSAM.AIX.PATH",
                    Status = "SHR",
                },
                new("ACCTFILE")
                {
                    Dataset = "AWS.M2.CARDDEMO.ACCTDATA.VSAM.KSDS",
                    Status = "SHR",
                },
                new("DISCGRP")
                {
                    Dataset = "AWS.M2.CARDDEMO.DISCGRP.VSAM.KSDS",
                    Status = "SHR",
                },
                new("TRANSACT")
                {
                    Dataset = "AWS.M2.CARDDEMO.SYSTRAN",
                    Generation = "+1",
                    Status = "NEW",
                    NormalDisposition = "CATLG",
                    AbnormalDisposition = "DELETE",
                },
            ],
        };
    }
}
