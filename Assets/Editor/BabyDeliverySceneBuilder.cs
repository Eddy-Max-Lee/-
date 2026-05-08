using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

// Tools → Baby Delivery Corp → Build MVP Scene
// Generates the complete BabyDeliveryCorp_MVP scene from scratch using only primitives.
public static class BabyDeliverySceneBuilder
{
    [MenuItem("Tools/Baby Delivery Corp/Build MVP Scene")]
    static void BuildScene()
    {
        bool ok = EditorUtility.DisplayDialog(
            "Build MVP Scene",
            "This will create a new scene at Assets/BabyDeliveryCorp_MVP.unity\nand overwrite any existing version. Continue?",
            "Build", "Cancel");
        if (!ok) return;

        // ── New scene ────────────────────────────────────────────────────────
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ── Lighting ─────────────────────────────────────────────────────────
        var dirLightGO = new GameObject("Directional Light");
        var dirLight   = dirLightGO.AddComponent<Light>();
        dirLight.type      = LightType.Directional;
        dirLight.intensity = 1.2f;
        dirLight.color     = new Color(1f, 0.95f, 0.85f);
        dirLightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // ── Factory floor (y = -0.05 to avoid Z-fighting with wall bases) ────────
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "FactoryFloor";
        floor.transform.position   = new Vector3(0f, -0.05f, 5f);
        floor.transform.localScale = new Vector3(7f, 1f, 7f);
        SetColor(floor, new Color(0.48f, 0.48f, 0.48f));

        // ── Boundary walls: bottom at y=0.25 so no Z-fight with floor ─────────
        MakeWall("WallNorth", new Vector3(0,   3.25f,  35f), new Vector3(71f, 6.5f, 1f), new Color(0.35f,0.35f,0.35f));
        MakeWall("WallSouth", new Vector3(0,   3.25f, -26f), new Vector3(71f, 6.5f, 1f), new Color(0.35f,0.35f,0.35f));
        MakeWall("WallEast",  new Vector3(35f, 3.25f,   5f), new Vector3(1f,  6.5f, 62f), new Color(0.35f,0.35f,0.35f));
        MakeWall("WallWest",  new Vector3(-35f,3.25f,   5f), new Vector3(1f,  6.5f, 62f), new Color(0.35f,0.35f,0.35f));

        // Ceiling to block skybox bleed
        MakeWall("Ceiling", new Vector3(0f, 6.5f, 5f), new Vector3(71f, 0.3f, 62f), new Color(0.28f, 0.28f, 0.28f));

        // ── Player ────────────────────────────────────────────────────────────
        var player = new GameObject("Pip Crookwing");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, -15f);

        var cc    = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.radius = 0.3f;
        var playerCtrl = player.AddComponent<PlayerController>();

