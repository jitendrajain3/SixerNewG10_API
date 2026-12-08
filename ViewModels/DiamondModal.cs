using System.Collections.Generic;


namespace BigBossClone.ViewModels
{
    public class Detail
    {
        public string roundId { get; set; }
        public string Competition { get; set; }
        public string Sport { get; set; }
        public int SportID { get; set; }
        public string autotime { get; set; }
        public string cardindex { get; set; }
        public string cardindex2 { get; set; }
        public string cardindexmain { get; set; }
    }

    public class Lastresult
    {
        public string roundid { get; set; }
        public string result { get; set; }
    }

    public class Runner
    {
        public string nation { get; set; }
        public string status { get; set; }
        public string backprice { get; set; }
        public string backsize { get; set; }
        public string layprice { get; set; }
        public string laysize { get; set; }
        public string c1 { get; set; }
        public string c2 { get; set; }
        public string c3 { get; set; }
        public int srno { get; set; }
    }

    public class CasinoOdds
    {
        public Detail detail { get; set; }
        public List<Runner> runner { get; set; }
    }


    public class Datum
    {
        public string mid { get; set; }
        public string result { get; set; }
    }

    public class CasinoResult
    {
        public IList<Datum> data { get; set; }
        public bool success { get; set; }
    }
}

namespace DaimondModel.MyModels
{

    public class Detail
    {
        public string roundId { get; set; }
        public string Competition { get; set; }
        public string Sport { get; set; }
        public int SportID { get; set; }
        public string autotime { get; set; }
        public string cardindex { get; set; }
        public string cardindex2 { get; set; }
        public string cardindexmain { get; set; }
    }

    public class Lastresult
    {
        public string roundid { get; set; }
        public string result { get; set; }
    }

    public class Runner
    {
        public string nation { get; set; }
        public string status { get; set; }
        public string backprice { get; set; }
        public string backsize { get; set; }
        public string layprice { get; set; }
        public string laysize { get; set; }
        public string c1 { get; set; }
        public string c2 { get; set; }
        public string c3 { get; set; }
        public int srno { get; set; }
    }

    public class Example
    {
        public Detail detail { get; set; }
        public Lastresult lastresult { get; set; }
        public List<Runner> runner { get; set; }
    }
}
