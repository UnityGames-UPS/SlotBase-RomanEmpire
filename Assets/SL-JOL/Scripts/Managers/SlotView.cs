
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using DG.Tweening;
using Spine.Unity;

public class SlotView : MonoBehaviour
{
    private const int ScatterCountForAnticipation = 2;
    private const int VisibleRowCount = 3;
    private const int RomanSymbolCount = 9;
    // Five 211-unit pitches per restart.
    private const float ReelTravelDistance = 1055f;
    private const float LandingStartOffset = 350f;
    private const float LandingDuration = 0.25f;
    private const float NormalStopSpacing = 0.2f;
    private const float ResultAssignmentProgress = 0.95f;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Win Line Presentation")]
    [Tooltip("Line1 through Line40, in server lineIndex order (0 through 39).")]
    [SerializeField] private List<GameObject> winLineObjects = new List<GameObject>(40);
    [SerializeField] private TMPro.TMP_Text winAmountTopText;
    [SerializeField] private TMPro.TMP_Text winAmountMidText;
    [SerializeField] private TMPro.TMP_Text winAmountLowerMidText;
    [SerializeField] private TMPro.TMP_Text winAmountBottomText;

    [Header("Existing Winboxes - Five Reels, Three Rows Each")]
    [Tooltip("Winbox/Slot through Slot (3), with each reel's Images 1 through 3 in top-to-bottom order.")]
    [SerializeField] private List<ReelImages> winBoxImages = new List<ReelImages>(5);

    [Header("Roman Symbol Sprites - Backend ID Order, 0 Through 8")]
    [FormerlySerializedAs("spriteLantern"), SerializeField] private Sprite symbolWildSprite;       // ID: 0 Wild
    [FormerlySerializedAs("spriteHammer"), SerializeField] private Sprite symbolScatterSprite;    // ID: 1 Gladiator (legacy field name)
    [SerializeField] private Sprite symbolMummySprite;       // ID: 2 Crown (legacy field name)
    [SerializeField] private Sprite symbolGoblinSprite;      // ID: 3 Lion (legacy field name)
    [SerializeField] private Sprite symbolVampireSprite;     // ID: 4 Crossed Swords (legacy field name)
    [SerializeField] private Sprite symbolWerewolfSprite;    // ID: 5 Shield (legacy field name)
    [SerializeField] private Sprite symbolASprite;           // ID: 6 Urn (legacy field name)
    [SerializeField] private Sprite symbolKSprite;           // ID: 7 Grapes (legacy field name)
    [SerializeField] private Sprite symbolQSprite;           // ID: 8 Bonus (legacy field name)
    [SerializeField] private Sprite symbolJSprite;           // ID: 9
    [SerializeField] private Sprite symbolTenSprite;         // ID: 10
    [SerializeField] private Sprite symbolNineSprite;        // ID: 11

    // Internal array built from named sprites
    private Sprite[] symbolSprites;

    [Header("Reel Containers")]
    [SerializeField] private Transform[] reelTransforms;

    [Header("Spin Strip Images (fixed symbols; never changed while spinning)")]
    [SerializeField] private List<ReelImages> reelImagesList;

    [System.Serializable]
    private sealed class ResultReelImages
    {
        public Image top;
        [FormerlySerializedAs("upperMiddle")] public Image middle;
        [FormerlySerializedAs("lowerMiddle")] public Image bottom;
    }

    [Header("Result Cells - Five Reels, Three Rows Each")]
    [Tooltip("Assign the three visible Images on reel 1, in top-to-bottom server row order.")]
    [SerializeField] private ResultReelImages reel1ResultImages = new ResultReelImages();
    [SerializeField] private ResultReelImages reel2ResultImages = new ResultReelImages();
    [SerializeField] private ResultReelImages reel3ResultImages = new ResultReelImages();
    [SerializeField] private ResultReelImages reel4ResultImages = new ResultReelImages();
    [SerializeField] private ResultReelImages reel5ResultImages = new ResultReelImages();

    [Header("Win Animation Layer - SlotAnimHolderTest")]
    [Tooltip("Five columns with at least three row containers, containing SpineAnimController children.")]
    [SerializeField] private Transform slotAnimHolder;

    [Header("Optional Spine Assets - Legacy Symbol ID Order")]
    [Tooltip("Leave disabled until Roman-specific Spine symbol animations are assigned. Disabled overlays keep the Roman Image sprite visible during wins.")]
    [SerializeField] private bool enableSymbolSpineOverlays;
    [SerializeField] private SkeletonDataAsset[] symbolSpineAssets = new SkeletonDataAsset[12];

    private readonly SpineAnimController[,] symbolControllers = new SpineAnimController[5, VisibleRowCount];
    private readonly RectTransform[,] animationCells = new RectTransform[5, VisibleRowCount];

    [System.Serializable]
    private sealed class SpinModeSettings
    {
        [Tooltip("Minimum full passes per reel. Server latency and anticipation can add passes.")]
        [Min(1)] public int resetsBeforeStopping;
        [Tooltip("Average UI units per second over a full pass. Flash easing varies the speed within each pass.")]
        [Min(1f)] public float movementSpeed;

        public SpinModeSettings(int resets, float speed)
        {
            resetsBeforeStopping = resets;
            movementSpeed = speed;
        }
    }

    [Header("Spin Modes")]
    [SerializeField] private SpinModeSettings normal = new SpinModeSettings(2, 1800f);
    [InspectorName("Fast (Turbo)"), SerializeField] private SpinModeSettings turbo = new SpinModeSettings(2, 2600f);
    [InspectorName("Skip (Quick)"), SerializeField] private SpinModeSettings quick = new SpinModeSettings(1, 5200f);

    [Header("Win Animation Settings")]
    [SerializeField] private float winPopDuration = 0.4f;
    [SerializeField] private int winPopRepeat = 3;


    [Header("Scatter Anticipation")]
    [Tooltip("Legacy template anticipation. Keep disabled for Roman Empire so it cannot delay reel stopping.")]
    [SerializeField] private bool enableScatterAnticipation = false;
    [Tooltip("Anticipation visuals for reels 2 through 5, in that order.")]
    [SerializeField] private GameObject[] scatterAnticipationObjects = new GameObject[4];
    [SerializeField, Min(0f)] private float scatterAnticipationDuration = 3f;
    [SerializeField, Min(0f)] private float scatterAnticipationSoundFadeDuration = 0.4f;


    [Header("Win Animation Settings")]
    [SerializeField] private float winAnimationDuration = 3.0f; // Total duration each win symbol animation plays
    [SerializeField] private float winSymbolLoopDuration = 1.5f;
    [SerializeField] private int winSymbolLoopCount = 3;
    [Tooltip("Delay before starting an individual symbol win animation.")]
    [SerializeField] private float winLineBoxToAnimationDelay = 0.05f;

    [Header("Cascade Presentation")]
    [SerializeField, Min(0.05f)] private float cascadeRemovalDuration = 0.15f;
    [SerializeField, Min(0.05f)] private float cascadeFallDuration = 0.3f;
    [SerializeField, Min(0.05f)] private float cascadeRefillDuration = 0.3f;
    [Tooltip("Roman cascade Spine animations indexed by symbol ID; Shield uses separate sprite frames.")]
    [SerializeField] private SkeletonDataAsset[] romanCascadeWinAssets = new SkeletonDataAsset[9];
    [SerializeField] private Material romanCascadeSkeletonGraphicMaterial;
    [SerializeField] private Sprite[] cascadeShieldFrames;
    [SerializeField, Min(1f)] private float cascadeShieldFramesPerSecond = 24f;
    [SerializeField] private Sprite[] cascadeSlashFrames;
    [SerializeField] private Sprite[] cascadeFractureFrames;
    [SerializeField, Min(1f)] private float cascadeSlashFramesPerSecond = 24f;
    [SerializeField, Min(1f)] private float cascadeFractureFramesPerSecond = 24f;
    [SerializeField, Min(1f)] private float cascadeSlashSizeMultiplier = 2f;

    [Header("Symbol Info Card")]
    [SerializeField] private SymbolInfoCard symbolInfoCard;


    private List<Tween> spinTweens = new List<Tween>();
    private List<Tween> winTweens = new List<Tween>();
    private List<int> reelCycleCount = new List<int>();
    private readonly float[] reelCycleBaseDurations = new float[5];
    private readonly bool[] reelIsAnticipating = new bool[5];
    private readonly bool[] reelHasStopped = new bool[5];
    private readonly Vector2[] reelStoppedPositions = new Vector2[5];
    private bool reelStoppedPositionsCaptured;
    private List<List<int>> pendingResultMatrix;
    private readonly bool[] reelResultPrepared = new bool[5];
    private bool manualStopRequested;
    private Coroutine stopSpinCoroutine;
    private Coroutine winAnimationCoroutine;
    private Coroutine loopingWinSymbolsCoroutine;
    private RectTransform cascadePresentationLayer;
    private readonly List<Image> cascadePresentationImages = new List<Image>();
    private readonly List<Tween> cascadePresentationTweens = new List<Tween>();
    private readonly List<CascadeWinVisual> cascadeWinVisuals = new List<CascadeWinVisual>();
    private readonly List<CascadeShieldVisual> cascadeShieldVisuals = new List<CascadeShieldVisual>();
    private int cascadePresentationGeneration;
    private System.Action cascadeComboCleanup;

    private sealed class CascadeShieldVisual
    {
        public Image image;
        public Image original;
    }

    private sealed class CascadeWinVisual
    {
        public GameObject container;
        public SkeletonGraphic graphic;
        public Image image;
        public Spine.Animation animation;
        public Spine.TrackEntry entry;
        public Spine.AnimationState.TrackEntryDelegate completion;
    }

    private sealed class CascadeOverlaySymbol
    {
        public Image image;
        public RectTransform rect;
        public int column;
        public int row;
    }

    internal List<List<int>> currentDisplayMatrix;

    private bool isSpinning;

    #region Initialization

    private void Awake()
    {
        CaptureReelStoppedPositions();
        BuildSymbolSpriteArray();
        BindSpinStripImages();
        ConfigureReelPlateImages();
        HasValidResultCells(true);
        BindResultAndAnimationLayer();
        HasValidWinBoxes(true);
        HideAllWinBoxes();
        InitializeReels();
    }

