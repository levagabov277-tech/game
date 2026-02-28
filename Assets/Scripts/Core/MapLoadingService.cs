using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Core
{
    [Serializable]
    public class MapEntry
    {
        public string Id;
        public string SceneName;
    }

    /// <summary>
    /// Loads gameplay scenes by map identifier.
    /// </summary>
    public class MapLoadingService : MonoBehaviour
    {
        [SerializeField] private List<MapEntry> maps = new()
        {
            new MapEntry { Id = "de_dust2", SceneName = "Game_Dust2" },
            new MapEntry { Id = "de_mirage", SceneName = "Game_Mirage" }
        };

        public void LoadMap(string mapId)
        {
            var map = maps.Find(x => x.Id.Equals(mapId, StringComparison.OrdinalIgnoreCase));
            if (map == null)
            {
                Debug.LogError($"Unknown map id: {mapId}");
                return;
            }

            SceneManager.LoadScene(map.SceneName, LoadSceneMode.Single);
        }
    }
}
