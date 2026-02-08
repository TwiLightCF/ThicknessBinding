using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.Data;

namespace ThicknessBinding.DAL
{
    public class SqlService
    {
        SqlHelper sqlHelper;

        public SqlService(string conStr)
        {
            sqlHelper = new SqlHelper(conStr);
        }
        #region 数据库通讯测试
        public bool SQLConnectTest(string SqlDataTableName, string VariableParameter)
        {
            try
            {
                string str = "select * from " + SqlDataTableName + " where " + VariableParameter + " = '0'";
                using (SqlDataReader sqlDataReader = sqlHelper.Query(str))
                {
                    sqlDataReader.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("查询数据库数据异常：" + ex.Message);
            }

        }
        #endregion

        #region 根据参数查询数据
        public void QueryDatasFromCode(string SqlDataTableName, string VariableParameter, string strCode, out List<SaveSqlData> saveSqlDatas)
        {
            try
            {
                saveSqlDatas = new List<SaveSqlData>();
                string str = "select * from " + SqlDataTableName + " where " + VariableParameter + " = '" + strCode + "'";
                using (SqlDataReader sqlDataReader = sqlHelper.Query(str))
                {
                    try
                    {
                        if (sqlDataReader.HasRows)
                        {
                            while (sqlDataReader.Read())
                            {
                                saveSqlDatas.Add(new SaveSqlData()
                                {
                                    DateTime = Convert.ToDateTime(sqlDataReader[1]),
                                    V = Convert.ToString(sqlDataReader[2]),
                                    R = Convert.ToString(sqlDataReader[3]),
                                    RVResult = Convert.ToString(sqlDataReader[4]),
                                    selfDischargeValue = Convert.ToString(sqlDataReader[5]),
                                    selfDischargeTime = Convert.ToString(sqlDataReader[6]),
                                    selfDischargeResult = Convert.ToString(sqlDataReader[7]),
                                    serviceId = Convert.ToString(sqlDataReader[8]),
                                    taskId = Convert.ToString(sqlDataReader[9]),
                                    returnTime = Convert.ToString(sqlDataReader[10]),
                                    IsOk = Convert.ToString(sqlDataReader[11]),

                                    returnMsg = Convert.ToString(sqlDataReader[12]),
                                    flag = Convert.ToString(sqlDataReader[13]),
                                    msg = Convert.ToString(sqlDataReader[14]),
                                    cellBarCode = Convert.ToString(sqlDataReader[15]),
                                    modelCode = Convert.ToString(sqlDataReader[16]),

                                    cellType = Convert.ToString(sqlDataReader[17]),
                                    barcodeType = Convert.ToString(sqlDataReader[18]),
                                    gradeCode = Convert.ToString(sqlDataReader[19]),
                                    gradeId = Convert.ToString(sqlDataReader[20]),
                                    gradeTime = Convert.ToString(sqlDataReader[21]),

                                    editTime = Convert.ToString(sqlDataReader[22]),
                                    ocv1Value = Convert.ToString(sqlDataReader[23]),
                                    ocv2Value = Convert.ToString(sqlDataReader[24]),
                                    ocv3Value = Convert.ToString(sqlDataReader[25]),
                                    dcirValue = Convert.ToString(sqlDataReader[26]),

                                    capcityValue = Convert.ToString(sqlDataReader[27]),
                                    thicknessValue = Convert.ToString(sqlDataReader[28]),
                                    vPlusTcom = Convert.ToString(sqlDataReader[29]),
                                    fixCapacity = Convert.ToString(sqlDataReader[30]),
                                    selfDisCharge = Convert.ToString(sqlDataReader[31]),

                                    preWeight = Convert.ToString(sqlDataReader[32]),
                                    preWeightTime = Convert.ToString(sqlDataReader[33]),
                                    ocv1Time = Convert.ToString(sqlDataReader[34]),
                                    ocv2Time = Convert.ToString(sqlDataReader[35]),
                                    ocv3Time = Convert.ToString(sqlDataReader[36]),

                                    statusTime = Convert.ToString(sqlDataReader[37]),
                                    status = Convert.ToString(sqlDataReader[38]),
                                    cellBatch = Convert.ToString(sqlDataReader[39]),
                                    cellBatchDay = Convert.ToString(sqlDataReader[40]),
                                    field2 = Convert.ToString(sqlDataReader[41]),
                                    field3 = Convert.ToString(sqlDataReader[42]),
                                    cellBatchCode = Convert.ToString(sqlDataReader[43]),
                                    thicknessData = Convert.ToString(sqlDataReader[44]),
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        saveSqlDatas = null;
                        throw new Exception("根据条码查询数据库数据异常：" + ex.Message);
                    }
                    finally
                    {
                        sqlDataReader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("根据条码查询数据库数据异常：" + ex.Message);
            }

        }

        public void QueryDatasFromCode(string SqlDataTableName, string VariableParameter, string strCode, out List<VoltData> vDatas)
        {
            try
            {
                vDatas = new List<VoltData>();
                string str = "select * from " + SqlDataTableName + " where " + VariableParameter + " = '" + strCode + "'";
                using (SqlDataReader sqlDataReader = sqlHelper.Query(str))
                {
                    try
                    {
                        if (sqlDataReader.HasRows)
                        {
                            while (sqlDataReader.Read())
                            {
                                vDatas.Add(new VoltData()
                                {
                                    DateTime = Convert.ToDateTime(sqlDataReader[1]),
                                    cellBarCode = Convert.ToString(sqlDataReader[2]),
                                    V = Convert.ToString(sqlDataReader[3]),
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        vDatas = null;
                        throw new Exception("根据条码查询数据库数据异常：" + ex.Message);
                    }
                    finally
                    {
                        sqlDataReader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("根据条码查询数据库数据异常：" + ex.Message);
            }

        }
        #endregion

        #region 根据时间查询数据
        public void QueryDatas(string SqlDataTableName, string VariableParameter, DateTime dateTime1, DateTime dateTime2, out List<SaveSqlData> saveSqlDatas)
        {
            saveSqlDatas = new List<SaveSqlData>();
            string str = "SELECT * FROM " + SqlDataTableName + " WHERE " + VariableParameter + " BETWEEN @dateTime1 AND @dateTime2";
            SqlParameter sqlParameter1 = new SqlParameter("dateTime1", dateTime1);
            SqlParameter sqlParameter2 = new SqlParameter("dateTime2", dateTime2);

            using (SqlDataReader sqlDataReader = sqlHelper.Query(str, sqlParameter1, sqlParameter2))
            {
                try
                {
                    if (sqlDataReader.HasRows)
                    {
                        while (sqlDataReader.Read())
                        {
                            saveSqlDatas.Add(new SaveSqlData()
                            {
                                DateTime = Convert.ToDateTime(sqlDataReader[1]),
                                V = Convert.ToString(sqlDataReader[2]),
                                R = Convert.ToString(sqlDataReader[3]),
                                RVResult = Convert.ToString(sqlDataReader[4]),
                                selfDischargeValue = Convert.ToString(sqlDataReader[5]),
                                selfDischargeTime = Convert.ToString(sqlDataReader[6]),
                                selfDischargeResult = Convert.ToString(sqlDataReader[7]),
                                serviceId = Convert.ToString(sqlDataReader[8]),
                                taskId = Convert.ToString(sqlDataReader[9]),
                                returnTime = Convert.ToString(sqlDataReader[10]),
                                IsOk = Convert.ToString(sqlDataReader[11]),

                                returnMsg = Convert.ToString(sqlDataReader[12]),
                                flag = Convert.ToString(sqlDataReader[13]),
                                msg = Convert.ToString(sqlDataReader[14]),
                                cellBarCode = Convert.ToString(sqlDataReader[15]),
                                modelCode = Convert.ToString(sqlDataReader[16]),

                                cellType = Convert.ToString(sqlDataReader[17]),
                                barcodeType = Convert.ToString(sqlDataReader[18]),
                                gradeCode = Convert.ToString(sqlDataReader[19]),
                                gradeId = Convert.ToString(sqlDataReader[20]),
                                gradeTime = Convert.ToString(sqlDataReader[21]),

                                editTime = Convert.ToString(sqlDataReader[22]),
                                ocv1Value = Convert.ToString(sqlDataReader[23]),
                                ocv2Value = Convert.ToString(sqlDataReader[24]),
                                ocv3Value = Convert.ToString(sqlDataReader[25]),
                                dcirValue = Convert.ToString(sqlDataReader[26]),

                                capcityValue = Convert.ToString(sqlDataReader[27]),
                                thicknessValue = Convert.ToString(sqlDataReader[28]),
                                vPlusTcom = Convert.ToString(sqlDataReader[29]),
                                fixCapacity = Convert.ToString(sqlDataReader[30]),
                                selfDisCharge = Convert.ToString(sqlDataReader[31]),

                                preWeight = Convert.ToString(sqlDataReader[32]),
                                preWeightTime = Convert.ToString(sqlDataReader[33]),
                                ocv1Time = Convert.ToString(sqlDataReader[34]),
                                ocv2Time = Convert.ToString(sqlDataReader[35]),
                                ocv3Time = Convert.ToString(sqlDataReader[36]),

                                statusTime = Convert.ToString(sqlDataReader[37]),
                                status = Convert.ToString(sqlDataReader[38]),
                                cellBatch = Convert.ToString(sqlDataReader[39]),
                                cellBatchDay = Convert.ToString(sqlDataReader[40]),
                                field2 = Convert.ToString(sqlDataReader[41]),
                                field3 = Convert.ToString(sqlDataReader[42]),
                                cellBatchCode = Convert.ToString(sqlDataReader[43]),
                                thicknessData = Convert.ToString(sqlDataReader[44]),
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    saveSqlDatas = null;
                    throw new Exception("查询数据库数据异常：" + ex.Message);
                }
                finally
                {
                    sqlDataReader.Close();
                }
            }
        }

        public void QueryDatas(string SqlDataTableName, string VariableParameter, DateTime dateTime1, DateTime dateTime2, out List<VoltData> vDatas)
        {
            vDatas = new List<VoltData>();
            string str = "SELECT * FROM " + SqlDataTableName + " WHERE " + VariableParameter + " BETWEEN @dateTime1 AND @dateTime2";
            SqlParameter sqlParameter1 = new SqlParameter("dateTime1", dateTime1);
            SqlParameter sqlParameter2 = new SqlParameter("dateTime2", dateTime2);

            using (SqlDataReader sqlDataReader = sqlHelper.Query(str, sqlParameter1, sqlParameter2))
            {
                try
                {
                    if (sqlDataReader.HasRows)
                    {
                        while (sqlDataReader.Read())
                        {
                            vDatas.Add(new VoltData()
                            {
                                DateTime = Convert.ToDateTime(sqlDataReader[1]),
                                cellBarCode = Convert.ToString(sqlDataReader[2]),
                                V = Convert.ToString(sqlDataReader[3]),
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    vDatas = null;
                    throw new Exception("查询数据库数据异常：" + ex.Message);
                }
                finally
                {
                    sqlDataReader.Close();
                }
            }
        }
        #endregion

        #region 批量插入数据
        public void BatchInsertCache(string sqlDataTable, SaveSqlData saveSqlDatas)
        {
            DataTable dt = new DataTable(sqlDataTable);

            Type type = typeof(SaveSqlData);
            var properties = type.GetProperties();
            //设置字段
            foreach (var property in properties)
            {
                dt.Columns.Add(property.Name);
            }
            //添加数据
            DataRow row = dt.NewRow();
            foreach (var property in properties)
            {
                row[property.Name] = type.GetProperty(property.Name).GetValue(saveSqlDatas);
            }
            dt.Rows.Add(row);
            //批量插入
            try
            {
                sqlHelper.BatchInsertCache(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("批量插入条码数据出现异常：" + ex.Message);
            }
        }
        #endregion

        #region 批量插入数据
        public void BatchInsertCacheV(string sqlDataTable, VoltData vData)
        {
            DataTable dt = new DataTable(sqlDataTable);

            Type type = typeof(VoltData);
            var properties = type.GetProperties();
            //设置字段
            foreach (var property in properties)
            {
                dt.Columns.Add(property.Name);
            }
            //添加数据
            DataRow row = dt.NewRow();
            foreach (var property in properties)
            {
                row[property.Name] = type.GetProperty(property.Name).GetValue(vData);
            }
            dt.Rows.Add(row);
            //批量插入
            try
            {
                sqlHelper.BatchInsertCache(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("批量插入条码数据出现异常：" + ex.Message);
            }
        }
        #endregion
    }
}
