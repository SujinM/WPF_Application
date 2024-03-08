using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMSTestConsoleApp.Configuration
{
    public class PLCConfig
    {
        public string AmsNetID { get; set; }
        public int AmsPort { get; set; }
        public List<string> VariableNames { get; set; }
    }
}
