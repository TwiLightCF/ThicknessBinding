using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThicknessBinding.DAL;

namespace ThicknessBinding.BLL
{
    public class ExportDataManager
    {
        private readonly ExportDataHelper exportDataHelper;

        public ExportDataManager()
        {
            exportDataHelper = new ExportDataHelper();
        }

        /// <summary>
        /// 导出DataGridView中的数据
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="customPath"></param>
        /// <returns></returns>
        public string ExportDataGridView(DataGridView dgv, string customPath = "")
        {
            try
            {
                if (dgv == null || dgv.Rows.Count == 0)
                {
                    return ("DataGridView为空或没有数据");
                }

                string filePath = exportDataHelper.ExportToExcel(dgv, customPath);
                return ("数据导出成功，文件路径：" + filePath);
            }
            catch (Exception ex)
            {
                return ("导出失败：" + ex.Message);
            }
        }
    }
}
