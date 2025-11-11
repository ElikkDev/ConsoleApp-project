using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace ConsoleApp
{
    public static class FileSystem
    {
        private const string FilePath = "data.json";

        public static void Save(List<Classroom> classrooms)
        {
            string json = JsonConvert.SerializeObject(classrooms, Formatting.Indented);
            File.WriteAllText(FilePath, json);
        }

        public static List<Classroom> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Classroom>();

            string json = File.ReadAllText(FilePath);
            return JsonConvert.DeserializeObject<List<Classroom>>(json) ?? new List<Classroom>();
        }

    }
}
