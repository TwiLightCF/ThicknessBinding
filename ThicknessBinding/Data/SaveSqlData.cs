using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.Data
{
    public class SaveSqlData
    {
        public DateTime DateTime { get; set; } = DateTime.Now;//当前时间
        public string LoadTime
        {
            get
            {
                return DateTime.ToString("yyyyMMdd HH:mm:ss");//上传日期
            }
        }//上传时间

        /// <summary>
        /// 包膜机测厚数据
        /// </summary>
        public string thicknessData { get; set; } = string.Empty;//
        public string V { get; set; } = string.Empty;//
        public string R { get; set; } = string.Empty;//
        public string RVResult { get; set; } = string.Empty;//
        public string selfDischargeValue { get; set; } = string.Empty;//
        public string selfDischargeTime { get; set; }
        public string selfDischargeResult { get; set; } = string.Empty;//
        public string serviceId { get; set; } = string.Empty;//
        public string taskId { get; set; } = string.Empty;//
        public string returnTime { get; set; } = string.Empty;//
        public string IsOk { get; set; } = string.Empty;//
        public string returnMsg { get; set; } = string.Empty;//

        public string flag { get; set; } = string.Empty;//
        public string msg { get; set; } = string.Empty;//
        public string cellBarCode { get; set; } = string.Empty;//

        public string modelCode { get; set; } = string.Empty;//
        public string cellType { get; set; } = string.Empty;//
        public string barcodeType { get; set; } = string.Empty;//
        public string gradeCode { get; set; } = string.Empty;//
        public string gradeId { get; set; } = string.Empty;//

        public string gradeTime { get; set; } = string.Empty;//
        public string editTime { get; set; } = string.Empty;//
        public string ocv1Value { get; set; } = string.Empty;//
        public string ocv2Value { get; set; } = string.Empty;//
        public string ocv3Value { get; set; } = string.Empty;//

        public string dcirValue { get; set; } = string.Empty;//
        public string capcityValue { get; set; } = string.Empty;//
        public string thicknessValue { get; set; } = string.Empty;//
        public string vPlusTcom { get; set; } = string.Empty;//
        public string fixCapacity { get; set; } = string.Empty;//

        public string selfDisCharge { get; set; } = string.Empty;//
        public string preWeight { get; set; } = string.Empty;//
        public string preWeightTime { get; set; } = string.Empty;//
        public string ocv1Time { get; set; } = string.Empty;//
        public string ocv2Time { get; set; } = string.Empty;//

        public string ocv3Time { get; set; } = string.Empty;//
        public string statusTime { get; set; } = string.Empty;//
        public string status { get; set; } = string.Empty;//
        public string cellBatch { get; set; } = string.Empty;//
        public string cellBatchDay { get; set; } = string.Empty;//

        public string field2 { get; set; } = string.Empty;//
        public string field3 { get; set; } = string.Empty;//
        public string cellBatchCode { get; set; } = string.Empty;//
        
    }
}
