using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;
using ThicknessBinding.Data;

namespace ThicknessBinding.BLL
{
    public class StandardSavingManager
    {
        private readonly StandardSavingHelper _fileDAL = new StandardSavingHelper();

        public List<string> GetAvailableTemplates(string basePath)
        {
            return _fileDAL.GetFileList(basePath);
        }

        public bool SaveStandardFile(string basePath, string fileName, StandardData data)
        {
            if (string.IsNullOrWhiteSpace(fileName) || data == null)
                return false;

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            string fullPath = Path.Combine(basePath, fileName + ".txt");

            bool result = _fileDAL.SaveFile(fullPath, data);
            return result;
        }

        public bool LoadStandardFile(string basePath, string fileName, out StandardData data)
        {
            data = null;

            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            string fullPath = Path.Combine(basePath, fileName + ".txt");

            bool result = _fileDAL.LoadFile(fullPath, out data);
            return result;
        }

        public bool DeleteStandardFile(string basePath, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            string fullPath = Path.Combine(basePath, fileName + ".txt");

            bool result = _fileDAL.DeleteFile(fullPath);
            return result;
        }
    }
}
