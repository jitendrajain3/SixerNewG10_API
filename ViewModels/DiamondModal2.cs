using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DaimondModel2.Custome.T20New
{

    public class T1
    {
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public int Srno { get; set; }
        public string UpdateTime { get; set; }
        public string b1 { get; set; }
        public string bs1 { get; set; }
        public string gtype { get; set; }
        public string gstatus { get; set; }
        public string l1 { get; set; }
        public string lasttime { get; set; }
        public string ls1 { get; set; }
        public string marketId { get; set; }
        public int max { get; set; }
        public int min { get; set; }
        public string nation { get; set; }
        public string remark { get; set; }
        public string sectionId { get; set; }
    }

    public class BF
    {
        public IList<T1> t1 { get; set; }
        public IList<T1> t2 { get; set; }
    }

    public class Data
    {
        public IList<T1> bf { get; set; }
    }

    public class Example
    {
        public Data data { get; set; }
        public bool success { get; set; }
    }


}

namespace DaimondModel2.Custome.T20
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

namespace DaimondModel2.Custome.Oneday
{
    public class Bf
    {
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public string Srno { get; set; }
        public string UpdateTime { get; set; }
        public int b1 { get; set; }
        public int bs1 { get; set; }
        public string gameType { get; set; }
        public string gstatus { get; set; }
        public int l1 { get; set; }
        public string lasttime { get; set; }
        public int ls1 { get; set; }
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
namespace DaimondModel2.Custome.Lucky7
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
namespace DaimondModel2.Custome.AB2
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

namespace DaimondModel2.Custome.ResultList
{

    public class Datum
    {
        public string mid { get; set; }
        public string result { get; set; }
    }

    public class Example
    {
        public IList<Datum> data { get; set; }
        public bool success { get; set; }
    }
}