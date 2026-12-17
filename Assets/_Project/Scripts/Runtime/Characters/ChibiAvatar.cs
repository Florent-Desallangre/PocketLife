using UnityEngine;

namespace LifeSimulation.Characters
{
    public sealed class ChibiAvatar : MonoBehaviour
    {
        void Awake()
        {
            var renderer = transform.Find("Body") != null ? transform.Find("Body").GetComponent<Renderer>() : null;
            var material = renderer != null ? renderer.sharedMaterial : null;
            Build(transform, material, false);

            var controller = GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.height = 1.8f;
                controller.radius = 0.5f;
                controller.center = new Vector3(0f, 0.9f, 0f);
            }

            var look = transform.Find("LookTarget");
            if (look != null)
            {
                look.localPosition = new Vector3(0f, 1.55f, 0f);
            }
        }

        public static GameObject Create(Transform parent, string objectName, Material material, Vector3 worldPosition)
        {
            var root = new GameObject(objectName);
            root.transform.SetParent(parent, false);
            root.transform.position = worldPosition;
            Build(root.transform, material, true);
            return root;
        }

        static void Build(Transform root, Material material, bool createBody)
        {
            var body = root.Find("Body");
            if (body == null && createBody)
            {
                var bodyObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                bodyObject.name = "Body";
                RemoveCollider(bodyObject);
                body = bodyObject.transform;
                body.SetParent(root, false);
                body.gameObject.hideFlags = HideFlags.DontSave;
            }

            if (body != null)
            {
                body.localPosition = new Vector3(0f, 0.7f, 0f);
                body.localScale = new Vector3(1.15f, 0.58f, 1f);
                Paint(body, material);
            }

            var head = root.Find("Head");
            if (head == null)
            {
                var headObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                headObject.name = "Head";
                RemoveCollider(headObject);
                head = headObject.transform;
                head.SetParent(root, false);
                if (createBody)
                {
                    head.gameObject.hideFlags = HideFlags.DontSave;
                }
            }

            head.localPosition = new Vector3(0f, 1.42f, 0f);
            head.localScale = new Vector3(0.98f, 0.92f, 0.98f);
            Paint(head, material);
        }

        static void RemoveCollider(GameObject target)
        {
            var collider = target.GetComponent<Collider>();
            if (collider == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(collider);
            }
            else
            {
                Object.DestroyImmediate(collider);
            }
        }

        static void Paint(Transform target, Material material)
        {
            if (material == null)
            {
                return;
            }

            var renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }
    }
}
