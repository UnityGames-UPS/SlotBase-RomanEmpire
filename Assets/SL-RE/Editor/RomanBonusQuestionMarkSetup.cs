using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class RomanBonusQuestionMarkSetup
{
    private const string ScenePath = "Assets/SL-JOL/Scenes/GameScene.unity";
    private const string FrameDir = "Assets/SL-RE/Animations/Question mark 1";
    private const string ClipPath = "Assets/SL-RE/Animations/RomanBonusQuestionMark.anim";
    private const string ControllerPath = "Assets/SL-RE/Animations/RomanBonusQuestionMark.controller";
    private const int FrameCount = 48;
    private const float Fps = 24f;

    public static void SetUp()
    {
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded || scene.isDirty)
        {
            Debug.LogError("[RomanBonusQuestionSetup] Open GameScene in Edit Mode and save existing changes first.");
            return;
        }
        var sprites = new Sprite[FrameCount];
        for (int i = 0; i < FrameCount; i++)
        {
            string path = $"{FrameDir}/Question mark_{i:D5}.png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            var settings = new TextureImporterSettings();
            if (importer == null) { Debug.LogError($"[RomanBonusQuestionSetup] Missing importer: {path}"); return; }
            importer.ReadTextureSettings(settings);
            importer.GetSourceTextureWidthAndHeight(out int sourceWidth, out int sourceHeight);
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                settings.spriteMeshType != SpriteMeshType.FullRect || sprites[i] == null ||
                sourceWidth != 400 || sourceHeight != 400 ||
                sprites[i].rect != new Rect(0, 0, 400, 400) ||
                sprites[i].pivot != new Vector2(200, 200))
            {
                string spriteRect = sprites[i] != null ? sprites[i].rect.ToString() : "<missing>";
                string spritePivot = sprites[i] != null ? sprites[i].pivot.ToString() : "<missing>";
                string textureSize = sprites[i] != null && sprites[i].texture != null
                    ? $"{sprites[i].texture.width}x{sprites[i].texture.height}" : "<missing>";
                Debug.LogError($"[RomanBonusQuestionSetup] Invalid frame: {path}; " +
                    $"source={sourceWidth}x{sourceHeight}, spriteTexture={textureSize}, " +
                    $"spriteRect={spriteRect}, pivot={spritePivot}, textureType={importer.textureType}, " +
                    $"spriteMode={importer.spriteImportMode}, meshType={settings.spriteMeshType}.");
                return;
            }
        }
        UIManager manager = null;
        foreach (var candidate in Object.FindObjectsByType<UIManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (candidate.gameObject.scene == scene)
            {
                if (manager != null) { Debug.LogError("[RomanBonusQuestionSetup] Multiple UIManagers found."); return; }
                manager = candidate;
            }
        if (manager == null) { Debug.LogError("[RomanBonusQuestionSetup] UIManager not found."); return; }
        var serialized = new SerializedObject(manager);
        var images = serialized.FindProperty("romanBonusMysteryOptionImages");
        var buttons = serialized.FindProperty("romanBonusMysteryOptionButtons");
        var animatorRefs = serialized.FindProperty("romanBonusQuestionMarkAnimators");
        if (images == null || buttons == null || animatorRefs == null || images.arraySize != 3 || buttons.arraySize != 3)
        { Debug.LogError("[RomanBonusQuestionSetup] Expected three existing Image/Button references."); return; }
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath);
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if ((AssetDatabase.LoadMainAssetAtPath(ClipPath) != null && clip == null) ||
            (AssetDatabase.LoadMainAssetAtPath(ControllerPath) != null && controller == null))
        { Debug.LogError("[RomanBonusQuestionSetup] An animation asset path is occupied."); return; }
        var binding = EditorCurveBinding.PPtrCurve("", typeof(Image), "m_Sprite");
        if (clip != null)
        {
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            if (keys == null || keys.Length != FrameCount + 1 || !clip.isLooping || Mathf.Abs(clip.frameRate - Fps) > 0.01f)
            { Debug.LogError("[RomanBonusQuestionSetup] Existing clip is incompatible; not overwriting it."); return; }
            for (int i = 0; i <= FrameCount; i++)
                if (keys[i].value != sprites[i % FrameCount] || Mathf.Abs(keys[i].time - i / Fps) > 0.0001f)
                { Debug.LogError("[RomanBonusQuestionSetup] Existing clip frames differ; not overwriting it."); return; }
        }
        if (controller != null && (clip == null || controller.layers.Length != 1 ||
            controller.layers[0].stateMachine.defaultState == null ||
            controller.layers[0].stateMachine.defaultState.name != "QuestionMarkLoop" ||
            controller.layers[0].stateMachine.defaultState.motion != clip))
        { Debug.LogError("[RomanBonusQuestionSetup] Existing controller is incompatible; not overwriting it."); return; }

        Transform orbs = null;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "MainCanvas") orbs = root.transform.Find("BG/LionWarriorBonusVisuals/MysteryOrbs");
        if (orbs == null) { Debug.LogError("[RomanBonusQuestionSetup] MysteryOrbs hierarchy not found."); return; }
        string[] optionNames = { "Orb_1", "Orb_1 (1)", "Orb_1 (2)" };
        var options = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            options[i] = images.GetArrayElementAtIndex(i).objectReferenceValue as Image;
            var button = buttons.GetArrayElementAtIndex(i).objectReferenceValue as Button;
            if (options[i] == null || button == null || options[i].gameObject != button.gameObject ||
                options[i].gameObject.scene != scene || options[i].transform != orbs.Find(optionNames[i]) ||
                options[i].GetComponents<Animator>().Length > 1)
            { Debug.LogError($"[RomanBonusQuestionSetup] Invalid option {i} references."); return; }
            var existing = options[i].GetComponent<Animator>();
            if (existing != null && existing.runtimeAnimatorController != null && existing.runtimeAnimatorController != controller)
            { Debug.LogError($"[RomanBonusQuestionSetup] Option {i} already has a different Animator controller."); return; }
        }
        if (clip == null)
        {
            clip = new AnimationClip { name = "RomanBonusQuestionMark", frameRate = Fps, wrapMode = WrapMode.Loop };
            var keys = new ObjectReferenceKeyframe[FrameCount + 1];
            for (int i = 0; i < keys.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / Fps, value = sprites[i % FrameCount] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, ClipPath);
        }
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            var state = controller.layers[0].stateMachine.AddState("QuestionMarkLoop");
            state.motion = clip;
            controller.layers[0].stateMachine.defaultState = state;
        }
        animatorRefs.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            var animator = options[i].GetComponent<Animator>();
            if (animator == null) animator = Undo.AddComponent<Animator>(options[i].gameObject);
            Undo.RecordObject(animator, "Configure Bonus question animation");
            animator.runtimeAnimatorController = controller;
            animator.enabled = false;
            animatorRefs.GetArrayElementAtIndex(i).objectReferenceValue = animator;
        }
        serialized.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene))
            Debug.Log("[RomanBonusQuestionSetup] Saved 48-frame animation and three option references.");
        else Debug.LogError("[RomanBonusQuestionSetup] Scene save failed; changes remain unsaved.");
    }
}
