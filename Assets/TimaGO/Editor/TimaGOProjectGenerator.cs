#if UNITY_EDITOR
using System.IO;
using TimaGO.AI;
using TimaGO.Audio;
using TimaGO.CameraSystem;
using TimaGO.Core;
using TimaGO.Data;
using TimaGO.Input;
using TimaGO.Race;
using TimaGO.Save;
using TimaGO.UI;
using TimaGO.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TimaGO.EditorTools
{
    public static class TimaGOProjectGenerator
    {
        const string Root = "Assets/TimaGO";

        [MenuItem("Tima GO/Generate Complete MVP")]
        public static void GenerateCompleteMvp()
        {
            CreateFolders();
            CreateMaterials();
            CreateData();
            CreateCarPrefabs();
            CreateScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Tima GO! complete MVP generated. Open Boot scene and press Play.");
        }

        [MenuItem("Tima GO/Generate MVP Project Assets")]
        public static void GenerateAssetsOnly()
        {
            CreateFolders();
            CreateMaterials();
            CreateData();
            CreateCarPrefabs();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("Tima GO/Create MVP Scenes")]
        public static void GenerateScenesOnly()
        {
            CreateScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        static void CreateFolders()
        {
            string[] dirs = { "Art/Materials", "Art/Models", "Art/Particles", "Art/Textures", "Audio/Music", "Audio/SFX", "Data/Cars", "Data/Tracks", "Prefabs/Cars", "Prefabs/UI", "Prefabs/VFX", "Scenes", "Settings" };
            foreach (var d in dirs) EnsureFolder($"{Root}/{d}");
        }

        static void CreateMaterials()
        {
            Mat("Mat_NeonCyan", new Color(0.05f, 0.95f, 1f), 2.5f);
            Mat("Mat_NeonMagenta", new Color(1f, 0.05f, 0.75f), 2.5f);
            Mat("Mat_AsphaltDark", new Color(0.03f, 0.03f, 0.035f), 0f);
            Mat("Mat_Barrier", new Color(0.22f, 0.22f, 0.25f), 0f);
            Mat("Mat_CarStarter", new Color(0.02f, 0.25f, 0.35f), 0.4f);
            Mat("Mat_CarRush", new Color(0.5f, 0.02f, 0.10f), 0.4f);
            Mat("Mat_CarDrift", new Color(0.25f, 0.02f, 0.48f), 0.4f);
            Mat("Mat_Desert", new Color(0.7f, 0.48f, 0.25f), 0f);
            Mat("Mat_Mountain", new Color(0.20f, 0.25f, 0.22f), 0f);
        }

        static Material Mat(string name, Color color, float emission)
        {
            string path = $"{Root}/Art/Materials/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = color;
            if (emission > 0f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * emission);
            }
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static void CreateData()
        {
            Car("Car_TimaStreetX", "street_x", "Tima Street X", true, 0, 185, 38, .75f, 42, 1250, .82f, 4, 32);
            Car("Car_TimaGTRush", "gt_rush", "Tima GT-Rush", false, 2500, 225, 42, .62f, 39, 1320, .76f, 4.5f, 36);
            Car("Car_TimaDriftBeast", "drift_beast", "Tima Drift Beast", false, 3500, 195, 34, .88f, 40, 1180, .70f, 4.2f, 34);
            Track("Track_NeonCity_Data", "neon_city", "Neon City Circuit", "Track_NeonCity", true, 0, 2);
            Track("Track_DesertHighway_Data", "desert_highway", "Desert Highway", "Track_DesertHighway", false, 1000, 2);
            Track("Track_MountainDrift_Data", "mountain_drift", "Mountain Drift", "Track_MountainDrift", false, 1800, 3);
        }

        static CarData Car(string asset, string id, string title, bool unlocked, int cost, float speed, float accel, float handling, float braking, float mass, float grip, float nitro, float nitroForce)
        {
            string path = $"{Root}/Data/Cars/{asset}.asset";
            var data = AssetDatabase.LoadAssetAtPath<CarData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<CarData>();
                AssetDatabase.CreateAsset(data, path);
            }
            data.id = id; data.displayName = title; data.unlockedByDefault = unlocked; data.cost = cost; data.maxSpeedKmh = speed; data.acceleration = accel; data.handling = handling; data.braking = braking; data.mass = mass; data.grip = grip; data.nitroCapacity = nitro; data.nitroForce = nitroForce;
            EditorUtility.SetDirty(data);
            return data;
        }

        static TrackData Track(string asset, string id, string title, string scene, bool unlocked, int cost, int laps)
        {
            string path = $"{Root}/Data/Tracks/{asset}.asset";
            var data = AssetDatabase.LoadAssetAtPath<TrackData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<TrackData>();
                AssetDatabase.CreateAsset(data, path);
            }
            data.id = id; data.displayName = title; data.sceneName = scene; data.unlockedByDefault = unlocked; data.unlockCost = cost; data.laps = laps;
            EditorUtility.SetDirty(data);
            return data;
        }

        static void CreateCarPrefabs()
        {
            CreateCarPrefab("PlayerCar", true, "Mat_CarStarter");
            CreateCarPrefab("AICar", false, "Mat_CarRush");
        }

        static void CreateCarPrefab(string name, bool player, string matName)
        {
            string path = $"{Root}/Prefabs/Cars/{name}.prefab";
            var root = new GameObject(name);
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, .55f, 0);
            body.transform.localScale = new Vector3(1.9f, .55f, 4.1f);
            body.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>($"{Root}/Art/Materials/{matName}.mat");
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1250;
            var input = player ? root.AddComponent<CarInput>() : null;
            var controller = root.AddComponent<CarController>();
            controller.playerInput = input;
            root.AddComponent<CarPhysics>();
            root.AddComponent<NitroSystem>();
            root.AddComponent<DriftSystem>();
            root.AddComponent<EngineAudioController>();
            if (!player) root.AddComponent<AIWaypointDriver>();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static void CreateScenes()
        {
            CreateBootScene();
            CreateMainMenuScene();
            CreateGarageScene();
            CreateTrackScene("Track_NeonCity", "Track_NeonCity_Data", "Mat_AsphaltDark", "Mat_NeonCyan", 1f);
            CreateTrackScene("Track_DesertHighway", "Track_DesertHighway_Data", "Mat_Desert", "Mat_NeonMagenta", 1.25f);
            CreateTrackScene("Track_MountainDrift", "Track_MountainDrift_Data", "Mat_Mountain", "Mat_NeonCyan", .85f);
        }

        static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            new GameObject("GameManager").AddComponent<GameManager>();
            new GameObject("SaveManager").AddComponent<SaveManager>();
            new GameObject("AudioManager").AddComponent<AudioManager>();
            SaveScene(scene, "Boot");
        }

        static void CreateMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            CreateEventSystem();
            var canvas = CreateCanvas("MainMenuCanvas");
            var title = CreateText(canvas.transform, "Tima GO!", 64, new Vector2(0, 150));
            title.color = new Color(.1f, .95f, 1f);
            var ui = new GameObject("UIManager").AddComponent<UIManager>();
            CreateButton(canvas.transform, "Quick Race", new Vector2(0, 50)).onClick.AddListener(ui.StartQuickRace);
            CreateButton(canvas.transform, "Garage", new Vector2(0, -20)).onClick.AddListener(ui.OpenGarageScene);
            CreateButton(canvas.transform, "Quit", new Vector2(0, -90)).onClick.AddListener(ui.Quit);
            SaveScene(scene, "MainMenu");
        }

        static void CreateGarageScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            CreateEventSystem();
            var canvas = CreateCanvas("GarageCanvas");
            CreateText(canvas.transform, "Garage", 48, new Vector2(0, 150));
            CreateText(canvas.transform, "Cars and upgrades are configured by GarageUI.", 24, new Vector2(0, 80));
            CreateButton(canvas.transform, "Back", new Vector2(0, -120)).onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"));
            SaveScene(scene, "Garage");
        }

        static void CreateTrackScene(string sceneName, string trackAsset, string roadMat, string neonMat, float scale)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 1.1f; light.transform.rotation = Quaternion.Euler(50, -30, 0);
            var cam = new GameObject("Main Camera").AddComponent<Camera>(); cam.tag = "MainCamera"; cam.gameObject.AddComponent<FollowCamera>(); cam.transform.position = new Vector3(0, 10, -14);
            var race = new GameObject("RaceManager").AddComponent<RaceManager>();
            var boot = new GameObject("SceneBootstrapper").AddComponent<SceneBootstrapper>();
            boot.raceManager = race; boot.followCamera = cam.GetComponent<FollowCamera>();
            boot.playerCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/Cars/PlayerCar.prefab");
            boot.aiCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/Cars/AICar.prefab");
            boot.trackData = AssetDatabase.LoadAssetAtPath<TrackData>($"{Root}/Data/Tracks/{trackAsset}.asset");
            boot.cars.Add(AssetDatabase.LoadAssetAtPath<CarData>($"{Root}/Data/Cars/Car_TimaStreetX.asset"));
            boot.cars.Add(AssetDatabase.LoadAssetAtPath<CarData>($"{Root}/Data/Cars/Car_TimaGTRush.asset"));
            boot.cars.Add(AssetDatabase.LoadAssetAtPath<CarData>($"{Root}/Data/Cars/Car_TimaDriftBeast.asset"));
            var playerSpawn = new GameObject("PlayerSpawn").transform; playerSpawn.position = new Vector3(0, .5f, -20); boot.playerSpawn = playerSpawn; race.playerSpawn = playerSpawn;
            for (int i = 0; i < 3; i++){var s = new GameObject("AISpawn_0"+(i+1)).transform; s.position = new Vector3(-3+i*3, .5f, -26-i*2); boot.aiSpawns.Add(s);}            
            var waypointRoot = new GameObject("WaypointRoot").transform; boot.waypointRoot = waypointRoot;
            Vector3[] pts = { new Vector3(0,0,-35), new Vector3(45*scale,0,-20), new Vector3(55*scale,0,35), new Vector3(0,0,55*scale), new Vector3(-55*scale,0,35), new Vector3(-45*scale,0,-20) };
            for (int i=0;i<pts.Length;i++){var w=new GameObject("WP_"+i).transform;w.SetParent(waypointRoot);w.position=pts[i];if(i<pts.Length-1)w.LookAt(pts[i+1]);}
            var cpRoot = new GameObject("CheckpointRoot").transform; boot.checkpointRoot = cpRoot;
            for (int i=0;i<pts.Length;i++){var cp=new GameObject("Checkpoint_"+i);cp.transform.SetParent(cpRoot);cp.transform.position=pts[i];var box=cp.AddComponent<BoxCollider>();box.isTrigger=true;box.size=new Vector3(18,6,5);var c=cp.AddComponent<Checkpoint>();c.index=i;c.respawnPoint=cp.transform;race.checkpoints.Add(c);}            
            var finish=new GameObject("FinishLine");finish.transform.position=new Vector3(0,0,-30);var fb=finish.AddComponent<BoxCollider>();fb.isTrigger=true;fb.size=new Vector3(20,6,5);var fc=finish.AddComponent<Checkpoint>();fc.isFinishLine=true;
            var mat=AssetDatabase.LoadAssetAtPath<Material>($"{Root}/Art/Materials/{roadMat}.mat");
            for (int i=0;i<pts.Length;i++){Vector3 a=pts[i], b=pts[(i+1)%pts.Length];CreateRoadSegment(a,b,mat);}            
            var neon=AssetDatabase.LoadAssetAtPath<Material>($"{Root}/Art/Materials/{neonMat}.mat");
            for(int i=0;i<12;i++){var p=GameObject.CreatePrimitive(PrimitiveType.Cube);p.name="NeonMarker";p.transform.position=new Vector3(Mathf.Sin(i)*60,2,Mathf.Cos(i)*60);p.transform.localScale=new Vector3(.35f,4,.35f);p.GetComponent<Renderer>().sharedMaterial=neon;}
            CreateRaceCanvas();
            SaveScene(scene, sceneName);
        }

        static void CreateRoadSegment(Vector3 a, Vector3 b, Material mat)
        {
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "RoadSegment";
            Vector3 mid = (a+b)*.5f; road.transform.position = mid;
            float len = Vector3.Distance(a,b); road.transform.localScale = new Vector3(14,.25f,len);
            road.transform.rotation = Quaternion.LookRotation(b-a, Vector3.up);
            road.GetComponent<Renderer>().sharedMaterial = mat;
            road.isStatic = true;
        }

        static Canvas CreateCanvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            go.AddComponent<GraphicRaycaster>();
            var safe = new GameObject("SafeArea"); safe.transform.SetParent(go.transform); safe.AddComponent<RectTransform>(); safe.AddComponent<SafeAreaFitter>();
            return canvas;
        }

        static void CreateRaceCanvas()
        {
            CreateEventSystem();
            var canvas = CreateCanvas("RaceCanvas");
            CreateText(canvas.transform, "00.00", 28, new Vector2(0, 175));
            CreateText(canvas.transform, "3", 60, new Vector2(0, 40));
            var input = new GameObject("MobileInputController"); input.AddComponent<MobileInputController>();
            input.transform.SetParent(canvas.transform);
            CreateHold(canvas.transform, "Left", new Vector2(-390,-150), HoldButton.ButtonType.Left);
            CreateHold(canvas.transform, "Right", new Vector2(-250,-150), HoldButton.ButtonType.Right);
            CreateHold(canvas.transform, "Gas", new Vector2(390,-145), HoldButton.ButtonType.Gas);
            CreateHold(canvas.transform, "Brake", new Vector2(250,-145), HoldButton.ButtonType.Brake);
            CreateHold(canvas.transform, "Nitro", new Vector2(390,-40), HoldButton.ButtonType.Nitro);
            CreateHold(canvas.transform, "Hand", new Vector2(250,-40), HoldButton.ButtonType.Handbrake);
        }

        static Text CreateText(Transform parent, string text, int size, Vector2 pos)
        {
            var go = new GameObject(text); go.transform.SetParent(parent);
            var rt = go.AddComponent<RectTransform>(); rt.sizeDelta = new Vector2(650, 90); rt.anchoredPosition = pos;
            var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize = size; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white;
            return t;
        }

        static Button CreateButton(Transform parent, string label, Vector2 pos)
        {
            var go = new GameObject(label); go.transform.SetParent(parent);
            var rt = go.AddComponent<RectTransform>(); rt.sizeDelta = new Vector2(280, 54); rt.anchoredPosition = pos;
            var img = go.AddComponent<Image>(); img.color = new Color(.05f,.09f,.12f,.95f);
            var btn = go.AddComponent<Button>();
            CreateText(go.transform, label, 24, Vector2.zero).rectTransform.sizeDelta = rt.sizeDelta;
            return btn;
        }

        static void CreateHold(Transform parent, string label, Vector2 pos, HoldButton.ButtonType type)
        {
            var btn = CreateButton(parent,label,pos); var hold = btn.gameObject.AddComponent<HoldButton>(); hold.buttonType = type;
        }

        static void CreateEventSystem(){if(Object.FindObjectOfType<EventSystem>()==null){new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));}}
        static void SaveScene(Scene scene, string name){EditorSceneManager.SaveScene(scene,$"{Root}/Scenes/{name}.unity");}
        static void EnsureFolder(string path){if(AssetDatabase.IsValidFolder(path))return;string parent=Path.GetDirectoryName(path).Replace("\\","/");string name=Path.GetFileName(path);if(!AssetDatabase.IsValidFolder(parent))EnsureFolder(parent);AssetDatabase.CreateFolder(parent,name);}    }
}
#endif
