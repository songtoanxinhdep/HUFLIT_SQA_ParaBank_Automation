using Newtonsoft.Json;
using System;
using System.IO;

namespace SeleniumProject.Utilities
{
    public class JsonReader
    {
        public static dynamic GetTestData()
        {
            // Trỏ đúng vào thư mục TestData và file users.json
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(basePath, "TestData", "users.json");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Lỗi: Không tìm thấy file dữ liệu tại {filePath}. " +
                    "Toàn nhớ chuột phải vào file chọn Properties -> Copy to Output Directory -> Copy always nhé!");
            }

            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject(json);
        }
    }
}