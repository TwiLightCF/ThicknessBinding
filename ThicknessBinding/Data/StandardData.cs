using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.Data
{
    public class StandardData
    {
        public string standardName { get; set; } = string.Empty;
        public string standardMinValue { get; set; } = string.Empty;
        public string standardMaxValue { get; set; } = string.Empty;
        public string selfDischargeMinTime { get; set; } = string.Empty;
        public string selfDischargeMaxTime { get; set; } = string.Empty;
    }
}
