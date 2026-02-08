using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using S7.Net;
using System.Text.RegularExpressions;
using CCD.DeviceLibrary.Attributes;
using CCD.DeviceLibrary.Interface;
using CCD.DeviceLibrary.Parameter;

namespace CCD.DeviceLibrary.Devices
{
    [DeviceAttribute("SiemesProtocol")]
    public class S7TCP : PlcBase, IDisposable
    {
        #region 字段和属性

        public bool isConnect { get; set; } = false;
        private readonly object Lock = new object();
        private Plc siemensPLC;
        #endregion

        public S7TCP(string name) : base(name)
        {

        }

        public S7TCPParameter s7TCPParameter { get; set; }

        public override bool Connect()
        {
            s7TCPParameter = (S7TCPParameter)Parameter;
            if (s7TCPParameter.IP.Length < 1)
            {
                return false;
            }
            try
            {
                S7.Net.CpuType memory = S7.Net.CpuType.S71200;
                switch (s7TCPParameter.CpuEnum)
                {
                    case "S7300":
                        memory = S7.Net.CpuType.S7300;
                        break;
                    case "S7400":
                        memory = S7.Net.CpuType.S7400;
                        break;
                    case "S71200":
                        memory = S7.Net.CpuType.S71200;
                        break;
                    case "S71500":
                        memory = S7.Net.CpuType.S71500;
                        break;
                    default:
                        throw new Exception($"西门子PLC连接异常：不支持当前CPU型号{s7TCPParameter.CpuEnum}");
                }
                siemensPLC = new Plc(memory, s7TCPParameter.IP, 0, 1);
                try
                {
                    siemensPLC.Open();
                    siemensPLC.ReadTimeout = 3000;
                    siemensPLC.WriteTimeout = 3000;
                    isConnect = true;
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("西门子PLC连接异常：" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("西门子PLC连接异常：" + ex.Message);
            }
        }

        public override void DisConnect()
        {
            if (isConnect)
            {
                siemensPLC?.Close();
                isConnect = false;
            }
        }

        public override bool Write(string memoryName, short value)
        {
            if (isConnect)
            {
                try
                {
                    if (value == null)
                    {
                        throw new Exception("写入值不能为空");
                    }
                    ProcessingFormat(memoryName, out int db, out int startByteAdr, out DataType memory);
                    lock (Lock)
                    {
                        siemensPLC.Write(memory, db, startByteAdr, value);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取多个Short值异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC读取单个Short值失败：PLC尚未连接!");
            }
        }

        public override bool Write(string memoryName, int value)
        {
            throw new NotImplementedException();
        }

        public override bool Read(string memoryName, out short value)
        {
            value = -1;
            if (isConnect)
            {
                try
                {
                    ProcessingFormat(memoryName, out int db, out int startByteAdr, out DataType memory);
                    lock (Lock)
                    {
                        byte[] bytes = siemensPLC.ReadBytes(memory, db, startByteAdr, 1);
                        value = Convert.ToInt16(bytes[0]);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取单个Short值异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC读取单个Short值失败：PLC尚未连接!");
            }
        }

        public override bool Read(string memoryName, out int value)
        {
            value = -1;
            if (isConnect)
            {
                try
                {
                    ProcessingFormat(memoryName, out int db, out int startByteAdr, out DataType memory);
                    lock (Lock)
                    {
                        value = (int)siemensPLC.Read(memory, db, startByteAdr, VarType.DInt, 1);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取多个Short值异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC读取单个Short值失败：PLC尚未连接!");
            }
        }

        public override bool Read(string memoryName, int valueCount, out short[] value)
        {
            value = null;
            if (isConnect)
            {
                try
                {
                    ProcessingFormat(memoryName, out int db, out int startByteAdr, out DataType memory);
                    byte[] bytes = new byte[] { };
                    lock (Lock)
                    {
                        bytes = (byte[])siemensPLC.Read(memory, db, startByteAdr, VarType.Byte, valueCount);
                    }
                    short[] shorts = new short[bytes.Length];
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        shorts[i] = bytes[i];
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取多个Short值异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC读取单个Short值失败：PLC尚未连接!");
            }
        }

        #region 处理点位格式
        private void ProcessingFormat(string variable, out int db, out int startByteAdr, out DataType memory)
        {
            memory = DataType.DataBlock;
            db = 0;
            startByteAdr = 0;
            try
            {
                if (variable.Contains("DB"))
                {
                    memory = DataType.DataBlock;
                }
                else if (variable.Contains("M"))
                {
                    memory = DataType.Memory;
                }
                else
                {
                    throw new Exception("目前只支持DB区和M区");
                }
                Match match = Regex.Match(variable, @"DB(\d+)\.(\d+)");
                if (match.Length == 0)
                {
                    throw new Exception("<DB100.1>点位格式不正确");
                }
                db = Convert.ToInt32(match.Groups[1].Value);
                startByteAdr = Convert.ToInt32(match.Groups[2].Value);
            }
            catch (Exception ex)
            {
                throw new Exception($"PLC处理点位格式异常：{ex.Message}");
            }
        }
        #endregion

        #region PLC批量写入Int值
        

        public override bool Write(string memoryName, int[] values)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
