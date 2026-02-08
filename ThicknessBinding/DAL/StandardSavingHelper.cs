using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.Data;

namespace ThicknessBinding.DAL
{
    public class StandardSavingHelper
    {
        public List<string> GetFileList(string basePath)
        {
            List<string> fileNames = new List<string>();
            if (Directory.Exists(basePath))
            {
                var files = new DirectoryInfo(basePath).GetFiles("*.txt");
                foreach (var item in files)
                {
                    string name = Path.GetFileNameWithoutExtension(item.Name);
                    fileNames.Add(name);
                }
            }
            return fileNames;
        }

        public bool SaveFile(string fullPath, StandardData standardData)
        {
            try
            {
                string json = JsonConvert.SerializeObject(standardData, Formatting.Indented);
                File.WriteAllText(fullPath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool LoadFile(string fullPath, out StandardData standardData)
        {
            standardData = null;
            try
            {
                if (!File.Exists(fullPath)) return false;

                string json = File.ReadAllText(fullPath);
                standardData = JsonConvert.DeserializeObject<StandardData>(json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteFile(string fullPath)
        {
            try
            {
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
