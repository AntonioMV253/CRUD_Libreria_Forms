using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CRUD_Libreria_Forms.Storage
{
    public class JsonFileStorage<T>
    {
        private readonly string _path;
        private readonly object _lock = new();
        private static readonly JsonSerializerOptions _opts = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonFileStorage(string path) => _path = path;

        public List<T> LoadOrEmpty()
        {
            try
            {
                if (!File.Exists(_path)) return new List<T>();
                var json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<List<T>>(json, _opts) ?? new List<T>();
            }
            catch { return new List<T>(); }
        }

        public void Save(IEnumerable<T> items)
        {
            var dir = Path.GetDirectoryName(_path)!;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            var tmp = _path + ".tmp";
            var json = JsonSerializer.Serialize(items, _opts);

            lock (_lock)
            {
                File.WriteAllText(tmp, json);
#if NET6_0_OR_GREATER
                File.Move(tmp, _path, true);
#else
                if (File.Exists(_path)) File.Delete(_path);
                File.Move(tmp, _path);
#endif
            }
        }
    }
}