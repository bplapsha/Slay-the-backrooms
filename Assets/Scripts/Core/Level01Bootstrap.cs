using Slap.CameraSystem;
using Slap.Combat;
using Slap.Player;
using Slap.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Slap.Core
{
    /// <summary>
    /// Runtime bootstrap for Level_01 so the scene is playable without manual wiring.
    /// Creates player, camera, a mannequin target, and a simple arena when missing.
    /// </summary>
    public static class Level01Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureLevel01Setup()
        {
            SetupIfNeeded();
        }

        public static void SetupIfNeeded()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name != "Level_01")
            {
                return;
            }

            if (Object.FindFirstObjectByType<PlayerMotor>() != null)
            {
                return;
            }

            CreateArena();
            PlayerMotor player = CreatePlayer();
            CreateCamera(player);
            CreateDummy(new Vector3(0f, 1f, 8f));
            CreateHud();
        }

        private static void CreateArena()
        {
            CreateBox("Floor", new Vector3(0f, -0.5f, 8f), new Vector3(20f, 1f, 30f), new Color(0.45f, 0.42f, 0.2f));
            CreateBox("Wall_Left", new Vector3(-10.5f, 1.5f, 8f), new Vector3(1f, 4f, 30f), new Color(0.62f, 0.56f, 0.2f));
            CreateBox("Wall_Right", new Vector3(10.5f, 1.5f, 8f), new Vector3(1f, 4f, 30f), new Color(0.62f, 0.56f, 0.2f));
            CreateBox("Wall_Back", new Vector3(0f, 1.5f, -7.5f), new Vector3(22f, 4f, 1f), new Color(0.58f, 0.53f, 0.2f));
            CreateBox("Wall_Front", new Vector3(0f, 1.5f, 23.5f), new Vector3(22f, 4f, 1f), new Color(0.58f, 0.53f, 0.2f));
            CreateBox("Cover_1", new Vector3(-2.5f, 0.75f, 5f), new Vector3(2f, 1.5f, 1f), new Color(0.35f, 0.32f, 0.16f));
            CreateBox("Cover_2", new Vector3(3f, 0.75f, 11f), new Vector3(2f, 1.5f, 1f), new Color(0.35f, 0.32f, 0.16f));
        }

        private static PlayerMotor CreatePlayer()
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, 0f);

            Object.Destroy(player.GetComponent<CapsuleCollider>());
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.radius = 0.3f;

            PlayerInputReader input = player.AddComponent<PlayerInputReader>();
            PlayerMotor motor = player.AddComponent<PlayerMotor>();

            GameObject cameraTarget = new GameObject("CameraTarget");
            cameraTarget.transform.SetParent(player.transform);
            cameraTarget.transform.localPosition = new Vector3(0f, 1.5f, 0f);

            // Simple visual "weapon" placeholder (no generated model).
            GameObject weapon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            weapon.name = "Weapon_Placeholder";
            weapon.transform.SetParent(player.transform);
            weapon.transform.localPosition = new Vector3(0.25f, 1.1f, 0.55f);
            weapon.transform.localScale = new Vector3(0.12f, 0.12f, 0.6f);
            Object.Destroy(weapon.GetComponent<BoxCollider>());

            RaycastWeapon shooter = player.AddComponent<RaycastWeapon>();
            SetPrivateField(shooter, "inputReader", input);
            SetPrivateField(shooter, "muzzle", weapon.transform);

            // expose target/motor wiring through serialized fields by known names
            return motor;
        }

        private static void CreateCamera(PlayerMotor player)
        {
            Camera mainCamera = Camera.main;
            GameObject cameraObject;
            if (mainCamera != null)
            {
                cameraObject = mainCamera.gameObject;
            }
            else
            {
                cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            ShoulderCameraController shoulder = cameraObject.GetComponent<ShoulderCameraController>();
            if (shoulder == null)
            {
                shoulder = cameraObject.AddComponent<ShoulderCameraController>();
            }

            Transform target = player.transform.Find("CameraTarget");
            PlayerInputReader input = player.GetComponent<PlayerInputReader>();

            SetPrivateField(shoulder, "target", target);
            SetPrivateField(shoulder, "inputReader", input);
            SetPrivateField(player, "cameraTransform", cameraObject.transform);
        }

        private static void CreateDummy(Vector3 position)
        {
            GameObject dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.name = "Mannequin";
            dummy.transform.position = position;

            Renderer renderer = dummy.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.8f, 0.75f, 0.7f);
            }

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(dummy.transform);
            head.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            head.transform.localScale = Vector3.one * 0.45f;
            Object.Destroy(head.GetComponent<SphereCollider>());

            Health health = dummy.AddComponent<Health>();
            SetPrivateField(health, "maxHealth", 100f);
            dummy.AddComponent<DummyTarget>();
        }

        private static void CreateHud()
        {
            GameObject hud = new GameObject("HUD_Crosshair");
            hud.AddComponent<CrosshairHud>();
        }

        private static void CreateBox(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = scale;

            Renderer renderer = box.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            if (target == null) return;
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(target, value);
            }
        }
    }
}
