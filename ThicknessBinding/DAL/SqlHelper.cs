using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.DAL
{
    public class SqlHelper
    {
        public string Constr { get; set; } = string.Empty;
        public SqlHelper(string constr)
        {
            Constr = constr;
        }

        #region 数据库插入数据
        /// <summary>
        /// 数据库插入数据
        /// </summary>
        /// <param name="sqlStr"></param>
        /// <param name="sqlParameter"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int Update(string sqlStr, params SqlParameter[] sqlParameter)
        {
            SqlConnection sqlConnection = new SqlConnection(Constr);
            SqlCommand sqlCommand = new SqlCommand(sqlStr, sqlConnection);
            sqlCommand.Parameters.AddRange(sqlParameter);
            try
            {
                sqlConnection.Open();
                return sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("数据库插入数据时出现异常" + ex.Message);
            }
            finally
            {
                sqlConnection.Close();
            }
        }
        #endregion

        #region 查询数据
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="sqlStr"></param>
        /// <param name="parameters"></param>
        /// <returns>查询结果</returns>
        /// <exception cref="Exception"></exception>
        public SqlDataReader Query(string sqlStr, params SqlParameter[] parameters)
        {
            SqlConnection sqlCon = new SqlConnection(Constr);
            SqlCommand cmd = new SqlCommand(sqlStr, sqlCon);
            cmd.Parameters.AddRange(parameters);
            try
            {
                sqlCon.Open();
                return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw new Exception("查询数据库数据时出现异常：" + ex.Message);
            }
        }
        #endregion

        #region 批量插入C15CacheDataTable数据
        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="dt">数据源</param>
        /// <exception cref="Exception"></exception>
        public void BatchInsertCache(DataTable dt)
        {
            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(Constr, SqlBulkCopyOptions.KeepNulls))
            {
                sqlBulkCopy.DestinationTableName = dt.TableName;
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName != "LoadTime")
                    {
                        sqlBulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                    }

                }
                try
                {
                    sqlBulkCopy.WriteToServer(dt);
                }
                catch (Exception ex)
                {

                    throw new Exception("批量插入数据出现异常：" + ex.Message);
                }
            }
        }
        #endregion
    }
}
