using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;
using ThicknessBinding.Data;

namespace ThicknessBinding.BLL
{
    public class CodeDataManager
    {
        SqlService sqlService;

        public CodeDataManager(string conStr)
        {
            sqlService = new SqlService(conStr);
        }
        #region 数据库通讯测试
        public string SQLConnectTest(string SqlDataTableName, string VariableParameter, out bool result)
        {
            result = false;
            try
            {
                result = sqlService.SQLConnectTest(SqlDataTableName, VariableParameter);
                return ("数据库通讯测试成功！");
            }
            catch (Exception ex)
            {
                return ("数据库通讯测试失败：" + ex.Message);
            }
        }
        #endregion

        #region 查询界面
        public bool QueryDatas(string SqlDataTableName, string VariableParameter, DateTime dateTime1, DateTime dateTime2, out List<SaveSqlData> saveSqlDatas)
        {
            saveSqlDatas = null;
            try
            {
                sqlService.QueryDatas(SqlDataTableName, VariableParameter, dateTime1, dateTime2, out saveSqlDatas);
                return true;
            }
            catch (Exception ex)
            {
                return true;
            }
        }
        public bool QueryDatas(string SqlDataTableName, string VariableParameter, DateTime dateTime1, DateTime dateTime2, out List<VoltData> vDatas)
        {
            vDatas = null;
            try
            {
                sqlService.QueryDatas(SqlDataTableName, VariableParameter, dateTime1, dateTime2, out vDatas);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region 查询界面输入条码查询
        public bool QueryDatasFromCode(string SqlDataTableName, string VariableParameter, string str, out List<SaveSqlData> saveSqlDatas)
        {
            saveSqlDatas = null;
            try
            {
                sqlService.QueryDatasFromCode(SqlDataTableName, VariableParameter, str, out saveSqlDatas);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool QueryDatasFromCode(string SqlDataTableName, string VariableParameter, string str, out List<VoltData> vDatas)
        {
            vDatas = null;
            try
            {
                sqlService.QueryDatasFromCode(SqlDataTableName, VariableParameter, str, out vDatas);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region 插入数据库数据表
        public bool BatchInsertCache(string SQLTableName, SaveSqlData saveSqlData)
        {
            try
            {
                sqlService.BatchInsertCache(SQLTableName, saveSqlData);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region 插入数据库数据表
        public string BatchInsertCacheV(string SQLTableName, VoltData vData)
        {
            try
            {
                sqlService.BatchInsertCacheV(SQLTableName, vData);
            }
            catch (Exception ex)
            {
                return ("数据插入数据库失败：" + ex.Message);
            }
            return ("数据插入数据库成功");
        }
        #endregion
    }
}
