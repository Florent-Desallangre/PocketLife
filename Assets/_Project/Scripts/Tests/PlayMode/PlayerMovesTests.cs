using System.Collections;
using LifeSimulation.Characters;
using LifeSimulation.Input;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LifeSimulation.Tests
{
    public sealed class PlayerMovesTests
    {
        [UnityTest]
        public IEnumerator PlayerMovesWhenInputIsHeld()
        {
            foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (camera.CompareTag("MainCamera"))
                {
                    camera.tag = "Untagged";
                }
            }

            var view = new GameObject("TestCamera");
            view.tag = "MainCamera";
            view.AddComponent<Camera>();
            view.transform.SetPositionAndRotation(new Vector3(0f, 2f, -6f), Quaternion.identity);

            var player = new GameObject("TestPlayer");
            player.transform.position = new Vector3(0f, 1f, 0f);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var settings = ScriptableObject.CreateInstance<LocomotionSettings>();
            settings.SpeedSmoothTime = 0.05f;
            var input = player.AddComponent<GameplayInput>();
            player.AddComponent<PlayerMotor>().Initialize(settings, input);

            Time.captureDeltaTime = 1f / 30f;
            yield return null;
            var start = player.transform.position;
            for (var frame = 0; frame < 30; frame++)
            {
                input.ReportDevice(Vector2.up, Vector2.zero, false);
                yield return null;
            }

            Time.captureDeltaTime = 0f;
            var moved = player.transform.position - start;
            moved.y = 0f;
            Assert.Greater(moved.magnitude, 2f);
            Object.Destroy(player);
            Object.Destroy(view);
        }
    }
}
