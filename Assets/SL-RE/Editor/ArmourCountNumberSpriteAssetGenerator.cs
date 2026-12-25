using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;

/// <summary>
/// Generates the TMP sprite asset for the already-sliced Armour Count number sheet.
/// It never changes the source texture, its import settings, or its slice metadata.
/// </summary>
[InitializeOnLoad]
public static class ArmourCountNumberSpriteAssetGenerator
{
    private const string SourceTexturePath = "Assets/SL-RE/UI/PNG's/Armour_Count_Numbers.png";
    private const string OutputFolderPath = "Assets/SL-RE/UI/TMP";
    private const string OutputAssetPath = OutputFolderPath + "/Armour_Count_Numbers_SpriteAsset.asset";

    // Digit -> existing manually-created source sprite name.
    private static readonly string[] SourceSpriteNames =
    {
        "Armour_Count_Numbers_9",
        "Armour_Count_Numbers_0",
        "Armour_Count_Numbers_1",
        "Armour_Count_Numbers_2",
        "Armour_Count_Numbers_3",
        "Armour_Count_Numbers_4",
        "Armour_Count_Numbers_5",
        "Armour_Count_Numbers_6",
        "Armour_Count_Numbers_7",
        "Armour_Count_Numbers_8"
    };

    static ArmourCountNumberSpriteAssetGenerator()
    {
        ScheduleGeneration();
    }

    public static void GenerateFromMenu()
    {
        GenerateIfNeeded();
    }

    private static void ScheduleGeneration()
    {
        EditorApplication.delayCall -= GenerateIfNeeded;
        EditorApplication.delayCall += GenerateIfNeeded;
    }

