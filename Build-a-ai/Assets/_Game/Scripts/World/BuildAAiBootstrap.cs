using UnityEngine;
using BuildAAi.Player;
using BuildAAi.AI;

namespace BuildAAi.World
{
    /// <summary>
    /// Creates a small procedural starting island so the project is playable
    /// before the authored scenes and art pipeline are introduced.
    /// </summary>
    public sealed class BuildAAiBootstrap : MonoBehaviour
    {
        private bool worldStarted;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle buttonStyle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateBootstrap()
        {
            if (FindFirstObjectByType<BuildAAiBootstrap>() != null) return;
            var root = new GameObject("Build a Ai - Runtime Bootstrap");
            root.AddComponent<BuildAAiAchievementService>();
            root.AddComponent<BuildAAiBootstrap>();
        }

        private void OnGUI()
        {
            EnsureStyles();
            if (!worldStarted)
            {
                DrawMainMenu();
                return;
            }

            DrawHud();
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.Clamp(Screen.width / 22, 28, 54),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = new Color(0.82f, 0.88f, 0.94f) }
            };

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                fixedHeight = 54
            };
        }

        private void DrawMainMenu()
        {
            float panelWidth = Mathf.Min(520f, Screen.width - 40f);
            Rect panel = new Rect((Screen.width - panelWidth) * 0.5f,
                Screen.height * 0.24f, panelWidth, 310f);

            GUI.Box(panel, GUIContent.none);
            GUILayout.BeginArea(new Rect(panel.x + 24f, panel.y + 24f, panel.width - 48f, panel.height - 48f));
            GUILayout.Label("BUILD A AI", titleStyle, GUILayout.Height(70f));
            GUILayout.Space(10f);
            GUILayout.Label("Baue deine erste Basis. Erkunde die Insel. Erschaffe die Zukunft der KI.", bodyStyle, GUILayout.Height(62f));
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("WELT ERSTELLEN", buttonStyle))
                StartWorld();

            GUILayout.Space(12f);
            GUILayout.Label("Früher Prototyp · Mehr Inhalte folgen Schritt für Schritt", bodyStyle, GUILayout.Height(38f));
            GUILayout.EndArea();
        }

        private void DrawHud()
        {
            GUI.Box(new Rect(16f, 16f, 300f, 92f), GUIContent.none);
            GUI.Label(new Rect(30f, 26f, 270f, 28f), "BUILD A AI  |  STARTINSEL");
            GUI.Label(new Rect(30f, 58f, 270f, 28f), "WASD bewegen  ·  Maus umsehen  ·  Space springen");

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 150f, Screen.height - 90f, 300f, 54f), "Klicken, um weiterzuspielen");
            }
        }

        private void StartWorld()
        {
            if (worldStarted) return;
            worldStarted = true;

            CreateLighting();
            CreateIsland();
            CreateWater();
            CreatePlayer();
            CreateResourceNodes();
            gameObject.AddComponent<GameLoop>();
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Sun - warm daylight");
            var sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            sun.color = new Color(1f, 0.91f, 0.76f);
            lightObject.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.55f, 0.64f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.67f, 0.78f, 0.84f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.0025f;
        }

        private static void CreateIsland()
        {
            const int resolution = 120;
            const float size = 240f;
            var mesh = new Mesh { name = "Procedural Island Mesh" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

            var vertices = new Vector3[(resolution + 1) * (resolution + 1)];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[resolution * resolution * 6];

            for (int z = 0; z <= resolution; z++)
            {
                for (int x = 0; x <= resolution; x++)
                {
                    float u = x / (float)resolution;
                    float v = z / (float)resolution;
                    float nx = u * 2f - 1f;
                    float nz = v * 2f - 1f;
                    float distance = Mathf.Sqrt(nx * nx + nz * nz);
                    float falloff = Mathf.Clamp01(1f - Mathf.Pow(distance, 1.65f));
                    float hills = Mathf.PerlinNoise(u * 5.2f + 2.1f, v * 5.2f + 1.7f) * 10f;
                    float detail = Mathf.PerlinNoise(u * 18f, v * 18f) * 1.6f;
                    float height = Mathf.Max(-1.5f, falloff * (hills + detail + 2f) - 2.2f);
                    int index = z * (resolution + 1) + x;
                    vertices[index] = new Vector3((u - 0.5f) * size, height, (v - 0.5f) * size);
                    uv[index] = new Vector2(u * 8f, v * 8f);
                }
            }

            int triangleIndex = 0;
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    int i = z * (resolution + 1) + x;
                    triangles[triangleIndex++] = i;
                    triangles[triangleIndex++] = i + resolution + 1;
                    triangles[triangleIndex++] = i + 1;
                    triangles[triangleIndex++] = i + 1;
                    triangles[triangleIndex++] = i + resolution + 1;
                    triangles[triangleIndex++] = i + resolution + 2;
                }
            }

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var island = new GameObject("Starting Island");
            var filter = island.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            var renderer = island.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateMaterial(new Color(0.24f, 0.43f, 0.27f));
            island.AddComponent<MeshCollider>().sharedMesh = mesh;
            island.AddComponent<TerrainSculptor>();
        }

        private static void CreateWater()
        {
            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Water";
            water.transform.position = new Vector3(0f, -2.5f, 0f);
            water.transform.localScale = new Vector3(30f, 1f, 30f);
            var renderer = water.GetComponent<Renderer>();
            renderer.sharedMaterial = CreateMaterial(new Color(0.08f, 0.32f, 0.48f, 0.82f));
        }

        private static void CreatePlayer()
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 13f, -24f);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var pivot = new GameObject("Camera Pivot");
            pivot.transform.SetParent(player.transform);
            pivot.transform.localPosition = new Vector3(0f, 1.58f, 0f);

            var cameraObject = new GameObject("Player Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(pivot.transform);
            cameraObject.transform.localPosition = Vector3.zero;
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 76f;
            camera.nearClipPlane = 0.08f;
            cameraObject.AddComponent<AudioListener>();

            var playerController = player.AddComponent<PlayerController>();
            playerController.ConfigureCameraPivot(pivot.transform);
        }


        private static void CreateResourceNodes()
        {
            var random = new System.Random(1077);
            for (int i = 0; i < 42; i++)
            {
                float x = (float)(random.NextDouble() * 150.0 - 75.0);
                float z = (float)(random.NextDouble() * 150.0 - 75.0);
                if (Mathf.Abs(x) < 12f && Mathf.Abs(z) < 12f) continue;
                if (Physics.Raycast(new Vector3(x, 70f, z), Vector3.down, out RaycastHit hit, 100f))
                {
                    if (hit.point.y < 0f) continue;
                    var tree = new GameObject("Oak tree - wood");
                    tree.transform.position = hit.point;
                    var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.name = "Trunk";
                    trunk.transform.SetParent(tree.transform, false);
                    trunk.transform.localPosition = new Vector3(0f, 1.15f, 0f);
                    trunk.transform.localScale = new Vector3(0.28f, 1.15f, 0.28f);
                    trunk.GetComponent<Renderer>().sharedMaterial = CreateMaterial(new Color(0.28f, 0.16f, 0.09f));
                    var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    leaves.name = "Canopy";
                    leaves.transform.SetParent(tree.transform, false);
                    leaves.transform.localPosition = new Vector3(0f, 3f, 0f);
                    leaves.transform.localScale = new Vector3(2.4f, 2.8f, 2.4f);
                    leaves.GetComponent<Renderer>().sharedMaterial = CreateMaterial(new Color(0.16f, 0.38f, 0.2f));
                    tree.AddComponent<ResourceNode>().Configure(ResourceKind.Wood, 5, 300f);
                }
            }

            for (int i = 0; i < 28; i++)
            {
                float x = (float)(random.NextDouble() * 145.0 - 72.5);
                float z = (float)(random.NextDouble() * 145.0 - 72.5);
                if (Physics.Raycast(new Vector3(x, 70f, z), Vector3.down, out RaycastHit hit, 100f))
                {
                    if (hit.point.y < 0f) continue;
                    var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    rock.name = i % 4 == 0 ? "Iron ore" : i % 5 == 0 ? "Copper ore" : "Stone";
                    rock.transform.position = hit.point + Vector3.up * 0.55f;
                    rock.transform.localScale = new Vector3(1.2f, 0.8f, 1f);
                    var renderer = rock.GetComponent<Renderer>();
                    ResourceKind kind = i % 4 == 0 ? ResourceKind.Iron : i % 5 == 0 ? ResourceKind.Copper : ResourceKind.Stone;
                    Color color = kind == ResourceKind.Iron ? new Color(0.38f,0.4f,0.43f) : kind == ResourceKind.Copper ? new Color(0.62f,0.3f,0.16f) : new Color(0.34f,0.36f,0.38f);
                    renderer.sharedMaterial = CreateMaterial(color);
                    rock.AddComponent<ResourceNode>().Configure(kind, 4, 600f);
                }
            }
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}
