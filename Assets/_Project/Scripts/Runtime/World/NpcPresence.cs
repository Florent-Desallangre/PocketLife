using UnityEngine;

namespace LifeSimulation.World
{
    public sealed class NpcPresence : MonoBehaviour
    {
        public string NpcId;
        public string DisplayName;
        public string Profile;

        Vector3 restPosition;

        void Start()
        {
            restPosition = transform.position;
        }

        void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            var phase = string.IsNullOrEmpty(NpcId) ? 0f : NpcId.GetHashCode() * 0.01f;
            var bob = Mathf.Sin((Time.time + phase) * 1.7f) * 0.035f;
            transform.position = restPosition + new Vector3(0f, bob, 0f);
        }
    }
}
