using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.Data
{
    public class MesData
    {
        //{\"msg\": \"数据读取成功\", \"Isok\": \"OK\", \"field1\": \"\", \"field2\": \"\", \"field3\": \"\", \"field4\": \"\", \"status\": \"0\",
        public string msg { get; set; }
        public string Isok { get; set; }
        public string field1 { get; set; }
        public string field2 { get; set; }
        public string field3 { get; set; }
        public string field4 { get; set; }
        public string status { get; set; }
        //\"barcode\": \"KYD19C15FKSDN100838\", \"gradeId\": \"2.5392890\", \"ImportBy\": \"\", \"OCV1Time\": \"2023-05-05 03:32:06\",
        public string barcode { get; set; }
        public string gradeId { get; set; }
        public string ImportBy { get; set; }
        public string OCV1Time { get; set; }
        //\"OCV2Time\": \"2023-05-10 12:38:00\", \"OCV3Time\": \"1900-01-01 00:00:00\", \"cellType\": \"FKSD\", \"editTime\": \"2023-05-10 14:45:47\",
        public string OCV2Time { get; set; }
        public string OCV3Time { get; set; }
        public string cellType { get; set; }
        public string editTime { get; set; }
        //\"DCIRValue\": \"0.5370\", \"OCV1Value\": \"3.2837610\", \"OCV2Value\": \"3.2839780\", \"OCV3Value\": \"\", \"cellBatch\": \"YD19\",
        public string DCIRValue { get; set; }
        public string OCV1Value { get; set; }
        public string OCV2Value { get; set; }
        public string OCV3Value { get; set; }
        public string cellBatch { get; set; }
        //\"gradeCode\": \"SC124-BG1EDA\", \"modelCode\": \"C15\", \"preWeight\": \"\", \"vPlusTcom\": \"\", \"returntime\": \"2024-11-20 10:19:28.000000\",
        public string gradeCode { get; set; }
        public string modelCode { get; set; }
        public string preWeight { get; set; }
        public string vPlusTcom { get; set; }
        public string returntime { get; set; }
        //\"statusTime\": \"2023-05-10 14:45:47\", \"barcodeType\": \"1\", \"cellBatchDay\": \"20230419\", \"capacityValue\": \"351.996591\",
        public string statusTime { get; set; }
        public string barcodeType { get; set; }
        public string cellBatchDay { get; set; }
        public string capacityValue { get; set; }
        //\"cellBatchCode\": \"20230419\", \"cellLabelCode\": \"KYD19C15FKSDN100838\", \"preWeightTime\": \"0000-00-00 00:00:00\", \"selfDisCharge\": \"-0.201706709\",
        public string cellBatchCode { get; set; }
        public string cellLabelCode { get; set; }
        public string preWeightTime { get; set; }
        public string selfDisCharge { get; set; }
        //\"thicknessValue\": \"\"}
        public string thicknessValue { get; set; }
    }
}
