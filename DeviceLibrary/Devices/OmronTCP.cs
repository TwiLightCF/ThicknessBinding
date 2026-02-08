using CCD.DeviceLibrary.Attributes;
using CCD.DeviceLibrary.Interface;
using CCD.DeviceLibrary.Parameter;
using HslCommunication.Profinet.Omron;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCD.DeviceLibrary.Devices
{
    [DeviceAttribute("OmronProtocol")]
    public class OmronTCP : PlcBase, IDisposable
    {
        public bool isConnect { get; set; } = false;
        private readonly object Lock = new object();
        private OmronFinsNet omronFinsNet = new OmronFinsNet();

        public OmronTCP(string name) : base(name)
        {
        }

        public OmronTCPParameter omronTCPParameter { get; set; }

        public override bool Connect()
        {
            try
            {
                omronTCPParameter = (OmronTCPParameter)Parameter;
                if (!HslCommunication.Authorization.SetAuthorizationCode("95057912-579c-42d1-ad31-eb598f73706f"))
                {
                    //return OperateResult.CreateFail("HslCommunication授权激活失败！");
                }
                omronFinsNet = new OmronFinsNet(omronTCPParameter.IP, omronTCPParameter.Port);
                omronFinsNet.ConnectTimeOut = 3000;
                HslCommunication.OperateResult operate = omronFinsNet.ConnectServer();
                if (operate.IsSuccess)
                {
                    isConnect = true;
                    //return OperateResult.CreateSuccess("PLC连接成功！");
                    return isConnect;
                }
                else
                {
                    //return OperateResult.CreateFail("PLC连接失败：" + operate.Message);
                    return isConnect;
                }
            }
            catch (Exception ex)
            {
                //return OperateResult.CreateFail("PLC连接异常：" + ex.Message);
                return isConnect;
            }
        }

        public override void DisConnect()
        {
            if (isConnect)
            {
                omronFinsNet?.ConnectClose();
                isConnect = false;
            }
        }

        public override bool Write(string memoryName, short value)
        {
            if (isConnect)
            {
                try
                {
                    lock (Lock)
                    {
                        HslCommunication.OperateResult writeResult = omronFinsNet.Write(memoryName, value);
                        if (!writeResult.IsSuccess)
                        {
                            throw new Exception("PLC写入失败：" + writeResult.Message);
                        }
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC写入异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC尚未连接!");
            }
        }

        public override bool Write(string memoryName, int value)
        {
            if (isConnect)
            {
                try
                {
                    lock (Lock)
                    {
                        HslCommunication.OperateResult writeResult = omronFinsNet.Write(memoryName, value);
                        if (!writeResult.IsSuccess)
                        {
                            throw new Exception("PLC写入失败：" + writeResult.Message);
                        }
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC写入异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC尚未连接!");
            }
        }
        public override bool Write(string memoryName, int[] values)
        {
            values = null;
            if (isConnect)
            {
                try
                {
                    lock (Lock)
                    {
                        HslCommunication.OperateResult writeResult = omronFinsNet.Write(memoryName, values);
                        if (!writeResult.IsSuccess)
                        {
                            throw new Exception("PLC写入失败：" + writeResult.Message);
                        }
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC写入异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC尚未连接!");
            }
        }
        public override bool Read(string memoryName, out short value)
        {
            if (isConnect)
            {
                try
                {
                    lock (Lock)
                    {
                        ushort len = 10;
                        HslCommunication.OperateResult<short[]> readResult = omronFinsNet.ReadInt16(memoryName, len);
                        if (readResult.IsSuccess)
                        {
                            value = readResult.Content[0];
                            return true;
                        }
                        else
                        {
                            throw new Exception("PLC读取失败：" + readResult.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC尚未连接!");
            }
        }

        public override bool Read(string memoryName, out int value)
        {
            if (isConnect)
            {
                try
                {
                    lock (Lock)
                    {
                        ushort len = 10;
                        HslCommunication.OperateResult<short[]> readResult = omronFinsNet.ReadInt16(memoryName, len);
                        if (readResult.IsSuccess)
                        {
                            value = readResult.Content[0];
                            return true;
                        }
                        else
                        {
                            throw new Exception("PLC读取失败：" + readResult.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC尚未连接!");
            }
        }

        public override bool Read(string adress, int valueCount, out short[] values)
        {
            if (isConnect)
            {
                try
                {
                    lock (Lock)
                    {
                        ushort len = Convert.ToUInt16(valueCount);
                        HslCommunication.OperateResult<short[]> readResult = omronFinsNet.ReadInt16(adress, len);
                        if (readResult.IsSuccess)
                        {
                            values = readResult.Content;
                            return true;
                        }
                        else
                        {
                            throw new Exception("PLC读取失败：" + readResult.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("PLC读取异常：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("PLC尚未连接!");
            }
        }


    }
}
