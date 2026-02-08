using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCD.DeviceLibrary.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeviceAttribute:Attribute
    {
        public string DeviceType { get; }
        public DeviceAttribute(string deviceType)
        {
            DeviceType = deviceType;
        }
    }
}
