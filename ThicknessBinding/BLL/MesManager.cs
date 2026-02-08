using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;
using ThicknessBinding.Data;

namespace ThicknessBinding.BLL
{
    public class MesManager
    {
        private MESHelper newMESHelper;
        public MesManager(string conUrl)
        {
            newMESHelper = new MESHelper(conUrl);
        }
        public string GetGrade(List<string> code, string type, out SaveSqlData saveSqlData, out string resultMes)
        {
            saveSqlData = new SaveSqlData();
            resultMes = "null";
            try
            {
                resultMes = newMESHelper.GetGrade(code, type);
                GetMesResuitDataM<MesData> getMesResuitDataM = JsonConvert.DeserializeObject<GetMesResuitDataM<MesData>>(resultMes);
                if (getMesResuitDataM.code != 200)
                {
                    saveSqlData.flag = getMesResuitDataM.flag.ToString();
                    saveSqlData.msg = getMesResuitDataM.msg;
                    return $"获取MES信息异常：网络异常，异常值：{getMesResuitDataM.code},{resultMes}";
                }
                if (!getMesResuitDataM.flag)
                {
                    saveSqlData.flag = getMesResuitDataM.flag.ToString();
                    saveSqlData.msg = getMesResuitDataM.msg;
                    return $"获取MES信息异常：Mes返回异常：{getMesResuitDataM.msg}";
                }
                else
                {
                    saveSqlData = new SaveSqlData()
                    {
                        serviceId = "",
                        taskId = "",
                        returnTime = getMesResuitDataM.data.returntime,
                        IsOk = getMesResuitDataM.data.Isok,
                        returnMsg = getMesResuitDataM.data.msg,

                        flag = getMesResuitDataM.flag.ToString(),
                        msg = getMesResuitDataM.msg,
                        cellBarCode = getMesResuitDataM.data.barcode,

                        modelCode = getMesResuitDataM.data.modelCode,
                        cellType = getMesResuitDataM.data.cellType,
                        barcodeType = getMesResuitDataM.data.barcodeType,
                        gradeCode = getMesResuitDataM.data.gradeCode,
                        gradeId = getMesResuitDataM.data.gradeId,

                        gradeTime = "",
                        editTime = getMesResuitDataM.data.editTime,
                        ocv1Value = getMesResuitDataM.data.OCV1Time,
                        ocv2Value = getMesResuitDataM.data.OCV2Time,
                        ocv3Value = getMesResuitDataM.data.OCV3Time,

                        dcirValue = getMesResuitDataM.data.DCIRValue,
                        capcityValue = getMesResuitDataM.data.capacityValue,
                        thicknessValue = getMesResuitDataM.data.thicknessValue,
                        vPlusTcom = getMesResuitDataM.data.vPlusTcom,
                        fixCapacity = "",

                        selfDisCharge = "",
                        preWeight = getMesResuitDataM.data.preWeight,
                        preWeightTime = getMesResuitDataM.data.preWeightTime,
                        ocv1Time = getMesResuitDataM.data.OCV1Time,
                        ocv2Time = getMesResuitDataM.data.OCV2Time,

                        ocv3Time = getMesResuitDataM.data.OCV3Time,
                        statusTime = getMesResuitDataM.data.statusTime,
                        status = getMesResuitDataM.data.status,
                        cellBatch = getMesResuitDataM.data.cellBatch,
                        cellBatchDay = getMesResuitDataM.data.cellBatchDay,

                        field2 = getMesResuitDataM.data.field2,
                        field3 = getMesResuitDataM.data.field3,
                        cellBatchCode = getMesResuitDataM.data.cellBatchCode,
                    };

                    return "获取MES信息成功！";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("获取MES信息异常：" + ex.Message);
            }
        }
    }
}
