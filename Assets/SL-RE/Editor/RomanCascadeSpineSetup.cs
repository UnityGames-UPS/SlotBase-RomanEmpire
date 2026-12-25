using Spine.Unity;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
using TMPro;

// Assigns only the Roman cascade animation references in the open production scene.
public static class RomanCascadeSpineSetup
{
    private const string ScenePath = "Assets/SL-JOL/Scenes/GameScene.unity";
    private const string AssetFolder = "Assets/SL-RE/Animations/symbols/symbols/";
    private static readonly int[] SymbolIds = { 0, 1, 2, 3, 6, 7 };
    private static readonly string[] Names = { "wild_symbol", "warrior_symbol", "crown_symbol", "lion_symbol", "vase_symbol", "grapes_symbol" };

    [InitializeOnLoadMethod]
    private static void ScheduleRomanFreeSpinsPresentationSetup()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty) return;
            UIManager[] managers = Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(candidate => candidate.gameObject.scene == scene).ToArray();
            if (managers.Length != 1) return;
            UIManager manager = managers[0];
            var serialized = new SerializedObject(manager);
            var text = serialized.FindProperty("romanFreeSpinsTextGraphic");
            var congratulations = serialized.FindProperty("romanFreeSpinsCongratulationsGraphic");
            var amount = serialized.FindProperty("romanFreeSpinsCongratulationsAmount");
            if (text != null && congratulations != null && amount != null &&
                text.objectReferenceValue == null && congratulations.objectReferenceValue == null && amount.objectReferenceValue == null)
                SetUpRomanFreeSpinsPresentation();
        };
    }

    // Temporary setup command; the attribute can be removed after the scene is saved.
    [MenuItem("Tools/Setup Roman Free Spins Text and Congratulations")]
    public static void SetUpRomanFreeSpinsPresentation()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanFreeSpinsSetup] Open GameScene in Edit Mode and save existing scene changes first.");
            return;
        }
        var textData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/SL-RE/Animations/free_spin_text/free_spin_text/free_s_text/free_s_text/Free_Spin_Text_SkeletonData.asset");
        var congratulationsData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/SL-RE/Animations/congratulations/congratulations/congratulations_SkeletonData.asset");
        if (!ValidatePresentationAsset(textData, new[] { "free_text_win" }) ||
            !ValidatePresentationAsset(congratulationsData, new[] { "in", "loop", "out" })) return;
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Spine/Runtime/spine-unity/Materials/UI-PMATexture/SkeletonGraphicDefault.mat");
        var numbers = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>("Assets/SL-RE/UI/TMP/MainScoreNumbers_TMP_SpriteAsset.asset");
        if (material == null || material.shader == null || !material.HasProperty("_Stencil") ||
            numbers == null || numbers.spriteCharacterTable == null ||
            !Enumerable.Range(0, 10).All(d => numbers.spriteCharacterTable.Any(c => c != null && c.name == d.ToString())) ||
            !numbers.spriteCharacterTable.Any(c => c != null && c.name == "dot"))
        {
            Debug.LogError("[RomanFreeSpinsSetup] Spine UI material or number sprite characters are missing.");
            return;
        }
        Transform bg = null;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "MainCanvas") bg = root.transform.Find("BG");
        Transform slotBG = bg != null ? bg.Find("SlotBG") : null;
        Transform slot = slotBG != null ? slotBG.Find("SlotObject") : null;
        RectTransform holder = slot != null ? slot.Find("SlotHolder") as RectTransform : null;
        UIManager[] managers = Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(candidate => candidate.gameObject.scene == scene).ToArray();
        if (bg == null || !(slotBG is RectTransform) || !(slot is RectTransform) || holder == null || managers.Length != 1 ||
            CountNamedChildren(slot, "RomanFreeSpinsTextPresentation") > 1 ||
            CountNamedChildren(slotBG, "RomanFreeSpinsCongratulations") > 1)
        {
            Debug.LogError("[RomanFreeSpinsSetup] Missing or ambiguous slot hierarchy or UIManager.");
            return;
        }
        var serialized = new SerializedObject(managers[0]);
        var textProperty = serialized.FindProperty("romanFreeSpinsTextGraphic");
        var congratulationsProperty = serialized.FindProperty("romanFreeSpinsCongratulationsGraphic");
        var amountProperty = serialized.FindProperty("romanFreeSpinsCongratulationsAmount");
        var winText = serialized.FindProperty("winAmountText")?.objectReferenceValue as TMP_Text;
        var landscapeTake = serialized.FindProperty("uwpTakeButton")?.objectReferenceValue as Button;
        var portraitTake = serialized.FindProperty("uwpTakeButtonPortrait")?.objectReferenceValue as Button;
        var font = winText != null ? winText.font : TMP_Settings.defaultFontAsset;
        Transform existingText = slot.Find("RomanFreeSpinsTextPresentation");
        Transform existingCongratulations = slotBG.Find("RomanFreeSpinsCongratulations");
        Transform existingAmount = existingCongratulations != null ? existingCongratulations.Find("Amount") : null;
        var textGraphic = existingText != null ? existingText.GetComponent<SkeletonGraphic>() : null;
        var congratulationsGraphic = existingCongratulations != null ? existingCongratulations.GetComponent<SkeletonGraphic>() : null;
        var amountText = existingAmount != null ? existingAmount.GetComponent<TMP_Text>() : null;
        if (textProperty == null || congratulationsProperty == null || amountProperty == null || font == null ||
            landscapeTake == null || portraitTake == null ||
            (existingText != null && textGraphic == null) ||
            (existingCongratulations != null && (congratulationsGraphic == null || amountText == null)) ||
            (textProperty.objectReferenceValue != null && textProperty.objectReferenceValue != textGraphic) ||
            (congratulationsProperty.objectReferenceValue != null && congratulationsProperty.objectReferenceValue != congratulationsGraphic) ||
            (amountProperty.objectReferenceValue != null && amountProperty.objectReferenceValue != amountText))
        {
            Debug.LogError("[RomanFreeSpinsSetup] Existing objects or Inspector references conflict; scene unchanged.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        try
        {
            var slotRect = (RectTransform)slot;
            Vector2 top = slot.InverseTransformPoint(holder.TransformPoint(new Vector3(holder.rect.center.x, holder.rect.yMax)));
            top -= slotRect.rect.center;
            var bgRect = (RectTransform)slotBG;
            Vector2 centre = slotBG.InverseTransformPoint(holder.TransformPoint(holder.rect.center));
            centre -= bgRect.rect.center;
            if (textGraphic == null)
                textGraphic = CreatePresentationGraphic("RomanFreeSpinsTextPresentation", slot, textData, material,
                    new Vector2(0.5f, 0.5f), top + new Vector2(0f, 65f), new Vector2(650f, 110f));
            if (congratulationsGraphic == null)
            {
                congratulationsGraphic = CreatePresentationGraphic("RomanFreeSpinsCongratulations", slotBG, congratulationsData, material,
                    new Vector2(0.5f, 0.5f), centre, new Vector2(1400f, 800f));
                congratulationsGraphic.transform.SetAsLastSibling();
                amountText = CreatePresentationText("Amount", congratulationsGraphic.transform, font, new Vector2(0f, -90f), 74f);
                amountText.spriteAsset = numbers;
                amountText.richText = true;
            }
            if (textGraphic.skeletonDataAsset != textData || congratulationsGraphic.skeletonDataAsset != congratulationsData ||
                textGraphic.material != material || congratulationsGraphic.material != material || amountText.spriteAsset != numbers ||
                textGraphic.raycastTarget || congratulationsGraphic.raycastTarget || amountText.raycastTarget)
                throw new System.Exception("Existing graphics do not match required assets or settings.");
            textGraphic.Initialize(false);
            congratulationsGraphic.Initialize(false);
            if (!textGraphic.IsValid || !congratulationsGraphic.IsValid) throw new System.Exception("SkeletonGraphic initialization failed.");
            Undo.RecordObject(managers[0], "Assign Roman Free Spins presentation");
            Undo.RecordObject(textGraphic.gameObject, "Hide Roman Free Spins text");
            Undo.RecordObject(congratulationsGraphic.gameObject, "Hide Roman Congratulations");
            textGraphic.gameObject.SetActive(false);
            congratulationsGraphic.gameObject.SetActive(false);
            textProperty.objectReferenceValue = textGraphic;
            congratulationsProperty.objectReferenceValue = congratulationsGraphic;
            amountProperty.objectReferenceValue = amountText;
            serialized.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Scene save failed.");
            Debug.Log("[RomanFreeSpinsSetup] Validated and saved Free Spins text and Congratulations references.");
        }
        catch (System.Exception exception)
        {
            Undo.RevertAllDownToGroup(group);
            Debug.LogError("[RomanFreeSpinsSetup] Setup failed: " + exception.Message);
        }
    }

    [InitializeOnLoadMethod]
    private static void ScheduleFreeSpinTransitionSetup()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty) return;
            UIManager manager = null;
            foreach (UIManager candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != scene) continue;
                if (manager != null) return;
                manager = candidate;
            }
            if (manager == null) return;
            var serialized = new SerializedObject(manager);
            var graphic = serialized.FindProperty("freeSpinTransitionGraphic");
            var backdrop = serialized.FindProperty("freeSpinTransitionBackdrop");
            if (graphic != null && backdrop != null && graphic.objectReferenceValue == null && backdrop.objectReferenceValue == null)
                SetUpFreeSpinTransition();
        };
    }

    // Temporary fallback; remove this attribute once the scene setup succeeds.
    [MenuItem("Tools/Setup Roman Free Spin Transition")]
    public static void SetUpFreeSpinTransition()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[FreeSpinTransitionSetup] Open GameScene in Edit Mode and save existing changes first.");
            return;
        }
        var data = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(
            "Assets/SL-RE/Animations/free_spin_transition/free_spin_transition/Free_Spin_transition_screen_SkeletonData.asset");
        if (!ValidatePresentationAsset(data, new[] { "freespin_win" })) return;
        Material material = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Spine/Runtime/spine-unity/Materials/UI-PMATexture/SkeletonGraphicDefault.mat");
        if (material == null || material.shader == null || !material.HasProperty("_Stencil"))
        {
            Debug.LogError("[FreeSpinTransitionSetup] Spine UI material is missing or incompatible.");
            return;
        }
        Transform bg = null;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "MainCanvas") bg = root.transform.Find("BG");
        UIManager manager = null;
        foreach (UIManager candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.gameObject.scene != scene) continue;
            if (manager != null) { Debug.LogError("[FreeSpinTransitionSetup] Multiple UIManagers found."); return; }
            manager = candidate;
        }
        if (bg == null || !(bg is RectTransform) || manager == null || CountNamedChildren(bg, "FreeSpinTransition") > 1)
        {
            Debug.LogError("[FreeSpinTransitionSetup] Missing or ambiguous BG or UIManager.");
            return;
        }
        Transform existing = bg.Find("FreeSpinTransition");
        Image existingBackdrop = existing != null ? existing.GetComponent<Image>() : null;
        Transform child = existing != null ? existing.Find("Spine") : null;
        SkeletonGraphic existingGraphic = child != null ? child.GetComponent<SkeletonGraphic>() : null;
        if (existing != null && (existingBackdrop == null || existingGraphic == null || CountNamedChildren(existing, "Spine") != 1))
        {
            Debug.LogError("[FreeSpinTransitionSetup] Conflicting transition hierarchy; scene unchanged.");
            return;
        }
        var serialized = new SerializedObject(manager);
        var graphicProperty = serialized.FindProperty("freeSpinTransitionGraphic");
        var backdropProperty = serialized.FindProperty("freeSpinTransitionBackdrop");
        if (graphicProperty == null || backdropProperty == null ||
            (graphicProperty.objectReferenceValue != null && graphicProperty.objectReferenceValue != existingGraphic) ||
            (backdropProperty.objectReferenceValue != null && backdropProperty.objectReferenceValue != existingBackdrop))
        {
            Debug.LogError("[FreeSpinTransitionSetup] Existing UIManager references conflict; scene unchanged.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        try
        {
            Image backdrop = existingBackdrop;
            SkeletonGraphic graphic = existingGraphic;
            if (existing == null)
            {
                var root = new GameObject("FreeSpinTransition", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                Undo.RegisterCreatedObjectUndo(root, "Create Free Spin transition");
                RectTransform rect = (RectTransform)root.transform;
                rect.SetParent(bg, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.SetAsLastSibling();
                backdrop = root.GetComponent<Image>();
                backdrop.color = new Color(0f, 0f, 0f, 0f);
                backdrop.raycastTarget = false;
                var spine = new GameObject("Spine", typeof(RectTransform), typeof(CanvasRenderer), typeof(SkeletonGraphic));
                Undo.RegisterCreatedObjectUndo(spine, "Create Free Spin transition Spine");
                RectTransform spineRect = (RectTransform)spine.transform;
                spineRect.SetParent(rect, false);
                spineRect.anchorMin = Vector2.zero;
                spineRect.anchorMax = Vector2.one;
                spineRect.offsetMin = spineRect.offsetMax = Vector2.zero;
                spineRect.pivot = new Vector2(0.5f, 0.5f);
                graphic = spine.GetComponent<SkeletonGraphic>();
                graphic.skeletonDataAsset = data;
                graphic.material = material;
                graphic.raycastTarget = false;
                graphic.startingAnimation = "";
                graphic.startingLoop = false;
                graphic.layoutScaleMode = SkeletonGraphic.LayoutMode.FitInParent;
                Canvas canvas = bg.GetComponentInParent<Canvas>();
                float ppu = canvas != null ? canvas.referencePixelsPerUnit : 100f;
                var skeleton = data.GetSkeletonData(false);
                var graphicSerialized = new SerializedObject(graphic);
                graphicSerialized.FindProperty("referenceSize").vector2Value =
                    new Vector2(skeleton.Width * data.scale * ppu, skeleton.Height * data.scale * ppu);
                graphicSerialized.FindProperty("referenceScale").floatValue = 1f;
                graphicSerialized.ApplyModifiedPropertiesWithoutUndo();
                graphic.Initialize(true);
            }
            if (graphic.skeletonDataAsset == data && !graphic.IsValid) graphic.Initialize(false);
            if (graphic.skeletonDataAsset != data || graphic.material != material || !graphic.IsValid ||
                graphic.raycastTarget || backdrop.raycastTarget)
                throw new System.Exception("Transition component validation failed.");
            backdrop.gameObject.SetActive(false);
            graphicProperty.objectReferenceValue = graphic;
            backdropProperty.objectReferenceValue = backdrop;
            serialized.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Scene save failed.");
            Debug.Log("[FreeSpinTransitionSetup] Validated and saved the transition overlay.");
        }
        catch (System.Exception exception)
        {
            Undo.RevertAllDownToGroup(group);
            Debug.LogError("[FreeSpinTransitionSetup] Setup failed: " + exception.Message);
        }
    }

    [InitializeOnLoadMethod]
    private static void ScheduleComboNumberStyling()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty) return;
            UIManager manager = null;
            foreach (UIManager candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != scene) continue;
                if (manager != null) return;
                manager = candidate;
            }
            if (manager == null) return;
            var serialized = new SerializedObject(manager);
            var number = serialized.FindProperty("cascadeComboNumber")?.objectReferenceValue as TMP_Text;
            var amount = serialized.FindProperty("cascadeComboAmount")?.objectReferenceValue as TMP_Text;
            if (number != null && amount != null && number.spriteAsset == null && amount.spriteAsset == null)
                SetUpComboNumberStyling();
        };
    }

    // Temporary fallback; remove this attribute after successful scene setup.
    [MenuItem("Tools/Setup Roman Combo Number Sprites")]
    public static void SetUpComboNumberStyling()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanComboNumbers] Open GameScene in Edit Mode and save existing changes first.");
            return;
        }
        var numberAsset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>("Assets/SL-RE/UI/TMP/Armour_Count_Numbers_SpriteAsset.asset");
        var amountAsset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>("Assets/SL-RE/UI/TMP/MainScoreNumbers_TMP_SpriteAsset.asset");
        if (!ValidateComboNumberAsset(numberAsset, "Armour_Count_Numbers_", false) ||
            !ValidateComboNumberAsset(amountAsset, "Main_Score_Numbers_", true)) return;

        UIManager manager = null;
        foreach (UIManager candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.gameObject.scene != scene) continue;
            if (manager != null) { Debug.LogError("[RomanComboNumbers] Multiple UIManagers found."); return; }
            manager = candidate;
        }
        if (manager == null) { Debug.LogError("[RomanComboNumbers] UIManager not found."); return; }
        var serialized = new SerializedObject(manager);
        var board = serialized.FindProperty("cascadeComboBoard")?.objectReferenceValue as SkeletonGraphic;
        var number = serialized.FindProperty("cascadeComboNumber")?.objectReferenceValue as TMP_Text;
        var amount = serialized.FindProperty("cascadeComboAmount")?.objectReferenceValue as TMP_Text;
        if (board == null || number == null || amount == null || number == amount ||
            number.transform.parent != board.transform || amount.transform.parent != board.transform)
        {
            Debug.LogError("[RomanComboNumbers] Existing Combo Board or its TMP references are invalid.");
            return;
        }
        Undo.RecordObjects(new Object[] { number, amount }, "Assign Roman Combo number sprites");
        number.spriteAsset = numberAsset;
        amount.spriteAsset = amountAsset;
        number.richText = amount.richText = true;
        EditorUtility.SetDirty(number);
        EditorUtility.SetDirty(amount);
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene))
            Debug.Log("[RomanComboNumbers] Validated sprite assets and saved Combo TMP references.");
        else Debug.LogError("[RomanComboNumbers] Scene save failed; assignments remain unsaved.");
    }

    private static bool ValidateComboNumberAsset(TMP_SpriteAsset asset, string sourcePrefix, bool includeDot)
    {
        int count = includeDot ? 11 : 10;
        if (asset == null || asset.spriteSheet == null || asset.material == null ||
            asset.material.mainTexture != asset.spriteSheet || asset.spriteCharacterTable == null ||
            asset.spriteGlyphTable == null || asset.spriteCharacterTable.Count != count || asset.spriteGlyphTable.Count != count)
        {
            Debug.LogError("[RomanComboNumbers] Missing or invalid TMP sprite asset: " + sourcePrefix);
            return false;
        }
        asset.UpdateLookupTables();
        for (int i = 0; i < count; i++)
        {
            string name = i == 10 ? "dot" : i.ToString();
            int index = asset.GetSpriteIndexFromName(name);
            if (index < 0 || index >= asset.spriteCharacterTable.Count) return false;
            TMP_SpriteCharacter character = asset.spriteCharacterTable[index];
            var glyph = character != null ? character.glyph as TMP_SpriteGlyph : null;
            int sourceIndex = i == 0 ? 9 : i == 10 ? 10 : i - 1;
            uint unicode = i == 10 ? (uint)'.' : (uint)('0' + i);
            if (glyph == null || glyph.sprite == null || glyph.sprite.texture != asset.spriteSheet ||
                glyph.sprite.name != sourcePrefix + sourceIndex || character.unicode != unicode)
            {
                Debug.LogError("[RomanComboNumbers] Invalid character mapping: " + sourcePrefix + name);
                return false;
            }
        }
        return true;
    }

    [InitializeOnLoadMethod]
    private static void ScheduleShieldSetup()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty) return;
            SlotView target = null;
            foreach (SlotView candidate in Object.FindObjectsByType<SlotView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != scene) continue;
                if (target != null) return;
                target = candidate;
            }
            if (target == null) return;
            var frames = new SerializedObject(target).FindProperty("cascadeShieldFrames");
            if (frames != null && frames.arraySize == 0) SetUpShieldFrames();
        };
    }

    // Temporary fallback; remove this attribute after the scene is configured.
    [MenuItem("Tools/Setup Roman Shield Win Animation")]
    public static void SetUpShieldFrames()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanShieldSetup] Open GameScene in Edit Mode and save existing changes first.");
            return;
        }
        SlotView target = null;
        foreach (SlotView candidate in Object.FindObjectsByType<SlotView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.gameObject.scene != scene) continue;
            if (target != null) { Debug.LogError("[RomanShieldSetup] Multiple SlotView components found."); return; }
            target = candidate;
        }
        var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>("Assets/SL-RE/Animations/sheild_atlas.spriteatlasv2");
        if (target == null || atlas == null)
        {
            Debug.LogError("[RomanShieldSetup] SlotView or Shield atlas is unavailable.");
            return;
        }
        var paths = new System.Collections.Generic.HashSet<string>();
        foreach (Object packable in UnityEditor.U2D.SpriteAtlasExtensions.GetPackables(atlas))
            paths.Add(AssetDatabase.GetAssetPath(packable));
        var frames = new Sprite[31];
        for (int i = 0; i < frames.Length; i++)
        {
            string path = "Assets/SL-RE/Animations/Shield/Shield_" + i.ToString("D5") + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null || !paths.Contains(path))
            {
                Debug.LogError("[RomanShieldSetup] Missing frame or atlas membership: " + path);
                return;
            }
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                settings.spriteMeshType != SpriteMeshType.FullRect || settings.spriteAlignment != (int)SpriteAlignment.Center ||
                width != 400 || height != 400 || sprites.Length != 1 ||
                sprites[0].rect != new Rect(0, 0, 400, 400) || sprites[0].pivot != new Vector2(200, 200))
            {
                Debug.LogError("[RomanShieldSetup] Invalid Single/Full Rect/centered 400×400 frame: " + path);
                return;
            }
            frames[i] = sprites[0];
        }
        var serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty("cascadeShieldFrames");
        if (property == null) { Debug.LogError("[RomanShieldSetup] SlotView Shield field is unavailable."); return; }
        property.arraySize = frames.Length;
        for (int i = 0; i < frames.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        serialized.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene)) Debug.Log("[RomanShieldSetup] Validated and saved all 31 Shield frames.");
        else Debug.LogError("[RomanShieldSetup] Scene save failed; references remain unsaved.");
    }

    [InitializeOnLoadMethod]
    private static void ScheduleFireComboSetup()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty) return;
            UIManager manager = null;
            foreach (UIManager candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != scene) continue;
                if (manager != null) return;
                manager = candidate;
            }
            if (manager == null) return;
            var serialized = new SerializedObject(manager);
            var fire = serialized.FindProperty("cascadeJewelFire");
            var combo = serialized.FindProperty("cascadeComboBoard");
            if (fire != null && combo != null && fire.objectReferenceValue == null && combo.objectReferenceValue == null)
                SetUpFireAndCombo();
        };
    }

    // Temporary setup menu; remove the attribute after the scene is configured.
    [MenuItem("Tools/Setup Roman Fire and Combo Presentation")]
    public static void SetUpFireAndCombo()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanCascadeUI] Open GameScene in Edit Mode and save existing changes first.");
            return;
        }
        var fireData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/SL-RE/Animations/fire/fire/Free_Spin_Fire_SkeletonData.asset");
        var comboData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/SL-RE/Animations/combo_board/combo_board/combo_board_SkeletonData.asset");
        if (!ValidatePresentationAsset(fireData, new[] { "win_1", "win_2", "win_3", "win_4", "win_5" }) ||
            !ValidatePresentationAsset(comboData, new[] { "combo_left", "combo_right" })) return;
        Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Spine/Runtime/spine-unity/Materials/UI-PMATexture/SkeletonGraphicDefault.mat");
        if (material == null || material.shader == null || !material.HasProperty("_Stencil"))
        {
            Debug.LogError("[RomanCascadeUI] Mask-compatible Spine UI material is missing.");
            return;
        }
        Transform slot = null;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "MainCanvas") slot = root.transform.Find("BG/SlotBG/SlotObject");
        Transform bar = slot != null ? slot.Find("FreeSpinBar") : null;
        UIManager manager = null;
        foreach (UIManager candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.gameObject.scene != scene) continue;
            if (manager != null) { Debug.LogError("[RomanCascadeUI] Multiple UIManagers found."); return; }
            manager = candidate;
        }
        if (slot == null || bar == null || manager == null || slot.Find("SlotHolder") == null)
        {
            Debug.LogError("[RomanCascadeUI] Existing slot, reel window, bar, or UIManager missing.");
            return;
        }
        Transform oldFire = bar.Find("CascadeJewelFire");
        Transform oldCombo = slot.Find("CascadeComboBoard");
        if (CountNamedChildren(bar, "CascadeJewelFire") > 1 || CountNamedChildren(slot, "CascadeComboBoard") > 1 ||
            (oldFire != null && oldFire.GetComponent<SkeletonGraphic>() == null) ||
            (oldCombo != null && (oldCombo.GetComponent<SkeletonGraphic>() == null ||
                oldCombo.Find("ComboNumber") == null || oldCombo.Find("ComboAmount") == null ||
                oldCombo.Find("ComboNumber").GetComponent<TMP_Text>() == null ||
                oldCombo.Find("ComboAmount").GetComponent<TMP_Text>() == null)))
        {
            Debug.LogError("[RomanCascadeUI] Conflicting existing presentation objects; scene unchanged.");
            return;
        }
        var serialized = new SerializedObject(manager);
        var fireProperty = serialized.FindProperty("cascadeJewelFire");
        var comboProperty = serialized.FindProperty("cascadeComboBoard");
        var numberProperty = serialized.FindProperty("cascadeComboNumber");
        var amountProperty = serialized.FindProperty("cascadeComboAmount");
        var baseTextProperty = serialized.FindProperty("winAmountText");
        TMP_Text baseText = baseTextProperty != null ? baseTextProperty.objectReferenceValue as TMP_Text : null;
        TMP_FontAsset font = baseText != null ? baseText.font : TMP_Settings.defaultFontAsset;
        if (fireProperty == null || comboProperty == null || numberProperty == null || amountProperty == null || font == null ||
            (fireProperty.objectReferenceValue != null && (oldFire == null || fireProperty.objectReferenceValue != oldFire.GetComponent<SkeletonGraphic>())) ||
            (comboProperty.objectReferenceValue != null && (oldCombo == null || comboProperty.objectReferenceValue != oldCombo.GetComponent<SkeletonGraphic>())) ||
            (numberProperty.objectReferenceValue != null && (oldCombo == null || numberProperty.objectReferenceValue != oldCombo.Find("ComboNumber").GetComponent<TMP_Text>())) ||
            (amountProperty.objectReferenceValue != null && (oldCombo == null || amountProperty.objectReferenceValue != oldCombo.Find("ComboAmount").GetComponent<TMP_Text>())))
        {
            Debug.LogError("[RomanCascadeUI] Missing UI fields/font or existing presentation references; scene unchanged.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        try
        {
            var reelWindow = (RectTransform)slot.Find("SlotHolder");
            var slotRect = (RectTransform)slot;
            Vector2 reelCenter = slot.InverseTransformPoint(reelWindow.TransformPoint(reelWindow.rect.center));
            reelCenter -= slotRect.rect.center;
            SkeletonGraphic fire = oldFire != null ? oldFire.GetComponent<SkeletonGraphic>() :
                CreatePresentationGraphic("CascadeJewelFire", bar, fireData, material,
                    new Vector2(0.5f, 1f), new Vector2(0f, 80f), new Vector2(150f, 150f));
            SkeletonGraphic combo = oldCombo != null ? oldCombo.GetComponent<SkeletonGraphic>() :
                CreatePresentationGraphic("CascadeComboBoard", slot, comboData, material,
                    new Vector2(0.5f, 0.5f), reelCenter, new Vector2(1200f, 675f));
            TMP_Text number = oldCombo != null ? oldCombo.Find("ComboNumber").GetComponent<TMP_Text>() :
                CreatePresentationText("ComboNumber", combo.transform, font, new Vector2(120f, 45f), 58f);
            TMP_Text amount = oldCombo != null ? oldCombo.Find("ComboAmount").GetComponent<TMP_Text>() :
                CreatePresentationText("ComboAmount", combo.transform, font, new Vector2(0f, -55f), 64f);
            if (fire.skeletonDataAsset != fireData || combo.skeletonDataAsset != comboData ||
                fire.material != material || combo.material != material)
                throw new System.Exception("Existing presentation uses different assets or material.");
            fire.Initialize(false);
            combo.Initialize(false);
            if (!fire.IsValid || !combo.IsValid) throw new System.Exception("SkeletonGraphic initialization failed.");
            fire.gameObject.SetActive(false);
            combo.gameObject.SetActive(false);
            fireProperty.objectReferenceValue = fire;
            comboProperty.objectReferenceValue = combo;
            numberProperty.objectReferenceValue = number;
            amountProperty.objectReferenceValue = amount;
            serialized.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Scene save failed.");
            Debug.Log("[RomanCascadeUI] Saved Fire and Combo presentation references.");
        }
        catch (System.Exception exception)
        {
            Undo.RevertAllDownToGroup(group);
            Debug.LogError("[RomanCascadeUI] Setup failed: " + exception.Message);
        }
    }

    private static int CountNamedChildren(Transform parent, string name)
    {
        int count = 0;
        foreach (Transform child in parent) if (child.name == name) count++;
        return count;
    }

    private static bool ValidatePresentationAsset(SkeletonDataAsset asset, string[] animationNames)
    {
        var data = asset != null ? asset.GetSkeletonData(false) : null;
        if (data == null || data.Width <= 0f || data.Height <= 0f || asset.atlasAssets == null ||
            asset.atlasAssets.Length != 1 || asset.atlasAssets[0] == null || asset.atlasAssets[0].MaterialCount != 1 ||
            asset.atlasAssets[0].PrimaryMaterial == null || asset.atlasAssets[0].PrimaryMaterial.mainTexture == null)
        {
            Debug.LogError("[RomanCascadeUI] Missing or invalid Spine skeleton, atlas, material or texture.");
            return false;
        }
        foreach (string name in animationNames)
            if (data.FindAnimation(name) == null || data.FindAnimation(name).Duration <= 0f)
            {
                Debug.LogError("[RomanCascadeUI] Missing animation " + name);
                return false;
            }
        return true;
    }

    private static SkeletonGraphic CreatePresentationGraphic(string name, Transform parent, SkeletonDataAsset data,
        Material material, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(SkeletonGraphic));
        Undo.RegisterCreatedObjectUndo(go, "Create Roman cascade presentation");
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
        var graphic = go.GetComponent<SkeletonGraphic>();
        graphic.skeletonDataAsset = data;
        graphic.material = material;
        graphic.startingAnimation = "";
        graphic.startingLoop = false;
        graphic.raycastTarget = false;
        graphic.Initialize(true);
        return graphic;
    }

    private static TMP_Text CreatePresentationText(string name, Transform parent, TMP_FontAsset font, Vector2 position, float size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(go, "Create Roman cascade text");
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(500f, 90f);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.text = "";
        return text;
    }

    [InitializeOnLoadMethod]
    private static void AssignFrameEffectsIfUnconfigured()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty) return;
            SlotView target = null;
            foreach (SlotView candidate in Object.FindObjectsByType<SlotView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != scene) continue;
                if (target != null) return;
                target = candidate;
            }
            if (target == null) return;
            var serialized = new SerializedObject(target);
            SerializedProperty slash = serialized.FindProperty("cascadeSlashFrames");
            SerializedProperty fracture = serialized.FindProperty("cascadeFractureFrames");
            if (slash != null && fracture != null && slash.arraySize == 0 && fracture.arraySize == 0)
                SetUpFrameEffects();
        };
    }

    public static void SetUpFrameEffects()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanCascadeFrames] Open the production scene in Edit Mode and save existing changes first.");
            return;
        }
        SlotView target = null;
        foreach (SlotView candidate in Object.FindObjectsByType<SlotView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.gameObject.scene != scene) continue;
            if (target != null) { Debug.LogError("[RomanCascadeFrames] Multiple SlotView components found."); return; }
            target = candidate;
        }
        if (target == null) { Debug.LogError("[RomanCascadeFrames] SlotView not found."); return; }
        if (!TryLoadFrames("Assets/SL-RE/Animations/Blue Slash 1/Blue Ray_", 1, 8, 500, 800,
                "Assets/SL-RE/Animations/Slash.spriteatlasv2", out Sprite[] slash) ||
            !TryLoadFrames("Assets/SL-RE/Animations/Cell fracture 1/Cell fracture_", 0, 14, 500, 500,
                "Assets/SL-RE/Animations/cell_fracture.spriteatlasv2", out Sprite[] fracture)) return;

        var serialized = new SerializedObject(target);
        SerializedProperty slashProperty = serialized.FindProperty("cascadeSlashFrames");
        SerializedProperty fractureProperty = serialized.FindProperty("cascadeFractureFrames");
        if (slashProperty == null || fractureProperty == null)
        {
            Debug.LogError("[RomanCascadeFrames] SlotView frame fields are unavailable.");
            return;
        }
        slashProperty.arraySize = slash.Length;
        for (int i = 0; i < slash.Length; i++) slashProperty.GetArrayElementAtIndex(i).objectReferenceValue = slash[i];
        fractureProperty.arraySize = fracture.Length;
        for (int i = 0; i < fracture.Length; i++) fractureProperty.GetArrayElementAtIndex(i).objectReferenceValue = fracture[i];
        serialized.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene)) Debug.Log("[RomanCascadeFrames] Validated and saved all 22 frames.");
        else Debug.LogError("[RomanCascadeFrames] Scene save failed; references remain unsaved.");
    }

    private static bool TryLoadFrames(string prefix, int first, int count, int width, int height,
        string atlasPath, out Sprite[] frames)
    {
        frames = new Sprite[count];
        SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        if (atlas == null) { Debug.LogError("[RomanCascadeFrames] Atlas not imported: " + atlasPath); return false; }
        var paths = new System.Collections.Generic.HashSet<string>();
        foreach (Object packable in UnityEditor.U2D.SpriteAtlasExtensions.GetPackables(atlas))
            paths.Add(AssetDatabase.GetAssetPath(packable));
        for (int i = 0; i < count; i++)
        {
            string path = prefix + (first + i).ToString("D5") + ".png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null || !paths.Contains(path))
            {
                Debug.LogError("[RomanCascadeFrames] Frame or atlas membership missing: " + path);
                return false;
            }
            importer.GetSourceTextureWidthAndHeight(out int actualWidth, out int actualHeight);
            if (actualWidth != width || actualHeight != height)
            {
                Debug.LogError("[RomanCascadeFrames] Unexpected source dimensions: " + path);
                return false;
            }
        }
        for (int i = 0; i < count; i++)
        {
            string path = prefix + (first + i).ToString("D5") + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                settings.spriteMeshType != SpriteMeshType.FullRect || settings.spriteAlignment != (int)SpriteAlignment.Center)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            Sprite[] imported = System.Array.FindAll(AssetDatabase.LoadAllAssetsAtPath(path), item => item is Sprite)
                .OfType<Sprite>().ToArray();
            if (imported.Length != 1 || imported[0].rect != new Rect(0, 0, width, height) ||
                imported[0].pivot != new Vector2(width * 0.5f, height * 0.5f))
            {
                Debug.LogError("[RomanCascadeFrames] Frame is not a single centered full-frame sprite: " + path);
                return false;
            }
            frames[i] = imported[0];
        }
        return true;
    }

    [InitializeOnLoadMethod]
    private static void AssignIfUnconfigured()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
                return;
            SlotView target = null;
            foreach (SlotView candidate in Object.FindObjectsByType<SlotView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != scene) continue;
                if (target != null) return;
                target = candidate;
            }
            if (target == null) return;
            var serialized = new SerializedObject(target);
            SerializedProperty references = serialized.FindProperty("romanCascadeWinAssets");
            SerializedProperty materialReference = serialized.FindProperty("romanCascadeSkeletonGraphicMaterial");
            if (references == null || materialReference == null || materialReference.objectReferenceValue != null) return;
            for (int i = 0; i < references.arraySize; i++)
                if (references.GetArrayElementAtIndex(i).objectReferenceValue != null) return;
            SetUp();
        };
    }

    public static void SetUp()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanCascadeSpineSetup] Open the production scene in Edit Mode and save existing changes first.");
            return;
        }

        SkeletonDataAsset[] assets = new SkeletonDataAsset[9];
        AtlasAssetBase sharedAtlas = null;
        for (int i = 0; i < SymbolIds.Length; i++)
        {
            SkeletonDataAsset asset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(AssetFolder + Names[i] + "_SkeletonData.asset");
            Spine.SkeletonData data = asset != null ? asset.GetSkeletonData(false) : null;
            Spine.Animation animation = data?.FindAnimation(Names[i]);
            if (animation == null || animation.Duration <= 0f || data.Width <= 0f || data.Height <= 0f ||
                asset.atlasAssets == null || asset.atlasAssets.Length != 1 || asset.atlasAssets[0] == null ||
                asset.atlasAssets[0].MaterialCount != 1 || asset.atlasAssets[0].PrimaryMaterial == null ||
                asset.atlasAssets[0].PrimaryMaterial.mainTexture == null)
            {
                Debug.LogError("[RomanCascadeSpineSetup] Missing or invalid skeleton, animation, atlas, material or texture: " + Names[i]);
                return;
            }
            if (sharedAtlas != null && asset.atlasAssets[0] != sharedAtlas)
            {
                Debug.LogError("[RomanCascadeSpineSetup] The Roman symbol assets do not share the expected atlas.");
                return;
            }
            sharedAtlas = asset.atlasAssets[0];
            assets[SymbolIds[i]] = asset;
        }

        Material material = null;
        foreach (string guid in AssetDatabase.FindAssets("SkeletonGraphicDefault t:Material"))
        {
            Material candidate = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            if (candidate != null && candidate.name == "SkeletonGraphicDefault" && candidate.shader != null &&
                candidate.HasProperty("_Stencil") && candidate.HasProperty("_StencilComp"))
            {
                material = candidate;
                break;
            }
        }
        if (material == null)
        {
            Debug.LogError("[RomanCascadeSpineSetup] Spine UI material SkeletonGraphicDefault is missing.");
            return;
        }

        SlotView target = null;
        foreach (SlotView candidate in Object.FindObjectsByType<SlotView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.gameObject.scene != scene) continue;
            if (target != null)
            {
                Debug.LogError("[RomanCascadeSpineSetup] More than one SlotView exists in the production scene.");
                return;
            }
            target = candidate;
        }
        if (target == null)
        {
            Debug.LogError("[RomanCascadeSpineSetup] SlotView was not found in the production scene.");
            return;
        }

        var serialized = new SerializedObject(target);
        SerializedProperty references = serialized.FindProperty("romanCascadeWinAssets");
        SerializedProperty materialReference = serialized.FindProperty("romanCascadeSkeletonGraphicMaterial");
        if (references == null || materialReference == null)
        {
            Debug.LogError("[RomanCascadeSpineSetup] SlotView animation fields are unavailable.");
            return;
        }
        if (references.arraySize < assets.Length) references.arraySize = assets.Length;
        foreach (int id in SymbolIds) references.GetArrayElementAtIndex(id).objectReferenceValue = assets[id];
        materialReference.objectReferenceValue = material;
        serialized.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene))
            Debug.Log("[RomanCascadeSpineSetup] Validated and saved all six Roman Spine references.");
        else
            Debug.LogError("[RomanCascadeSpineSetup] Scene could not be saved; references remain unsaved.");
    }
}
