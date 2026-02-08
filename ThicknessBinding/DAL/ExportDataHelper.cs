using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThicknessBinding.DAL
{
    public class ExportDataHelper
    {
        //创建文件夹名称
        private string exportPath = Application.StartupPath + "\\ExportData";

        /// <summary>
        /// 创建文件夹
        /// </summary>
        public ExportDataHelper()
        {
            if (!Directory.Exists(exportPath))
                Directory.CreateDirectory(exportPath);
        }

        /// <summary>
        /// 生成文件夹名称
        /// </summary>
        /// <returns></returns>
        private string GenerateFileName()
        {
            return DateTime.Now.ToString("yyyyMMdd HHmmss") + ".xls";
        }

        /// <summary>
        /// 导出数据至指定路径
        /// </summary>
        /// <param name="dataGridView"></param>
        /// <param name="customPath"></param>
        /// <returns></returns>
        public string ExportToExcel(DataGridView dataGridView, string customPath)
        {
            try
            {
                string fileName = GenerateFileName();
                string filePath = string.IsNullOrEmpty(customPath)
                    ? Path.Combine(exportPath, fileName)
                    : Path.Combine(customPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write))
                using (var writer = new StreamWriter(stream, Encoding.UTF8))
                {
                    // 写入列标题
                    string columnTitle = "";
                    for (int i = 0; i < dataGridView.ColumnCount; i++)
                    {
                        if (i > 0) columnTitle += "\t";
                        columnTitle += dataGridView.Columns[i].HeaderText?.Replace("\t", " ") ?? "";
                    }
                    writer.WriteLine(columnTitle);

                    // 写入行数据
                    for (int j = 0; j < dataGridView.Rows.Count; j++)
                    {
                        string rowValue = "";
                        for (int k = 0; k < dataGridView.Columns.Count; k++)
                        {
                            if (k > 0) rowValue += "\t";
                            var cell = dataGridView.Rows[j].Cells[k].Value;
                            rowValue += (cell?.ToString()?.Replace("\t", " ") ?? "").Trim();
                        }
                        writer.WriteLine(rowValue);
                    }
                }

                return ("数据导出成功");
            }
            catch (Exception ex)
            {
                return ("数据导出失败：" + ex.Message);
            }
        }
    }
}
