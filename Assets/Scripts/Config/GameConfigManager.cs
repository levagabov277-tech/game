using System.IO;
using UnityEngine;

namespace Project.Config
{
    /// <summary>
    /// Loads JSON config files from Config/ folder at repository root.
    /// </summary>
    public class GameConfigManager : MonoBehaviour
    {
        [SerializeField] private string configDirectory = "Config";

        public T LoadJson<T>(string fileName)
        {
            var fullPath = Path.Combine(Application.dataPath, "..", configDirectory, fileName);
            if (!File.Exists(fullPath))
            {
                Debug.LogError($"Config file not found: {fullPath}");
                return default;
            }

            var raw = File.ReadAllText(fullPath);
            return JsonUtility.FromJson<T>(raw);
        }
    }
}
