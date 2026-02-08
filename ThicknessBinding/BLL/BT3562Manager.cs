using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;
using ThicknessBinding.Data;
using ThicknessBinding.HiokiEnum;

namespace ThicknessBinding.BLL
{
    public class BT3562Manager
    {
        public BT3562Helper bT3562Helper;

        public BT3562Manager(SerialParam serialParam)
        {
            bT3562Helper = new BT3562Helper(serialParam);
        }

        public BT3562Manager()
        {

        }

        /// <summary>
        /// 内阻仪连接
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool BT3562Connect(VoltRange voltRange, ResRange resRange)
        {
            try
            {
                var isConn = bT3562Helper.Connect(voltRange, resRange);
                return isConn;
            }
            catch (Exception ex)
            {
                throw new Exception("内阻仪连接异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 断开内阻仪连接
        /// </summary>
        public void BT3562DisConnect()
        {
            if (bT3562Helper != null && bT3562Helper.IsConnect)
            {
                bT3562Helper.DisConnect();
            }
        }

        public bool Measure(out decimal volt, out decimal resistance)
        {
            volt = 0;
            resistance = 0;
            try
            {
                string result = bT3562Helper.Receive(":FETC?\r\n");
                string[] strings = result.Split(',').Select(x => x.Trim()).ToArray(); //索引0=电阻单位与选择的电阻量程有关，毫欧的量程，1=电压，
                decimal.TryParse(strings.ElementAtOrDefault(0), System.Globalization.NumberStyles.Any, null, out resistance);
                decimal.TryParse(strings.ElementAtOrDefault(1), System.Globalization.NumberStyles.Any, null, out volt);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("内阻仪读取单次电压数据异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 设置测量功能（例如V 只测电压）
        /// </summary>
        /// <param name="func"></param>
        /// <returns></returns>
        public bool SetFunction(string func) => bT3562Helper.SendCommand($":FUNC {func}");

        /// <summary>
        /// 设置触发方式（IMMed 或EXT）
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public bool SetTriggerSource(string source) => bT3562Helper.SendCommand($":TRIG:SOUR {source}");

        /// <summary>
        /// 启用或禁用连续模式
        /// </summary>
        /// <param name="enable"></param>
        /// <returns></returns>
        public bool SetContinuousMode(bool enable) => bT3562Helper.SendCommand($":INIT:CONT {(enable ? "ON" : "OFF")}");
    }
}
