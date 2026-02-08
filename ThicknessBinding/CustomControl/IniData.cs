using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.CustomControl
{
    public class IniData
    {
        public string group { get; set; }
        public string name { get; set; }
        public string str { get; set; }
        public bool delete { get; set; } = true;
    }
}
