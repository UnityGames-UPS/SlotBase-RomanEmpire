using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Spine.Unity;

/// <summary>One-shot setup for the existing Roman Bonus screen.</summary>
public static class BonusCoinShowerSetup
{
    private const string ScenePath = "Assets/SL-JOL/Scenes/GameScene.unity";
    private const string DataPath = "Assets/SL-RE/Animations/bonus_coin_shower/bonus_coin_shower_SkeletonData.asset";
    private const string RootPath = "MainCanvas/BG/LionWarriorBonusVisuals";

    [InitializeOnLoadMethod]
    private static void ScheduleAutomaticSetup()
    {
        EditorApplication.delayCall += () =>
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
                return;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name != "MainCanvas") continue;
                var bonusRoot = root.transform.Find("BG/LionWarriorBonusVisuals");
                if (bonusRoot != null && bonusRoot.Find("BonusCoinShower") != null) return;
            }
            SetUp();
        };
    }

    public static void SetUp()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("[BonusCoinShowerSetup] Exit Play Mode before setup.");
            return;
        }
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[BonusCoinShowerSetup] Open GameScene and save its existing changes before setup.");
            return;
        }
        var data = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(DataPath);
        var skeleton = data != null ? data.GetSkeletonData(false) : null;
        if (skeleton == null || skeleton.FindAnimation("bonus_coin_shower") == null)
        {
            Debug.LogError("[BonusCoinShowerSetup] Imported Spine skeleton or animation is unavailable; scene unchanged.");
            return;
        }
        Material material = null;
        foreach (string guid in AssetDatabase.FindAssets("SkeletonGraphicDefault t:Material"))
        {
            var candidate = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            if (candidate != null && candidate.name == "SkeletonGraphicDefault") { material = candidate; break; }
        }
        if (material == null)
        {
            Debug.LogError("[BonusCoinShowerSetup] Spine SkeletonGraphicDefault material is missing; scene unchanged.");
            return;
        }
        // Find inactive Bonus root through the scene hierarchy.
        Transform root = null;
        foreach (var sceneRoot in scene.GetRootGameObjects())
            if (sceneRoot.name == "MainCanvas") root = sceneRoot.transform.Find("BG/LionWarriorBonusVisuals");
        UIManager[] managers = Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        UIManager manager = null;
        foreach (var candidate in managers)
            if (candidate.gameObject.scene == scene) { if (manager != null) { Debug.LogError("[BonusCoinShowerSetup] Multiple UIManagers; scene unchanged."); return; } manager = candidate; }
        if (root == null || manager == null)
        {
            Debug.LogError("[BonusCoinShowerSetup] Bonus root or UIManager missing; scene unchanged.");
            return;
        }
        Transform existing = root.Find("BonusCoinShower");
        int matchingChildren = 0;
        foreach (Transform child in root) if (child.name == "BonusCoinShower") matchingChildren++;
        if (matchingChildren > 1 || (existing != null && existing.GetComponent<SkeletonGraphic>() == null))
        {
            Debug.LogError("[BonusCoinShowerSetup] Conflicting BonusCoinShower objects; scene unchanged.");
            return;
        }
        var serialized = new SerializedObject(manager);
        var property = serialized.FindProperty("romanBonusCoinShower");
        if (property == null) { Debug.LogError("[BonusCoinShowerSetup] UIManager field unavailable; scene unchanged."); return; }
        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        SkeletonGraphic graphic;
        if (existing == null)
        {
            var go = new GameObject("BonusCoinShower", typeof(RectTransform), typeof(CanvasRenderer), typeof(SkeletonGraphic));
            Undo.RegisterCreatedObjectUndo(go, "Create Bonus Coin Shower");
            go.transform.SetParent(root, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 80f);
            rect.sizeDelta = new Vector2(1000f, 600f);
            rect.localScale = Vector3.one * 45f;
            rect.SetSiblingIndex(1);
            graphic = go.GetComponent<SkeletonGraphic>();
        }
        else graphic = existing.GetComponent<SkeletonGraphic>();
        Undo.RecordObject(graphic, "Configure Bonus Coin Shower");
        graphic.skeletonDataAsset = data;
        graphic.material = material;
        graphic.startingAnimation = "";
        graphic.startingLoop = false;
        graphic.raycastTarget = false;
        graphic.Initialize(true);
        if (!graphic.IsValid)
        {
            Undo.RevertAllDownToGroup(undoGroup);
            Debug.LogError("[BonusCoinShowerSetup] SkeletonGraphic failed validation; setup reverted.");
            return;
        }
        graphic.gameObject.SetActive(false);
        property.objectReferenceValue = graphic;
        serialized.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene))
            Debug.Log("[BonusCoinShowerSetup] Configured and saved " + RootPath + "/BonusCoinShower.");
        else Debug.LogError("[BonusCoinShowerSetup] Could not save GameScene; setup remains unsaved.");
    }
}
