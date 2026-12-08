using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DaimondModel2.Custome.Test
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
