using System;
using System.IO;
using UnityEngine;
using BuildAAi.Player;
using BuildAAi.Save;
using BuildAAi.AI;

namespace BuildAAi.World
{
    [Serializable]
    public sealed class WorldSaveData
    {
        public int wood, stone, iron, copper, silicon;
        public int money = 100;
        public int level = 1;
        public int servers;
        public float water = 100f;
        public float gameMinutes;
        public Vector3 playerPosition;
        public float[] terrainHeights;
        public bool terraformUnlocked;
        public bool hasBench, hasHouse, closedLoop;
        public int waterTanks, rainCollectors;
    }

    /// <summary>First complete gameplay loop: gather, craft, build, power, cool and save.</summary>
    public sealed class GameLoop : MonoBehaviour
    {
        private WorldSaveData data = new WorldSaveData();
        private PlayerController player;
        private float saveTimer, simulationTimer;
        private int poweredServers;
        private bool hasBench, hasHouse, closedLoop;
        private string notice = "Willkommen! Sammle Holz und Stein mit E.";
        private float noticeUntil;
        private GUIStyle heading, normal, small, button;
        private Light sun;
        private Transform buildRoot;
        private TerrainSculptor terrain;

        private const string SaveSlot = "world-01";

        private void Start()
        {
            player = FindFirstObjectByType<PlayerController>();
            buildRoot = new GameObject("Player Buildings").transform;
            Load();
            hasBench = data.hasBench;
            hasHouse = data.hasHouse;
            if (data.hasBench) CreateBuilding("Werkbank", new Vector3(3f, 0.8f, 3f), new Color(0.48f, 0.27f, 0.13f));
            if (data.hasHouse) CreateBuilding("Starterhaus", new Vector3(-5f, 1.5f, 4f), new Color(0.62f, 0.39f, 0.22f));
            for (int i = 1; i <= data.servers; i++) CreateBuilding("KI-Server " + i, new Vector3(3f + i * 1.3f, 1.2f, 5f), new Color(0.12f, 0.55f, 0.72f));
            for (int i = 0; i < data.waterTanks; i++) CreateBuilding("Wassertank", new Vector3(-3f + i * 2f, 1.1f, 6f), new Color(0.1f, 0.48f, 0.72f));
            for (int i = 0; i < data.rainCollectors; i++) CreateBuilding("Regen-Sammler", new Vector3(-1f + i * 2f, 1f, 7f), new Color(0.2f, 0.65f, 0.78f));
            closedLoop = data.closedLoop;
            if (data.playerPosition != Vector3.zero && player != null)
                player.transform.position = data.playerPosition;
            terrain = FindFirstObjectByType<TerrainSculptor>();
            if (terrain != null)
            {
                terrain.ImportHeights(data.terrainHeights);
                if (data.terraformUnlocked) terrain.Unlock();
            }
            sun = FindFirstObjectByType<Light>();
            if (sun == null)
            {
                var sunObject = new GameObject("Dynamic Sun");
                sun = sunObject.AddComponent<Light>();
                sun.type = LightType.Directional;
            }
        }

        private void Update()
        {
            if (player == null) player = FindFirstObjectByType<PlayerController>();
            if (Input.GetKeyDown(KeyCode.F5)) Save();
            if (Input.GetKeyDown(KeyCode.E)) GatherOrInteract();
            if (Input.GetKeyDown(KeyCode.B)) BuildWorkbenchOrServer();
            if (Input.GetKeyDown(KeyCode.H)) BuildHouse();
            if (Input.GetKeyDown(KeyCode.T)) BuildWaterTank();
            if (Input.GetKeyDown(KeyCode.P)) BuildRainCollector();
            if (Input.GetKeyDown(KeyCode.C)) ToggleClosedLoop();
            if (Input.GetKeyDown(KeyCode.F)) CraftTerraformTool();
            if (Input.GetKeyDown(KeyCode.Escape)) Save();

            simulationTimer += Time.deltaTime;
            if (simulationTimer >= 1f)
            {
                Simulate(simulationTimer);
                simulationTimer = 0f;
            }
            saveTimer += Time.deltaTime;
            if (saveTimer >= 60f) { Save(); saveTimer = 0f; }

            float day = (data.gameMinutes % 20f) / 20f;
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(day * 360f - 90f, -32f, 0f);
                sun.intensity = Mathf.Lerp(0.12f, 1.2f, Mathf.Clamp01(Mathf.Sin(day * Mathf.PI)));
            }
        }

