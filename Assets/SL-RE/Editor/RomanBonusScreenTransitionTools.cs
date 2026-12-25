using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor-only setup and Play Mode preview commands for the Roman Bonus screen
/// transition. This utility never sends a request, mutates runtime gameplay
/// state, or creates scene objects.
/// </summary>
internal static class RomanBonusScreenTransitionTools
{
    private const string ScenePath = "Assets/SL-JOL/Scenes/GameScene.unity";
    private const string MenuRoot = "Roman Empire/Bonus Game/";
    private const string StartButtonAssetPath = "Assets/SL-RE/UI/PNG's/Start_Button.png";

    private static void AssignScreenTransitionReferences()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("[RomanBonusPreview] Exit Play Mode before assigning scene references.");
            return;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.path != ScenePath)
        {
            Debug.LogWarning($"[RomanBonusPreview] Open {ScenePath} before assigning Roman Bonus transition references.");
            return;
        }

        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            Debug.LogError("[RomanBonusPreview] UIManager was not found in the active GameScene.");
            return;
        }

        GameObject landscape = GameObject.Find("MainCanvas/BG/LandScapeIMG");
        GameObject portrait = GameObject.Find("MainCanvas/BG/PortraitIMG");
        GameObject freeSpinsLandscape = GameObject.Find("MainCanvas/BG/FreeSpinsLandscapeBG");
        GameObject freeSpinsPortrait = GameObject.Find("MainCanvas/BG/FreeSpinsPortraitBG");
        GameObject curtains = GameObject.Find("MainCanvas/BG/Curtains");
        Image startButtonImage = GameObject.Find(
            "MainCanvas/BG/LionWarriorBonusVisuals/BonusBottomUI/StartButton")?.GetComponent<Image>();
        Sprite orangeStart = LoadSprite("Start_Button_2");
        Sprite greyButton = LoadSprite("Start_Button_1");

        if (landscape == null || portrait == null || freeSpinsLandscape == null || curtains == null ||
            startButtonImage == null || orangeStart == null || greyButton == null)
        {
            Debug.LogError("[RomanBonusPreview] Required Bonus transition references are missing. " +
                "Expected LandScapeIMG, PortraitIMG, FreeSpinsLandscapeBG, Curtains, StartButton Image, " +
                "and Start_Button_2 / Start_Button_1 sprites.");
            return;
        }

        SerializedObject serializedUiManager = new SerializedObject(uiManager);
        Assign(serializedUiManager, "romanBonusLandscapeBackground", landscape);
        Assign(serializedUiManager, "romanBonusPortraitBackground", portrait);
        Assign(serializedUiManager, "romanBonusFreeSpinsLandscapeBackground", freeSpinsLandscape);
        Assign(serializedUiManager, "romanBonusFreeSpinsPortraitBackground", freeSpinsPortrait);
        Assign(serializedUiManager, "romanBonusCurtains", curtains);
        Assign(serializedUiManager, "romanBonusStartButtonImage", startButtonImage);
        Assign(serializedUiManager, "romanBonusOrangeStartSprite", orangeStart);
        Assign(serializedUiManager, "romanBonusGreyButtonSprite", greyButton);
        serializedUiManager.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(uiManager);
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);

        string portraitStatus = freeSpinsPortrait != null ? "assigned" : "not found (optional reference remains null)";
        Debug.Log($"[RomanBonusPreview] Assigned Roman Bonus transition references and saved {ScenePath}. " +
            $"FreeSpinsPortraitBG: {portraitStatus}.");
    }

    private static bool ValidatePreviewOpen()
    {
        return EditorApplication.isPlaying;
    }

    private static void PreviewOpen()
    {
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            Debug.LogError("[RomanBonusPreview] UIManager was not found in Play Mode.");
            return;
        }

        uiManager.OpenBonusGame();
        Debug.Log("[RomanBonusPreview] Opened Roman Bonus screen preview. No backend request was sent.");
    }

    private static bool ValidatePreviewClose()
    {
        return EditorApplication.isPlaying;
    }

    private static void PreviewClose()
    {
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            Debug.LogError("[RomanBonusPreview] UIManager was not found in Play Mode.");
            return;
        }

        uiManager.EndBonusGame();
        Debug.Log("[RomanBonusPreview] Closed Roman Bonus screen preview. No backend request was sent.");
    }

    private static Sprite LoadSprite(string spriteName)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(StartButtonAssetPath))
        {
            if (asset is Sprite sprite && sprite.name == spriteName)
            {
                return sprite;
            }
        }

        Debug.LogError($"[RomanBonusPreview] Sprite '{spriteName}' was not found in {StartButtonAssetPath}.");
        return null;
    }

    private static void Assign(SerializedObject serializedObject, string propertyName, Object value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            Debug.LogError($"[RomanBonusPreview] UIManager field '{propertyName}' was not found.");
            return;
        }

        property.objectReferenceValue = value;
    }
}
