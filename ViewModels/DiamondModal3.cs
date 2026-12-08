using System.Collections.Generic;

namespace DaimondModel3.Custome.Oneday
{
    public class Bf
    {
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public string Srno { get; set; }
        public string UpdateTime { get; set; }
        public string b1 { get; set; }
        public string bs1 { get; set; }
        public string gameType { get; set; }
        public string gstatus { get; set; }
        public string l1 { get; set; }
        public string lasttime { get; set; }
        public string ls1 { get; set; }
        public string marketId { get; set; }
        public string max { get; set; }
        public string min { get; set; }
        public string nation { get; set; }
        public string remark { get; set; }
        public string sectionId { get; set; }
    }

    public class Data
    {
        public IList<Bf> bf { get; set; }
    }

    public class Example
    {
        public Data data { get; set; }
        public bool success { get; set; }
    }
}

namespace DaimondModel3.Custome.T20
{
    public class T1
    {
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public string C4 { get; set; }
        public string C5 { get; set; }
        public string C6 { get; set; }
        public string autotime { get; set; }
        public string gtype { get; set; }
        public int max { get; set; }
        public string mid { get; set; }
        public int min { get; set; }
        public string remark { get; set; }
    }

    public class T2
    {
        public string gstatus { get; set; }
        public string mid { get; set; }
        public string nation { get; set; }
        public string rate { get; set; }
        public string sid { get; set; }
    }

    public class Data
    {
        public IList<T1> t1 { get; set; }
        public IList<T2> t2 { get; set; }
    }

    public class Example
    {
        public Data data { get; set; }
        public bool success { get; set; }
    }


}

namespace DaimondModel3.Custome.Lucky7
{
    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string gtype { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string C1 { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string nat { get; set; }
        public string sid { get; set; }
        public string rate { get; set; }
        public string gstatus { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public int l1 { get; set; }
        public int b1 { get; set; }
    }

    public class Data
    {
        public List<T1> t1 { get; set; }
        public List<T2> t2 { get; set; }
    }

    public class Luck7Model 
    {
        public bool success { get; set; }
        public Data data { get; set; }
    }

}

namespace DaimondModel3.Custome.Lucky7B
{
    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string gtype { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string C1 { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string nat { get; set; }
        public string sid { get; set; }
        public string rate { get; set; }
        public string gstatus { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public int l1 { get; set; }
        public int b1 { get; set; }
    }

    public class Data
    {
        public List<T1> t1 { get; set; }
        public List<T2> t2 { get; set; }
    }

    public class Luck7BModel
    {
        public bool success { get; set; }
        public Data data { get; set; }
    }

}

namespace DaimondModel3.Custome.AB2
{
    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string remark { get; set; }
        public string gtype { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string C1 { get; set; }
        public string Cards { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string nat { get; set; }
        public string sid { get; set; }
        public string b1 { get; set; }
        public string gstatus { get; set; }
    }

    public class Data
    {
        public List<T1> t1 { get; set; }
        public List<T2> t2 { get; set; }
    }

    public class Model
    {
        public bool success { get; set; }
        public Data data { get; set; }
    }


}

namespace DaimondModel3.Custome.Test
{
    public class Example
    {
        public Data data { get; set; }
        public bool success { get; set; }
    }

    public class Data
    {
        public IList<T1> t1 { get; set; }
        public IList<T2> t2 { get; set; }
    }

    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string gtype { get; set; }
        public string remark { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public string C4 { get; set; }
        public string C5 { get; set; }
        public string C6 { get; set; }
        public string C7 { get; set; }
        public string C8 { get; set; }
        public string C9 { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string nation { get; set; }
        public string tsection { get; set; }
        public string trate { get; set; }
        public string lsection { get; set; }
        public string lrate { get; set; }
        public string dsectionid { get; set; }
        public string drate { get; set; }
        public string tstatus { get; set; }
        public string lstatus { get; set; }
        public string dstatus { get; set; }
    }
}

namespace DaimondModel3.Custome.DragonTiger2020
{
    public class Example
    {
        public Data data { get; set; }
        public bool success { get; set; }
    }

    public class Data
    {
        public IList<T1> t1 { get; set; }
        public IList<T2> t2 { get; set; }
    }

    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string gtype { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string C1 { get; set; }
        public string C2 { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string nat { get; set; }
        public string sid { get; set; }
        public string rate { get; set; }
        public string gstatus { get; set; }
        public string min { get; set; }
        public string max { get; set; }
    }
}

namespace DaimondModel3.Custome.AAA
{
    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string remark { get; set; }
        public string C1 { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string sid { get; set; }
        public string nat { get; set; }
        public string b1 { get; set; }
        public string l1 { get; set; }
        public string gtype { get; set; }
        public string gstatus { get; set; }
        public int min { get; set; }
        public int max { get; set; }
    }

    public class Data
    {
        public List<T1> t1 { get; set; }
        public List<T2> t2 { get; set; }
    }

    public class AmarAkbarAnthonyModel
    {
        public bool success { get; set; }
        public Data data { get; set; }
    }

}

namespace DaimondModel3.Custome.BollyWood
{
    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public string remark { get; set; }
        public string C1 { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string sid { get; set; }
        public string nat { get; set; }
        public string b1 { get; set; }
        public string l1 { get; set; }
        public string gtype { get; set; }
        public string gstatus { get; set; }
        public int min { get; set; }
        public int max { get; set; }
    }

    public class Data
    {
        public List<T1> t1 { get; set; }
        public List<T2> t2 { get; set; }
    }

    public class BollyWoodCasinoModel
    {
        public bool success { get; set; }
        public Data data { get; set; }
    }

}

namespace DaimondModel3.Custome.Card32A
{
    public class T1
    {
        public string mid { get; set; }
        public string autotime { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public string C4 { get; set; }
        public string remark { get; set; }
        public string desc { get; set; }
    }

    public class T2
    {
        public string mid { get; set; }
        public string sid { get; set; }
        public string nation { get; set; }
        public string b1 { get; set; }
        public string bs1 { get; set; }
        public string l1 { get; set; }
        public string ls1 { get; set; }
        public string gtype { get; set; }
        public string gstatus { get; set; }

    }

    public class Data
    {
        public List<T1> t1 { get; set; }
        public List<T2> t2 { get; set; }
    }

    public class Card32AModel
    {
        public bool success { get; set; }
        public Data data { get; set; }
    }

}

