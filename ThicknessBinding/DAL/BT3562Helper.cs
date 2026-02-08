using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ThicknessBinding.Data;
using ThicknessBinding.HiokiEnum;

namespace ThicknessBinding.DAL
{
    public class BT3562Helper
    {
        /// <summary>
        /// 电压量程对照表，要把数字转成科学计数法6位有效数字
        /// </summary>
        private static readonly Dictionary<VoltRange, decimal> VoltRangeMap = new Dictionary<VoltRange, decimal>() { { VoltRange.SixVolt, 6 }, { VoltRange.SixtyVolt, 60 } };
        /// <summary>
        /// 电阻量程对照表，要把数字转成科学计数法5位有效数字？
        /// </summary>
        private static readonly Dictionary<ResRange, decimal> ResRangeMap = new Dictionary<ResRange, decimal>() { { ResRange.ThreeMilliOhm,0.003m},{ ResRange.ThirtyMilliOhm, 0.03m },
            { ResRange.ThreeHundredMilliOhm, 0.3m },{ResRange.ThreeOhm,3m },{ResRange.ThirtyOhm,30m },{ResRange.ThreeHundredOhm,300m },{ResRange.ThreeThousandOhm,3000m } };

        private SerialPort serialPort;
        public bool IsConnect { get; set; } = false;
        public BT3562Helper(SerialParam serialParam)
        {
            serialPort = new SerialPort(serialParam.PortName)
            {
                BaudRate = serialParam.BaudRate,
                DataBits = serialParam.DataBits,
                StopBits = (StopBits)System.Enum.Parse(typeof(StopBits), serialParam.StopBits),
                Parity = (Parity)System.Enum.Parse(typeof(Parity), serialParam.Parity),
            };
        }

        public bool Connect(VoltRange voltRange, ResRange resRange)
        {
            try
            {
                if (serialPort != null && IsConnect)
                {
                    IsConnect = serialPort.IsOpen;
                    return IsConnect;
                }
                else
                {
                    serialPort.Open();
                    string vrange = VoltRangeMap[voltRange].ToString("e6");
                    string rrange = ResRangeMap[resRange].ToString("e6");
                    serialPort.DiscardInBuffer();
                    string configMsg = $":FUNC RV;:TRIG:SOUR IMM;:INIT:CONT ON;:VOLT:RANG {vrange};:RES:RANG {rrange};:SYST:KLOC OFF\r\n";
                    serialPort.Write(configMsg);

                    IsConnect= serialPort.IsOpen;
                    return serialPort.IsOpen;
                }
            }
            catch
            {
                return false;
            }
        }

        public void DisConnect()
        {
            if (serialPort.IsOpen && serialPort != null)
            {
                serialPort.Close();
            }
        }

        public bool SendCommand(string command)
        {
            if (serialPort.IsOpen && serialPort != null)
            {
                try
                {
                    serialPort.Write(command);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("指令发送失败：" + ex.Message);
                }
            }
            else
            {
                throw new Exception("连接失败，请检查内阻仪通讯！");
            }
        }

        public string Receive(string command)
        {
            if (serialPort.IsOpen && serialPort != null)
            {
                try
                {
                    int receiveLength = 0;
                    string message = null;
                    serialPort.Write(command);
                    Thread.Sleep(100);//必须要延时读取，因为仪器读取数据需要时间
                    do
                    {
                        receiveLength = serialPort.BytesToRead;
                        if (receiveLength > 0)
                        {
                            message += serialPort.ReadExisting();
                        }
                        Task.Delay(10);
                    }
                    while (!(receiveLength == 0 && serialPort.BytesToRead == 0));
                    return message;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                throw new Exception("内阻仪未连接，请检查");
            }
        }
    }
}
