using UnityEngine;
using UnityEngine.SceneManagement;

namespace LifeSimulation.Bootstrap
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] string neighborhoodSceneName = "Neighborhood";

        void Start()
        {
            if (!SceneManager.GetSceneByName(neighborhoodSceneName).isLoaded)
            {
                SceneManager.LoadScene(neighborhoodSceneName);
            }
        }
    }
}
