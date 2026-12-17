#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class RollABallProjectSetup
{
    static RollABallProjectSetup()
    {
        EditorApplication.delayCall += CreateSceneIfMissing;
    }

    private static void CreateSceneIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");

        if (!System.IO.File.Exists("Assets/Scenes/MainScene.unity"))
        {
            CreateDemoScene();
            Debug.Log("Roll-a-Ball: MainScene generated. Open Assets/Scenes/MainScene.unity.");
        }
    }

    [MenuItem("Tools/Roll-a-Ball/Generate Demo Scene")]
    public static void CreateDemoScene()
    {
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Materials");

        Material groundMat = MakeMaterial("Ground_Mat", new Color(0.16f, 0.22f, 0.28f));
        Material playerMat = MakeMaterial("Player_Mat", new Color(0.15f, 0.55f, 0.95f));
        Material pickupMat = MakeMaterial("Pickup_Mat", new Color(1f, 0.78f, 0.12f));
        Material boostMat = MakeMaterial("SpeedBoost_Mat", new Color(0.2f, 1f, 0.45f));
        Material wallMat = MakeMaterial("Wall_Mat", new Color(0.35f, 0.42f, 0.5f));

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 0.55f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        player.AddComponent<PlayerController>();

        // Arena boundary walls
        CreateWall("Wall_North", new Vector3(0f, 0.5f, 10f), new Vector3(20f, 1f, 0.5f), wallMat);
        CreateWall("Wall_South", new Vector3(0f, 0.5f, -10f), new Vector3(20f, 1f, 0.5f), wallMat);
        CreateWall("Wall_East", new Vector3(10f, 0.5f, 0f), new Vector3(0.5f, 1f, 20f), wallMat);
        CreateWall("Wall_West", new Vector3(-10f, 0.5f, 0f), new Vector3(0.5f, 1f, 20f), wallMat);

        Vector3[] pickupPositions = {
            new Vector3(-6f, 0.55f, -6f), new Vector3(-3f, 0.55f, -6f),
            new Vector3(0f, 0.55f, -6f), new Vector3(3f, 0.55f, -6f),
            new Vector3(6f, 0.55f, -3f), new Vector3(6f, 0.55f, 1f),
            new Vector3(3f, 0.55f, 5f), new Vector3(0f, 0.55f, 6f),
            new Vector3(-3f, 0.55f, 5f), new Vector3(-6f, 0.55f, 2f)
        };

        foreach (Vector3 pos in pickupPositions)
        {
            GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pickup.name = "Pickup";
            pickup.transform.position = pos;
            pickup.transform.localScale = Vector3.one * 0.65f;
            pickup.GetComponent<Renderer>().sharedMaterial = pickupMat;
            Collider col = pickup.GetComponent<Collider>();
            col.isTrigger = true;
            pickup.AddComponent<Collectible>();
        }

        GameObject boost = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        boost.name = "SpeedBoost";
        boost.transform.position = new Vector3(0f, 0.65f, 3f);
        boost.transform.localScale = Vector3.one * 0.8f;
        boost.GetComponent<Renderer>().sharedMaterial = boostMat;
        boost.GetComponent<Collider>().isTrigger = true;
        boost.AddComponent<SpeedBoost>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 60f;
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.SetTarget(player.transform);
        cameraObject.transform.position = new Vector3(0f, 9f, -8f);
        cameraObject.transform.LookAt(player.transform.position);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject manager = new GameObject("GameManager");
        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        Text score = CreateText(canvasObject.transform, "ScoreText", "Score: 0 / 10",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f),
            new Vector2(400f, 60f), 28, TextAnchor.UpperLeft);
        Text message = CreateText(canvasObject.transform, "MessageText", "Collect all the pickups!",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -25f),
            new Vector2(700f, 60f), 30, TextAnchor.UpperCenter);

        GameManager gm = manager.AddComponent<GameManager>();
        SerializedObject so = new SerializedObject(gm);
        so.FindProperty("scoreText").objectReferenceValue = score;
        so.FindProperty("messageText").objectReferenceValue = message;
        so.FindProperty("totalCollectibles").intValue = pickupPositions.Length;
        so.ApplyModifiedPropertiesWithoutUndo();

        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainScene.unity");
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
    }

    private static void CreateWall(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static Text CreateText(Transform parent, string name, string value,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition,
        Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(anchorMin.x, anchorMax.y);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        return text;
    }

    private static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
