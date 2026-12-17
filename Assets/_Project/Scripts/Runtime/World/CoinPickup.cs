using LifeSimulation.Simulation;
using UnityEngine;

namespace LifeSimulation.World
{
    public sealed class CoinPickup : MonoBehaviour
    {
        public const int Value = 20;
        public string PickupId;

        void Start()
        {
            var simulation = FindFirstObjectByType<NeighborhoodSimulation>();
            if (simulation != null && simulation.IsCollected(PickupId))
            {
                gameObject.SetActive(false);
            }
        }
    }
}