    private void Start()
    {
        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            BuildSymbolSpriteArray();
        }
        DisableAllOverlays();
        HideWinLinePresentation();
        StopAllScatterAnticipationVisuals();
        SetupSymbolButtons();
    }

    private void DisableAllOverlays()
    {
        StopAnimationOverlays();
        if (symbolInfoCard) symbolInfoCard.HideCard();
    }

    private void SetupSymbolButtons()
    {
        if (reelImagesList == null) return;
        for (int col = 0; col < reelImagesList.Count; col++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                Image img = GetNormalResultImage(col, row);
                if (img != null)
                {
                    SymbolButtonHandler btnHandler = img.GetComponent<SymbolButtonHandler>();
                    if (btnHandler == null)
                    {
                        btnHandler = img.gameObject.AddComponent<SymbolButtonHandler>();
                    }
                    btnHandler.Init(col, row, this);
                }
            }
        }
    }

    private void BindSpinStripImages()
    {
        if (HasCompleteSpinStrips()) return;

        reelImagesList = new List<ReelImages>(5);
        int columnCount = reelTransforms == null ? 0 : Mathf.Min(5, reelTransforms.Length);

        for (int col = 0; col < columnCount; col++)
        {
            ReelImages strip = new ReelImages();
            strip.images.Clear();
            Transform reelTransform = reelTransforms[col];

            if (reelTransform != null)
            {
                for (int childIndex = 0; childIndex < reelTransform.childCount; childIndex++)
                {
                    Image image = reelTransform.GetChild(childIndex).GetComponent<Image>();
                    if (image != null) strip.images.Add(image);
                }
            }

            reelImagesList.Add(strip);
        }

        if (!HasCompleteSpinStrips())
            Debug.LogError("[SlotView] Each regular reel must contain at least 4 Image children.");
    }

    private void ConfigureReelPlateImages()
    {
        if (reelImagesList == null) return;
        foreach (ReelImages reel in reelImagesList)
        {
            if (reel?.images == null) continue;
            foreach (Image image in reel.images)
            {
                if (image == null) continue;
                image.transform.localScale = Vector3.one;
                image.preserveAspect = true;
                ConfigurePlateVisual(image);
            }
        }
    }

    private void ConfigurePlateVisual(Image image)
    {
        if (image == null) return;
        RomanReelPlateVisual effect = image.GetComponent<RomanReelPlateVisual>();
        if (effect == null) effect = image.gameObject.AddComponent<RomanReelPlateVisual>();
        effect.SetSymbols(symbolSprites);
    }

    private bool HasCompleteSpinStrips()
    {
        if (reelImagesList == null || reelImagesList.Count < 5) return false;

        for (int col = 0; col < 5; col++)
        {
            ReelImages strip = reelImagesList[col];
            if (strip == null || strip.images == null || strip.images.Count < VisibleRowCount) return false;
            for (int index = 0; index < strip.images.Count; index++)
                if (strip.images[index] == null) return false;
        }

        return true;
    }

    private bool HasValidResultCells(bool logErrors)
    {
        if (reelTransforms == null || reelTransforms.Length != 5 || !HasCompleteSpinStrips())
        {
            if (logErrors)
                Debug.LogError("[SlotView] Assign five reel containers and their spin-strip Images before spinning.", this);
            return false;
        }

        HashSet<Image> assignedImages = new HashSet<Image>();
        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                Image image = GetNormalResultImage(column, row);
                if (image == null || reelTransforms[column] == null ||
                    !image.transform.IsChildOf(reelTransforms[column]) ||
                    !reelImagesList[column].images.Contains(image) || !assignedImages.Add(image))
                {
                    if (logErrors)
                        Debug.LogError($"[SlotView] Result cell on reel {column + 1}, row {row + 1} is missing, duplicated, or belongs to another reel. Assign Top through Bottom under Result Cells.", this);
                    return false;
                }
            }
        }

        return true;
    }

    private void BindResultAndAnimationLayer()
    {
        if (slotAnimHolder == null)
        {
            GameObject holderObject = GameObject.Find("SlotAnimHolderTest");
            if (holderObject != null) slotAnimHolder = holderObject.transform;
        }

        if (slotAnimHolder == null || slotAnimHolder.childCount != 5)
        {
            Debug.LogError("[SlotView] Assign SlotAnimHolderTest with five columns and three Spine rows per column.", this);
            return;
        }

        for (int col = 0; col < 5; col++)
        {
            Transform column = slotAnimHolder.GetChild(col);
            if (column.childCount < VisibleRowCount)
            {
                Debug.LogError($"[SlotView] Animation reel {col + 1} must have at least three row containers.", this);
                continue;
            }

            // Overlay positions follow the stopped result cells, not a separate layout.
            LayoutGroup layout = column.GetComponent<LayoutGroup>();
            if (layout != null) layout.enabled = false;
            ContentSizeFitter fitter = column.GetComponent<ContentSizeFitter>();
            if (fitter != null) fitter.enabled = false;

            for (int row = 0; row < VisibleRowCount; row++)
            {
                Transform cell = column.GetChild(row);
                animationCells[col, row] = cell as RectTransform;
                SpineAnimController controller = cell.GetComponentInChildren<SpineAnimController>(true);
                symbolControllers[col, row] = controller;
                if (controller == null) continue;

                controller.Stop();
                controller.gameObject.SetActive(false);
                cell.gameObject.SetActive(true);
                if (controller.SkeletonGraphic != null)
                    controller.SkeletonGraphic.raycastTarget = false;
            }
        }

        if (!HasCompleteResultLayer())
            Debug.LogError("[SlotView] Every animation row needs a RectTransform and a child SpineAnimController.", this);

        if (!enableSymbolSpineOverlays)
            return;

        for (int symbolId = 0; symbolId < RomanSymbolCount; symbolId++)
        {
            SkeletonDataAsset asset = GetSymbolSpineAsset(symbolId);
            Spine.Animation animation = asset != null ? asset.GetSkeletonData(false)?.FindAnimation("animation") : null;
            if (animation == null || animation.Duration <= 0f)
                Debug.LogError($"[SlotView] Symbol ID {symbolId} needs a Spine asset with a non-empty 'animation' clip. Its normal sprite will remain visible.", this);
        }
    }

    private bool HasCompleteResultLayer()
    {
        for (int col = 0; col < 5; col++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
                if (symbolControllers[col, row] == null || animationCells[col, row] == null) return false;
        }

        return true;
    }

    internal void HideSymbolInfoCard()
    {
        if (symbolInfoCard != null) symbolInfoCard.HideCard();
    }

    internal void OnBetChanged()
    {
        if (symbolInfoCard != null && symbolInfoCard.gameObject.activeSelf)
        {
            symbolInfoCard.RefreshCard(gameManager);
        }
    }

    internal void OnSymbolClicked(int col, int row, RectTransform symbolRect)
    {
        if (isSpinning)
        {
            if (symbolInfoCard != null) symbolInfoCard.HideCard();
            return;
        }

        if (currentDisplayMatrix == null || col >= currentDisplayMatrix.Count || row >= currentDisplayMatrix[col].Count)
        {
            return;
        }

        int symbolId = currentDisplayMatrix[col][row];
        if (symbolInfoCard != null)
        {
            symbolInfoCard.ShowCard(symbolId, col, row, symbolRect, gameManager);
        }
    }

    private SpineAnimController GetSpineController(int column, int row)
    {
        if (column < 0 || column >= 5 || row < 0 || row >= VisibleRowCount) return null;
        return symbolControllers[column, row];
    }

    private SkeletonDataAsset GetSymbolSpineAsset(int symbolId)
    {
        if (!enableSymbolSpineOverlays)
            return null;

        return symbolSpineAssets != null && symbolId >= 0 && symbolId < symbolSpineAssets.Length
            ? symbolSpineAssets[symbolId]
            : null;
    }

    private void AlignAnimationCell(int column, int row)
    {
        Image resultImage = GetNormalResultImage(column, row);
        RectTransform cell = animationCells[column, row];
        if (resultImage == null || cell == null) return;

        RectTransform resultRect = resultImage.rectTransform;
        Vector3 resultCenter = resultRect.TransformPoint(resultRect.rect.center);
        Vector3 animationCenter = cell.TransformPoint(cell.rect.center);
        cell.position += resultCenter - animationCenter;
    }

    private bool TryPrepareWinSymbol(int column, int row, out SpineAnimController controller)
    {
        controller = GetSpineController(column, row);
        if (controller == null || GetNormalResultImage(column, row) == null ||
            animationCells[column, row] == null || currentDisplayMatrix == null ||
            column >= currentDisplayMatrix.Count || currentDisplayMatrix[column] == null ||
            row >= currentDisplayMatrix[column].Count)
            return false;

        SkeletonDataAsset asset = GetSymbolSpineAsset(currentDisplayMatrix[column][row]);
        if (asset == null) return false;

        AlignAnimationCell(column, row);
        controller.gameObject.SetActive(true);
        if (!controller.BeginSynchronizedPlayback(asset))
        {
            controller.Stop();
            controller.gameObject.SetActive(false);
            SetNormalResultVisible(column, row, true);
            return false;
        }

        SetNormalResultVisible(column, row, false);
        return true;
    }

    private bool HasValidWinBoxes(bool logErrors)
    {
        if (winBoxImages == null || winBoxImages.Count != 5)
        {
            if (logErrors)
                Debug.LogError("[SlotView] Assign the five existing Winbox reels, with three row Images per reel.", this);
            return false;
        }

        HashSet<Image> assignedImages = new HashSet<Image>();
        for (int column = 0; column < 5; column++)
        {
            List<Image> images = winBoxImages[column]?.images;
            if (images == null || images.Count != VisibleRowCount)
            {
                if (logErrors)
                    Debug.LogError($"[SlotView] Winbox reel {column + 1} must contain Images 1 through 3 in row order.", this);
                return false;
            }

            for (int row = 0; row < VisibleRowCount; row++)
            {
                if (images[row] == null || !assignedImages.Add(images[row]))
                {
                    if (logErrors)
                        Debug.LogError($"[SlotView] Winbox on reel {column + 1}, row {row + 1} is missing or duplicated.", this);
                    return false;
                }
            }
        }

        return true;
    }

    private void SetWinBoxVisible(int column, int row, bool visible, Color? color = null)
    {
        if (winBoxImages == null || column < 0 || column >= winBoxImages.Count) return;

        List<Image> images = winBoxImages[column]?.images;
        if (images == null || row < 0 || row >= images.Count) return;

        Image box = images[row];
        if (box == null) return;

        box.raycastTarget = false;
        if (color.HasValue) box.color = color.Value;
        box.gameObject.SetActive(visible);
    }

    private void HideAllWinBoxes()
    {
        if (winBoxImages == null) return;

        foreach (ReelImages reel in winBoxImages)
        {
            if (reel?.images == null) continue;

            foreach (Image box in reel.images)
            {
                if (box == null) continue;
                box.raycastTarget = false;
                box.gameObject.SetActive(false);
            }
        }
    }

    private Color GetWinLineColor(int lineIndex)
    {
        if (winLineObjects == null || lineIndex < 0 || lineIndex >= winLineObjects.Count)
            return Color.white;

        GameObject line = winLineObjects[lineIndex];
        if (line == null) return Color.white;

        UILineConnector connector = line.GetComponent<UILineConnector>();
        if (connector != null) return connector.LineColor;

        Transform segment = line.transform.Find("Segment_0");
        Image image = segment != null ? segment.GetComponent<Image>() : null;
        return image != null ? image.color : Color.white;
    }

    private void BuildSymbolSpriteArray()
    {
        // Backend symbol IDs are the Roman Empire IDs 0 through 8.
        // The legacy serialized field names are preserved to avoid breaking the scene.
        symbolSprites = new Sprite[RomanSymbolCount];
        symbolSprites[0] = symbolWildSprite;
        symbolSprites[1] = symbolScatterSprite;
        symbolSprites[2] = symbolMummySprite;
        symbolSprites[3] = symbolGoblinSprite;
        symbolSprites[4] = symbolVampireSprite;
        symbolSprites[5] = symbolWerewolfSprite;
        symbolSprites[6] = symbolASprite;
        symbolSprites[7] = symbolKSprite;
        symbolSprites[8] = symbolQSprite;
        // Validate
        for (int i = 0; i < symbolSprites.Length; i++)
        {
            if (symbolSprites[i] == null)
            {
                Debug.LogError($"[SlotView] Symbol sprite at index {i} is not assigned in inspector!");
            }
        }

    }

    private void InitializeReels()
    {
        int rowCount = VisibleRowCount;
        reelCycleCount.Clear();

        currentDisplayMatrix = new List<List<int>>();
        for (int col = 0; col < 5; col++)
        {
            var defaultCol = new List<int>();
            for (int r = 0; r < rowCount; r++)
            {
                Image sceneImage = GetNormalResultImage(col, r);
                int symbolId = GetSymbolId(sceneImage != null ? sceneImage.sprite : null);
                defaultCol.Add(symbolId);
                SetSpinLoopBufferSymbol(col, r, symbolId);
            }
            currentDisplayMatrix.Add(defaultCol);
            reelCycleCount.Add(0);
        }
    }


    [ContextMenu("Capture Reel Stopped Positions")]
    private void CaptureReelStoppedPositions()
    {
        if (reelTransforms == null) return;

        for (int column = 0; column < reelTransforms.Length; column++)
        {
            RectTransform reel = reelTransforms[column] as RectTransform;
            if (reel != null)
                reelStoppedPositions[column] = reel.anchoredPosition;
        }

        reelStoppedPositionsCaptured = true;
    }

    #endregion

    #region Symbol Display

    private void SetResultSymbols(int columnIndex, List<int> visibleSymbolIds)
    {
        if (reelImagesList == null || columnIndex < 0 || columnIndex >= reelImagesList.Count)
        {
            Debug.LogError($"SetResultSymbols: Invalid column index {columnIndex}");
            return;
        }

        int rowCount = VisibleRowCount;

        if (visibleSymbolIds == null || visibleSymbolIds.Count != rowCount)
        {
            Debug.LogError($"SetResultSymbols: Invalid visibleSymbolIds count {visibleSymbolIds?.Count}, expected {rowCount}");
            return;
        }

        for (int row = 0; row < rowCount; row++)
        {
            Image resultImage = GetNormalResultImage(columnIndex, row);
            if (resultImage != null)
            {
                int symbolId = visibleSymbolIds[row];
                resultImage.gameObject.SetActive(true);
                resultImage.enabled = true;
                resultImage.sprite = GetSymbolSprite(symbolId);
                resultImage.preserveAspect = true;
                resultImage.transform.localScale = Vector3.one;
                Color color = resultImage.color;
                resultImage.color = new Color(color.r, color.g, color.b, 1f);
                SetSpinLoopBufferSymbol(columnIndex, row, symbolId);
            }
        }
    }

    private void SetSpinLoopBufferSymbol(int columnIndex, int row, int symbolId)
    {
        if (reelImagesList == null || columnIndex < 0 || columnIndex >= reelImagesList.Count ||
            row < 0 || row >= VisibleRowCount)
            return;

        List<Image> images = reelImagesList[columnIndex]?.images;
        if (images == null || row >= images.Count) return;

        Image bufferImage = images[row];
        if (bufferImage == null) return;

        bufferImage.gameObject.SetActive(true);
        bufferImage.enabled = true;
        bufferImage.sprite = GetSymbolSprite(symbolId);
        bufferImage.preserveAspect = true;
        bufferImage.transform.localScale = Vector3.one;
        Color color = bufferImage.color;
        bufferImage.color = new Color(color.r, color.g, color.b, 1f);
    }

    private Image GetNormalResultImage(int column, int row)
    {
        ResultReelImages reel = column switch
        {
            0 => reel1ResultImages,
            1 => reel2ResultImages,
            2 => reel3ResultImages,
            3 => reel4ResultImages,
            4 => reel5ResultImages,
            _ => null
        };

        if (reel == null) return null;

        return row switch
        {
            0 => reel.top,
            1 => reel.middle,
            2 => reel.bottom,
            _ => null
        };
    }

    private void HideAnimationColumn(int column)
    {
        if (column < 0 || column >= 5) return;

        for (int row = 0; row < VisibleRowCount; row++)
        {
            ResetSymbolScale(column, row);
        }
    }

    private void SetNormalResultVisible(int column, int row, bool visible)
    {
        Image image = GetNormalResultImage(column, row);
        if (image == null) return;

        image.DOKill();
        Color color = image.color;
        image.color = new Color(color.r, color.g, color.b, 1f);
        // Keep the cell in the VerticalLayoutGroup when its overlay is shown.
        image.enabled = visible;
    }

    #region Cascade Processing

    // Applies validated server cascade steps immediately. Presentation effects
    // will be added later; no reel-strip child is moved, reordered, or cloned.
    internal bool ApplyCascadeSequence(IReadOnlyList<CascadeStep> cascades)
    {
        if (cascades == null || cascades.Count == 0)
            return true;

        if (!TryCloneRomanMatrix(currentDisplayMatrix, "current stopped grid", out List<List<int>> workingMatrix))
            return false;

        Debug.Log($"[CascadeDebug] Initial displayed matrix: {FormatCascadeMatrix(workingMatrix)}", this);

        for (int stepIndex = 0; stepIndex < cascades.Count; stepIndex++)
        {
            CascadeStep nextStep = stepIndex + 1 < cascades.Count ? cascades[stepIndex + 1] : null;
            if (!ApplyCascadeStep(cascades[stepIndex], nextStep, stepIndex))
                return false;
        }

        Debug.Log($"[CascadeDebug] Final currentDisplayMatrix: {FormatCascadeMatrix(currentDisplayMatrix)}; " +
            $"visible sprites: {FormatVisibleSpriteNames()}", this);
        return true;
    }

    // A complete, validated step boundary. GameManager invokes this one step at
    // a time so future presentation can run between commits without changing
    // the server-authoritative reconstruction logic.
    internal bool ApplyCascadeStep(CascadeStep step, CascadeStep nextStep, int stepIndex)
    {
        if (!TryPrepareCascadeStep(step, nextStep, stepIndex, out List<List<int>> reconstructedMatrix))
            return false;

        ApplyCascadeMatrix(reconstructedMatrix);
        Debug.Log($"[CascadeDebug] Step {stepIndex + 1} accepted.", this);
        return true;
    }

    private bool TryPrepareCascadeStep(
        CascadeStep step,
        CascadeStep nextStep,
        int stepIndex,
        out List<List<int>> reconstructedMatrix)
    {
        reconstructedMatrix = null;
        if (!TryCloneRomanMatrix(currentDisplayMatrix, "current stopped grid", out List<List<int>> workingMatrix))
            return false;

        if (step == null ||
            !TryCloneRomanMatrix(step.matrix, $"cascade step {stepIndex + 1} matrix", out List<List<int>> stepMatrix))
            return false;

        Debug.Log($"[CascadeDebug] Step {stepIndex + 1} matrix: {FormatCascadeMatrix(stepMatrix)}", this);

        if (!TryVerifyMatricesMatch(workingMatrix, stepMatrix, stepIndex,
                "current grid does not match the declared cascade matrix"))
            return false;

        if (!TryReconstructCascadeResult(workingMatrix, step, stepIndex, out reconstructedMatrix))
            return false;

        Debug.Log($"[CascadeDebug] Step {stepIndex + 1} reconstructed post-refill matrix: " +
            $"{FormatCascadeMatrix(reconstructedMatrix)}", this);

        if (nextStep != null &&
            (!TryCloneRomanMatrix(nextStep.matrix, $"cascade step {stepIndex + 2} matrix", out List<List<int>> nextMatrix) ||
             !TryVerifyMatricesMatch(reconstructedMatrix, nextMatrix, stepIndex,
                 "reconstructed grid does not match the next cascade matrix")))
        {
            reconstructedMatrix = null;
            return false;
        }

        return true;
    }

    // Finite visual presentation for one server-authoritative cascade step.
    // The real layout-driven reel Images remain stationary; temporary copies
    // inside SlotHolder perform the removal, fall, and refill presentation.
    internal IEnumerator PlayCascadeStepPresentation(
        CascadeStep step,
        CascadeStep nextStep,
        int stepIndex,
        System.Action<int> onBreakStarted,
        System.Func<IEnumerator> playCombo,
        System.Action stopCombo,
        System.Action<bool> onComplete)
    {
        if (!TryPrepareCascadeStep(step, nextStep, stepIndex, out List<List<int>> reconstructedMatrix))
        {
            CleanupCascadePresentation(true);
            onComplete?.Invoke(false);
            yield break;
        }

        if (!TryCreateCascadePresentation(out CascadeOverlaySymbol[,] overlaySymbols))
        {
            CleanupCascadePresentation(true);
            onComplete?.Invoke(false);
            yield break;
        }

        // Cascades intentionally do not show payline artwork or Winboxes.
        // The backend's lineWins remain data-only; removedPositions is the
        // complete authoritative destruction set for this grid.
        HideWinLinePresentation();
        HideAllWinBoxes();

        int presentationGeneration = cascadePresentationGeneration;
        cascadeComboCleanup = stopCombo;
        if (playCombo == null)
        {
            yield return PlayCascadeWinAnimations(step, overlaySymbols, presentationGeneration);
        }
        else
        {
            // Start both presentations concurrently; the combo coroutine releases
            // the slash phase near the end of the board's actual animation.
            Coroutine symbolAnimations = StartCoroutine(PlayCascadeWinAnimations(step, overlaySymbols, presentationGeneration));
            yield return new WaitForSeconds(0.5f);
            if (presentationGeneration == cascadePresentationGeneration && isActiveAndEnabled)
                yield return playCombo();
            if (symbolAnimations != null) StopCoroutine(symbolAnimations);
            if (presentationGeneration == cascadePresentationGeneration)
                CleanupCascadeWinAnimations();
        }
        if (presentationGeneration != cascadePresentationGeneration || !isActiveAndEnabled)
        {
            onComplete?.Invoke(false);
            yield break;
        }

        bool[,] removed = BuildCascadeRemovalMask(step);
        yield return PlayCascadeFrameEffect(step, overlaySymbols, cascadeSlashFrames, 8,
            cascadeSlashFramesPerSecond, null, presentationGeneration, cascadeSlashSizeMultiplier);
        yield return PlayCascadeFrameEffect(step, overlaySymbols, cascadeFractureFrames, 14,
            cascadeFractureFramesPerSecond, removed, presentationGeneration, 1f);
        if (presentationGeneration != cascadePresentationGeneration || !isActiveAndEnabled)
        {
            onComplete?.Invoke(false);
            yield break;
        }

        // The step has passed reconstruction validation and its masked overlay
        // is ready. Notify presentation consumers once, immediately before the
        // backend-authoritative removal sequence starts.
        onBreakStarted?.Invoke(stepIndex);

        Sequence removalSequence = DOTween.Sequence();
        bool hasRemovedSymbols = false;
        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                if (!removed[column, row]) continue;

                Image image = overlaySymbols[column, row]?.image;
                if (image == null) continue;

                hasRemovedSymbols = true;
                removalSequence.Join(image.DOFade(0f, cascadeRemovalDuration));
                removalSequence.Join(image.rectTransform.DOScale(0.85f, cascadeRemovalDuration));
            }
        }

        if (hasRemovedSymbols)
        {
            cascadePresentationTweens.Add(removalSequence);
            yield return removalSequence.WaitForCompletion();
        }
        else
        {
            removalSequence.Kill();
        }

        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                if (removed[column, row] && overlaySymbols[column, row]?.image != null)
                    overlaySymbols[column, row].image.gameObject.SetActive(false);
            }
        }

        Sequence fallSequence = DOTween.Sequence();
        bool hasFallingSymbols = false;
        for (int column = 0; column < 5; column++)
        {
            int destinationRow = CountRemovedInColumn(removed, column);
            for (int sourceRow = 0; sourceRow < VisibleRowCount; sourceRow++)
            {
                if (removed[column, sourceRow]) continue;

                CascadeOverlaySymbol survivor = overlaySymbols[column, sourceRow];
                if (survivor != null && survivor.rect != null && sourceRow != destinationRow &&
                    TryGetCascadeCellGeometry(column, destinationRow, out Vector2 destinationPosition, out _))
                {
                    hasFallingSymbols = true;
                    fallSequence.Join(survivor.rect.DOAnchorPos(destinationPosition, cascadeFallDuration)
                        .SetEase(Ease.InQuad));
                }

                destinationRow++;
            }
        }

        if (hasFallingSymbols)
        {
            cascadePresentationTweens.Add(fallSequence);
            yield return fallSequence.WaitForCompletion();
        }
        else
        {
            fallSequence.Kill();
        }

        Sequence refillSequence = DOTween.Sequence();
        bool hasRefills = false;
        if (step.newSymbolsFilled != null)
        {
            foreach (CascadeReplacement replacement in step.newSymbolsFilled)
            {
                if (!TryGetCascadeCellGeometry(replacement.col, replacement.row,
                        out Vector2 destinationPosition, out Vector2 destinationSize))
                    continue;

                Image refillImage = CreateCascadeOverlayImage(
                    GetSymbolSprite(replacement.symbolId), destinationPosition, destinationSize,
                    replacement.col, replacement.row);
                if (refillImage == null) continue;

                RectTransform refillRect = refillImage.rectTransform;
                refillRect.anchoredPosition = destinationPosition + Vector2.up *
                    destinationSize.y * (VisibleRowCount + 1);
                hasRefills = true;
                refillSequence.Join(refillRect.DOAnchorPos(destinationPosition, cascadeRefillDuration)
                    .SetEase(Ease.OutQuad));
            }
        }

        if (hasRefills)
        {
            cascadePresentationTweens.Add(refillSequence);
            yield return refillSequence.WaitForCompletion();
        }
        else
        {
            refillSequence.Kill();
        }

        ApplyCascadeMatrix(reconstructedMatrix);
        CleanupCascadePresentation(false);
        Debug.Log($"[CascadeDebug] Step {stepIndex + 1} presentation completed.", this);
        onComplete?.Invoke(true);
    }

    private IEnumerator PlayCascadeFrameEffect(CascadeStep step, CascadeOverlaySymbol[,] cells,
        Sprite[] frames, int expectedFrames, float framesPerSecond, bool[,] removed, int generation, float sizeMultiplier)
    {
        if (generation != cascadePresentationGeneration || !isActiveAndEnabled || cascadePresentationLayer == null ||
            step.lineWins == null || frames == null || frames.Length != expectedFrames ||
            framesPerSecond <= 0f || float.IsNaN(framesPerSecond) || float.IsInfinity(framesPerSecond))
            yield break;
        foreach (Sprite frame in frames)
            if (frame == null) yield break;

        bool[,] seen = new bool[5, VisibleRowCount];
        var effects = new List<Image>();
        var fadingSymbols = new List<Image>();
        var slashMasks = new List<GameObject>();
        foreach (CascadeLineWin line in step.lineWins)
        {
            if (line?.matchedPositions == null) continue;
            foreach (GridPosition position in line.matchedPositions)
            {
                if (!IsValidCascadePosition(position) || seen[position.col, position.row]) continue;
                seen[position.col, position.row] = true;
                Image symbol = cells[position.col, position.row]?.image;
                if (symbol == null) continue;
                Vector2 cellSize = symbol.rectTransform.rect.size;
                float effectSize = !float.IsNaN(sizeMultiplier) && !float.IsInfinity(sizeMultiplier)
                    ? Mathf.Max(1f, sizeMultiplier) : 1f;
                Image effect = CreateCascadeOverlayImage(frames[0], symbol.rectTransform.anchoredPosition,
                    cellSize * effectSize, position.col, position.row);
                if (effect == null) continue;
                if (removed == null && effectSize > 1f)
                {
                    var mask = new GameObject("CascadeSlashCellMask", typeof(RectTransform), typeof(RectMask2D));
                    var maskRect = (RectTransform)mask.transform;
                    maskRect.SetParent(cascadePresentationLayer, false);
                    maskRect.anchorMin = maskRect.anchorMax = maskRect.pivot = new Vector2(0.5f, 0.5f);
                    maskRect.sizeDelta = cellSize;
                    maskRect.anchoredPosition = symbol.rectTransform.anchoredPosition;
                    effect.rectTransform.SetParent(maskRect, false);
                    effect.rectTransform.anchoredPosition = Vector2.zero;
                    slashMasks.Add(mask);
                }
                effect.gameObject.name = "CascadeFrameEffect";
                effects.Add(effect);
                if (removed != null && removed[position.col, position.row]) fadingSymbols.Add(symbol);
            }
        }
        if (effects.Count == 0) yield break;

        float duration = frames.Length / framesPerSecond;
        float elapsed = 0f;
        int displayedFrame = -1;
        while (elapsed < duration && generation == cascadePresentationGeneration && isActiveAndEnabled)
        {
            int frameIndex = Mathf.Min((int)(elapsed * framesPerSecond), frames.Length - 1);
            if (frameIndex != displayedFrame)
            {
                displayedFrame = frameIndex;
                foreach (Image effect in effects) if (effect != null) effect.sprite = frames[frameIndex];
            }
            // Preserve non-removed matches; leave a faint symbol for the existing removal tween.
            if (removed != null)
            {
                float alpha = Mathf.Lerp(1f, 0.08f, Mathf.Clamp01(elapsed / duration));
                foreach (Image symbol in fadingSymbols)
                    if (symbol != null) symbol.canvasRenderer.SetAlpha(alpha);
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (generation != cascadePresentationGeneration) yield break;
        foreach (Image effect in effects)
        {
            if (effect == null) continue;
            cascadePresentationImages.Remove(effect);
            effect.gameObject.SetActive(false);
            Destroy(effect.gameObject);
        }
        foreach (GameObject mask in slashMasks)
            if (mask != null) { mask.SetActive(false); Destroy(mask); }
        foreach (Image symbol in fadingSymbols)
            if (symbol != null) symbol.canvasRenderer.SetAlpha(0.08f);
    }

    private static string RomanCascadeAnimationName(int symbolId)
    {
        switch (symbolId)
        {
            case 0: return "wild_symbol";
            case 1: return "warrior_symbol";
            case 2: return "crown_symbol";
            case 3: return "lion_symbol";
            case 6: return "vase_symbol";
            case 7: return "grapes_symbol";
            default: return null;
        }
    }

    private IEnumerator PlayCascadeWinAnimations(CascadeStep step, CascadeOverlaySymbol[,] cells, int generation)
    {
        if (step.lineWins == null)
            yield break;

        bool shieldFramesValid = cascadeShieldFrames != null && cascadeShieldFrames.Length == 31 &&
            cascadeShieldFramesPerSecond > 0f && !float.IsNaN(cascadeShieldFramesPerSecond) &&
            !float.IsInfinity(cascadeShieldFramesPerSecond);
        if (shieldFramesValid)
            foreach (Sprite frame in cascadeShieldFrames)
                if (frame == null) { shieldFramesValid = false; break; }
        bool[,] seen = new bool[5, VisibleRowCount];
        foreach (CascadeLineWin line in step.lineWins)
        {
            if (line?.matchedPositions == null) continue;
            foreach (GridPosition position in line.matchedPositions)
            {
                if (!IsValidCascadePosition(position) || seen[position.col, position.row]) continue;
                seen[position.col, position.row] = true;
                int symbolId = step.matrix[position.col][position.row];
                Image image = cells[position.col, position.row]?.image;
                if (symbolId == 5 && shieldFramesValid && image != null)
                {
                    Image shield = CreateCascadeOverlayImage(cascadeShieldFrames[0], image.rectTransform.anchoredPosition,
                        image.rectTransform.rect.size, position.col, position.row);
                    if (shield != null)
                    {
                        shield.gameObject.name = "CascadeWinShield";
                        shield.color = image.color;
                        cascadeShieldVisuals.Add(new CascadeShieldVisual { image = shield, original = image });
                        image.enabled = false;
                    }
                    continue;
                }
                string animationName = RomanCascadeAnimationName(symbolId);
                if (animationName == null || romanCascadeSkeletonGraphicMaterial == null) continue;
                SkeletonDataAsset asset = romanCascadeWinAssets != null && symbolId < romanCascadeWinAssets.Length
                    ? romanCascadeWinAssets[symbolId] : null;
                if (asset == null || image == null) continue;

                GameObject visualObject = null;
                try
                {
                    Spine.SkeletonData data = asset.GetSkeletonData(false);
                    Spine.Animation animation = data?.FindAnimation(animationName);
                    float width = data != null ? data.Width * asset.scale : 0f;
                    float height = data != null ? data.Height * asset.scale : 0f;
                    if (animation == null || animation.Duration <= 0f || width <= 0f || height <= 0f) continue;

                    visualObject = new GameObject("CascadeWinSpine", typeof(RectTransform), typeof(RectMask2D));
                    visualObject.SetActive(false);
                    RectTransform rect = (RectTransform)visualObject.transform;
                    rect.SetParent(cascadePresentationLayer, false);
                    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.sizeDelta = image.rectTransform.rect.size;
                    rect.localScale = Vector3.one;
                    rect.anchoredPosition = image.rectTransform.anchoredPosition;
                    float fit = Mathf.Min(rect.sizeDelta.x / width, rect.sizeDelta.y / height);

                    GameObject graphicObject = new GameObject("SkeletonGraphic", typeof(RectTransform), typeof(CanvasRenderer), typeof(SkeletonGraphic));
                    RectTransform graphicRect = (RectTransform)graphicObject.transform;
                    graphicRect.SetParent(rect, false);
                    graphicRect.anchorMin = graphicRect.anchorMax = graphicRect.pivot = new Vector2(0.5f, 0.5f);
                    graphicRect.sizeDelta = rect.sizeDelta;
                    graphicRect.localScale = Vector3.one;
                    graphicRect.anchoredPosition = -new Vector2(
                        (data.X + data.Width * 0.5f) * asset.scale * fit,
                        (data.Y + data.Height * 0.5f) * asset.scale * fit);
                    SkeletonGraphic graphic = graphicObject.GetComponent<SkeletonGraphic>();
                    graphic.skeletonDataAsset = asset;
                    graphic.material = romanCascadeSkeletonGraphicMaterial;
                    graphic.raycastTarget = false;
                    graphic.maskable = true;
                    graphic.color = image.color;
                    graphic.startingAnimation = "";
                    graphic.Initialize(true);
                    if (!graphic.IsValid)
                    {
                        Destroy(visualObject);
                        continue;
                    }
                    // The graphic is still inactive here; use the active overlay's
                    // nearest canvas, which supplies SkeletonGraphic's mesh scale.
                    Canvas canvas = cascadePresentationLayer.GetComponentInParent<Canvas>();
                    float pixelsPerUnit = canvas != null ? canvas.referencePixelsPerUnit : 100f;
                    if (pixelsPerUnit <= 0f)
                    {
                        Destroy(visualObject);
                        continue;
                    }
                    graphic.Skeleton.ScaleX = graphic.Skeleton.ScaleY = fit / pixelsPerUnit;
                    cascadeWinVisuals.Add(new CascadeWinVisual { container = visualObject, graphic = graphic, image = image, animation = animation });
                }
                catch (System.Exception exception)
                {
                    if (visualObject != null) Destroy(visualObject);
                    Debug.LogWarning($"[CascadeDebug] Unable to prepare Spine win animation for symbol {symbolId}: {exception.Message}", this);
                }
            }
        }

        int remaining = 0;
        foreach (CascadeWinVisual visual in cascadeWinVisuals)
        {
            try
            {
                visual.container.SetActive(true);
                visual.entry = visual.graphic.AnimationState.SetAnimation(0, visual.animation, false);
                remaining++;
                visual.completion = entry => { remaining--; };
                visual.entry.Complete += visual.completion;
                visual.image.enabled = false;
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"[CascadeDebug] Unable to start Spine win animation: {exception.Message}", this);
            }
        }
        float shieldDuration = cascadeShieldVisuals.Count > 0 ? cascadeShieldFrames.Length / cascadeShieldFramesPerSecond : 0f;
        float shieldElapsed = 0f;
        int shieldFrame = 0;
        while ((remaining > 0 || shieldElapsed < shieldDuration) &&
            generation == cascadePresentationGeneration && isActiveAndEnabled)
        {
            if (shieldElapsed < shieldDuration)
            {
                int frame = Mathf.Min((int)(shieldElapsed * cascadeShieldFramesPerSecond), cascadeShieldFrames.Length - 1);
                if (frame != shieldFrame)
                {
                    shieldFrame = frame;
                    foreach (CascadeShieldVisual visual in cascadeShieldVisuals)
                        if (visual.image != null) visual.image.sprite = cascadeShieldFrames[frame];
                }
                shieldElapsed += Time.deltaTime;
                if (shieldElapsed >= shieldDuration) CleanupCascadeShieldAnimations();
            }
            yield return null;
        }
        if (generation == cascadePresentationGeneration)
            CleanupCascadeWinAnimations();
    }

    private void CleanupCascadeWinAnimations()
    {
        CleanupCascadeShieldAnimations();
        foreach (CascadeWinVisual visual in cascadeWinVisuals)
        {
            if (visual.entry != null && visual.completion != null)
                visual.entry.Complete -= visual.completion;
            if (visual.image != null) visual.image.enabled = true;
            if (visual.container != null)
            {
                visual.container.SetActive(false);
                Destroy(visual.container);
            }
        }
        cascadeWinVisuals.Clear();
    }

    private void CleanupCascadeShieldAnimations()
    {
        foreach (CascadeShieldVisual visual in cascadeShieldVisuals)
        {
            if (visual.original != null) visual.original.enabled = true;
            if (visual.image == null) continue;
            cascadePresentationImages.Remove(visual.image);
            visual.image.gameObject.SetActive(false);
            Destroy(visual.image.gameObject);
        }
        cascadeShieldVisuals.Clear();
    }

    private bool TryCreateCascadePresentation(out CascadeOverlaySymbol[,] overlaySymbols)
    {
        overlaySymbols = new CascadeOverlaySymbol[5, VisibleRowCount];
        CleanupCascadePresentation(false);

        if (!EnsureCascadePresentationLayer())
            return false;

        Canvas.ForceUpdateCanvases();
        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                Image sourceImage = GetNormalResultImage(column, row);
                if (sourceImage == null || !TryGetCascadeCellGeometry(column, row, out Vector2 position, out Vector2 size))
                    return false;

                Image copy = CreateCascadeOverlayImage(sourceImage.sprite, position, size, column, row);
                if (copy == null) return false;

                copy.color = sourceImage.color;
                copy.material = sourceImage.material;
                overlaySymbols[column, row] = new CascadeOverlaySymbol
                {
                    image = copy,
                    rect = copy.rectTransform,
                    column = column,
                    row = row
                };
            }
        }

        SetCascadeRealSymbolsVisible(false);
        return true;
    }

    private bool EnsureCascadePresentationLayer()
    {
        if (cascadePresentationLayer != null) return true;
        if (reelTransforms == null || reelTransforms.Length == 0) return false;

        RectTransform slotHolder = reelTransforms[0]?.parent as RectTransform;
        if (slotHolder == null || slotHolder.GetComponent<Mask>() == null)
        {
            Debug.LogError("[CascadeDebug] Cannot create cascade presentation layer: reel parent is not the masked SlotHolder.", this);
            return false;
        }

        GameObject layerObject = new GameObject("CascadePresentationRuntime", typeof(RectTransform));
        cascadePresentationLayer = layerObject.GetComponent<RectTransform>();
        cascadePresentationLayer.SetParent(slotHolder, false);
        cascadePresentationLayer.anchorMin = Vector2.zero;
        cascadePresentationLayer.anchorMax = Vector2.one;
        cascadePresentationLayer.offsetMin = Vector2.zero;
        cascadePresentationLayer.offsetMax = Vector2.zero;
        cascadePresentationLayer.pivot = new Vector2(0.5f, 0.5f);
        cascadePresentationLayer.SetAsLastSibling();
        return true;
    }

    private Image CreateCascadeOverlayImage(Sprite sprite, Vector2 position, Vector2 size, int column, int row)
    {
        if (cascadePresentationLayer == null || sprite == null) return null;

        GameObject copyObject = new GameObject($"CascadeSymbol_{column}_{row}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform copyRect = copyObject.GetComponent<RectTransform>();
        copyRect.SetParent(cascadePresentationLayer, false);
        copyRect.anchorMin = new Vector2(0.5f, 0.5f);
        copyRect.anchorMax = new Vector2(0.5f, 0.5f);
        copyRect.pivot = new Vector2(0.5f, 0.5f);
        copyRect.anchoredPosition = position;
        copyRect.sizeDelta = size;

        Image image = copyObject.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.maskable = true;
        // Cascade effects use separate sprites and must keep their existing size.
        if (IsRomanPlateSprite(sprite)) ConfigurePlateVisual(image);
        cascadePresentationImages.Add(image);
        return image;
    }

    private bool IsRomanPlateSprite(Sprite sprite)
    {
        if (sprite == null || symbolSprites == null) return false;
        foreach (Sprite symbol in symbolSprites)
            if (symbol == sprite) return true;
        return false;
    }

    private bool TryGetCascadeCellGeometry(int column, int row, out Vector2 position, out Vector2 size)
    {
        position = default;
        size = default;
        Image source = GetNormalResultImage(column, row);
        if (source == null || cascadePresentationLayer == null) return false;

        Vector3[] corners = new Vector3[4];
        source.rectTransform.GetWorldCorners(corners);
        Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        for (int index = 0; index < corners.Length; index++)
        {
            Vector3 local = cascadePresentationLayer.InverseTransformPoint(corners[index]);
            min = Vector2.Min(min, local);
            max = Vector2.Max(max, local);
        }

        position = (min + max) * 0.5f;
        size = max - min;
        return size.x > 0f && size.y > 0f;
    }

    private static bool[,] BuildCascadeRemovalMask(CascadeStep step)
    {
        bool[,] removed = new bool[5, VisibleRowCount];
        if (step?.removedPositions == null) return removed;

        foreach (GridPosition position in step.removedPositions)
        {
            if (position != null && position.col >= 0 && position.col < 5 &&
                position.row >= 0 && position.row < VisibleRowCount)
                removed[position.col, position.row] = true;
        }

        return removed;
    }

    private static int CountRemovedInColumn(bool[,] removed, int column)
    {
        int count = 0;
        for (int row = 0; row < VisibleRowCount; row++)
            if (removed[column, row]) count++;
        return count;
    }

    private void SetCascadeRealSymbolsVisible(bool visible)
    {
        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                Image image = GetNormalResultImage(column, row);
                if (image == null) continue;
                image.DOKill();
                image.enabled = visible;
            }
        }
    }

    private void CleanupCascadePresentation(bool restoreRealSymbols)
    {
        cascadePresentationGeneration++;
        System.Action stopCombo = cascadeComboCleanup;
        cascadeComboCleanup = null;
        stopCombo?.Invoke();
        CleanupCascadeWinAnimations();
        foreach (Tween tween in cascadePresentationTweens)
            tween?.Kill();
        cascadePresentationTweens.Clear();

        foreach (Image image in cascadePresentationImages)
        {
            if (image == null) continue;
            image.gameObject.SetActive(false);
            Destroy(image.gameObject);
        }
        cascadePresentationImages.Clear();

        if (cascadePresentationLayer != null)
        {
            Destroy(cascadePresentationLayer.gameObject);
            cascadePresentationLayer = null;
        }

        HideAllWinBoxes();
        HideWinLinePresentation();
        if (restoreRealSymbols)
            SetCascadeRealSymbolsVisible(true);
    }

    private bool TryReconstructCascadeResult(
        List<List<int>> sourceMatrix,
        CascadeStep step,
        int stepIndex,
        out List<List<int>> reconstructedMatrix)
    {
        reconstructedMatrix = CloneRomanMatrix(sourceMatrix);
        bool[,] removed = new bool[5, VisibleRowCount];

        if (step.removedPositions != null)
        {
            for (int index = 0; index < step.removedPositions.Count; index++)
            {
                GridPosition position = step.removedPositions[index];
                if (!IsValidCascadePosition(position))
                {
                    LogCascadeError(stepIndex, position, $"removedPositions[{index}] is outside the visible 5x3 grid");
                    reconstructedMatrix = null;
                    return false;
                }

                if (removed[position.col, position.row])
                {
                    LogCascadeError(stepIndex, position, $"removedPositions[{index}] duplicates an earlier removed position");
                    reconstructedMatrix = null;
                    return false;
                }

                removed[position.col, position.row] = true;
            }
        }

        for (int column = 0; column < 5; column++)
        {
            var survivors = new List<int>(VisibleRowCount);
            for (int row = 0; row < VisibleRowCount; row++)
            {
                if (!removed[column, row])
                    survivors.Add(sourceMatrix[column][row]);
            }

            for (int row = 0; row < VisibleRowCount; row++)
                reconstructedMatrix[column][row] = -1;

            int firstDestinationRow = VisibleRowCount - survivors.Count;
            for (int survivorIndex = 0; survivorIndex < survivors.Count; survivorIndex++)
                reconstructedMatrix[column][firstDestinationRow + survivorIndex] = survivors[survivorIndex];
        }

        if (step.newSymbolsFilled != null)
        {
            for (int index = 0; index < step.newSymbolsFilled.Count; index++)
            {
                CascadeReplacement replacement = step.newSymbolsFilled[index];
                if (!IsValidCascadePosition(replacement) || !IsRomanSymbolId(replacement.symbolId))
                {
                    LogCascadeError(stepIndex, replacement, $"newSymbolsFilled[{index}] has an invalid position or Roman symbol ID");
                    reconstructedMatrix = null;
                    return false;
                }

                if (reconstructedMatrix[replacement.col][replacement.row] != -1)
                {
                    LogCascadeError(stepIndex, replacement, $"newSymbolsFilled[{index}] targets a non-empty cell after gravity");
                    reconstructedMatrix = null;
                    return false;
                }

                reconstructedMatrix[replacement.col][replacement.row] = replacement.symbolId;
            }
        }

        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                if (!IsRomanSymbolId(reconstructedMatrix[column][row]))
                {
                    LogCascadeError(stepIndex, new GridPosition { row = row, col = column },
                        "the server did not provide a replacement symbol for this empty cell");
                    reconstructedMatrix = null;
                    return false;
                }
            }
        }

        return true;
    }

    private bool TryVerifyMatricesMatch(
        List<List<int>> actual,
        List<List<int>> expected,
        int stepIndex,
        string reason)
    {
        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                if (actual[column][row] != expected[column][row])
                {
                    LogCascadeError(stepIndex, new GridPosition { row = row, col = column },
                        $"{reason}; expected {expected[column][row]}, reconstructed {actual[column][row]}");
                    return false;
                }
            }
        }

        return true;
    }

    private void ApplyCascadeMatrix(List<List<int>> matrix)
    {
        currentDisplayMatrix = CloneRomanMatrix(matrix);

        for (int column = 0; column < 5; column++)
        {
            SetResultSymbols(column, matrix[column]);
            HideAnimationColumn(column);
        }

        Debug.Log($"[CascadeDebug] SetResultSymbols applied matrix. Visible sprites: {FormatVisibleSpriteNames()}", this);
    }

    private static string FormatCascadeMatrix(List<List<int>> matrix)
    {
        if (matrix == null) return "null";

        var rows = new List<string>(VisibleRowCount);
        for (int row = 0; row < VisibleRowCount; row++)
        {
            var values = new List<string>(5);
            for (int column = 0; column < 5; column++)
                values.Add(matrix[column][row].ToString());
            rows.Add(string.Join(",", values));
        }

        return $"[{string.Join(" / ", rows)}]";
    }

    private string FormatVisibleSpriteNames()
    {
        var rows = new List<string>(VisibleRowCount);
        for (int row = 0; row < VisibleRowCount; row++)
        {
            var names = new List<string>(5);
            for (int column = 0; column < 5; column++)
            {
                Image image = GetNormalResultImage(column, row);
                names.Add(image != null && image.sprite != null ? image.sprite.name : "null");
            }
            rows.Add(string.Join(",", names));
        }

        return $"[{string.Join(" / ", rows)}]";
    }

    private bool TryCloneRomanMatrix(List<List<int>> source, string label, out List<List<int>> matrix)
    {
        matrix = null;
        if (source == null || source.Count != 5)
        {
            Debug.LogError($"[SlotView] Cascade rejected: {label} must contain five reel columns.", this);
            return false;
        }

        matrix = new List<List<int>>(5);
        for (int column = 0; column < 5; column++)
        {
            if (source[column] == null || source[column].Count != VisibleRowCount)
            {
                Debug.LogError($"[SlotView] Cascade rejected: {label} reel {column + 1} must contain three rows.", this);
                matrix = null;
                return false;
            }

            var reel = new List<int>(VisibleRowCount);
            for (int row = 0; row < VisibleRowCount; row++)
            {
                int symbolId = source[column][row];
                if (!IsRomanSymbolId(symbolId))
                {
                    Debug.LogError($"[SlotView] Cascade rejected: {label} has invalid symbol ID {symbolId} at reel {column + 1}, row {row + 1}.", this);
                    matrix = null;
                    return false;
                }
                reel.Add(symbolId);
            }
            matrix.Add(reel);
        }

        return true;
    }

    private static List<List<int>> CloneRomanMatrix(List<List<int>> source)
    {
        var clone = new List<List<int>>(source.Count);
        for (int column = 0; column < source.Count; column++)
            clone.Add(new List<int>(source[column]));
        return clone;
    }

    private static bool IsRomanSymbolId(int symbolId)
    {
        return symbolId >= 0 && symbolId < RomanSymbolCount;
    }

    private static bool IsValidCascadePosition(GridPosition position)
    {
        return position != null && position.row >= 0 && position.row < VisibleRowCount &&
            position.col >= 0 && position.col < 5;
    }

    private static bool IsValidCascadePosition(CascadeReplacement replacement)
    {
        return replacement != null && replacement.row >= 0 && replacement.row < VisibleRowCount &&
            replacement.col >= 0 && replacement.col < 5;
    }

    private void LogCascadeError(int stepIndex, GridPosition position, string reason)
    {
        string location = position == null ? "unknown position" : $"row {position.row}, col {position.col}";
        Debug.LogError($"[SlotView] Cascade step {stepIndex + 1} rejected at {location}: {reason}.", this);
    }

    private void LogCascadeError(int stepIndex, CascadeReplacement replacement, string reason)
    {
        GridPosition position = replacement == null ? null : new GridPosition
        {
            row = replacement.row,
            col = replacement.col
        };
        LogCascadeError(stepIndex, position, reason);
    }

    #endregion

    private void StopAnimationOverlays()
    {
        HideAllWinBoxes();
        for (int col = 0; col < 5; col++)
            HideAnimationColumn(col);
    }

    private Sprite GetSymbolSprite(int symbolId)
    {
        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            BuildSymbolSpriteArray();
        }

        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            Debug.LogError("[SlotView] symbolSprites array is null or empty after BuildSymbolSpriteArray!");
            return null;
        }

        // Validate against the Roman Empire backend ID range.
        if (symbolId < 0 || symbolId >= symbolSprites.Length)
        {
            Debug.LogWarning($"[SlotView] Invalid symbolId {symbolId}, using default sprite 0. Total sprites: {symbolSprites.Length}");
            return symbolSprites[0];
        }

        if (symbolSprites[symbolId] == null)
        {
            Debug.LogError($"[SlotView] Symbol sprite for ID {symbolId} is null!");
            return symbolSprites[0];
        }

        return symbolSprites[symbolId];
    }

    private int GetSymbolId(Sprite sprite)
    {
        if (sprite != null && symbolSprites != null)
        {
            for (int symbolId = 0; symbolId < symbolSprites.Length; symbolId++)
            {
                if (symbolSprites[symbolId] == sprite) return symbolId;
            }
        }

        return 0;
    }

    #endregion

    #region Spin Animation

    internal void StartSpin()
    {
        if (isSpinning || !HasValidResultCells(true)) return;
        if (symbolInfoCard != null) symbolInfoCard.HideCard();

        CleanupCascadePresentation(true);
        KillAllTweens();
        pendingResultMatrix = null;
        isSpinning = true;
        manualStopRequested = false;
        AudioManager.Instance?.PlaySpinningReel();
        DisableAllOverlays();

        for (int column = 0; column < 5; column++)
        {
            reelCycleCount[column] = 0;
            reelHasStopped[column] = false;
            reelResultPrepared[column] = false;
            StartReelCycle(column);
        }
    }


    private void StartReelCycle(int columnIndex)
    {
        if (!isSpinning || columnIndex >= reelTransforms.Length) return;

        RectTransform reel = reelTransforms[columnIndex] as RectTransform;
        if (reel == null)
        {
            Debug.LogError($"[SlotView] Reel {columnIndex + 1} needs a RectTransform.");
            return;
        }

        // A one-second base tween lets timeScale express the configured speed.
        const float baseCycleDuration = 1f;
        reelCycleBaseDurations[columnIndex] = baseCycleDuration;
        Vector2 stoppedPosition = GetReelStoppedPosition(columnIndex);
        float endY = stoppedPosition.y - ReelTravelDistance;
        SetReelStoppedPosition(columnIndex);
        Tween cycleTween = reel
            .DOAnchorPosY(endY, baseCycleDuration)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Flash)
            .OnUpdate(() => TryApplyPendingReelResult(columnIndex))
            .OnStepComplete(() =>
            {
                if (!isSpinning) return;

                // Handles a frame that skips over the 95% trigger.
                TryApplyPendingReelResult(columnIndex, force: true);
                reelCycleCount[columnIndex]++;
            });

        if (spinTweens.Count <= columnIndex)
            spinTweens.Add(cycleTween);
        else
            spinTweens[columnIndex] = cycleTween;

        ApplyCurrentSpinSpeedToReel(columnIndex);
    }

    private void TryApplyPendingReelResult(int columnIndex, bool force = false)
    {
        if (!isSpinning ||
            columnIndex < 0 ||
            columnIndex >= reelResultPrepared.Length ||
            reelResultPrepared[columnIndex] ||
            pendingResultMatrix == null ||
            columnIndex >= pendingResultMatrix.Count)
            return;

        List<int> symbols = pendingResultMatrix[columnIndex];
        if (symbols == null || symbols.Count != VisibleRowCount)
            return;

        if (!force)
        {
            RectTransform reel = reelTransforms[columnIndex] as RectTransform;
            if (reel == null) return;

            float progress = Mathf.InverseLerp(
                GetReelStoppedPosition(columnIndex).y,
                GetReelStoppedPosition(columnIndex).y - ReelTravelDistance,
                reel.anchoredPosition.y);

            if (progress < ResultAssignmentProgress)
                return;
        }

        SetResultSymbols(columnIndex, symbols);
        reelResultPrepared[columnIndex] = true;
    }

    private Vector2 GetReelStoppedPosition(int columnIndex)
    {
        if (!reelStoppedPositionsCaptured)
            CaptureReelStoppedPositions();

        if (columnIndex < 0 || columnIndex >= reelStoppedPositions.Length)
            return Vector2.zero;

        return reelStoppedPositions[columnIndex];
    }

    private void SetReelStoppedPosition(int columnIndex)
    {
        if (reelTransforms == null || columnIndex < 0 || columnIndex >= reelTransforms.Length) return;
        RectTransform reel = reelTransforms[columnIndex] as RectTransform;
        if (reel == null) return;
        reel.anchoredPosition = GetReelStoppedPosition(columnIndex);
    }

    private bool SkipStopWaits()
    {
        return manualStopRequested ||
            (gameManager != null && gameManager.currentSpinSpeed == SpinSpeed.QuickSpin);
    }

    private float GetStopTimeScale()
    {
        if (gameManager == null || gameManager.currentSpinSpeed != SpinSpeed.Turbo)
            return 1f;

        return Mathf.Max(1f, turbo.movementSpeed / Mathf.Max(1f, normal.movementSpeed));
    }

    private bool CanPlayScatterAnticipation()
    {
        return enableScatterAnticipation &&
            !manualStopRequested &&
            (gameManager == null || gameManager.currentSpinSpeed == SpinSpeed.Normal);
    }

    internal void RequestManualStop()
    {
        if (!isSpinning) return;
        manualStopRequested = true;
        StopAllScatterAnticipationVisuals();
    }

    private void OnValidate()
    {
        normal ??= new SpinModeSettings(2, 1800f);
        turbo ??= new SpinModeSettings(2, 2600f);
        quick ??= new SpinModeSettings(1, 5200f);
        foreach (SpinModeSettings settings in new[] { normal, turbo, quick })
        {
            settings.resetsBeforeStopping = Mathf.Max(1, settings.resetsBeforeStopping);
            settings.movementSpeed = Mathf.Max(1f, settings.movementSpeed);
        }
    }

    private void Update()
    {
        if (!isSpinning) return;
        // Inspector edits also take effect during an active spin.
        for (int column = 0; column < 5; column++)
            ApplyCurrentSpinSpeedToReel(column);
    }

    internal void OnSpinSpeedChanged(SpinSpeed speed)
    {
        if (!isSpinning) return;

        if (speed != SpinSpeed.Normal)
        {
            // Anticipation is Normal-only. Fast keeps its first-reel boundary wait;
            // Skip bypasses the boundary and spacing waits.
            StopAllScatterAnticipationVisuals();
        }

        for (int reelIndex = 0; reelIndex < reelCycleBaseDurations.Length; reelIndex++)
        {
            ApplyCurrentSpinSpeedToReel(reelIndex);
        }
    }

    private void ApplyCurrentSpinSpeedToReel(int reelIndex)
    {
        if (reelIndex < 0 || reelIndex >= reelCycleBaseDurations.Length ||
            reelIndex >= spinTweens.Count)
            return;

        Tween reelTween = spinTweens[reelIndex];
        float baseCycleDuration = reelCycleBaseDurations[reelIndex];
        if (baseCycleDuration <= 0f || reelTween == null || !reelTween.IsActive())
            return;

        SpinSpeed speed = gameManager != null
            ? gameManager.currentSpinSpeed
            : SpinSpeed.Normal;
        float targetCycleDuration = GetCycleDurationForSpeed(speed);
        float targetTimeScale = baseCycleDuration / targetCycleDuration;

        reelTween.timeScale = targetTimeScale;
    }

    private SpinModeSettings GetSpinSettings(SpinSpeed speed)
    {
        return speed switch
        {
            SpinSpeed.Turbo => turbo,
            SpinSpeed.QuickSpin => quick,
            _ => normal
        };
    }

    private float GetCycleDurationForSpeed(SpinSpeed speed)
    {
        return ReelTravelDistance / Mathf.Max(1f, GetSpinSettings(speed).movementSpeed);
    }

    #endregion

    #region Stop Spin

    internal void StopSpin(List<List<int>> resultMatrix, System.Action onComplete)
    {
        if (!TryNormalizeRomanResultMatrix(resultMatrix, out List<List<int>> reelResultMatrix))
        {
            AbortInvalidResultStop(onComplete);
            return;
        }

        resultMatrix = reelResultMatrix;

        if (!isSpinning)
        {
            currentDisplayMatrix = resultMatrix;
            for (int col = 0; col < 5; col++)
            {
                SetResultSymbols(col, resultMatrix[col]);
                HideAnimationColumn(col);
                SetReelStoppedPosition(col);
            }
            onComplete?.Invoke();
            return;
        }

        if (stopSpinCoroutine == null)
            stopSpinCoroutine = StartCoroutine(StopSpinSequence(resultMatrix, onComplete, false));
    }

    internal void StopSpinTogether(List<List<int>> resultMatrix, System.Action onComplete)
    {
        if (!TryNormalizeRomanResultMatrix(resultMatrix, out List<List<int>> reelResultMatrix))
        {
            AbortInvalidResultStop(onComplete);
            return;
        }

        resultMatrix = reelResultMatrix;

        if (!isSpinning)
        {
            currentDisplayMatrix = resultMatrix;
            for (int col = 0; col < 5; col++)
            {
                SetResultSymbols(col, resultMatrix[col]);
                HideAnimationColumn(col);
                SetReelStoppedPosition(col);
            }
            onComplete?.Invoke();
            return;
        }

        RequestManualStop();
        if (stopSpinCoroutine == null)
            stopSpinCoroutine = StartCoroutine(StopSpinSequence(resultMatrix, onComplete, true));
    }

    // SlotView displays matrix data as [reel column][visible row]. The current
    // Roman layout is always five columns by three visible rows. Some backend
    // integrations provide the same 15 values as [row][column]; normalize that
    // known transpose without changing any symbol ID or outcome.
    private bool TryNormalizeRomanResultMatrix(
        List<List<int>> source,
        out List<List<int>> normalized)
    {
        normalized = null;

        if (source == null)
        {
            Debug.LogError("[SlotView] Cannot stop reels: result matrix is null.", this);
            return false;
        }

        bool isColumnMajor = source.Count == 5;
        if (isColumnMajor)
        {
            for (int column = 0; column < 5; column++)
            {
                if (source[column] == null || source[column].Count != VisibleRowCount)
                {
                    isColumnMajor = false;
                    break;
                }
            }
        }

        if (isColumnMajor)
        {
            normalized = source;
        }
        else
        {
            bool isRowMajor = source.Count == VisibleRowCount;
            if (isRowMajor)
            {
                for (int row = 0; row < VisibleRowCount; row++)
                {
                    if (source[row] == null || source[row].Count != 5)
                    {
                        isRowMajor = false;
                        break;
                    }
                }
            }

            if (!isRowMajor)
            {
                string rowLengths = string.Empty;
                for (int index = 0; index < source.Count; index++)
                {
                    if (index > 0) rowLengths += ", ";
                    rowLengths += source[index] == null ? "null" : source[index].Count.ToString();
                }

                Debug.LogError(
                    $"[SlotView] Cannot stop reels: expected a 5x{VisibleRowCount} [column][row] matrix " +
                    $"or a {VisibleRowCount}x5 [row][column] matrix, but received {source.Count} outer lists " +
                    $"with lengths [{rowLengths}].",
                    this);
                return false;
            }

            normalized = new List<List<int>>(5);
            for (int column = 0; column < 5; column++)
            {
                var reel = new List<int>(VisibleRowCount);
                for (int row = 0; row < VisibleRowCount; row++)
                    reel.Add(source[row][column]);
                normalized.Add(reel);
            }

            Debug.LogWarning(
                "[SlotView] Received a 3x5 row-major result matrix; transposed it to the required 5x3 reel matrix.",
                this);
        }

        for (int column = 0; column < normalized.Count; column++)
        {
            for (int row = 0; row < normalized[column].Count; row++)
            {
                int symbolId = normalized[column][row];
                if (symbolId < 0 || symbolId >= RomanSymbolCount)
                {
                    Debug.LogError(
                        $"[SlotView] Cannot stop reels: symbol ID {symbolId} at reel {column + 1}, row {row + 1} " +
                        $"is outside the Roman Empire range 0-{RomanSymbolCount - 1}.",
                        this);
                    normalized = null;
                    return false;
                }
            }
        }

        return true;
    }

    private void AbortInvalidResultStop(System.Action onComplete)
    {
        pendingResultMatrix = null;
        KillAllTweens();

        isSpinning = false;
        manualStopRequested = false;
        for (int column = 0; column < 5; column++)
        {
            reelHasStopped[column] = true;
            reelResultPrepared[column] = false;
            HideAnimationColumn(column);
            SetReelStoppedPosition(column);
        }

        AudioManager.Instance?.StopSpinningReel();
        onComplete?.Invoke();
    }

    private IEnumerator StopSpinSequence(
        List<List<int>> resultMatrix,
        System.Action onComplete,
        bool stopTogether)
    {
        currentDisplayMatrix = resultMatrix;
        pendingResultMatrix = resultMatrix;
        if (stopTogether) RequestManualStop();

        int stoppedScatterCount = 0;
        for (int column = 0; column < 5; column++)
        {
            if (CanPlayScatterAnticipation() && stoppedScatterCount == ScatterCountForAnticipation)
                yield return PlayScatterAnticipation(column, scatterAnticipationDuration);

            // Normal requests each reel's next boundary after a pause.
            // Fast uses timed spacing after the first reel's boundary.
            // Skip and manual Stop advance to the next reel after one frame.
            yield return StopSingleReel(column, resultMatrix[column]);
            stoppedScatterCount += CountScatterSymbols(resultMatrix[column]);
        }

        // Landings can overlap because launch spacing can be less than 0.25 seconds.
        // Keep game completion tied to the last actual tween completion.
        yield return new WaitUntil(() => System.Array.TrueForAll(reelHasStopped, stopped => stopped));
        isSpinning = false;
        stopSpinCoroutine = null;
        AudioManager.Instance?.StopSpinningReel();
        onComplete?.Invoke();
    }

    private IEnumerator StopSingleReel(
        int columnIndex,
        List<int> targetSymbols)
    {
        int cycleWhenRequested = reelCycleCount[columnIndex];
        while (true)
        {
            SpinSpeed speed = gameManager != null
                ? gameManager.currentSpinSpeed
                : SpinSpeed.Normal;
            int requiredResets = Mathf.Max(1, GetSpinSettings(speed).resetsBeforeStopping);
            bool minimumMet = manualStopRequested ||
                reelCycleCount[columnIndex] >= requiredResets;
            bool boundaryReady = SkipStopWaits() ||
                (speed == SpinSpeed.Turbo && columnIndex > 0) ||
                reelCycleCount[columnIndex] > cycleWhenRequested;
            if (minimumMet && boundaryReady) break;

            yield return null;
        }

        spinTweens[columnIndex]?.Kill();
        // Prevent live movement-speed changes from scaling the landing tween.
        reelCycleBaseDurations[columnIndex] = 0f;
        Vector2 stoppedPosition = GetReelStoppedPosition(columnIndex);
        float stoppedY = stoppedPosition.y;
        RectTransform reel = (RectTransform)reelTransforms[columnIndex];
        reel.anchoredPosition = new Vector2(stoppedPosition.x, stoppedY + LandingStartOffset);
        TryApplyPendingReelResult(columnIndex, force: true);
        HideAnimationColumn(columnIndex);

        spinTweens[columnIndex] = reel
            .DOAnchorPosY(stoppedY, LandingDuration / GetStopTimeScale())
            .SetEase(Ease.OutBack)
            .SetSpeedBased(false)
            .OnComplete(() =>
            {
                reelHasStopped[columnIndex] = true;
                AudioManager.Instance?.PlayReelStop();
                if (CountScatterSymbols(targetSymbols) > 0)
                    AudioManager.Instance?.PlayScatterInReel();
            });

        float elapsed = 0f;
        while (true)
        {
            yield return null;
            elapsed += Time.deltaTime;

            float stopInterval = gameManager != null &&
                gameManager.currentSpinSpeed == SpinSpeed.Turbo &&
                columnIndex < reelHasStopped.Length - 1
                ? GetCycleDurationForSpeed(SpinSpeed.Normal) * 0.5f
                : NormalStopSpacing / GetStopTimeScale();
            if (elapsed >= stopInterval || SkipStopWaits()) break;
        }
    }

    private int CountScatterSymbols(IReadOnlyList<int> symbols)
    {
        int scatterSymbolId = gameManager?.gameConfig?.scatterSymbolId ?? -1;
        if (scatterSymbolId < 0 || symbols == null) return 0;

        int scatterCount = 0;
        int visibleRowCount = Mathf.Min(VisibleRowCount, symbols.Count);
        for (int row = 0; row < visibleRowCount; row++)
        {
            if (symbols[row] == scatterSymbolId)
            {
                scatterCount++;
            }
        }
        return scatterCount;
    }

    private IEnumerator PlayScatterAnticipation(int reelIndex, float duration)
    {
        if (duration <= 0f || reelIndex <= 0 || reelIndex >= 5 || !CanPlayScatterAnticipation())
            yield break;

        reelIsAnticipating[reelIndex] = true;
        ApplyCurrentSpinSpeedToReel(reelIndex);

        GameObject anticipationVisual = GetScatterAnticipationVisual(reelIndex);
        ImageAnimation anticipationAnimation = anticipationVisual != null
            ? anticipationVisual.GetComponent<ImageAnimation>()
            : null;
        if (anticipationVisual != null)
        {
            anticipationVisual.SetActive(true);
            if (anticipationAnimation != null)
            {
                anticipationAnimation.doLoopAnimation = true;
                anticipationAnimation.StopAnimation();
                anticipationAnimation.StartAnimation();
            }
        }

        AudioManager.Instance?.PlayReelTension();

        float elapsed = 0f;
        float fadeDuration = Mathf.Min(scatterAnticipationSoundFadeDuration, duration);
        bool fadeStarted = false;
        while (elapsed < duration && reelIsAnticipating[reelIndex] && CanPlayScatterAnticipation())
        {
            float remaining = duration - elapsed;
            if (!fadeStarted && fadeDuration > 0f && remaining <= fadeDuration)
            {
                fadeStarted = true;
                AudioManager.Instance?.FadeOutReelTension(fadeDuration);
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        StopScatterAnticipationVisual(reelIndex);
        AudioManager.Instance?.StopReelTension();
        reelIsAnticipating[reelIndex] = false;
        ApplyCurrentSpinSpeedToReel(reelIndex);
    }

    private GameObject GetScatterAnticipationVisual(int reelIndex)
    {
        int anticipationIndex = reelIndex - 1;
        return scatterAnticipationObjects != null &&
            anticipationIndex >= 0 && anticipationIndex < scatterAnticipationObjects.Length
                ? scatterAnticipationObjects[anticipationIndex]
                : null;
    }

    private void StopScatterAnticipationVisual(int reelIndex)
    {
        GameObject anticipationVisual = GetScatterAnticipationVisual(reelIndex);
        if (anticipationVisual == null) return;

        ImageAnimation animation = anticipationVisual.GetComponent<ImageAnimation>();
        if (animation != null)
        {
            animation.doLoopAnimation = false;
            animation.StopAnimation();
        }
        anticipationVisual.SetActive(false);
    }

    private void StopAllScatterAnticipationVisuals()
    {
        AudioManager.Instance?.StopReelTension();

        for (int reelIndex = 0; reelIndex < reelIsAnticipating.Length; reelIndex++)
        {
            reelIsAnticipating[reelIndex] = false;
        }

        if (scatterAnticipationObjects == null) return;

        for (int index = 0; index < scatterAnticipationObjects.Length; index++)
        {
            StopScatterAnticipationVisual(index + 1);
        }
    }


    #endregion

    #region Quick Spin

    internal void QuickStop(List<List<int>> resultMatrix, System.Action onComplete = null)
    {
        StopSpin(resultMatrix, onComplete);
    }

    #endregion

    #region Stop Symbol Animations

    internal void AnimateAllScatters(int loopCount)
    {
        if (currentDisplayMatrix == null) return;

        // Clear any individual hit animations before starting the collective one
        KillWinTweens();

        int actualScatterId = gameManager?.gameConfig != null ? gameManager.gameConfig.scatterSymbolId : -1;
        if (actualScatterId < 0) return;
        
        for (int col = 0; col < 5; col++)
        {
            for (int row = 0; row < currentDisplayMatrix[col].Count; row++)
            {
                if (currentDisplayMatrix[col][row] == actualScatterId)
                {
                    AnimateSymbolSingleLoop(col, row, loopCount);
                }
            }
        }
    }

    private void AnimateSymbolSingleLoop(int column, int row, int loopCount = 1)
    {
        Canvas.ForceUpdateCanvases();
        if (!TryPrepareWinSymbol(column, row, out SpineAnimController controller)) return;

        SetWinBoxVisible(column, row, true, GetWinLineColor(0));
        float loopDuration = Mathf.Max(0.01f, winSymbolLoopDuration);
        float duration = loopDuration * Mathf.Max(1, loopCount);
        float elapsedTime = 0f;
        Tween playback = DOTween.To(
                () => elapsedTime,
                value =>
                {
                    elapsedTime = value;
                    controller.SetSynchronizedTime(value, loopDuration);
                },
                duration,
                duration)
            .SetEase(Ease.Linear)
            .OnComplete(() => ResetSymbolScale(column, row));
        winTweens.Add(playback);
    }

    #endregion

    #region Win Line Animation

    internal void ShowWinLineAnimation(List<WinLine> winLines, System.Action onComplete)
    {
        // The first phase is the total-win presentation, so line artwork and
        // individual line amounts must start hidden.
        HideWinLinePresentation();

        if (winLines == null || winLines.Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        KillWinTweens();
        winAnimationCoroutine = StartCoroutine(PlayTwoPhaseWinLines(winLines, onComplete));
    }

    private IEnumerator PlayTwoPhaseWinLines(List<WinLine> winLines, System.Action onComplete)
    {
        const int multipleWinLineLoopCount = 2;
        const int winLinePresentationPassCount = 2;

        // ==========================================
        // PHASE 1: Show all winning icons at once
        // ==========================================
        HashSet<int> allWinPositions = new HashSet<int>();
        foreach (var winLine in winLines)
        {
            if (winLine.positions != null)
            {
                foreach (int flatIndex in winLine.positions)
                {
                    allWinPositions.Add(flatIndex);
                }
            }
        }

        Debug.Log($"[PlayTwoPhaseWinLines] Phase 1: Showing all {allWinPositions.Count} winning icons at once for {winLines.Count} win lines");

        // A free-spin trigger has another screen waiting after the win display.
        // Keep this animation finite, clean it up before invoking the callback,
        // and never enter the ordinary repeating win-line presentation.
        bool hasFreeSpinTrigger = gameManager != null &&
            gameManager.lastResult != null &&
            gameManager.lastResult.freeSpinData != null &&
            gameManager.lastResult.freeSpinData.isTriggered;

        if (hasFreeSpinTrigger)
        {
            yield return AnimateWinPositions(
                allWinPositions,
                1,
                false,
                null);

            HideAllWinLineTexts();
            KillWinTweens(false);
            winAnimationCoroutine = null;

            Debug.Log("[PlayTwoPhaseWinLines] Free-spin trigger animation complete. Continuing game flow.");
            onComplete?.Invoke();
            yield break;
        }

        List<WinLine> displayWinLines = new List<WinLine>();
        foreach (WinLine winLine in winLines)
        {
            if (winLine.positions != null && winLine.positions.Count > 0)
                displayWinLines.Add(winLine);
        }

        // Preserve the initial all-wins presentation for two complete symbol
        // loops before moving into the individual winning-line sequence.
        yield return AnimateWinPositions(
            allWinPositions,
            multipleWinLineLoopCount,
            false,
            null);

        HideAllWinLineTexts();
        HideWinLinePresentation();

        // Invoke onComplete immediately after Phase 1 so game logic (Free Spins / Autoplay / Win complete) can proceed
        onComplete?.Invoke();

        // Skip Phase 2 while the server-authoritative free-spin trigger is being processed.
        bool hasSpecialFeature = gameManager != null && gameManager.lastResult != null &&
            gameManager.lastResult.freeSpinData != null &&
            gameManager.lastResult.freeSpinData.isTriggered;

        bool skipPhase2 = (gameManager != null && (gameManager.isInFreeSpins || gameManager.isAutoPlaying)) || hasSpecialFeature;
        if (skipPhase2)
        {
            KillWinTweens(false);
            yield break;
        }

        if (displayWinLines.Count == 0)
        {
            KillWinTweens(false);
            yield break;
        }

        // ==========================================
        // PHASE 2: Show two complete passes through the individual win lines.
        // ==========================================
        for (int pass = 0; pass < winLinePresentationPassCount; pass++)
        {
            foreach (WinLine winLine in displayWinLines)
            {
                HideAllWinLineTexts();
                HideWinLinePresentation();

                AudioManager.Instance?.PlayWinLineSwitch();
                ShowWinLinePresentation(winLine);

                yield return AnimateWinPositions(
                    winLine.positions,
                    multipleWinLineLoopCount,
                    winBoxLineIndex: winLine.lineId);
            }
        }

        // PHASE 3: Animate all winning symbols together until the next spin.
        HideAllWinLineTexts();
        HideWinLinePresentation();

        yield return AnimateWinPositions(
            allWinPositions,
            multipleWinLineLoopCount,
            continueUntilNextSpin: true);
    }

    private IEnumerator AnimateWinPositions(
        IEnumerable<int> flatPositions,
        int loopCountTarget,
        bool continueUntilNextSpin = false,
        System.Action onInitialLoopsComplete = null,
        ISet<int> positionsToKeepActive = null,
        int winBoxLineIndex = 0)
    {
        if (flatPositions == null) yield break;

        int rowLimit = VisibleRowCount;
        loopCountTarget = Mathf.Max(1, loopCountTarget);
        float loopDuration = Mathf.Max(0.01f, winSymbolLoopDuration);

        List<SpineAnimController> activeAnims = new List<SpineAnimController>();
        List<Vector2Int> activePositions = new List<Vector2Int>();
        List<int> activeFlatIndices = new List<int>();
        HashSet<int> preparedPositions = new HashSet<int>();
        Color winBoxColor = GetWinLineColor(winBoxLineIndex);
        Canvas.ForceUpdateCanvases();

        foreach (int flatIndex in flatPositions)
        {
            int row = flatIndex / 5;
            int col = flatIndex % 5;

            if (flatIndex < 0 || col >= 5 || row >= rowLimit || !preparedPositions.Add(flatIndex)) continue;
            if (!TryPrepareWinSymbol(col, row, out SpineAnimController controller)) continue;

            activeAnims.Add(controller);
            activePositions.Add(new Vector2Int(col, row));
            activeFlatIndices.Add(flatIndex);
        }

        // Activate every position before advancing the shared clock so all
        // symbols and WinBoxes begin on the same rendered frame.
        for (int index = 0; index < activeAnims.Count; index++)
        {
            Vector2Int position = activePositions[index];
            SetWinBoxVisible(position.x, position.y, true, winBoxColor);
        }

        if (activeAnims.Count > 0)
        {
            float phaseDuration = loopDuration * loopCountTarget;
            float elapsedTime = 0f;

            while (elapsedTime < phaseDuration)
            {
                for (int index = 0; index < activeAnims.Count; index++)
                {
                    activeAnims[index].SetSynchronizedTime(elapsedTime, loopDuration);
                }

                yield return null;
                elapsedTime += Time.deltaTime;
            }

            // Put every animation on the exact shared boundary in the same frame.
            for (int index = 0; index < activeAnims.Count; index++)
            {
                activeAnims[index].SetSynchronizedTime(phaseDuration, loopDuration);
            }
            elapsedTime = phaseDuration;

            onInitialLoopsComplete?.Invoke();

            if (continueUntilNextSpin)
            {
                while (true)
                {
                    yield return null;
                    elapsedTime += Time.deltaTime;

                    for (int index = 0; index < activeAnims.Count; index++)
                    {
                        activeAnims[index].SetSynchronizedTime(elapsedTime, loopDuration);
                    }
                }
            }

            for (int i = 0; i < activeAnims.Count; i++)
            {
                if (positionsToKeepActive != null && positionsToKeepActive.Contains(activeFlatIndices[i]))
                    continue;

                Vector2Int position = activePositions[i];
                ResetSymbolScale(position.x, position.y);
            }
        }
        else
        {
            yield return new WaitForSeconds(loopDuration * loopCountTarget);
            onInitialLoopsComplete?.Invoke();
        }
    }

    private void ShowWinLineTextOnIcon(int col, int row, double winAmount)
    {
        Image symbolImage = GetNormalResultImage(col, row);
        if (symbolImage == null) return;

        Transform textTransform = symbolImage.transform.Find("WinLineText");
        if (textTransform != null)
        {
            var tmpText = textTransform.GetComponent<TMPro.TMP_Text>();
            if (tmpText != null)
            {
                tmpText.text = winAmount.ToString("0.###");
            }
            AnimateTextScaleAppear(textTransform);
        }
    }

    private void HideAllWinLineTexts()
    {
        for (int col = 0; col < 5; col++)
        {
            for (int row = 0; row < VisibleRowCount; row++)
            {
                Image image = GetNormalResultImage(col, row);
                if (image != null)
                {
                    Transform textTransform = image.transform.Find("WinLineText");
                    if (textTransform != null)
                    {
                        textTransform.DOKill();
                        textTransform.localScale = Vector3.one;
                        textTransform.gameObject.SetActive(false);
                    }
                }
            }
        }
    }

    private void ShowWinLinePresentation(WinLine winLine)
    {
        HideWinLinePresentation();
        if (winLine == null || winLine.positions == null || winLine.positions.Count == 0) return;

        // Server lineIndex is zero-based, matching Line1 through Line40 in this list.
        int lineIndex = winLine.lineId;
        if (lineIndex >= 0 && lineIndex < winLineObjects.Count && winLineObjects[lineIndex] != null)
        {
            winLineObjects[lineIndex].SetActive(true);
        }

        int amountRow = GetWinAmountRow(winLine);
        TMPro.TMP_Text amountText = amountRow switch
        {
            0 => winAmountTopText,
            1 => winAmountMidText,
            2 => winAmountLowerMidText,
            _ => winAmountBottomText
        };

        if (amountText != null)
        {
            string amount = winLine.winAmount.ToString(
                "0.###",
                System.Globalization.CultureInfo.InvariantCulture);

            var builder = new System.Text.StringBuilder(amount.Length * 11);

            foreach (char character in amount)
            {
                if (character >= '0' && character <= '9')
                    builder.Append("<sprite=").Append(character - '0').Append('>');
                else if (character == '.')
                    builder.Append("<sprite=10>");
            }

            if (amountText.spriteAsset == null && winAmountTopText != null)
                amountText.spriteAsset = winAmountTopText.spriteAsset;

            amountText.richText = true;
            amountText.text = builder.ToString();
            amountText.gameObject.SetActive(true);
        }
    }

    private int GetWinAmountRow(WinLine winLine)
    {
        int centerReelIndex = gameManager != null && gameManager.gameConfig != null
            ? gameManager.gameConfig.reelCount / 2
            : 2;

        // Use the complete configured payline rather than only the winning
        // symbols. A partial win can stop before the centre reel, while its
        // line still crosses Top, Mid, or Bottom there.
        List<List<int>> paylines = gameManager?.gameConfig?.paylines;
        if (paylines != null &&
            winLine.lineId >= 0 && winLine.lineId < paylines.Count &&
            paylines[winLine.lineId] != null &&
            centerReelIndex >= 0 && centerReelIndex < paylines[winLine.lineId].Count)
        {
            return Mathf.Clamp(paylines[winLine.lineId][centerReelIndex], 0, VisibleRowCount - 1);
        }

        // Safe fallback for incomplete configuration data.
        foreach (int flatIndex in winLine.positions)
        {
            if (flatIndex % 5 == centerReelIndex)
            {
                return Mathf.Clamp(flatIndex / 5, 0, VisibleRowCount - 1);
            }
        }

        return Mathf.Clamp(winLine.positions[0] / 5, 0, VisibleRowCount - 1);
    }

    private void HideWinLinePresentation()
    {
        if (winLineObjects != null)
        {
            foreach (GameObject lineObject in winLineObjects)
            {
                if (lineObject != null) lineObject.SetActive(false);
            }
        }

        if (winAmountTopText) winAmountTopText.gameObject.SetActive(false);
        if (winAmountMidText) winAmountMidText.gameObject.SetActive(false);
        if (winAmountLowerMidText) winAmountLowerMidText.gameObject.SetActive(false);
        if (winAmountBottomText) winAmountBottomText.gameObject.SetActive(false);
    }

    private void AnimateTextScaleAppear(Transform textTransform, float popScale = 1.2f, float durationUp = 0.15f, float durationDown = 0.10f)
    {
        if (textTransform == null) return;
        textTransform.DOKill();
        textTransform.localScale = Vector3.zero;
        textTransform.gameObject.SetActive(true);

        Sequence seq = DOTween.Sequence();
        seq.Append(textTransform.DOScale(popScale, durationUp).SetEase(Ease.OutQuad));
        seq.Append(textTransform.DOScale(1.0f, durationDown).SetEase(Ease.InQuad));
        winTweens.Add(seq);
    }
    private void ResetSymbolScale(int col, int row)
    {
        SetWinBoxVisible(col, row, false);
        Image resultImage = GetNormalResultImage(col, row);
        if (resultImage != null)
        {
            resultImage.DOKill();
            resultImage.gameObject.SetActive(true);
            resultImage.transform.localScale = Vector3.one;
            // Restore alpha to full opacity
            Color c = resultImage.color;
            resultImage.color = new Color(c.r, c.g, c.b, 1f);
        }

        SpineAnimController controller = GetSpineController(col, row);
        if (controller != null)
        {
            controller.Stop();
            controller.gameObject.SetActive(false);
        }
        if (resultImage != null && currentDisplayMatrix != null && col < currentDisplayMatrix.Count &&
            currentDisplayMatrix[col] != null && row < currentDisplayMatrix[col].Count)
            resultImage.sprite = GetSymbolSprite(currentDisplayMatrix[col][row]);
        SetNormalResultVisible(col, row, true);
    }


    private void AnimateWinSymbol(int column, int row)
    {
        int loopCount = (gameManager != null && (gameManager.isInFreeSpins || gameManager.isAutoPlaying)) ? 1 : winSymbolLoopCount;
        Sequence sequence = DOTween.Sequence();
        if (winLineBoxToAnimationDelay > 0f)
            sequence.AppendInterval(winLineBoxToAnimationDelay);
        sequence.AppendCallback(() => AnimateSymbolSingleLoop(column, row, loopCount));
        winTweens.Add(sequence);
    }

    private void KillWinTweens(bool stopCoroutine = true)
    {
        HideAllWinBoxes();
        foreach (var tween in winTweens)
        {
            tween?.Kill();
        }
        winTweens.Clear();

        if (stopCoroutine && winAnimationCoroutine != null)
        {
            StopCoroutine(winAnimationCoroutine);
            winAnimationCoroutine = null;
        }

        if (stopCoroutine && loopingWinSymbolsCoroutine != null)
        {
            StopCoroutine(loopingWinSymbolsCoroutine);
            loopingWinSymbolsCoroutine = null;
        }

        StopAnimationOverlays();

        HideAllWinLineTexts();
        HideWinLinePresentation();
    }

    #endregion


    internal List<List<int>> GetCurrentDisplayMatrix()
    {
        return currentDisplayMatrix;
    }

    internal bool IsSpinning()
    {
        return isSpinning;
    }


    private void KillAllTweens()
    {
        if (stopSpinCoroutine != null)
        {
            StopCoroutine(stopSpinCoroutine);
            stopSpinCoroutine = null;
        }
        StopAllScatterAnticipationVisuals();

        foreach (var tween in spinTweens)
        {
            tween?.Kill();
        }
        spinTweens.Clear();

        for (int reelIndex = 0; reelIndex < reelCycleBaseDurations.Length; reelIndex++)
        {
            reelCycleBaseDurations[reelIndex] = 0f;
        }

        KillWinTweens();
    }

    #region Cleanup

    private void OnDisable()
    {
        CleanupCascadePresentation(true);
    }

    private void OnDestroy()
    {
        CleanupCascadePresentation(true);
        KillAllTweens();
    }

    #endregion
}

[System.Serializable]
public class ReelImages
{
    public List<Image> images = new List<Image>(16);
}

// Enlarges only the rendered UI mesh, leaving the cell RectTransform unchanged.
internal sealed class RomanReelPlateVisual : BaseMeshEffect
{
    private const float PlateVisualSize = 1.10f;
    private Sprite[] romanSymbols;
    private Image plateImage;

    internal void SetSymbols(Sprite[] sprites)
    {
        romanSymbols = sprites;
        if (plateImage == null) plateImage = GetComponent<Image>();
        if (graphic != null) graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vertices)
    {
        if (!IsActive() || plateImage == null || romanSymbols == null || vertices.currentVertCount == 0)
            return;

        Sprite current = plateImage.overrideSprite;
        bool isRomanSymbol = false;
        foreach (Sprite symbol in romanSymbols)
        {
            if (symbol != null && symbol == current)
            {
                isRomanSymbol = true;
                break;
            }
        }
        if (!isRomanSymbol) return;

        // The Image has already fitted the sprite while preserving its aspect ratio.
        // Scale about the fitted geometry's centre, without changing its RectTransform.
        UIVertex vertex = default;
        Vector2 minimum = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 maximum = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertex, i);
            minimum = Vector2.Min(minimum, vertex.position);
            maximum = Vector2.Max(maximum, vertex.position);
        }
        Vector2 centre = (minimum + maximum) * 0.5f;
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertex, i);
            Vector3 position = vertex.position;
            position.x = centre.x + (position.x - centre.x) * PlateVisualSize;
            position.y = centre.y + (position.y - centre.y) * PlateVisualSize;
            vertex.position = position;
            vertices.SetUIVertex(vertex, i);
        }
    }
}
