using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Godot;

namespace PalmOilSim.Core
{
    /// <summary>
    /// Singleton: loads all JSON files from res://Data/ and supports hot-reload
    /// via FileSystemWatcher. Access data with Get("filename") or GetAs&lt;T&gt;().
    /// </summary>
    public partial class JsonSchemaHandler : Node
    {
        public static JsonSchemaHandler Instance { get; private set; } = null!;

        private readonly Dictionary<string, JsonDocument> _cache = new();
        private FileSystemWatcher? _watcher;

        private static string DataPath => ProjectSettings.GlobalizePath("res://Data/");

        public override void _Ready()
        {
            Instance = this;
            LoadAll();
            InitHotReload();
        }

        public override void _ExitTree()
        {
            _watcher?.Dispose();
            foreach (var doc in _cache.Values) doc?.Dispose();
        }

        /// <summary>Returns root JsonElement for a named file (without extension).</summary>
        public JsonElement? Get(string fileName)
        {
            if (_cache.TryGetValue(fileName.ToLower(), out var doc))
                return doc.RootElement;
            GD.PrintErr($"[JSON] Not found: {fileName}");
            return null;
        }

        /// <summary>Deserializes a JSON file directly to a C# type.</summary>
        public T? GetAs<T>(string fileName) where T : class
        {
            var el = Get(fileName);
            if (el == null) return null;
            return JsonSerializer.Deserialize<T>(
                el.Value.GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public float GetFloat(string file, string key, float fallback = 0f)
        {
            var el = Get(file);
            if (el == null) return fallback;
            if (el.Value.TryGetProperty(key, out var prop))
                return prop.GetSingle();
            return fallback;
        }

        private void LoadAll()
        {
            if (!Directory.Exists(DataPath))
            { GD.PrintErr($"[JSON] Data dir missing: {DataPath}"); return; }

            foreach (var file in Directory.GetFiles(DataPath, "*.json"))
                LoadFile(file);
        }

        private void LoadFile(string path)
        {
            string key = Path.GetFileNameWithoutExtension(path).ToLower();
            try
            {
                var doc = JsonDocument.Parse(
                    File.ReadAllText(path),
                    new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip });

                if (_cache.TryGetValue(key, out var old)) old?.Dispose();
                _cache[key] = doc;
                GD.Print($"[JSON] Loaded: {key}.json");
            }
            catch (Exception ex) { GD.PrintErr($"[JSON] Error {key}: {ex.Message}"); }
        }

        private void InitHotReload()
        {
            try
            {
                _watcher = new FileSystemWatcher(DataPath, "*.json")
                {
                    NotifyFilter = NotifyFilters.LastWrite,
                    EnableRaisingEvents = true
                };
                _watcher.Changed += (_, e) =>
                    Callable.From(() => LoadFile(e.FullPath)).CallDeferred();
            }
            catch (Exception ex) { GD.PrintErr($"[JSON] Watcher failed: {ex.Message}"); }
        }
    }
}
