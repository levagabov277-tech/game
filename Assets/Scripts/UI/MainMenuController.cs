using Project.Core;
using UnityEngine;

namespace Project.UI
{
    /// <summary>
    /// Attach to MainMenu Canvas root.
    /// Hook StartMatch() to Play button.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private MapLoadingService mapLoadingService;
        [SerializeField] private string defaultMapId = "de_dust2";

        public void StartMatch()
        {
            mapLoadingService.LoadMap(defaultMapId);
        }

        public void ExitGame()
        {
            Application.Quit();
        }
    }
}
