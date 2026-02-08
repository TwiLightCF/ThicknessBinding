using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.Data
{
    internal class GetMesResuitDataM<T> where T : class
    {
        public string msg { get; set; }
        public bool flag { get; set; }
        public int code { get; set; }
        public T data { get; set; }
    }
}
