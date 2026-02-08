using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.Data;

namespace ThicknessBinding.DAL
{
    public class BT4560Helper
    {
        private SerialPort serialPort;
        public bool IsConnect { get; set; } = false;
        public BT4560Helper(SerialParam serialParam)
        {
            serialPort = new SerialPort(serialParam.PortName)
            {
                BaudRate = serialParam.BaudRate,
                DataBits = serialParam.DataBits,
                StopBits = (StopBits)System.Enum.Parse(typeof(StopBits), serialParam.StopBits),
                Parity = (Parity)System.Enum.Parse(typeof(Parity), serialParam.Parity),
            };
        }

        public bool Connect()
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
                    serialPort.WriteLine(command);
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

        public string Query(string command)
        {
            if (serialPort.IsOpen && serialPort != null)
            {
                try
                {
                    serialPort.DiscardInBuffer();
                    serialPort.WriteLine(command);
                    return serialPort.ReadLine();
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
