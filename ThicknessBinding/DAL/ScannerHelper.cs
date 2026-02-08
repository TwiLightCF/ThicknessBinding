using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ThicknessBinding.DAL
{
    public class ScannerHelper
    {
        private bool isOpen = false;
        private string ip { get; set; }
        private int port { get; set; }
        private int receiveTime = 2000;
        private int sendTimeout = 2000;
        private int getDateTimeout = 5000;

        private Socket socket;

        public ScannerHelper(string IP, int Port)
        {
            ip = IP;
            port = Port;
        }

        /// <summary>
        /// 连接扫码器
        /// </summary>
        /// <param name="IP"></param>
        /// <param name="Port"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool Connect()
        {
            if (ip.Length < 1 || port == 0)
            {
                return false;
            }
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.ReceiveTimeout = receiveTime;
            socket.SendTimeout = sendTimeout;
            try
            {
                socket.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
                isOpen = true;
                return true;
            }
            catch (Exception ex)
            {
                isOpen = false;
                throw new Exception("扫码器连接异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 获取条码信息
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string GetCode()
        {
            if (!isOpen)
            {
                throw new Exception("扫码器未连接，无法扫码!");
            }
            try
            {
                //清缓存
                ClearRAM();
                //发送扫码信息
                socket.Send(Encoding.ASCII.GetBytes("LON\r\n"));
                Thread.Sleep(100);//延时100
                byte[] buff = new byte[512];
                int count = socket.Receive(buff);
                if (count == 0)
                {
                    throw new Exception("扫码失败：读取二维码为空！");
                }
                string result = Encoding.Default.GetString(buff);
                string[] result1 = result.Split('\0');
                string[] result2 = result1[0].Split('\r');//
                if (result2[0].Contains("OK"))
                {
                    string[] result3 = result2[0].Split('\r');
                    return result3[1];
                }
                else
                {
                    return result2[0];
                }
            }
            catch (Exception ex)
            {
                throw new Exception("扫码异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 清除扫码器缓存
        /// </summary>
        /// <exception cref="Exception"></exception>
        public void ClearRAM()
        {
            int tmpTime = socket.ReceiveTimeout;
            try
            {
                socket.ReceiveTimeout = 50;
                byte[] vs = new byte[socket.ReceiveBufferSize];
                int length = socket.Receive(vs);
                if (length != 0)
                {
                    string result = Encoding.Default.GetString(vs);
                }
            }
            catch (Exception ex)
            {
                if (ex.GetType() == typeof(SocketException))
                {
                    //((SocketException)ex).SocketErrorCode == SocketError.TimedOut;
                    return;
                }
                else
                {
                    throw new Exception("清除Sokect缓存异常：" + ex.Message);
                }
            }
            finally
            {
                socket.ReceiveTimeout = tmpTime;
            }
        }
        //接受数据
        public string Recieve()
        {
            DateTime startTime = DateTime.Now;
            while (true)
            {
                if (socket.Available > 0)
                {
                    byte[] buffer = new byte[1024];
                    int length = socket.Receive(buffer);
                    return Encoding.ASCII.GetString(buffer, 0, length);
                }
                else if ((DateTime.Now - startTime).TotalMilliseconds >= getDateTimeout)
                {
                    return null;
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
        }
        //关闭扫码器
        public void Close()
        {
            //如果为null，则返回null；如果不为null,则close
            socket?.Close();
        }
    }
}
