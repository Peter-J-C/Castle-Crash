#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class CastleCrashSceneBuilder
{
    [MenuItem("Castle Crash/Create Demo Tabletop Scene")]
    public static void CreateScene()
    {
        if (!EditorUtility.DisplayDialog("Create Castle Crash Scene",
            "This creates a new scene with a table, catapult, castle, projectiles and basic UI. Continue?",
            "Create", "Cancel")) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "CastleCrash";

        Material wood = Mat("Wood", new Color(0.30f, 0.16f, 0.08f));
        Material darkWood = Mat("DarkWood", new Color(0.16f, 0.08f, 0.035f));
        Material stone = Mat("CastleStone", new Color(0.58f, 0.57f, 0.52f));
        Material red = Mat("ProjectileRed", new Color(0.65f, 0.12f, 0.08f));
        Material green = Mat("ButtonGreen", new Color(0.12f, 0.55f, 0.2f));

        GameObject table = Cube("Tabletop", new Vector3(0, 0.8f, 0), new Vector3(1.8f, 0.12f, 1.2f), wood);
        Cube("TableLeg1", new Vector3(-0.75f, 0.38f, -0.45f), new Vector3(0.12f, 0.76f, 0.12f), darkWood);
        Cube("TableLeg2", new Vector3(0.75f, 0.38f, -0.45f), new Vector3(0.12f, 0.76f, 0.12f), darkWood);
        Cube("TableLeg3", new Vector3(-0.75f, 0.38f, 0.45f), new Vector3(0.12f, 0.76f, 0.12f), darkWood);
        Cube("TableLeg4", new Vector3(0.75f, 0.38f, 0.45f), new Vector3(0.12f, 0.76f, 0.12f), darkWood);

        GameObject catapult = new GameObject("Catapult");
        catapult.transform.position = new Vector3(-0.55f, 0.91f, 0);
        CubeChild("CatapultBase", catapult.transform, new Vector3(0, 0.06f, 0), new Vector3(0.38f, 0.12f, 0.28f), darkWood);
        GameObject arm = CubeChild("CatapultArm", catapult.transform, new Vector3(0, 0.22f, 0), new Vector3(0.08f, 0.42f, 0.08f), wood);
        GameObject socket = new GameObject("ProjectileSocket");
        socket.transform.SetParent(catapult.transform);
        socket.transform.localPosition = new Vector3(0, 0.43f, 0.12f);
        GameObject catapultVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        catapultVisual.name = "CatapultFireTrigger";
        catapultVisual.transform.SetParent(catapult.transform);
        catapultVisual.transform.localPosition = new Vector3(0, 0.08f, -0.22f);
        catapultVisual.transform.localScale = new Vector3(0.12f, 0.04f, 0.12f);
        catapultVisual.GetComponent<Renderer>().sharedMaterial = green;
        catapultVisual.AddComponent<ResetButton>();
        CatapultController cc = catapult.AddComponent<CatapultController>();
        SetPrivate(cc, "arm", arm.transform);
        SetPrivate(cc, "projectileSocket", socket.transform);

        GameObject castle = new GameObject("Castle");
        float[] xs = { 0.30f, 0.52f, 0.74f };
        int index = 0;
        foreach (float x in xs)
        {
            GameObject block = Cube("CastleBlock_" + index++, new Vector3(x, 0.99f, -0.12f), new Vector3(0.18f, 0.25f, 0.18f), stone);
            block.transform.SetParent(castle.transform);
            block.AddComponent<Rigidbody>();
            block.AddComponent<CastleBlock>();
        }
        for (int row = 0; row < 2; row++)
        {
            GameObject block = Cube("CastleWall_" + index++, new Vector3(0.52f, 1.11f + row * 0.20f, 0.10f), new Vector3(0.62f, 0.16f, 0.16f), stone);
            block.transform.SetParent(castle.transform);
            block.AddComponent<Rigidbody>();
            block.AddComponent<CastleBlock>();
        }
        GameObject tower1 = Cube("CastleTower_Left", new Vector3(0.22f, 1.13f, 0.12f), new Vector3(0.18f, 0.5f, 0.18f), stone);
        tower1.transform.SetParent(castle.transform); tower1.AddComponent<Rigidbody>(); tower1.AddComponent<CastleBlock>();
        GameObject tower2 = Cube("CastleTower_Right", new Vector3(0.82f, 1.13f, 0.12f), new Vector3(0.18f, 0.5f, 0.18f), stone);
        tower2.transform.SetParent(castle.transform); tower2.AddComponent<Rigidbody>(); tower2.AddComponent<CastleBlock>();

        GameObject basket = new GameObject("AmmunitionBasket");
        basket.transform.position = new Vector3(-0.55f, 0.91f, 0.42f);
        for (int i = 0; i < 3; i++)
        {
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Projectile_" + (i + 1);
            ball.transform.position = basket.transform.position + new Vector3((i - 1) * 0.13f, 0.10f, 0);
            ball.transform.localScale = Vector3.one * 0.09f;
            ball.GetComponent<Renderer>().sharedMaterial = red;
            Rigidbody rb = ball.AddComponent<Rigidbody>();
            rb.mass = 0.25f;
            rb.isKinematic = true;
            ball.AddComponent<Projectile>();
        }

        GameObject gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        GameObject reset = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        reset.name = "ResetButton";
        reset.transform.position = new Vector3(0.78f, 0.91f, 0.43f);
        reset.transform.localScale = new Vector3(0.13f, 0.035f, 0.13f);
        reset.GetComponent<Renderer>().sharedMaterial = green;
        reset.AddComponent<ResetButton>();

        GameObject canvasObject = new GameObject("GameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasObject.transform.position = new Vector3(0.35f, 1.42f, 0.42f);
        canvasObject.transform.rotation = Quaternion.Euler(55, 0, 0);
        canvasObject.transform.localScale = Vector3.one * 0.0015f;
        RectTransform rt = canvasObject.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(700, 250);
        TMP_Text score = Text(canvasObject.transform, "ScoreText", "SCORE: 0", new Vector2(0, 65));
        TMP_Text ammo = Text(canvasObject.transform, "AmmoText", "AMMO: 3", new Vector2(0, 0));
        TMP_Text message = Text(canvasObject.transform, "MessageText", "Knock down the castle!", new Vector2(0, -65));
        SetPrivate(gm.GetComponent<GameManager>(), "scoreText", score);
        SetPrivate(gm.GetComponent<GameManager>(), "ammoText", ammo);
        SetPrivate(gm.GetComponent<GameManager>(), "messageText", message);

        GameObject floor = Cube("Floor", new Vector3(0, -0.08f, 0), new Vector3(10, 0.1f, 10), Mat("Floor", new Color(0.20f,0.22f,0.24f)));
        floor.isStatic = true;

        string path = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, path + "/CastleCrash.unity");
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Scene Created", "Created Assets/Scenes/CastleCrash.unity. Add an XR Origin (VR) before testing in the headset.", "OK");
    }

    static Material Mat(string name, Color color)
    {
        Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.name = name; m.color = color;
        return m;
    }

    static GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject CubeChild(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = Cube(name, parent.position + localPos, scale, mat);
        go.transform.SetParent(parent); go.transform.localPosition = localPos;
        return go;
    }

    static TMP_Text Text(Transform parent, string name, string value, Vector2 pos)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(650, 65);
        TMP_Text text = go.GetComponent<TMP_Text>();
        text.text = value; text.fontSize = 42; text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        return text;
    }

    static void SetPrivate(object target, string field, object value)
    {
        var f = target.GetType().GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (f != null) f.SetValue(target, value);
    }
}
#endif