    private static void GenerateIfNeeded()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            ScheduleGeneration();
            return;
        }

        try
        {
            Texture2D sourceTexture;
            Sprite[] digitSprites;
            string validationError;
            if (!TryLoadAndValidateSource(out sourceTexture, out digitSprites, out validationError))
            {
                Debug.LogError("[ArmourCountTMP] Generation skipped: " + validationError);
                return;
            }

            TMP_SpriteAsset existingAsset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(OutputAssetPath);
            if (existingAsset != null)
            {
                if (IsValid(existingAsset, sourceTexture, digitSprites))
                {
                    Debug.Log("[ArmourCountTMP] Existing Armour Count TMP Sprite Asset is valid; no action taken.", existingAsset);
                }
                else
                {
                    Debug.LogError("[ArmourCountTMP] A TMP asset already exists at the output path but does not match the required digit mapping. It was left unchanged for safety.", existingAsset);
                }
                return;
            }

            if (TMP_Settings.instance == null)
            {
                Debug.LogError("[ArmourCountTMP] TMP Essential Resources are unavailable. No asset was created.");
                return;
            }

            Shader spriteShader = Shader.Find("TextMeshPro/Sprite");
            if (spriteShader == null)
            {
                Debug.LogError("[ArmourCountTMP] TextMeshPro/Sprite shader was not found. No asset was created.");
                return;
            }

            EnsureOutputFolder();
            CreateAsset(sourceTexture, digitSprites, spriteShader);
        }
        catch (Exception exception)
        {
            Debug.LogError("[ArmourCountTMP] Generation failed. No source artwork was modified.\n" + exception);
        }
    }

    private static bool TryLoadAndValidateSource(
        out Texture2D sourceTexture,
        out Sprite[] digitSprites,
        out string error)
    {
        sourceTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(SourceTexturePath);
        digitSprites = new Sprite[10];
        error = null;

        if (sourceTexture == null)
        {
            error = "Source texture was not found at " + SourceTexturePath;
            return false;
        }

        UnityEngine.Object[] sourceAssets = AssetDatabase.LoadAllAssetsAtPath(SourceTexturePath);
        Dictionary<string, Sprite> spritesByName = new Dictionary<string, Sprite>();
        int spriteCount = 0;
        foreach (UnityEngine.Object sourceAsset in sourceAssets)
        {
            Sprite sprite = sourceAsset as Sprite;
            if (sprite == null) continue;

            spriteCount++;
            if (!spritesByName.ContainsKey(sprite.name))
            {
                spritesByName.Add(sprite.name, sprite);
            }
        }

        if (spriteCount != 10)
        {
            error = "Expected exactly 10 source sprites, but found " + spriteCount + ".";
            return false;
        }

        for (int digit = 0; digit <= 9; digit++)
        {
            Sprite sprite;
            if (!spritesByName.TryGetValue(SourceSpriteNames[digit], out sprite))
            {
                error = "Required source sprite '" + SourceSpriteNames[digit] + "' for digit " + digit + " was not found.";
                return false;
            }

            if (sprite.texture != sourceTexture)
            {
                error = "Source sprite '" + sprite.name + "' does not belong to the expected texture.";
                return false;
            }

            digitSprites[digit] = sprite;
        }

        return true;
    }

    private static void CreateAsset(Texture2D sourceTexture, Sprite[] digitSprites, Shader spriteShader)
    {
        TMP_SpriteAsset spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
        spriteAsset.name = "Armour_Count_Numbers_SpriteAsset";
        spriteAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(spriteAsset.name);
        spriteAsset.spriteSheet = sourceTexture;

        for (int digit = 0; digit <= 9; digit++)
        {
            Sprite sprite = digitSprites[digit];
            TMP_SpriteGlyph glyph = new TMP_SpriteGlyph
            {
                index = (uint)digit,
                metrics = new GlyphMetrics(
                    sprite.rect.width,
                    sprite.rect.height,
                    -sprite.pivot.x,
                    sprite.rect.height - sprite.pivot.y,
                    sprite.rect.width),
                glyphRect = new GlyphRect(sprite.rect),
                scale = 1f,
                sprite = sprite
            };

            TMP_SpriteCharacter character = new TMP_SpriteCharacter((uint)('0' + digit), glyph)
            {
                name = digit.ToString(),
                scale = 1f
            };

            spriteAsset.spriteGlyphTable.Add(glyph);
            spriteAsset.spriteCharacterTable.Add(character);
        }

        Material material = new Material(spriteShader)
        {
            name = spriteAsset.name + " Material"
        };
        material.SetTexture(ShaderUtilities.ID_MainTex, sourceTexture);
        spriteAsset.material = material;

        AssetDatabase.CreateAsset(spriteAsset, OutputAssetPath);
        AssetDatabase.AddObjectToAsset(material, spriteAsset);

        SerializedObject serializedAsset = new SerializedObject(spriteAsset);
        serializedAsset.FindProperty("m_Version").stringValue = "1.1.0";
        serializedAsset.ApplyModifiedPropertiesWithoutUndo();

        spriteAsset.UpdateLookupTables();
        EditorUtility.SetDirty(spriteAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(OutputAssetPath);

        if (!IsValid(spriteAsset, sourceTexture, digitSprites))
        {
            AssetDatabase.DeleteAsset(OutputAssetPath);
            AssetDatabase.SaveAssets();
            Debug.LogError("[ArmourCountTMP] Generated asset failed validation and was removed.");
            return;
        }

        Selection.activeObject = spriteAsset;
        Debug.Log("[ArmourCountTMP] Created valid TMP Sprite Asset with digits 0-9 at " + OutputAssetPath, spriteAsset);
    }

    private static bool IsValid(TMP_SpriteAsset spriteAsset, Texture2D sourceTexture, Sprite[] digitSprites)
    {
        if (spriteAsset == null || spriteAsset.spriteSheet != sourceTexture ||
            spriteAsset.spriteCharacterTable == null || spriteAsset.spriteGlyphTable == null ||
            spriteAsset.spriteCharacterTable.Count != 10 || spriteAsset.spriteGlyphTable.Count != 10)
        {
            return false;
        }

        spriteAsset.UpdateLookupTables();
        for (int digit = 0; digit <= 9; digit++)
        {
            TMP_SpriteCharacter matchingCharacter = null;
            foreach (TMP_SpriteCharacter character in spriteAsset.spriteCharacterTable)
            {
                if (character != null && character.unicode == (uint)('0' + digit) && character.name == digit.ToString())
                {
                    matchingCharacter = character;
                    break;
                }
            }

            TMP_SpriteGlyph glyph = matchingCharacter != null ? matchingCharacter.glyph as TMP_SpriteGlyph : null;
            if (glyph == null || glyph.index != (uint)digit || glyph.sprite != digitSprites[digit])
            {
                return false;
            }
        }

        return spriteAsset.material != null && spriteAsset.material.mainTexture == sourceTexture;
    }

    private static void EnsureOutputFolder()
    {
        if (!AssetDatabase.IsValidFolder(OutputFolderPath))
        {
            AssetDatabase.CreateFolder("Assets/SL-RE/UI", "TMP");
        }
    }
}

