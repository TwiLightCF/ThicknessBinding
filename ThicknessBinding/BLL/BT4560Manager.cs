using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;
using ThicknessBinding.Data;

namespace ThicknessBinding.BLL
{
    //这里做成懒汉模式，防止重复构建实例
    public class BT4560Manager
    {
        public BT4560Helper bT4560Helper;

        public BT4560Manager(SerialParam serialParam)
        {
            bT4560Helper = new BT4560Helper(serialParam);
        }

        /// <summary>
        /// 内阻仪连接
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool BT4560Connect()
        {
            try
            {
                var isConn = bT4560Helper.Connect();
                SetFunction("V");           //设置测量为电压模式
                SetTriggerSource("IMMed");  //设置立即触发
                SetContinuousMode(true);    //开启连续模式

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
        public void BT4560DisConnect()
        {
            if (bT4560Helper != null && bT4560Helper.IsConnect)
            {
                bT4560Helper.DisConnect();
            }
        }

        //public string MeasureOnce()
        //{
        //    try
        //    {
        //        bT4560Helper.SendCommand(":FUNC V");
        //        bT4560Helper.SendCommand(":TRIG:SOUR IMMed");
        //        string result = bT4560Helper.Query(":READ?");
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("内阻仪读取单次电压数据异常：" + ex.Message);
        //    }
        //}

        /// <summary>
        /// 设置测量功能（例如V 只测电压）
        /// </summary>
        /// <param name="func"></param>
        /// <returns></returns>
        public bool SetFunction(string func) => bT4560Helper.SendCommand($":FUNC {func}");

        /// <summary>
        /// 设置触发方式（IMMed 或EXT）
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public bool SetTriggerSource(string source) => bT4560Helper.SendCommand($":TRIG:SOUR {source}");

        /// <summary>
        /// 启用或禁用连续模式
        /// </summary>
        /// <param name="enable"></param>
        /// <returns></returns>
        public bool SetContinuousMode(bool enable) => bT4560Helper.SendCommand($":INIT:CONT {(enable ? "ON" : "OFF")}");

        /// <summary>
        /// 查询上一次测量数据(FETCh?)
        /// </summary>
        /// <returns></returns>
        public string FetchLastMeasurement() => bT4560Helper.Query(":FETCh?");

        /// <summary>
        /// 查询设备型号
        /// </summary>
        /// <returns></returns>
        public string GetModelName() => bT4560Helper.Query(":QPID");

        /// <summary>
        /// 读取一次（立即测量）
        /// </summary>
        /// <returns></returns>
        public string ReadOnce() => bT4560Helper.Query(":READ?");

    }
}