        // Camera child
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(player.transform);
        camGO.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        var cam = camGO.AddComponent<Camera>();
        cam.nearClipPlane  = 0.1f;
        cam.farClipPlane   = 300f;
        cam.clearFlags     = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.1f);
        camGO.AddComponent<AudioListener>();
        playerCtrl.cameraTransform = camGO.transform;

        // Beak visual (yellow capsule below camera)
        var beakVis = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        beakVis.name = "BeakVisual";
        beakVis.transform.SetParent(camGO.transform);
        beakVis.transform.localPosition = new Vector3(0f, -0.22f, 0.65f);
        beakVis.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        beakVis.transform.localScale    = new Vector3(0.07f, 0.5f, 0.07f);
        SetColor(beakVis, new Color(1f, 0.85f, 0.2f));
        Object.DestroyImmediate(beakVis.GetComponent<Collider>());

        // Beak solid collider (pushes Rigidbody objects)
        var beakColGO = new GameObject("BeakCollider");
        beakColGO.transform.SetParent(camGO.transform);
        beakColGO.transform.localPosition = new Vector3(0f, -0.22f, 0.95f);
        var beakBox  = beakColGO.AddComponent<BoxCollider>();
        beakBox.size = new Vector3(0.22f, 0.18f, 1.2f);
        // BeakInteractor (E-tap IInteractable) + BeakGrabber (LMB/E-hold physics seize)
        var beakInteractor = camGO.AddComponent<BeakInteractor>();
        beakInteractor.cam = cam;
        camGO.AddComponent<BeakGrabber>();

        // ── Cart ──────────────────────────────────────────────────────────────
        var cart = new GameObject("Cart");
        // y=0.025: CartFloor half-height 0.075 puts its bottom at y=-0.05 (floor level).
        // FreezePositionY prevents the cart from sinking into the floor after Play.
        cart.transform.position = new Vector3(0f, 0.025f, -12f);

        var cartRb            = cart.AddComponent<Rigidbody>();
        cartRb.mass           = 3f;
        cartRb.drag           = 1.2f;
        cartRb.angularDrag    = 8f;
        cartRb.constraints    = RigidbodyConstraints.FreezeRotationX
                              | RigidbodyConstraints.FreezeRotationY
                              | RigidbodyConstraints.FreezeRotationZ
                              | RigidbodyConstraints.FreezePositionY;

        var cartPhysMat       = new PhysicMaterial("CartLowFriction");
        cartPhysMat.dynamicFriction = 0.05f;
        cartPhysMat.staticFriction  = 0.05f;
        cartPhysMat.bounciness      = 0.1f;

        var cartBodyCol       = cart.AddComponent<BoxCollider>();
        cartBodyCol.size      = new Vector3(1.5f, 0.15f, 0.8f); // bottom floor of cart
        cartBodyCol.center    = new Vector3(0f, 0f, 0f);
        cartBodyCol.sharedMaterial = cartPhysMat;
        cart.AddComponent<CartController>();

        var owDestroyer = cart.AddComponent<OverweightDestroyer>();

        // Cart visual body (no extra collider)
        MakeDecorCube(cart.transform, "CartFloor",    Vector3.zero,             new Vector3(1.5f, 0.15f, 0.8f), new Color(0.6f, 0.4f, 0.2f));
        // Solid walls — taller (0.8 m) so organs can't bounce out; low-friction material to damp
        // Bottom at y=0.075 (top of CartFloor collider); top at y=0.875
        MakePhysCube(cart.transform, "CartSideFront", new Vector3(0f,0.475f,0.4f),   new Vector3(1.5f, 0.8f, 0.06f), new Color(0.5f, 0.3f, 0.1f), cartPhysMat);
        MakePhysCube(cart.transform, "CartSideBack",  new Vector3(0f,0.475f,-0.4f),  new Vector3(1.5f, 0.8f, 0.06f), new Color(0.5f, 0.3f, 0.1f), cartPhysMat);
        MakePhysCube(cart.transform, "CartSideLeft",  new Vector3(-0.75f,0.475f,0f), new Vector3(0.06f,0.8f, 0.8f), new Color(0.5f, 0.3f, 0.1f), cartPhysMat);
        MakePhysCube(cart.transform, "CartSideRight", new Vector3( 0.75f,0.475f,0f), new Vector3(0.06f,0.8f, 0.8f), new Color(0.5f, 0.3f, 0.1f), cartPhysMat);

        // Cart Container trigger – detects components inside
        var containerGO = new GameObject("CartContainer");
        containerGO.transform.SetParent(cart.transform);
        containerGO.transform.localPosition = new Vector3(0f, 0.48f, 0f);
        var containerCol  = containerGO.AddComponent<BoxCollider>();
        containerCol.size = new Vector3(1.38f, 0.8f, 0.68f);
        containerCol.isTrigger = true;
        var cartContainer = containerGO.AddComponent<CartContainer>();
        owDestroyer.cartContainer = cartContainer;

        // Wheels (4 decorative cylinders, no collider, axis along cart X)
        string[] wNames  = { "WheelFL", "WheelFR", "WheelBL", "WheelBR" };
        // y=0.075 → wheel radius 0.15 puts wheel bottom at local y=-0.075 = scene floor level
        Vector3[] wPoses = {
            new Vector3(-0.68f, 0.075f,  0.32f),
            new Vector3( 0.68f, 0.075f,  0.32f),
            new Vector3(-0.68f, 0.075f, -0.32f),
            new Vector3( 0.68f, 0.075f, -0.32f),
        };
        for (int wi = 0; wi < 4; wi++)
        {
            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = wNames[wi];
            wheel.transform.SetParent(cart.transform);
            wheel.transform.localPosition = wPoses[wi];
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale    = new Vector3(0.3f, 0.08f, 0.3f);
            Object.DestroyImmediate(wheel.GetComponent<Collider>());
            SetColor(wheel, new Color(0.1f, 0.1f, 0.1f));
        }

        // Handle uprights
        MakeDecorCube(cart.transform, "HandleUpL", new Vector3(-0.55f, 0.55f, -0.42f),
                      new Vector3(0.05f, 0.85f, 0.05f), new Color(0.75f, 0.55f, 0.2f));
        MakeDecorCube(cart.transform, "HandleUpR", new Vector3( 0.55f, 0.55f, -0.42f),
                      new Vector3(0.05f, 0.85f, 0.05f), new Color(0.75f, 0.55f, 0.2f));

        // Handle bar (horizontal capsule, decorative)
        var handleBar = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        handleBar.name = "HandleBar";
        handleBar.transform.SetParent(cart.transform);
        handleBar.transform.localPosition = new Vector3(0f, 0.92f, -0.46f);
        handleBar.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        handleBar.transform.localScale    = new Vector3(0.06f, 0.52f, 0.06f);
        Object.DestroyImmediate(handleBar.GetComponent<Collider>());
        SetColor(handleBar, new Color(0.75f, 0.55f, 0.2f));

        // Back grab zone — thin solid slab at handle height, behind the back wall.
        // BeakGrabber SphereCast (from eye y≈1.55) hits this when player faces the cart rear.
        // Does NOT cover the top opening, so organs can fall in freely.
        var grabZoneGO = new GameObject("CartGrabZone");
        grabZoneGO.transform.SetParent(cart.transform);
        grabZoneGO.transform.localPosition = new Vector3(0f, 0.85f, -0.42f);
        var grabZoneCol = grabZoneGO.AddComponent<BoxCollider>();
        grabZoneCol.size = new Vector3(1.5f, 1.6f, 0.25f);

        // ── Departments ───────────────────────────────────────────────────────
        // BrainDepartment  (yellow, left-mid)
        MakeDepartment("BrainDepartment",  new Vector3(-14f,0f, 5f), new Color(1f,0.85f,0f),  ComponentType.Brain);
        // HeartDepartment  (red, left-back)
        MakeDepartment("HeartDepartment",  new Vector3(-10f,0f,12f), new Color(0.9f,0.15f,0.15f), ComponentType.Heart);
        // GoldenBrainStation (orange, far-left) – special high-cost brain
        MakeGoldenBrainStation(new Vector3(-18f, 0f, 5f));
        // LimbDepartment   (green, right-mid)
        MakeDepartment("LimbDepartment",   new Vector3( 14f,0f, 5f), new Color(0.3f,0.8f,0.3f), ComponentType.Limb);
        // SkinDepartment   (cyan, centre-back)
        MakeDepartment("SkinDepartment",   new Vector3(  0f,0f,20f), new Color(0.4f,0.85f,0.9f), ComponentType.Skin);

        // ── Order Board ───────────────────────────────────────────────────────
        var orderBoard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        orderBoard.name = "OrderBoard";
        orderBoard.transform.position   = new Vector3(0f, 1.5f, -22f);
        orderBoard.transform.localScale = new Vector3(3f, 2.5f, 0.3f);
        SetColor(orderBoard, new Color(0.3f, 0.2f, 0.08f));

        // Pin board decal
        MakeDecorCube(orderBoard.transform, "PinBoard", new Vector3(0f, 0f, -0.55f),
                      new Vector3(0.85f, 0.7f, 0.05f), new Color(0.9f, 0.85f, 0.65f));

        // Order board trigger – world-space object (NOT child of scaled board)
        // Board is at z=-22; trigger sits at z=-19 so player walks into it naturally
        var obTrigGO = new GameObject("OrderBoardTrigger");
        obTrigGO.transform.position = new Vector3(0f, 1.5f, -19f);
        var obTrigCol  = obTrigGO.AddComponent<BoxCollider>();
        obTrigCol.size = new Vector3(4f, 3f, 5f);
        obTrigCol.isTrigger = true;
        obTrigGO.AddComponent<OrderBoardTrigger>();

        // ── Soul Input Gate ───────────────────────────────────────────────────
        var soulGate = new GameObject("SoulInputGate");
        soulGate.transform.position = new Vector3(0f, 2f, 28f);

        var soulTrig  = soulGate.AddComponent<BoxCollider>();
        soulTrig.size = new Vector3(6f, 4f, 3f);
        soulTrig.isTrigger = true;

        var evalSys = soulGate.AddComponent<EvaluationSystem>();
        evalSys.cartContainer = cartContainer;

        // Gate visuals
        MakeDecorCube(soulGate.transform, "LeftPillar",  new Vector3(-3f, 0f,0f), new Vector3(0.5f,4f,0.5f), new Color(0.8f,0.6f,0.2f));
        MakeDecorCube(soulGate.transform, "RightPillar", new Vector3( 3f, 0f,0f), new Vector3(0.5f,4f,0.5f), new Color(0.8f,0.6f,0.2f));
        MakeDecorCube(soulGate.transform, "TopBar",      new Vector3(0f, 2.1f,0f), new Vector3(6.5f,0.45f,0.5f), new Color(0.8f,0.6f,0.2f));

        // Glowing sign
        MakeDecorCube(soulGate.transform, "GateSign", new Vector3(0f,2.8f,0f),
                      new Vector3(2f,0.5f,0.1f), new Color(1f,0.95f,0.5f));

        // ── Game Manager (singleton hub) ──────────────────────────────────────
        var gmGO = new GameObject("GameManager");
        var gm   = gmGO.AddComponent<GameManager>();
        gm.CartContainer = cartContainer;
        gmGO.AddComponent<OrderManager>();
        gmGO.AddComponent<BudgetSystem>();
        gmGO.AddComponent<ComponentSpawner>();
        gmGO.AddComponent<ProcessingMiniGame>();
        gmGO.AddComponent<EffectEventTrigger>();

        // ── Audio Manager ─────────────────────────────────────────────────────
        var audioGO = new GameObject("AudioManager");
        audioGO.transform.SetParent(gmGO.transform);
        audioGO.AddComponent<AudioSource>();

        // ── UI Canvas ─────────────────────────────────────────────────────────
        var canvasGO     = new GameObject("UI Canvas");
        var canvas       = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler       = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode          = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution  = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight   = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        var uiMgr = canvasGO.AddComponent<UIManager>();

        // Background panel (top-left info block)
        var infoPanelGO = MakeUIPanel(canvasGO.transform, "InfoPanel",
            new Vector2(10f, -10f), new Vector2(340f, 420f),
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Color(0f, 0f, 0f, 0.55f));

        uiMgr.orderText        = MakeUIText(infoPanelGO.transform, "OrderText",
            "Order: –", new Vector2(10f,-10f), new Vector2(320f, 110f));
        uiMgr.budgetText       = MakeUIText(infoPanelGO.transform, "BudgetText",
            "Budget: –", new Vector2(10f,-130f), new Vector2(320f, 36f));
        uiMgr.cartContentsText = MakeUIText(infoPanelGO.transform, "CartText",
            "Cart: (empty)", new Vector2(10f,-175f), new Vector2(320f, 200f));
        uiMgr.stateText        = MakeUIText(infoPanelGO.transform, "StateText",
            "[WaitingOrder]", new Vector2(10f,-385f), new Vector2(320f, 30f));
        if (uiMgr.stateText) uiMgr.stateText.color = new Color(0.7f, 0.7f, 0.7f);

        // Warning / result text (centre top)
        uiMgr.warningText = MakeUICentreText(canvasGO.transform, "WarningText",
            "Go to Order Board → [E]", new Vector2(0f, 120f), new Vector2(900f, 60f), 26);
        if (uiMgr.warningText) uiMgr.warningText.color = Color.white;

        // Hint text (centre bottom)
        uiMgr.hintText = MakeUICentreText(canvasGO.transform, "HintText",
            "", new Vector2(0f, -220f), new Vector2(600f, 40f), 18);
        if (uiMgr.hintText) uiMgr.hintText.color = new Color(1f, 0.92f, 0.3f);

        // Mini-game text (centre, just above slider)
        uiMgr.miniGameText = MakeUICentreText(canvasGO.transform, "MiniGameText",
            "", new Vector2(0f, 60f), new Vector2(600f, 44f), 22);

        // Mini-game slider
        uiMgr.miniGameSlider = MakeMiniGameSlider(canvasGO.transform, new Vector2(0f, 20f), new Vector2(480f, 28f));
        uiMgr.miniGameSlider.gameObject.SetActive(false);

        // Crosshair (+)
        var chGO   = new GameObject("Crosshair");
        chGO.transform.SetParent(canvasGO.transform, false);
        var chRect = chGO.AddComponent<RectTransform>();
        chRect.anchorMin       = new Vector2(0.5f, 0.5f);
        chRect.anchorMax       = new Vector2(0.5f, 0.5f);
        chRect.anchoredPosition= Vector2.zero;
        chRect.sizeDelta       = new Vector2(24f, 24f);
        var chText             = chGO.AddComponent<Text>();
        chText.text            = "+";
        chText.fontSize        = 28;
        chText.color           = Color.white;
        chText.alignment       = TextAnchor.MiddleCenter;
        chText.font            = GetDefaultFont();

        // ── Save scene ────────────────────────────────────────────────────────
        const string scenePath = "Assets/BabyDeliveryCorp_MVP.unity";
        EditorSceneManager.SaveScene(scene, scenePath);

        Debug.Log("[SceneBuilder] BabyDeliveryCorp_MVP scene built and saved to " + scenePath);
        EditorUtility.DisplayDialog("Done!",
            "Scene saved to:\n" + scenePath +
            "\n\nPress Play to test.\nWalk to Order Board → [E] to begin.",
            "Let's go!");
    }

    // ── Department factory ────────────────────────────────────────────────────
    static void MakeDepartment(string name, Vector3 pos, Color color, ComponentType type)
    {
        var dept = new GameObject(name);
        dept.transform.position = pos;

        // Coloured floor tile
        var tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
        tile.name = "DeptFloor";
        tile.transform.SetParent(dept.transform);
        tile.transform.localPosition = Vector3.zero;
        tile.transform.localScale    = new Vector3(0.6f, 1f, 0.6f);
        SetColor(tile, color * 0.45f);

        // Spawn point — organ drops from here; no table so it falls into cart below
        var spawnGO = new GameObject("SpawnPoint");
        spawnGO.transform.SetParent(dept.transform);
        spawnGO.transform.localPosition = new Vector3(0f, 1.0f, 0f);

        // Trigger zone
        var trigGO = new GameObject("DeptTrigger");
        trigGO.transform.SetParent(dept.transform);
        trigGO.transform.localPosition = Vector3.zero;
        var trigCol  = trigGO.AddComponent<BoxCollider>();
        trigCol.size = new Vector3(5f, 3f, 5f);
        trigCol.isTrigger = true;

        var dt = trigGO.AddComponent<DepartmentTrigger>();
        dt.componentType = type;
        dt.spawnPoint    = spawnGO.transform;
        trigGO.AddComponent<AudioEventTrigger>();

        // Label sign
        MakeDecorCube(dept.transform, "DeptSign", new Vector3(0f, 2f, -0.7f),
                      new Vector3(1.8f, 0.4f, 0.06f), color);
    }

    static void MakeGoldenBrainStation(Vector3 pos)
    {
        var dept = new GameObject("GoldenBrainStation");
        dept.transform.position = pos;

        var tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
        tile.name = "DeptFloor";
        tile.transform.SetParent(dept.transform);
        tile.transform.localPosition = Vector3.zero;
        tile.transform.localScale    = new Vector3(0.5f, 1f, 0.5f);
        SetColor(tile, new Color(0.7f, 0.6f, 0f));

        var spawnGO = new GameObject("SpawnPoint");
        spawnGO.transform.SetParent(dept.transform);
        spawnGO.transform.localPosition = new Vector3(0f, 1.0f, 0f);

        var trigGO = new GameObject("GoldenBrainTrigger");
        trigGO.transform.SetParent(dept.transform);
        trigGO.transform.localPosition = Vector3.zero;
        var trigCol  = trigGO.AddComponent<BoxCollider>();
        trigCol.size = new Vector3(5f, 3f, 5f);
        trigCol.isTrigger = true;

        var dt = trigGO.AddComponent<DepartmentTrigger>();
        // Override data at Start via public field — we do it via a custom sub-script instead:
        // For simplicity we use a standard DepartmentTrigger (Brain type) and rely on
        // the golden brain being unlocked via a future upgrade station.
        // In MVP just duplicate Brain station so player can grab cheap brain.
        dt.componentType = ComponentType.Brain;
        dt.spawnPoint    = spawnGO.transform;
        trigGO.AddComponent<AudioEventTrigger>();

        MakeDecorCube(dept.transform, "GoldSign", new Vector3(0f, 2f, -0.6f),
                      new Vector3(1.6f, 0.4f, 0.06f), new Color(1f, 0.85f, 0f));
    }

    // ── UI helpers ────────────────────────────────────────────────────────────
    static GameObject MakeUIPanel(Transform parent, string name, Vector2 pos, Vector2 size,
                                  Vector2 anchorMin, Vector2 anchorMax, Color bgColor)
    {
        var go   = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.pivot           = new Vector2(anchorMin.x, anchorMax.y); // top-left pivot matches anchor
        rect.anchorMin       = anchorMin;
        rect.anchorMax       = anchorMax;
        rect.anchoredPosition= pos;
        rect.sizeDelta       = size;
        var img  = go.AddComponent<Image>();
        img.color = bgColor;
        return go;
    }

    static Text MakeUIText(Transform parent, string name, string defaultText,
                           Vector2 pos, Vector2 size)
    {
        var go   = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.pivot           = new Vector2(0f, 1f); // top-left pivot
        rect.anchorMin       = new Vector2(0f, 1f);
        rect.anchorMax       = new Vector2(0f, 1f);
        rect.anchoredPosition= pos;
        rect.sizeDelta       = size;
        var txt  = go.AddComponent<Text>();
        txt.text      = defaultText;
        txt.font      = GetDefaultFont();
        txt.fontSize  = 15;
        txt.color     = Color.white;
        txt.alignment = TextAnchor.UpperLeft;
        return txt;
    }

    static Text MakeUICentreText(Transform parent, string name, string defaultText,
                                 Vector2 pos, Vector2 size, int fontSize)
    {
        var go   = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin       = new Vector2(0.5f, 0.5f);
        rect.anchorMax       = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition= pos;
        rect.sizeDelta       = size;
        var txt  = go.AddComponent<Text>();
        txt.text      = defaultText;
        txt.font      = GetDefaultFont();
        txt.fontSize  = fontSize;
        txt.color     = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        return txt;
    }

    static Slider MakeMiniGameSlider(Transform parent, Vector2 pos, Vector2 size)
    {
        // Container
        var sliderGO = new GameObject("MiniGameSlider");
        sliderGO.transform.SetParent(parent, false);
        var sliderRect            = sliderGO.AddComponent<RectTransform>();
        sliderRect.anchorMin      = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax      = new Vector2(0.5f, 0.5f);
        sliderRect.anchoredPosition = pos;
        sliderRect.sizeDelta      = size;
        var slider                = sliderGO.AddComponent<Slider>();
        slider.minValue           = 0f;
        slider.maxValue           = 1f;
        slider.value              = 0f;
        slider.wholeNumbers       = false;

        // Background image
        var bgGO  = new GameObject("Background");
        bgGO.transform.SetParent(sliderGO.transform, false);
        var bgRect = bgGO.AddComponent<RectTransform>();
        bgRect.anchorMin  = Vector2.zero;
        bgRect.anchorMax  = Vector2.one;
        bgRect.sizeDelta  = Vector2.zero;
        var bgImg = bgGO.AddComponent<Image>();
        bgImg.color = new Color(0.15f, 0.15f, 0.15f, 0.85f);
        slider.targetGraphic = bgImg;

        // Fill area
        var fillAreaGO   = new GameObject("Fill Area");
        fillAreaGO.transform.SetParent(sliderGO.transform, false);
        var fillAreaRect  = fillAreaGO.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = new Vector2(-2f, -2f);

        var fillGO   = new GameObject("Fill");
        fillGO.transform.SetParent(fillAreaGO.transform, false);
        var fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0f, 1f); // width controlled by slider
        fillRect.sizeDelta = Vector2.zero;
        var fillImg  = fillGO.AddComponent<Image>();
        fillImg.color = new Color(0.2f, 0.85f, 0.2f);
        slider.fillRect = fillRect;
        // handleRect left unset (null) – no knob needed for this progress bar

        return slider;
    }

    // ── Primitive helpers ─────────────────────────────────────────────────────
    static void MakeWall(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); // keep collider!
        go.name = name;
        go.transform.position   = pos;
        go.transform.localScale = scale;
        SetColor(go, color);
    }

    // Decorative cube: no extra BoxCollider needed (removes the auto one)
    static GameObject MakeDecorCube(Transform parent, string name, Vector3 localPos,
                                    Vector3 localScale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = localPos;
        go.transform.localScale    = localScale;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        SetColor(go, color);
        return go;
    }

    // Physical cube: keeps BoxCollider so it can contain rigidbodies or be grabbed
    static GameObject MakePhysCube(Transform parent, string name, Vector3 localPos,
                                   Vector3 localScale, Color color, PhysicMaterial mat = null)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = localPos;
        go.transform.localScale    = localScale;
        if (mat != null) go.GetComponent<Collider>().sharedMaterial = mat;
        SetColor(go, color);
        return go;
    }

    static void SetColor(GameObject go, Color color)
    {
        var rend = go.GetComponent<Renderer>();
        if (rend == null) return;
        // Create instance so we don't tint the shared default material
        var mat = new Material(rend.sharedMaterial) { color = color };
        rend.sharedMaterial = mat;
    }

    static Font GetDefaultFont()
    {
        // Unity 2022 built-in font name
        var f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return f;
    }
}
