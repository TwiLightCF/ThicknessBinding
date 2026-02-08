using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;

namespace ThicknessBinding.BLL
{
    public class ScannerManager
    {
        ScannerHelper scannerHelper;
        public bool IsOpen = false;

        public ScannerManager(string IP, int port)
        {
            scannerHelper = new ScannerHelper(IP, port);
        }

        #region 扫码器连接
        public string ScannerConnect()
        {
            try
            {
                scannerHelper.Connect();
                IsOpen = true;
            }
            catch (Exception ex)
            {
                IsOpen = false;
                return ("扫码器连接异常：" + ex.Message);
            }
            return ("扫码器连接完成");

        }
        #endregion

        #region 扫码获取条码
        public string GetCode()
        {
            try
            {
                string code = scannerHelper.GetCode();
                IsOpen = true;
                return code;
            }
            catch (Exception ex)
            {
                IsOpen = false;
                return ("扫码器扫码异常：" + ex.Message);
            }
        }
        #endregion

        #region 关闭扫码器
        public void CloseScanner()
        {
            try
            {
                IsOpen = false;
                scannerHelper.Close();
            }
            catch (Exception)
            {
                IsOpen = false;
            }
        }
        #endregion
    }
}
