using CCD.DeviceLibrary.Parameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCD.DeviceLibrary.Interface
{
    public abstract class PlcBase : IDisposable
    {
        public string Name { get; }
        public bool IsConnected { get; }

        public PlcBase(string name)
        {
            Name = name;
        }
        public virtual PlcParameterBase Parameter { get; set; }
        public void Dispose()
        {
            if (IsConnected)
            {
                DisConnect();
            }
            Dispose();
        }

        public abstract bool Connect();
        public abstract void DisConnect();

        #region 写入方法
        public abstract bool Write(string memoryName, short value);
        public abstract bool Write(string memoryName, int value);
        public abstract bool Write(string memoryName, int[] values);
        #endregion

        #region 读取方法
        public abstract bool Read(string memoryName, out short value);
        public abstract bool Read(string memoryName, out int value);
        public abstract bool Read(string adress, int valueCount,out short[] values);

        #endregion

        protected bool CanConvertTo<ConvertType>(IConvertible value) where ConvertType : IConvertible
        {
            try
            {
                if (value == null)
                {
                    return false;
                }
                value.ToType(typeof(ConvertType), null);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