/// <summary>Creates the Main Score TMP asset from its eleven existing slices.</summary>
[InitializeOnLoad]
public static class MainScoreNumbersSpriteAssetGenerator
{
    private const string SourcePath = "Assets/SL-RE/UI/PNG's/Main_Score_Numbers.png";
    private const string OutputPath = "Assets/SL-RE/UI/TMP/MainScoreNumbers_TMP_SpriteAsset.asset";
    private static readonly string[] CharacterNames = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "dot" };
    private static readonly int[] SourceIndices = { 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 10 };

    static MainScoreNumbersSpriteAssetGenerator()
    {
        EditorApplication.delayCall += Generate;
    }

    // Temporary fallback for cases where the Editor did not run the delayed setup.
    [MenuItem("Tools/Generate Main Score TMP Sprite Asset")]
    public static void Generate()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall -= Generate;
            EditorApplication.delayCall += Generate;
            return;
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[MainScoreTMP] Run setup in Edit Mode after the Editor finishes importing.");
            return;
        }
        bool created = false;
        try
        {
            var importer = AssetImporter.GetAtPath(SourcePath) as TextureImporter;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(SourcePath);
            if (importer == null || texture == null || importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Multiple)
                throw new InvalidOperationException("Source must be an imported Sprite texture in Multiple mode.");
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            if (width != 1024 || height != 1024) throw new InvalidOperationException("Unexpected source dimensions.");

            var byName = new Dictionary<string, Sprite>();
            foreach (UnityEngine.Object item in AssetDatabase.LoadAllAssetsAtPath(SourcePath))
            {
                if (!(item is Sprite sprite)) continue;
                if (byName.ContainsKey(sprite.name)) throw new InvalidOperationException("Duplicate source sprite name: " + sprite.name);
                byName.Add(sprite.name, sprite);
            }
            if (byName.Count != 11) throw new InvalidOperationException("Expected exactly 11 source slices; found " + byName.Count + ".");
            var sprites = new Sprite[11];
            for (int i = 0; i < sprites.Length; i++)
            {
                int sourceIndex = SourceIndices[i];
                string name = "Main_Score_Numbers_" + sourceIndex;
                if (!byName.TryGetValue(name, out Sprite sprite)) throw new InvalidOperationException("Missing slice " + name);
                Rect expected = new Rect((sourceIndex % 4) * 256, 683 - (sourceIndex / 4) * 341, 256, 341);
                if (sprite.texture != texture || sprite.rect != expected || sprite.pivot != new Vector2(128f, 170.5f))
                    throw new InvalidOperationException("Invalid bounds or pivot for " + name + ": " + sprite.rect);
                sprites[i] = sprite;
            }

            UnityEngine.Object existing = AssetDatabase.LoadMainAssetAtPath(OutputPath);
            if (existing != null)
            {
                if (existing is TMP_SpriteAsset valid && IsValid(valid, texture, sprites))
                    Debug.Log("[MainScoreTMP] Existing asset validated: " + OutputPath, valid);
                else Debug.LogError("[MainScoreTMP] Output path is occupied by an incompatible asset; no changes made.");
                return;
            }
            if (!AssetDatabase.IsValidFolder("Assets/SL-RE/UI/TMP") || TMP_Settings.instance == null)
                throw new InvalidOperationException("TMP output folder or TMP Essential Resources are missing.");
            Shader shader = Shader.Find("TextMeshPro/Sprite");
            if (shader == null) throw new InvalidOperationException("TextMeshPro/Sprite shader is missing.");

            var asset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
            asset.name = "MainScoreNumbers_TMP_SpriteAsset";
            asset.hashCode = TMP_TextUtilities.GetSimpleHashCode(asset.name);
            asset.spriteSheet = texture;
            for (int i = 0; i < sprites.Length; i++)
            {
                Sprite sprite = sprites[i];
                var glyph = new TMP_SpriteGlyph
                {
                    index = (uint)i,
                    metrics = new GlyphMetrics(sprite.rect.width, sprite.rect.height, -sprite.pivot.x,
                        sprite.rect.height - sprite.pivot.y, sprite.rect.width),
                    glyphRect = new GlyphRect(sprite.rect), scale = 1f, sprite = sprite
                };
                uint unicode = i < 10 ? (uint)('0' + i) : (uint)'.';
                var character = new TMP_SpriteCharacter(unicode, glyph) { name = CharacterNames[i], scale = 1f };
                asset.spriteGlyphTable.Add(glyph);
                asset.spriteCharacterTable.Add(character);
            }
            var material = new Material(shader) { name = asset.name + " Material" };
            material.SetTexture(ShaderUtilities.ID_MainTex, texture);
            asset.material = material;
            AssetDatabase.CreateAsset(asset, OutputPath);
            created = true;
            AssetDatabase.AddObjectToAsset(material, asset);
            var serialized = new SerializedObject(asset);
            var version = serialized.FindProperty("m_Version");
            if (version == null) throw new InvalidOperationException("TMP sprite asset version field is unavailable.");
            version.stringValue = "1.1.0";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            asset.UpdateLookupTables();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(OutputPath, ImportAssetOptions.ForceUpdate);
            TMP_SpriteAsset saved = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(OutputPath);
            if (!IsValid(saved, texture, sprites))
            {
                throw new InvalidOperationException("Generated asset failed verification.");
            }
            Debug.Log("[MainScoreTMP] Created and verified 11 characters: " + OutputPath, saved);
        }
        catch (Exception exception)
        {
            if (created && !AssetDatabase.DeleteAsset(OutputPath))
                Debug.LogError("[MainScoreTMP] Could not remove the incomplete generated asset: " + OutputPath);
            Debug.LogError("[MainScoreTMP] Setup failed; source artwork was not modified. " + exception);
        }
    }

    private static bool IsValid(TMP_SpriteAsset asset, Texture2D texture, Sprite[] sprites)
    {
        if (asset == null || asset.spriteSheet != texture || asset.material == null || asset.material.mainTexture != texture ||
            asset.material.shader == null || asset.material.shader.name != "TextMeshPro/Sprite" ||
            asset.spriteGlyphTable == null || asset.spriteGlyphTable.Count != 11 ||
            asset.spriteCharacterTable == null || asset.spriteCharacterTable.Count != 11) return false;
        asset.UpdateLookupTables();
        for (int i = 0; i < sprites.Length; i++)
        {
            int index = asset.GetSpriteIndexFromName(CharacterNames[i]);
            if (index < 0 || index >= asset.spriteCharacterTable.Count) return false;
            TMP_SpriteCharacter character = asset.spriteCharacterTable[index];
            var glyph = character != null ? character.glyph as TMP_SpriteGlyph : null;
            uint expectedUnicode = i < 10 ? (uint)('0' + i) : (uint)'.';
            if (character == null || character.unicode != expectedUnicode || glyph == null || glyph.sprite != sprites[i] ||
                glyph.glyphRect.x != (int)sprites[i].rect.x || glyph.glyphRect.y != (int)sprites[i].rect.y ||
                glyph.glyphRect.width != (int)sprites[i].rect.width || glyph.glyphRect.height != (int)sprites[i].rect.height)
                return false;
        }
        return true;
    }
}
