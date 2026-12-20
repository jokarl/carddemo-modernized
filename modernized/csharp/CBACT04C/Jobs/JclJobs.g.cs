// Generated from the estate's JCL. Rewritten on every run; do not edit.
#nullable enable
namespace Modernized.Jobs
{
    public static class JclJobs
    {
        public static IReadOnlyList<JclJob> All { get; } =
        [
            new Cbpaup0jJob(),
            new Dbpautp0Job(),
            new LoadpadbJob(),
            new UnldgsamJob(),
            new UnldpadbJob(),
            new Creadb2Job(),
            new Mnttrdb2Job(),
            new TranextrJob(),
            new AcctfileJob(),
            new CardfileJob(),
            new CbadmcdjJob(),
            new CbexportJob(),
            new CbimportJob(),
            new ClosefilJob(),
            new CombtranJob(),
            new CreastmtJob(),
            new CustfileJob(),
            new DalyrejsJob(),
            new DefcustJob(),
            new DefgdgbJob(),
            new DefgdgdJob(),
            new DiscgrpJob(),
            new DusrsecjJob(),
            new EsdsrrdsJob(),
            new FtpjclsJob(),
            new IntcalcJob(),
            new Intrdrj1Job(),
            new Intrdrj2Job(),
            new OpenfilJob(),
            new PosttranJob(),
            new PrtcatblJob(),
            new ReadacctJob(),
            new ReadcardJob(),
            new ReadcustJob(),
            new ReadxrefJob(),
            new ReptfileJob(),
            new TcatbalfJob(),
            new TranbkpJob(),
            new TrancatgJob(),
            new TranfileJob(),
            new TranidxJob(),
            new TranreptJob(),
            new TrantypeJob(),
            new Txt2pdf1Job(),
            new WaitstepJob(),
            new XreffileJob(),
        ];

        public static JclJob? Find(string name) =>
            All.FirstOrDefault(j => string.Equals(j.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}
