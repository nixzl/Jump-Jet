using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AwickaaaSceneSetup
{
    private const string PlatformSheetPath = "Assets/Sprites/Platfrom (1).png";
    private const string StarterPlatformPath = "Assets/Sprites/Platfrom.png";
    private const string StarterPlatformPrefabPath = "Assets/Sprites/Plaform.prefab";
    private const string PlayerPrefabPath = "Assets/Sprites/astro_0.prefab";
    private const string ObstacleSpritePath = "Assets/Sprites/Obstacle_Placeholder.png";
    private const string BackgroundSpritePath = "Assets/Sprites/Test Envi.png";
    private const string GameOverBgPath = "Assets/Sprites/CG16.png";
    private const string BangersFontPath = "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset";
    private const string FallbackFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    private const string PrefabsDir = "Assets/Prefabs";
    private const string NormalPrefabPath = "Assets/Prefabs/Platform_Normal.prefab";
    private const string WaterPrefabPath = "Assets/Prefabs/Platform_WaterBoost.prefab";
    private const string FragilePrefabPath = "Assets/Prefabs/Platform_FragileRock.prefab";
    private const string ObstaclePrefabPath = "Assets/Prefabs/Obstacle_Placeholder.prefab";

    private const string MainMenuScenePath = "Assets/Scenes/Main Menu.unity";
    private const string MainScenePath = "Assets/Scenes/Main.unity";
    private const string GameOverScenePath = "Assets/Scenes/GameOver.unity";

    [MenuItem("Tools/Awickaaa/Rebuild Endless Setup")]
    public static void RunSetup()
    {
        Debug.Log("[AwickaaaSetup] Starting project setup...");

        if (!Directory.Exists(PrefabsDir))
        {
            Directory.CreateDirectory(PrefabsDir);
        }

        // 1. Configure Obstacle_Placeholder.png importer as a single Sprite
        ConfigureObstacleSpriteImporter();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        // 2. Load fonts & sprites
        TMP_FontAsset mainFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BangersFontPath);
        if (mainFont == null)
        {
            mainFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackFontPath);
            Debug.LogWarning("[AwickaaaSetup] Bangers SDF not found, falling back to LiberationSans SDF.");
        }

        Sprite[] sheetSprites = AssetDatabase.LoadAllAssetsAtPath(PlatformSheetPath).OfType<Sprite>().ToArray();
        Sprite waterSprite = sheetSprites.FirstOrDefault(s => s.name == "Platfrom (1)_0");
        Sprite rockSprite = sheetSprites.FirstOrDefault(s => s.name == "Platfrom (1)_1");
        Sprite grassSprite = sheetSprites.FirstOrDefault(s => s.name == "Platfrom (1)_3");
        Sprite starterPlatSprite = AssetDatabase.LoadAllAssetsAtPath(StarterPlatformPath).OfType<Sprite>().FirstOrDefault();
        Sprite obstacleSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ObstacleSpritePath);
        Sprite bgSprite = AssetDatabase.LoadAllAssetsAtPath(BackgroundSpritePath).OfType<Sprite>().FirstOrDefault();
        Sprite gameOverBgSprite = AssetDatabase.LoadAllAssetsAtPath(GameOverBgPath).OfType<Sprite>().FirstOrDefault();

        if (waterSprite == null || rockSprite == null || grassSprite == null)
        {
            Debug.LogError($"[AwickaaaSetup] Missing sprite(s) in {PlatformSheetPath}. Found: {string.Join(", ", sheetSprites.Select(s => s.name))}");
            throw new System.Exception("Missing platform sheet sub-sprites");
        }
        if (obstacleSprite == null)
        {
            throw new System.Exception($"Missing obstacle sprite at {ObstacleSpritePath}");
        }

        LogSpriteInfo("Water", waterSprite);
        LogSpriteInfo("Rock", rockSprite);
        LogSpriteInfo("GrassAmethyst", grassSprite);
        LogSpriteInfo("StarterGrass", starterPlatSprite);
        LogSpriteInfo("Obstacle", obstacleSprite);

        // 3. Update player & starter platform prefabs
        UpdatePlayerPrefab();
        UpdateStarterPlatformPrefab(starterPlatSprite);

        // 4. Create endless platform & obstacle prefabs
        GameObject normalPrefab = CreatePlatformPrefab(
            NormalPrefabPath,
            "Platform_Normal",
            grassSprite,
            new Vector3(0.095f, 0.095f, 1f),
            new Vector2(-9.4f, 2.05f),
            new Vector2(9.2f, 2.05f),
            PlatformType.Normal,
            11f,
            true
        );

        GameObject waterPrefab = CreatePlatformPrefab(
            WaterPrefabPath,
            "Platform_WaterBoost",
            waterSprite,
            new Vector3(0.095f, 0.095f, 1f),
            new Vector2(-8.5f, 0.55f),
            new Vector2(8.5f, 0.55f),
            PlatformType.WaterBoost,
            18.5f,
            true
        );

        GameObject fragilePrefab = CreatePlatformPrefab(
            FragilePrefabPath,
            "Platform_FragileRock",
            rockSprite,
            new Vector3(0.115f, 0.115f, 1f),
            new Vector2(-6.3f, 2.90f),
            new Vector2(6.3f, 2.90f),
            PlatformType.Fragile,
            11f,
            true
        );

        GameObject obstaclePrefab = CreateObstaclePrefab(ObstaclePrefabPath, obstacleSprite);

        // 5. Rebuild scenes cleanly
        UpdateMainScene(mainFont, normalPrefab, waterPrefab, fragilePrefab, obstaclePrefab, bgSprite);
        UpdateMainMenuScene(mainFont, bgSprite);
        UpdateGameOverScene(mainFont, gameOverBgSprite);

        // 6. Save all assets & ensure build settings order is correct
        EnsureBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("[AwickaaaSetup] Setup complete!");
    }

    private static void ConfigureObstacleSpriteImporter()
    {
        TextureImporter importer = AssetImporter.GetAtPath(ObstacleSpritePath) as TextureImporter;
        if (importer == null)
        {
            AssetDatabase.ImportAsset(ObstacleSpritePath, ImportAssetOptions.ForceSynchronousImport);
            importer = AssetImporter.GetAtPath(ObstacleSpritePath) as TextureImporter;
        }
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100f;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 512;
        importer.SaveAndReimport();
    }

    private static void LogSpriteInfo(string label, Sprite s)
    {
        if (s == null) return;
        Debug.Log($"[AwickaaaSetup] Sprite {label} ({s.name}): rect={s.rect}, bounds.size={s.bounds.size}, ppu={s.pixelsPerUnit}");
    }

    private static void UpdatePlayerPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            root.tag = "Player";
            SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingOrder = 5;
            }

            PunyaKaki move = root.GetComponent<PunyaKaki>();
            if (move != null)
            {
                move.movementSpeed = 7.5f;
                move.wrapHorizontally = true;
                move.horizontalWrapMargin = 0.35f;
                move.maxTiltAngle = 8f;
            }

            Rigidbody2D rb = root.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.freezeRotation = true;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }

            PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            Debug.Log("[AwickaaaSetup] Updated astro_0.prefab");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void UpdateStarterPlatformPrefab(Sprite starterSprite)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(StarterPlatformPrefabPath);
        try
        {
            root.transform.localScale = new Vector3(0.088f, 0.088f, 1f);
            SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (starterSprite != null) sr.sprite = starterSprite;
                sr.sortingOrder = 0;
            }

            EdgeCollider2D edge = root.GetComponent<EdgeCollider2D>();
            if (edge != null)
            {
                edge.usedByEffector = true;
                edge.points = new[] { new Vector2(-12.5f, 2.50f), new Vector2(12.2f, 2.50f) };
            }

            PlatformEffector2D effector = root.GetComponent<PlatformEffector2D>();
            if (effector != null)
            {
                effector.useOneWay = true;
                effector.surfaceArc = 180f;
                effector.useSideFriction = false;
                effector.useSideBounce = false;
            }

            Platform plat = root.GetComponent<Platform>();
            if (plat != null)
            {
                plat.platformType = PlatformType.Normal;
                plat.jumpForce = 11f;
            }

            PrefabUtility.SaveAsPrefabAsset(root, StarterPlatformPrefabPath);
            Debug.Log("[AwickaaaSetup] Updated Plaform.prefab");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static GameObject CreatePlatformPrefab(
        string prefabPath,
        string objectName,
        Sprite sprite,
        Vector3 scale,
        Vector2 edgeLeft,
        Vector2 edgeRight,
        PlatformType type,
        float jumpForce,
        bool giveBounceBeforeBreak)
    {
        GameObject go = new GameObject(objectName);
        go.transform.localScale = scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 0;

        Material defaultSpriteMat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        if (defaultSpriteMat != null)
        {
            sr.material = defaultSpriteMat;
        }

        EdgeCollider2D edge = go.AddComponent<EdgeCollider2D>();
        edge.usedByEffector = true;
        edge.points = new[] { edgeLeft, edgeRight };

        PlatformEffector2D effector = go.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.surfaceArc = 180f;
        effector.useSideFriction = false;
        effector.useSideBounce = false;

        Platform plat = go.AddComponent<Platform>();
        plat.platformType = type;
        plat.jumpForce = jumpForce;
        plat.giveBounceBeforeBreak = giveBounceBeforeBreak;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);
        Debug.Log($"[AwickaaaSetup] Saved prefab: {prefabPath} ({type}, jumpForce={jumpForce})");
        return saved;
    }

    private static GameObject CreateObstaclePrefab(string prefabPath, Sprite sprite)
    {
        GameObject go = new GameObject("Obstacle_Placeholder");
        go.transform.localScale = new Vector3(0.42f, 0.42f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;

        Material defaultSpriteMat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        if (defaultSpriteMat != null)
        {
            sr.material = defaultSpriteMat;
        }

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.78f;

        Obstacle obs = go.AddComponent<Obstacle>();
        obs.canMove = false;
        obs.moveSpeed = 1.8f;
        obs.moveRange = 1.6f;
        obs.rotationSpeed = 0f;
        obs.wobbleAngle = 12f;
        obs.wobbleSpeed = 2.6f;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);
        Debug.Log($"[AwickaaaSetup] Saved prefab: {prefabPath}");
        return saved;
    }

    private static void UpdateMainScene(
        TMP_FontAsset mainFont,
        GameObject normalPrefab,
        GameObject waterPrefab,
        GameObject fragilePrefab,
        GameObject obstaclePrefab,
        Sprite bgSprite)
    {
        Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);

        // Remove finite-level walls/killers/win barriers/cinemachine confiner
        string[] objectsToRemove = { "FollowCam", "Collider", "GameObject", "GameOver", "Main" };
        foreach (string objName in objectsToRemove)
        {
            GameObject target = GameObject.Find(objName);
            if (target != null)
            {
                Debug.Log($"[AwickaaaSetup] Removing finite-level object '{objName}' from Main.unity");
                Object.DestroyImmediate(target);
            }
        }

        // Configure Main Camera for crisp orthographic endless one-way follow
        GameObject camObj = GameObject.Find("Main Camera");
        Camera mainCam = camObj != null ? camObj.GetComponent<Camera>() : Camera.main;
        if (mainCam != null)
        {
            mainCam.orthographic = true;
            mainCam.orthographicSize = 5.5f;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.05f, 0.16f, 0.34f, 1f);
            mainCam.transform.position = new Vector3(0f, 0.5f, -10f);

            // Disable CinemachineBrain so CamFollow owns the camera cleanly
            Component[] comps = mainCam.GetComponents<Component>();
            foreach (Component c in comps)
            {
                if (c != null && c.GetType().Name == "CinemachineBrain")
                {
                    Object.DestroyImmediate(c);
                }
            }
        }

        // Position player & starter platform cleanly
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj == null)
        {
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            playerObj = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
        }
        playerObj.transform.position = new Vector3(0f, 0.4f, 0f);
        playerObj.transform.rotation = Quaternion.identity;

        GameObject starterPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(StarterPlatformPrefabPath);
        GameObject starterPlat = (GameObject)PrefabUtility.InstantiatePrefab(starterPrefab, scene);
        starterPlat.name = "StarterPlatform";
        starterPlat.transform.position = new Vector3(0f, -1.55f, 0f);
        starterPlat.transform.localScale = new Vector3(0.115f, 0.095f, 1f); // Extra wide comfy launch pad

        // Add one safe starter water & normal preview right on screen? Let's put a single normal platform above left and let Level spawn the rest
        if (mainCam != null)
        {
            CamFollow camFollow = mainCam.GetComponent<CamFollow>();
            if (camFollow == null)
            {
                camFollow = mainCam.gameObject.AddComponent<CamFollow>();
            }
            camFollow.enabled = true;
            camFollow.target = playerObj.transform;
            camFollow.smoothTime = 0.12f;
            camFollow.yOffset = 0.5f;
            camFollow.lockX = true;
        }

        // Convert background to parallax backdrop that never runs out
        GameObject bgObj = GameObject.Find("CG16_0");
        if (bgObj == null)
        {
            bgObj = new GameObject("Background");
            bgObj.AddComponent<SpriteRenderer>();
        }
        bgObj.name = "Background";
        SpriteRenderer bgSr = bgObj.GetComponent<SpriteRenderer>();
        if (bgSprite != null) bgSr.sprite = bgSprite;
        bgSr.sortingOrder = -10;
        ParallaxBackground parallax = bgObj.GetComponent<ParallaxBackground>();
        if (parallax == null) parallax = bgObj.AddComponent<ParallaxBackground>();
        parallax.targetCamera = mainCam;
        parallax.verticalParallax = 0.025f;
        // Pre-fit for 16:9 Scene View so it looks clean even before Play Mode
        if (bgSr.sprite != null)
        {
            float scale = 0.72f;
            bgObj.transform.localScale = new Vector3(scale, scale, 1f);
            float halfH = bgSr.sprite.bounds.size.y * scale * 0.5f;
            float camHalfH = mainCam != null ? mainCam.orthographicSize : 5.5f;
            float camY = mainCam != null ? mainCam.transform.position.y : 0.5f;
            bgObj.transform.position = new Vector3(0f, camY + (halfH - camHalfH), 10f);
        }

        // Tweak existing peeking sticker easter egg neatly into lower-right starting view
        GameObject sticker = GameObject.Find("\u5077\u611F_1");
        if (sticker != null)
        {
            sticker.transform.position = new Vector3(6.6f, -3.5f, 0f);
            SpriteRenderer stickerSr = sticker.GetComponent<SpriteRenderer>();
            if (stickerSr != null) stickerSr.sortingOrder = -2;
        }

        // Configure single endless Level generator
        GameObject levelObj = GameObject.Find("Level");
        if (levelObj == null) levelObj = new GameObject("Level");
        levelObj.transform.position = Vector3.zero;

        Level[] oldLevels = levelObj.GetComponents<Level>();
        for (int i = 1; i < oldLevels.Length; i++)
        {
            Object.DestroyImmediate(oldLevels[i]);
        }
        Level level = oldLevels.Length > 0 ? oldLevels[0] : levelObj.AddComponent<Level>();
        level.player = playerObj.transform;
        level.mainCamera = mainCam;
        level.normalPlatformPrefab = normalPrefab;
        level.waterBoostPlatformPrefab = waterPrefab;
        level.fragileRockPlatformPrefab = fragilePrefab;
        level.obstaclePrefab = obstaclePrefab;
        level.startSpawnY = -0.2f;
        level.spawnAheadDistance = 24f;
        level.despawnBelowDistance = 12f;
        level.maxHorizontalHalfRange = 6.2f;
        level.edgePadding = 1.15f;
        level.minVerticalGap = 1.55f;
        level.baseMaxVerticalGap = 2.6f;
        level.hardMaxVerticalGap = 3.45f;
        level.difficultyHeight = 220f;
        level.maxHorizontalStep = 5.4f;
        level.waterBoostChance = 0.14f;
        level.baseFragileChance = 0.18f;
        level.maxFragileChance = 0.30f;
        level.obstacleStartY = 14f;
        level.baseObstacleChance = 0.10f;
        level.maxObstacleChance = 0.28f;
        level.minObstacleSpacingY = 5.5f;
        level.obstaclePlatformClearanceX = 2.4f;
        level.movingObstacleChance = 0.45f;

        // Remove any old HUDCanvas if re-running setup
        GameObject oldHud = GameObject.Find("HUDCanvas");
        if (oldHud != null) Object.DestroyImmediate(oldHud);
        GameObject oldGm = GameObject.Find("GameManager");
        if (oldGm != null) Object.DestroyImmediate(oldGm);

        // Create crisp gameplay HUD Canvas
        GameObject hudCanvasObj = CreateScaledCanvas("HUDCanvas");
        GameObject scoreCard = CreatePillPanel(
            hudCanvasObj.transform,
            "ScorePanel",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(36f, -30f),
            new Vector2(320f, 84f),
            new Color(0.05f, 0.10f, 0.22f, 0.62f)
        );
        TMP_Text scoreText = CreateTMPText(
            scoreCard.transform,
            "ScoreText",
            "SCORE: 0",
            mainFont,
            46f,
            new Color(1f, 0.96f, 0.85f, 1f),
            TextAlignmentOptions.Center,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero
        );
        AddOutlineShadow(scoreText.gameObject, new Color(0f, 0f, 0f, 0.75f));

        GameObject bestCard = CreatePillPanel(
            hudCanvasObj.transform,
            "BestPanel",
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-36f, -30f),
            new Vector2(320f, 84f),
            new Color(0.05f, 0.10f, 0.22f, 0.62f)
        );
        TMP_Text highScoreText = CreateTMPText(
            bestCard.transform,
            "HighScoreText",
            "BEST: 0",
            mainFont,
            46f,
            new Color(1f, 0.80f, 0.22f, 1f),
            TextAlignmentOptions.Center,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero
        );
        AddOutlineShadow(highScoreText.gameObject, new Color(0f, 0f, 0f, 0.75f));

        // Create GameManager wired to HUD, player, camera
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.player = playerObj.transform;
        gm.mainCamera = mainCam;
        gm.scoreText = scoreText;
        gm.highScoreText = highScoreText;
        gm.scorePerUnit = 10f;
        gm.fallMargin = 1.4f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MainScenePath);
        Debug.Log("[AwickaaaSetup] Saved Main.unity");
    }

    private static void UpdateMainMenuScene(TMP_FontAsset mainFont, Sprite bgSprite)
    {
        Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);

        GameObject camObj = GameObject.Find("Main Cam");
        if (camObj != null)
        {
            camObj.tag = "MainCamera";
            Camera cam = camObj.GetComponent<Camera>();
            if (cam != null) cam.orthographic = true;
            AudioSource audio = camObj.GetComponent<AudioSource>();
            if (audio != null) audio.loop = true;
        }

        // Remove old Canvas so layout is crisp & cleanly anchored at 1920x1080
        GameObject oldCanvas = GameObject.Find("Canvas");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

        GameObject canvasObj = CreateScaledCanvas("Canvas");

        // Full-bleed atmospheric background (Test Envi.png) preserving exact aspect ratio (no stretching!)
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = bgSprite;
        bgImg.preserveAspect = false;
        bgImg.color = new Color(0.55f, 0.72f, 0.95f, 1f);
        AspectRatioFitter bgFitter = bgObj.GetComponent<AspectRatioFitter>();
        bgFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        bgFitter.aspectRatio = bgSprite != null ? (bgSprite.rect.width / bgSprite.rect.height) : 0.75f;

        // Subtle dark vignette overlay for crisp UI contrast
        GameObject overlay = new GameObject("Overlay", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(canvasObj.transform, false);
        RectTransform ovRt = overlay.GetComponent<RectTransform>();
        ovRt.anchorMin = Vector2.zero;
        ovRt.anchorMax = Vector2.one;
        ovRt.offsetMin = Vector2.zero;
        ovRt.offsetMax = Vector2.zero;
        Image ovImg = overlay.GetComponent<Image>();
        ovImg.color = new Color(0.03f, 0.08f, 0.20f, 0.35f);
        ovImg.raycastTarget = false;

        // Menu controller holder
        GameObject menuObj = new GameObject("Main Menu");
        menuObj.transform.SetParent(canvasObj.transform, false);
        Main menuScript = menuObj.AddComponent<Main>();

        // Game Title
        TMP_Text titleText = CreateTMPTextAnchored(
            canvasObj.transform,
            "TitleText",
            "JET JUMP",
            mainFont,
            172f,
            new Color(1f, 0.80f, 0.16f, 1f),
            TextAlignmentOptions.Center,
            new Vector2(0f, 250f),
            new Vector2(1100f, 210f)
        );
        AddOutlineShadow(titleText.gameObject, new Color(0.05f, 0.05f, 0.15f, 0.9f), new Vector2(5f, -5f));

        // High Score Badge UI (solid outer border behind opaque navy fill — avoids Outline bleed!)
        GameObject bestBadgeBorder = CreatePillPanel(
            canvasObj.transform,
            "HighScorePanel",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 92f),
            new Vector2(468f, 100f),
            new Color(1f, 0.80f, 0.22f, 1f)
        );
        GameObject bestBadge = CreatePillPanel(
            bestBadgeBorder.transform,
            "HighScoreInner",
            Vector2.zero,
            Vector2.one,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(-10f, -10f),
            new Color(0.04f, 0.08f, 0.20f, 1f)
        );

        TMP_Text bestText = CreateTMPText(
            bestBadge.transform,
            "HighScoreText",
            "BEST: 0",
            mainFont,
            58f,
            new Color(1f, 0.86f, 0.30f, 1f),
            TextAlignmentOptions.Center,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero
        );
        AddOutlineShadow(bestText.gameObject, new Color(0f, 0f, 0f, 0.8f));

        // Wire HighScore TMP_Text to Main.cs
        SerializedObject soMenu = new SerializedObject(menuScript);
        soMenu.FindProperty("highScoreText").objectReferenceValue = bestText;
        soMenu.ApplyModifiedPropertiesWithoutUndo();

        // Play Button
        Button playBtn = CreateStyledButton(
            canvasObj.transform,
            "PlayButton",
            "PLAY",
            mainFont,
            66f,
            new Vector2(0f, -60f),
            new Vector2(400f, 112f),
            new Color(0.16f, 0.64f, 0.88f, 0.94f),
            new Color(1f, 1f, 1f, 1f)
        );
        UnityEventTools.AddVoidPersistentListener(playBtn.onClick, menuScript.PlayGame);

        // Quit Button
        Button quitBtn = CreateStyledButton(
            canvasObj.transform,
            "QuitButton",
            "QUIT",
            mainFont,
            58f,
            new Vector2(0f, -205f),
            new Vector2(400f, 100f),
            new Color(0.16f, 0.22f, 0.38f, 0.88f),
            new Color(0.95f, 0.95f, 1f, 1f)
        );
        UnityEventTools.AddVoidPersistentListener(quitBtn.onClick, menuScript.QuitGame);

        // Controls & Platform Legend Footer
        TMP_Text hintText = CreateTMPTextAnchored(
            canvasObj.transform,
            "HintText",
            "A / D or Arrow Keys to Move   •   Water = Jump Boost   •   Rock = Fragile   •   Avoid Spikes!",
            mainFont,
            34f,
            new Color(0.88f, 0.95f, 1f, 0.88f),
            TextAlignmentOptions.Center,
            new Vector2(0f, -430f),
            new Vector2(1500f, 70f)
        );
        AddOutlineShadow(hintText.gameObject, new Color(0f, 0f, 0f, 0.7f));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        Debug.Log("[AwickaaaSetup] Saved Main Menu.unity");
    }

    private static void UpdateGameOverScene(TMP_FontAsset mainFont, Sprite gameOverBgSprite)
    {
        Scene scene = EditorSceneManager.OpenScene(GameOverScenePath, OpenSceneMode.Single);

        GameObject camObj = GameObject.Find("Main Camera");
        if (camObj != null)
        {
            AudioSource audio = camObj.GetComponent<AudioSource>();
            if (audio != null) audio.loop = true;
        }

        // Remove old Canvas & helper object so layout is crisp & cleanly anchored at 1920x1080
        GameObject oldCanvas = GameObject.Find("Canvas");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);
        GameObject oldUi = GameObject.Find("GameOverUI");
        if (oldUi != null) Object.DestroyImmediate(oldUi);

        GameObject canvasObj = CreateScaledCanvas("Canvas");

        // Full-bleed CG16 background preserving aspect ratio
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = gameOverBgSprite;
        bgImg.preserveAspect = false;
        bgImg.color = new Color(0.92f, 0.92f, 0.96f, 1f);
        AspectRatioFitter bgFitter = bgObj.GetComponent<AspectRatioFitter>();
        bgFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        bgFitter.aspectRatio = gameOverBgSprite != null ? (gameOverBgSprite.rect.width / gameOverBgSprite.rect.height) : (4093f / 2894f);

        // Dark scrim for strong readability
        GameObject scrim = new GameObject("Scrim", typeof(RectTransform), typeof(Image));
        scrim.transform.SetParent(canvasObj.transform, false);
        RectTransform scRt = scrim.GetComponent<RectTransform>();
        scRt.anchorMin = Vector2.zero;
        scRt.anchorMax = Vector2.one;
        scRt.offsetMin = Vector2.zero;
        scRt.offsetMax = Vector2.zero;
        Image scImg = scrim.GetComponent<Image>();
        scImg.color = new Color(0.02f, 0.04f, 0.10f, 0.58f);
        scImg.raycastTarget = false;

        // Centered Game Over Card (crisp border panel behind rich dark interior)
        GameObject cardBorder = CreatePillPanel(
            canvasObj.transform,
            "GameOverCardBorder",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(736f, 716f),
            new Color(0.35f, 0.78f, 1f, 0.95f)
        );
        GameObject card = CreatePillPanel(
            cardBorder.transform,
            "GameOverCard",
            Vector2.zero,
            Vector2.one,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(-12f, -12f),
            new Color(0.03f, 0.05f, 0.13f, 0.95f)
        );

        // GameOva controller script
        GameOva gameOva = card.AddComponent<GameOva>();

        // Title
        TMP_Text titleText = CreateTMPTextAnchored(
            card.transform,
            "GameOverTitle",
            "GAME OVER",
            mainFont,
            116f,
            new Color(1f, 0.38f, 0.42f, 1f),
            TextAlignmentOptions.Center,
            new Vector2(0f, 232f),
            new Vector2(640f, 140f)
        );
        AddOutlineShadow(titleText.gameObject, new Color(0f, 0f, 0f, 0.85f), new Vector2(4f, -4f));

        // NEW BEST badge (hidden by default unless beaten)
        GameObject newBestBadge = CreatePillPanel(
            card.transform,
            "NewBestBadge",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 134f),
            new Vector2(280f, 54f),
            new Color(0.95f, 0.68f, 0.10f, 1f)
        );
        TMP_Text newBestText = CreateTMPText(
            newBestBadge.transform,
            "NewBestText",
            "NEW BEST!",
            mainFont,
            38f,
            new Color(0.14f, 0.08f, 0.02f, 1f),
            TextAlignmentOptions.Center,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero
        );
        newBestBadge.SetActive(false);

        // Score readout
        TMP_Text scoreText = CreateTMPTextAnchored(
            card.transform,
            "ScoreText",
            "SCORE: 0",
            mainFont,
            72f,
            new Color(1f, 0.96f, 0.88f, 1f),
            TextAlignmentOptions.Center,
            new Vector2(0f, 44f),
            new Vector2(600f, 92f)
        );
        AddOutlineShadow(scoreText.gameObject, new Color(0f, 0f, 0f, 0.75f));

        // High Score readout
        TMP_Text highScoreText = CreateTMPTextAnchored(
            card.transform,
            "HighScoreText",
            "BEST: 0",
            mainFont,
            60f,
            new Color(1f, 0.82f, 0.25f, 1f),
            TextAlignmentOptions.Center,
            new Vector2(0f, -38f),
            new Vector2(600f, 80f)
        );
        AddOutlineShadow(highScoreText.gameObject, new Color(0f, 0f, 0f, 0.75f));

        // Restart Button
        Button restartBtn = CreateStyledButton(
            card.transform,
            "RestartButton",
            "RESTART",
            mainFont,
            56f,
            new Vector2(0f, -155f),
            new Vector2(400f, 96f),
            new Color(0.16f, 0.64f, 0.88f, 0.96f),
            Color.white
        );
        UnityEventTools.AddVoidPersistentListener(restartBtn.onClick, gameOva.RestartGame);

        // Main Menu Button
        Button menuBtn = CreateStyledButton(
            card.transform,
            "MainMenuButton",
            "MAIN MENU",
            mainFont,
            48f,
            new Vector2(0f, -268f),
            new Vector2(400f, 86f),
            new Color(0.20f, 0.26f, 0.42f, 0.94f),
            new Color(0.95f, 0.97f, 1f, 1f)
        );
        UnityEventTools.AddVoidPersistentListener(menuBtn.onClick, gameOva.MainMenu);

        // Keyboard shortcut hint
        TMP_Text hint = CreateTMPTextAnchored(
            canvasObj.transform,
            "ShortcutHint",
            "R / Space to Restart   •   Esc for Main Menu",
            mainFont,
            34f,
            new Color(0.9f, 0.94f, 1f, 0.85f),
            TextAlignmentOptions.Center,
            new Vector2(0f, -430f),
            new Vector2(1000f, 60f)
        );
        AddOutlineShadow(hint.gameObject, new Color(0f, 0f, 0f, 0.75f));

        // Wire GameOva serialized fields
        SerializedObject so = new SerializedObject(gameOva);
        so.FindProperty("scoreText").objectReferenceValue = scoreText;
        so.FindProperty("highScoreText").objectReferenceValue = highScoreText;
        so.FindProperty("newBestBadge").objectReferenceValue = newBestBadge;
        so.FindProperty("enableKeyboardShortcuts").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, GameOverScenePath);
        Debug.Log("[AwickaaaSetup] Saved GameOver.unity");
    }

    private static void EnsureBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MainMenuScenePath, true),
            new EditorBuildSettingsScene(MainScenePath, true),
            new EditorBuildSettingsScene(GameOverScenePath, true),
            new EditorBuildSettingsScene("Assets/Scenes/Win.unity", true)
        };
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static GameObject CreateScaledCanvas(string name)
    {
        GameObject canvasObj = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        return canvasObj;
    }

    private static GameObject CreatePillPanel(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        Image img = panel.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return panel;
    }

    private static TMP_Text CreateTMPText(
        Transform parent,
        string name,
        string text,
        TMP_FontAsset font,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (font != null) tmp.font = font;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static TMP_Text CreateTMPTextAnchored(
        Transform parent,
        string name,
        string text,
        TMP_FontAsset font,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        Vector2 anchoredPos,
        Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (font != null) tmp.font = font;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateStyledButton(
        Transform parent,
        string name,
        string label,
        TMP_FontAsset font,
        float fontSize,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Color bgColor,
        Color textColor)
    {
        // Outer crisp border wrapper so transparent Outline never bleeds behind button fill
        GameObject borderGo = new GameObject(name + "Border", typeof(RectTransform), typeof(Image));
        borderGo.transform.SetParent(parent, false);
        RectTransform bRt = borderGo.GetComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0.5f, 0.5f);
        bRt.anchorMax = new Vector2(0.5f, 0.5f);
        bRt.pivot = new Vector2(0.5f, 0.5f);
        bRt.anchoredPosition = anchoredPos;
        bRt.sizeDelta = sizeDelta + new Vector2(8f, 8f);
        Image bImg = borderGo.GetComponent<Image>();
        bImg.color = new Color(1f, 1f, 1f, 0.55f);
        bImg.raycastTarget = false;

        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(borderGo.transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(4f, 4f);
        rt.offsetMax = new Vector2(-4f, -4f);

        Image img = go.GetComponent<Image>();
        img.color = bgColor;

        Button btn = go.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(0.86f, 0.96f, 1f, 1f);
        cb.pressedColor = new Color(0.68f, 0.80f, 0.90f, 1f);
        cb.selectedColor = Color.white;
        btn.colors = cb;

        TMP_Text tmp = CreateTMPText(
            go.transform,
            "Label",
            label,
            font,
            fontSize,
            textColor,
            TextAlignmentOptions.Center,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero
        );
        AddOutlineShadow(tmp.gameObject, new Color(0f, 0f, 0f, 0.55f));
        return btn;
    }

    private static void AddOutlineShadow(GameObject go, Color color, Vector2? distance = null)
    {
        Shadow shadow = go.AddComponent<Shadow>();
        shadow.effectColor = color;
        shadow.effectDistance = distance ?? new Vector2(3f, -3f);
    }
}