        private void Simulate(float seconds)
        {
            data.gameMinutes += seconds / 60f;
            float minutes = seconds / 60f;
            float waterUse = data.servers * (closedLoop ? 0.1f : 1f) * minutes;
            data.water = Mathf.Max(0f, data.water - waterUse);
            if (data.servers > 0 && data.water <= 0f)
                SetNotice("WASSER LEER! Server laufen ohne Wasserkuehlung.");
            poweredServers = data.servers;
        }

        private void GatherOrInteract()
        {
            if (Camera.main == null) return;
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit, 5f))
            {
                var node = hit.collider.GetComponentInParent<ResourceNode>();
                if (node != null)
                {
                    int gained = node.Harvest(1);
                    AddResource(node.Resource, gained);
                    if (gained > 0) { SetNotice("+" + gained + " " + ResourceName(node.Resource)); BuildAAiAchievementService.Instance?.Unlock("FIRST_RESOURCE"); }
                    return;
                }
                if (hit.collider.name.Contains("Water"))
                {
                    data.water = Mathf.Min(500f, data.water + 25f);
                    SetNotice("+25 L Wasser aufgenommen");
                    return;
                }
            }
            SetNotice("Nichts in Reichweite. Ziele auf einen Baum oder Felsen.");
        }

        private void AddResource(ResourceKind kind, int count)
        {
            switch (kind)
            {
                case ResourceKind.Wood: data.wood += count; break;
                case ResourceKind.Stone: data.stone += count; break;
                case ResourceKind.Iron: data.iron += count; break;
                case ResourceKind.Copper: data.copper += count; break;
                case ResourceKind.Silicon: data.silicon += count; break;
            }
        }

        private void BuildWorkbenchOrServer()
        {
            if (!hasBench)
            {
                if (data.wood < 12 || data.stone < 6) { SetNotice("Werkbank: 12 Holz + 6 Stein benoetigt."); return; }
                data.wood -= 12; data.stone -= 6; hasBench = true; data.hasBench = true;
                CreateBuilding("Werkbank", new Vector3(3f, 0.8f, 3f), new Color(0.48f, 0.27f, 0.13f));
                SetNotice("Werkbank gebaut! B baut jetzt Server.");
                BuildAAiAchievementService.Instance?.Unlock("FIRST_WORKBENCH");
                return;
            }
            if (data.wood < 8 || data.iron < 4 || data.copper < 2)
            { SetNotice("Server-Rack: 8 Holz, 4 Eisen, 2 Kupfer benoetigt."); return; }
            data.wood -= 8; data.iron -= 4; data.copper -= 2;
            data.servers++; data.money += 20;
            data.level = Mathf.Max(data.level, 2);
            CreateBuilding("KI-Server " + data.servers, new Vector3(3f + data.servers * 1.3f, 1.2f, 5f), new Color(0.12f, 0.55f, 0.72f));
            SetNotice("KI-Server gebaut! Einnahmen +20 Euro.");
            BuildAAiAchievementService.Instance?.Unlock("FIRST_SERVER");
        }

        private void BuildHouse()
        {
            if (hasHouse) { SetNotice("Du hast bereits ein Starterhaus."); return; }
            if (data.wood < 30 || data.stone < 15) { SetNotice("Haus: 30 Holz + 15 Stein benoetigt."); return; }
            data.wood -= 30; data.stone -= 15; hasHouse = true; data.hasHouse = true;
            CreateBuilding("Starterhaus", new Vector3(-5f, 1.5f, 4f), new Color(0.62f, 0.39f, 0.22f));
            SetNotice("Haus gebaut! Terraform-Tool jetzt freischaltbar.");
            BuildAAiAchievementService.Instance?.Unlock("FIRST_HOUSE");
        }

        private void BuildWaterTank()
        {
            if (data.iron < 5 || data.wood < 5) { SetNotice("Wassertank: 5 Eisen + 5 Holz benoetigt."); return; }
            data.iron -= 5; data.wood -= 5; data.waterTanks++;
            data.water = Mathf.Min(500f, data.water + 150f);
            CreateBuilding("Wassertank", new Vector3(-3f, 1.1f, 6f), new Color(0.1f, 0.48f, 0.72f));
            SetNotice("Wassertank gebaut: +150 L Speicherkapazitaet.");
        }

        private void BuildRainCollector()
        {
            if (data.wood < 10 || data.iron < 2) { SetNotice("Regen-Sammler: 10 Holz + 2 Eisen benoetigt."); return; }
            data.wood -= 10; data.iron -= 2; data.rainCollectors++;
            data.water = Mathf.Min(500f, data.water + 50f);
            CreateBuilding("Regen-Sammler", new Vector3(-1f, 1f, 7f), new Color(0.2f, 0.65f, 0.78f));
            SetNotice("Regen-Sammler gebaut! +50 L Wasser.");
        }

        private void ToggleClosedLoop()
        {
            if (!closedLoop && (data.iron < 10 || data.copper < 8))
            { SetNotice("Kreislauf: 10 Eisen + 8 Kupfer benoetigt."); return; }
            if (!closedLoop) { data.iron -= 10; data.copper -= 8; }
            closedLoop = !closedLoop;
            data.closedLoop = closedLoop;
            SetNotice(closedLoop ? "Geschlossener Kuehlkreislauf aktiv: 90% weniger Wasserverbrauch." : "Kuehlkreislauf deaktiviert.");
        }

        private void CraftTerraformTool()
        {
            if (!hasHouse || data.level < 2) { SetNotice("Terraform-Tool: zuerst Haus bauen und Stufe 2 erreichen."); return; }
            if (data.iron < 30 || data.copper < 20 || data.silicon < 10 || data.money < 500)
            { SetNotice("Terraform-Tool: 30 Eisen, 20 Kupfer, 10 Silizium und 500 Euro benoetigt."); return; }
            data.iron -= 30; data.copper -= 20; data.silicon -= 10; data.money -= 500;
            terrain = FindFirstObjectByType<TerrainSculptor>();
            if (terrain != null) terrain.Unlock();
            data.terraformUnlocked = true;
            SetNotice("Terraform-Tool aktiv! Linksklick halten, R wechselt den Modus.");
            BuildAAiAchievementService.Instance?.Unlock("FIRST_TERRAFORM");
        }

        private void CreateBuilding(string label, Vector3 position, Color color)
        {
            var root = new GameObject(label);
            root.transform.SetParent(buildRoot);
            root.transform.position = position;
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = label + " body";
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(1.7f, 1.7f, 1.7f);
            var renderer = body.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            renderer.sharedMaterial = material;
            if (label.Contains("Server"))
            {
                var glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                glow.name = "Status light";
                glow.transform.SetParent(root.transform, false);
                glow.transform.localPosition = new Vector3(0f, 0.35f, -0.88f);
                glow.transform.localScale = Vector3.one * 0.18f;
                glow.GetComponent<Renderer>().sharedMaterial = new Material(shader) { color = new Color(0.15f, 0.9f, 1f) };
            }
        }

        private void Save()
        {
            if (player != null) data.playerPosition = player.transform.position;
            if (terrain != null) data.terrainHeights = terrain.ExportHeights();
            if (!BuildAAiSaveService.Write(SaveSlot, data, out string error))
                Debug.LogWarning("Build a Ai save failed: " + error);
        }

        private void Load()
        {
            if (BuildAAiSaveService.TryRead(SaveSlot, out WorldSaveData saved, out string error))
            {
                data = saved ?? new WorldSaveData();
                return;
            }

            // One-time migration from the prototype's original flat JSON save.
            string legacyPath = Path.Combine(Application.persistentDataPath, "build-a-ai-world.json");
            try
            {
                if (File.Exists(legacyPath))
                {
                    data = JsonUtility.FromJson<WorldSaveData>(File.ReadAllText(legacyPath)) ?? new WorldSaveData();
                    BuildAAiSaveService.Write(SaveSlot, data, out _);
                    File.Move(legacyPath, legacyPath + ".migrated");
                }
                else if (!string.IsNullOrEmpty(error))
                    Debug.LogWarning("Build a Ai save could not be loaded: " + error);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Build a Ai legacy save migration failed: " + exception.Message);
                data = new WorldSaveData();
            }
        }

        private void OnApplicationQuit() => Save();

        private void SetNotice(string message)
        {
            notice = message;
            noticeUntil = Time.time + 4f;
        }

        private static string ResourceName(ResourceKind kind) => kind switch
        {
            ResourceKind.Wood => "Holz", ResourceKind.Stone => "Stein",
            ResourceKind.Iron => "Eisen", ResourceKind.Copper => "Kupfer",
            _ => "Silizium"
        };

        private void OnGUI()
        {
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                normal = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
                small = new GUIStyle(normal) { fontSize = 13, normal = { textColor = new Color(0.75f, 0.83f, 0.9f) } };
                button = new GUIStyle(GUI.skin.button) { fontSize = 15, fixedHeight = 32 };
            }
            GUI.Box(new Rect(14, 14, 310, 186), GUIContent.none);
            GUI.Label(new Rect(28, 22, 280, 30), "BUILD A AI  |  DEINE BASIS", heading);
            GUI.Label(new Rect(28, 56, 280, 23), $"Holz {data.wood}   Stein {data.stone}   Eisen {data.iron}", normal);
            GUI.Label(new Rect(28, 80, 280, 23), $"Kupfer {data.copper}   Silizium {data.silicon}", normal);
            GUI.Label(new Rect(28, 104, 280, 23), $"Server {data.servers}   Geld {data.money} Euro", normal);
            GUI.Label(new Rect(28, 128, 280, 23), $"Wasser {data.water:0} L   Kuehlung {(closedLoop ? "Kreislauf" : "offen")}", normal);
            GUI.Label(new Rect(28, 152, 280, 23), $"Spielzeit {data.gameMinutes:0.0} Min", small);

            float x = Screen.width - 285f;
            GUI.Box(new Rect(x, 14, 270, 218), GUIContent.none);
            GUI.Label(new Rect(x + 12, 22, 250, 28), "BAUEN & CRAFTEN", heading);
            GUI.Label(new Rect(x + 12, 56, 250, 22), "E  Sammeln / Wasser holen", normal);
            GUI.Label(new Rect(x + 12, 80, 250, 22), "B  Werkbank / KI-Server", normal);
            GUI.Label(new Rect(x + 12, 104, 250, 22), "H  Starterhaus", normal);
            GUI.Label(new Rect(x + 12, 128, 250, 22), "T  Wassertank", normal);
            GUI.Label(new Rect(x + 12, 152, 250, 22), "P  Regen-Sammler", normal);
            GUI.Label(new Rect(x + 12, 176, 250, 22), "C Kreislauf | F5 Speichern", small);
            if (data.terraformUnlocked)
                GUI.Box(new Rect(x, 242, 270, 74), "TERRAFORM: Linksklick halten\nR Modus | - / + Radius");

            if (Time.time < noticeUntil)
            {
                Rect message = new Rect(Screen.width * 0.5f - 260f, Screen.height - 105f, 520f, 55f);
                GUI.Box(message, notice);
            }
            else
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 180f, Screen.height - 70f, 360f, 38f), "Ziele auf Ressourcen und druecke E");
            }
        }
    }
}