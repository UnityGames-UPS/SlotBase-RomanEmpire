using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private JSFunctCalls jsFunctCalls;
    [SerializeField] private OCController orientationController;

    [Header("Loading & Intro")]
    [SerializeField] private GameObject gameScreen;



    [Header("Bet Controls")]
    [SerializeField] private TMP_Text betAmountText;
    [SerializeField] private Button betPlusButton;
    [SerializeField] private Button betMinusButton;
    [Header("Bet Controls - Portrait")]
    [SerializeField] private TMP_Text betAmountTextPortrait;
    [SerializeField] private Button betPlusButtonPortrait;
    [SerializeField] private Button betMinusButtonPortrait;

    [Header("Balance & Win")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text winAmountText;
    [SerializeField] private GameObject winTextObject;
    [SerializeField] private GameObject goodLuckObject;
    [Header("Balance & Win - Portrait")]
    [SerializeField] private TMP_Text balanceTextPortrait;
    [SerializeField] private TMP_Text winAmountTextPortrait;
    [SerializeField] private GameObject winTextObjectPortrait;
    [SerializeField] private GameObject goodLuckObjectPortrait;

    [Header("Bonus Wheel")]
    [SerializeField] private GameObject wheelScreen;
    [SerializeField] private Button wheelSpinButton;
    [SerializeField] private Button wheelSpinButton2;
    [SerializeField] private Transform wheelTitleTransform;
    [SerializeField] private List<Transform> wheelTitleObjects = new List<Transform>();
    [SerializeField] private CanvasGroup transitionBackFilm;
    [SerializeField] private StarFountain wheelCoinFountain;
    [SerializeField] private Transform wheelAnticlockwiseRotatingObject;
    [SerializeField] private float wheelRotationDuration = 8f;
    private Tween wheelAnticlockwiseRotationTween;
    private List<Tween> wheelTitleTweens = new List<Tween>();
    private Dictionary<Transform, Vector3> wheelTitleInitialScales = new Dictionary<Transform, Vector3>();
    [Header("Bonus Wheel - Portrait")]
    [SerializeField] private Button wheelSpinButtonPortrait;
    [SerializeField] private Button wheelSpinButtonPortrait2;
    [SerializeField] private Transform wheelTitleTransformPortrait;

    [Header("Roman Bonus Game UI")]
    [SerializeField] private GameObject romanBonusGameRoot;
    [SerializeField] private Button romanBonusStartButton;
    [SerializeField] private Image romanBonusStartButtonImage;
    [SerializeField] private Sprite romanBonusOrangeStartSprite;
    [SerializeField] private Sprite romanBonusGreyButtonSprite;
    [SerializeField] private Image[] romanBonusMysteryOptionImages;
    [SerializeField] private Button[] romanBonusMysteryOptionButtons;
    [SerializeField] private Animator[] romanBonusQuestionMarkAnimators;
    [SerializeField] private TMP_Text romanBonusMultiplierText;
    [SerializeField] private TMP_Text romanBonusTotalWinAmountText;
    private TMP_Text romanBonusThisWinText;
    private double romanBonusPendingPrize;
    private double romanBonusPendingTotal;
    private bool romanBonusPendingPresentation;
    [SerializeField] private Spine.Unity.SkeletonGraphic romanBonusCoinShower;
    [SerializeField] private Sprite romanBonusSwordHalfSprite;
    [SerializeField] private Sprite romanBonusSwordFullSprite;
    [SerializeField] private Sprite romanBonusShieldHalfSprite;
    [SerializeField] private Sprite romanBonusShieldFullSprite;

    [Header("Roman Bonus Screen Transition")]
    [SerializeField] private GameObject romanBonusLandscapeBackground;
    [SerializeField] private GameObject romanBonusPortraitBackground;
    [SerializeField] private GameObject romanBonusFreeSpinsLandscapeBackground;
    [SerializeField] private GameObject romanBonusFreeSpinsPortraitBackground;
    [SerializeField] private GameObject romanBonusCurtains;
    
    [Header("Universal Win Popup")]
    [SerializeField] private GameObject universalWinPopup;
    [SerializeField] private RectTransform universalWinPopupRect;
    [SerializeField] private GameObject uwpCongratulationsTitle;
    [SerializeField] private GameObject uwpYouWonSubtitle;
    [SerializeField] private TMP_Text uwpWinAmountText;
    [SerializeField] private TMP_Text uwpFreeSpinCountText;
    [SerializeField] private GameObject uwpFreeSpinObject;
    [SerializeField] private Button uwpTakeButton;
    [Header("Universal Win Popup - Portrait")]
    [SerializeField] private Button uwpTakeButtonPortrait;
    [Header("Universal Win Popup - Star Particle Burst")]
    [SerializeField] private StarFountain starFountain;

    [Header("Spin Button")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button stopButton;
    [Header("Spin Button - Portrait")]
    [SerializeField] private Button spinButtonPortrait;
    [SerializeField] private Button stopButtonPortrait;

    [Header("Auto Play Stop Control")]
    [SerializeField] private Button autoSpinStopButton;
    [SerializeField] private TMP_Text autoSpinRemainingText;
    [Header("Auto Play Stop Control - Portrait")]
    [SerializeField] private Button autoSpinStopButtonPortrait;
    [SerializeField] private TMP_Text autoSpinRemainingTextPortrait;

    [Header("Auto Play Panel")]
    [SerializeField] private GameObject autoPlayPanel;
    [SerializeField] private RectTransform autoPlayPanelRect;
    [SerializeField] private Button autoPlayCloseButton;
    [Header("Auto Play Selection Buttons")]
    [SerializeField] private Button autoPlay10Button;
    [SerializeField] private Button autoPlay50Button;
    [SerializeField] private Button autoPlay100Button;
    [SerializeField] private Button autoPlay200Button;
    [SerializeField] private Button autoPlay500Button;
    [SerializeField] private Button autoPlayInfiniteButton;

    [Header("Auto Play Panel - Portrait")]
    [SerializeField] private GameObject autoPlayPanelPortrait;
    [SerializeField] private RectTransform autoPlayPanelRectPortrait;
    [SerializeField] private Button autoPlayCloseButtonPortrait;
    [SerializeField] private Button autoPlay10ButtonPortrait;
    [SerializeField] private Button autoPlay50ButtonPortrait;
    [SerializeField] private Button autoPlay100ButtonPortrait;
    [SerializeField] private Button autoPlay200ButtonPortrait;
    [SerializeField] private Button autoPlay500ButtonPortrait;
    [SerializeField] private Button autoPlayInfiniteButtonPortrait;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private RectTransform settingsPanelRect;
    [SerializeField] private Button settingsOpenButton;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private Button settingsBgCloseButton;
    [SerializeField] private Button gameQuitButton;
    [Header("Settings Panel - Portrait")]
    [SerializeField] private GameObject settingsPanelPortrait;
    [SerializeField] private RectTransform settingsPanelRectPortrait;
    [SerializeField] private Button settingsOpenButtonPortrait;
    [SerializeField] private Button settingsCloseButtonPortrait;
    [SerializeField] private Button settingsBgCloseButtonPortrait;
    [SerializeField] private Button gameQuitButtonPortrait;

    [Header("Speed Buttons (Three-Layer Toggle)")]
    [SerializeField] private Button normalSpeedButton;
    [SerializeField] private Button turboSpeedButton;
    [SerializeField] private Button quickSpeedButton;
    [Header("Speed Buttons - Portrait")]
    [SerializeField] private Button normalSpeedButtonPortrait;
    [SerializeField] private Button turboSpeedButtonPortrait;
    [SerializeField] private Button quickSpeedButtonPortrait;

    [Header("Sound Panel")]
    [SerializeField] private GameObject soundPanel;
    [SerializeField] private RectTransform soundPanelRect;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button soundPanelCloseButton;
    [SerializeField] private Button soundPanelOpenButton;
    [SerializeField] private Button soundPanelOpenButtonPortrait;

    [Header("Game Rules Panel")]
    [SerializeField] private GameObject gameRulesPanel;
    [SerializeField] private RectTransform gameRulesPanelRect;
    [SerializeField] private Button gameRulesOpenButton;
    [SerializeField] private Button gameRulesBackButton;
    [Header("Game Rules Panel - Portrait")]
    [SerializeField] private Button gameRulesOpenButtonPortrait;

    [Header("Guide Panel")]
    [SerializeField] private GameObject guidePanel;
    [SerializeField] private RectTransform guidePanelRect;
    [SerializeField] private Button guideOpenButton;
    [SerializeField] private Button guideBackButton;
    [Header("Guide Panel - Portrait")]
    [SerializeField] private Button guideOpenButtonPortrait;

    [Header("Game Rules Dynamic Texts")]
    [SerializeField] private TMP_Text totalLineCountText;
    [SerializeField] private TMP_Text totalLineCountTextPortrait;
    [SerializeField] private TMP_Text ruleSymbol0Text;
    [SerializeField] private TMP_Text ruleSymbol1Text;
    [SerializeField] private TMP_Text ruleSymbol2Text;
    [SerializeField] private TMP_Text ruleSymbol3Text;
    [SerializeField] private TMP_Text ruleSymbol4Text;
    [SerializeField] private TMP_Text ruleSymbol5Text;
    [SerializeField] private TMP_Text ruleSymbol6Text;
    [SerializeField] private TMP_Text ruleSymbol7Text;
    [SerializeField] private TMP_Text ruleSymbol8Text;
    [SerializeField] private TMP_Text ruleSymbol9Text;

    // Mummy; Goblin/Vampire/Werewolf; A/K; Q/J; 10/9; Scatter.
    // Grouped symbols share a paytable, so each block uses its first symbol.
    private static readonly int[] InfoPageMultiplierSymbolIds = { 2, 3, 6, 8, 10, 1 };

    [Header("Free Games Feature Panel")]
    [SerializeField] private GameObject freeGamesFeaturePanel;
    [SerializeField] private GameObject freeGamesStartPanel;
    [SerializeField] private GameObject freeGamesMidPanel;
    [SerializeField] private GameObject gameLogo;
    [SerializeField] private GameObject freeGamesEndPanel;
    [SerializeField] private GameObject freeGamesBlackFilm;
    [SerializeField] private GameObject freeGamesBrokenGlass;
    [SerializeField] private GameObject landscapeGreyFilm;
    [SerializeField] private GameObject portraitGreyFilm;
    [SerializeField] private Button freeGamesStartButtonLandscape;
    [SerializeField] private Button freeGamesStartButtonPortrait;
    [SerializeField] private Button freeGamesTakeButtonLandscape;
    [SerializeField] private Button freeGamesTakeButtonPortrait;
    [SerializeField] private Button freeGamesContinueButton;
    [SerializeField] private Transform freeGamesEndTitle;
    [SerializeField] private TMP_Text freeGamesRemainingSpriteText;
    [SerializeField] private TMP_Text freeGamesGameWinSpriteText;
    [SerializeField] private TMP_Text freeGamesFeatureWinSpriteText;
    [SerializeField] private TMP_Text freeGamesTotalWinSpriteText;

    [Header("Roman Free Spins Counter")]
    [SerializeField] private TMP_Text romanFreeSpinsRemainingText;
    [SerializeField] private Spine.Unity.SkeletonGraphic freeSpinTransitionGraphic;
    [SerializeField] private Image freeSpinTransitionBackdrop;
    [SerializeField] private Spine.Unity.SkeletonGraphic romanFreeSpinsTextGraphic;
    [SerializeField] private Spine.Unity.SkeletonGraphic romanFreeSpinsCongratulationsGraphic;
    [SerializeField] private TMP_Text romanFreeSpinsCongratulationsAmount;
    private Spine.TrackEntry romanFreeSpinsCongratulationsEntry;
    private Coroutine romanFreeSpinsEndCoroutine;
    private bool romanFreeSpinsCongratulationsPending;
    private bool romanFreeSpinsTakeReady;
    private bool romanFreeSpinsScreenActive;
    private double? romanFreeSpinsConfirmedTotal;
    [SerializeField] private float freeGamesAmountCountDuration = 2f;
    [SerializeField] private float freeGamesStartDisplayDuration = 3f;

    [Header("Roman Cascade Jewels")]
    [SerializeField] private GameObject cascadeJewelBar;
    [SerializeField] private Image[] cascadeJewelSlots = new Image[7];
    [SerializeField] private Spine.Unity.SkeletonGraphic cascadeJewelFire;
    [SerializeField] private Spine.Unity.SkeletonGraphic cascadeComboBoard;
    [SerializeField] private TMP_Text cascadeComboNumber;
    [SerializeField] private TMP_Text cascadeComboAmount;
    private Spine.TrackEntry cascadeFireEntry;
    private Spine.TrackEntry cascadeComboEntry;
    private bool cascadeComboFinished;
    private Spine.TrackEntry freeSpinTransitionEntry;
    private Tween freeSpinTransitionBackdropTween;
    private System.Action freeSpinTransitionCompletion;

    internal bool HasCascadeJewelPresentationReferences
    {
        get
        {
            if (cascadeJewelBar == null || cascadeJewelSlots == null || cascadeJewelSlots.Length == 0)
                return false;

            for (int index = 0; index < cascadeJewelSlots.Length; index++)
            {
                if (cascadeJewelSlots[index] == null)
                    return false;
            }

            return true;
        }
    }

    internal int CascadeJewelSlotCapacity =>
        cascadeJewelSlots == null ? 0 : cascadeJewelSlots.Length;

    [Header("Ping Display")]
    [SerializeField] private TMP_Text pingText;
    [SerializeField] private TMP_Text pingTextPortrait;

    [Header("Platform Jackpot")]
    [SerializeField] private TMP_Text grandJackpotText;
    [SerializeField] private TMP_Text majorJackpotText;
    [SerializeField] private TMP_Text minorJackpotText;
    [SerializeField] private TMP_Text miniJackpotText;

    [Header("Platform Jackpot - Portrait")]
    [SerializeField] private TMP_Text grandJackpotTextPortrait;
    [SerializeField] private TMP_Text majorJackpotTextPortrait;
    [SerializeField] private TMP_Text minorJackpotTextPortrait;
    [SerializeField] private TMP_Text miniJackpotTextPortrait;

    [Header("Platform Jackpot - Portrait Floating Icons")]
    [SerializeField] private RectTransform grandJackpotIconPortrait;
    [SerializeField] private RectTransform majorJackpotIconPortrait;
    [SerializeField] private RectTransform minorJackpotIconPortrait;
    [SerializeField] private RectTransform miniJackpotIconPortrait;

    private const float PortraitJackpotFloatDistance = 12f;
    private const float PortraitJackpotFloatDuration = 2f;
    private readonly List<Tween> portraitJackpotIconTweens = new List<Tween>();
    private readonly Dictionary<RectTransform, Vector2> portraitJackpotIconStartPositions =
        new Dictionary<RectTransform, Vector2>();

    [Header("Expand-Shrink Controls")]
    [SerializeField] private Button expandButton;
    [SerializeField] private Button shrinkButton;
    [Header("Expand-Shrink Controls - Portrait")]
    [SerializeField] private Button expandButtonPortrait;
    [SerializeField] private Button shrinkButtonPortrait;

    private bool isExpanded = false;
    private bool isSettingsPanelOpen = false;

    private Tween balanceTween;
    private Tween winTween;
    private double totalFreeSpinWin = 0;
    private int totalFreeSpinsAwarded = 0;

    private int initialFreeSpins = 0;

    private Tween freeGamesAmountTween;
    private Coroutine freeGamesStartAnnouncementCoroutine;
    private int pendingFreeSpins;
    private double freeGamesTriggerWin;
    private double freeGamesFeatureWin;
    private double freeGamesHeldBalance;
    private bool isFreeGamesFeatureActive;
    private bool isFreeGamesEndScreenActive;
    private bool isFreeGamesAmountAnimationComplete;
    private bool isFreeGamesRetriggerStart;
    private bool isFreeGamesAwaitingStartButton;
    private bool FreeSpinControlsLocked =>
        gameManager != null && gameManager.AreFreeSpinControlsLocked;

    // Optimistic balance: the locally-deducted balance shown while the spin is in flight
    private double optimisticBalance = 0;
    private bool hasOptimisticBalance = false;

    [Header("Rapid Stop Cooldown")]
    [Tooltip("Seconds the player must wait before pressing Stop again after an immediate stop.")]
    [SerializeField] private float rapidStopCooldown = 1f;
    private float lastRapidStopTime = -99f;

    private int currentRulesPage = 0;
    private bool isPageAnimating;
    [Header("UI State")]
    private double currentWinDisplayValue = 0;
    private int currentWinDecimalPlaces = 0;
    private bool isSpecialWinActive = false;
    internal bool IsSpecialWinActive => isSpecialWinActive;
    public System.Action OnSpecialWinComplete;

    // Universal Win Popup state
    private System.Action universalWinPopupCallback;
    private Coroutine uwpAutoCloseCoroutine;
    private Tween uwpWinTween;
    [SerializeField] private float uwpAutoCloseDelay = 5f;

    public enum RomanBonusGameUiState
    {
        Hidden,
        Ready,
        AwaitingSelection,
        SelectionPending,
        AwaitingBackendResult,
        Revealing,
        ReadyForNextRound,
        AwaitingCollectConfirmation,
        Completed
    }

    /// <summary>
    /// UI-facing reveal artwork values. A future backend adapter must choose
    /// one explicitly from its confirmed response; option index never implies
    /// an outcome.
    /// </summary>
    public enum RomanBonusRevealArtwork
    {
        SwordHalf,
        SwordFull,
        ShieldHalf,
        ShieldFull
    }

    public RomanBonusGameUiState RomanBonusState { get; private set; } = RomanBonusGameUiState.Hidden;
    public int RomanBonusSelectedOptionIndex { get; private set; } = -1;
    public int RomanBonusRemainingLives { get; private set; }
    public double RomanBonusBackendConfirmedTotalWin { get; private set; }
    public event System.Action<int> BonusGameSelectionRequested;
    public event System.Action<int> BonusGameConfirmedSelectionApplied;
    public event System.Action<int> BonusGameCollectContinueRequested;
    public event System.Action<RomanBonusGameUiState> RomanBonusStateChanged;

    private UnityEngine.Events.UnityAction[] romanBonusOptionClickHandlers;
    private bool romanBonusListenersRegistered;
    private Coroutine romanBonusUiSequenceCoroutine;
    private readonly Dictionary<GameObject, bool> romanBonusVisibilitySnapshot =
        new Dictionary<GameObject, bool>();
    private bool romanBonusScreenTransitionActive;
    private Sprite[] romanBonusQuestionMarkSprites;
    private bool romanBonusCollectContinueRequested;

    private void Awake()
    {
        if (orientationController == null)
        {
            orientationController = Object.FindFirstObjectByType<OCController>();
        }

        if (jsFunctCalls != null)
        {
            jsFunctCalls.RegisterVisibilityListener(gameObject.name);
        }
    }



    public void OnFocusChanged(string value)
    {
        bool focused = value == "1";
        Debug.Log("UNITY FOCUS CHANGED: " + value + " (focused: " + focused + ")");
        AudioManager.Instance?.SetMuteAll(!focused);
        if (gameManager != null && gameManager.socketManager != null)
        {
            gameManager.socketManager.HandleFocusChange(focused);
        }
    }

    private void Start()
    {
        InitializeFreeGamesFeaturePanel();
        SetupButtons();
        RegisterRomanBonusGameListeners();
        SetupAutoPlayPanel();
        SetupSettingsPanel();
        SetupGameRulesPanel();
        SetupGuidePanel();

        InitializeExpandShrink();

        if (gameScreen) gameScreen.SetActive(true);
        InitializeUI();
        StartPortraitJackpotIconAnimations();
        StartCoroutine(WaitForInitialization());
        RegisterFullscreenListener();
    }

    private void OnEnable()
    {
        OrientationChange.OnOrientationChanged += HandleOrientationChangedForWheelButtons;
        if (romanFreeSpinsCongratulationsPending && romanFreeSpinsEndCoroutine == null)
            romanFreeSpinsEndCoroutine = StartCoroutine(ShowRomanFreeSpinsCongratulations());
        else if (gameManager != null && gameManager.isInFreeSpins && !gameManager.waitingForFreeSpinStart)
            StartRomanFreeSpinsText();
    }

    private void OnDisable()
    {
        if (romanFreeSpinsEndCoroutine != null) StopCoroutine(romanFreeSpinsEndCoroutine);
        romanFreeSpinsEndCoroutine = null;
        StopRomanFreeSpinsText();
        StopRomanFreeSpinsCongratulations();
        if (romanFreeSpinsCongratulationsPending)
        {
            romanFreeSpinsTakeReady = false;
            SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
        }
        StopFreeSpinTransition(true);
        StopCascadeVisuals();
        StopRomanBonusQuestionAnimations();
        StopRomanBonusCoinShower();
        OrientationChange.OnOrientationChanged -= HandleOrientationChangedForWheelButtons;
        StopRomanBonusUiSequence();
        SetRomanBonusOptionButtonsInteractable(false);
        RestoreRomanBonusScreenTransition();
    }

    private void HandleOrientationChangedForWheelButtons(OrientationChange.OrientationMode mode, int width, int height)
    {
        UpdateNewWheelSpinButtonsVisibility();
        UpdateFreeGamesActionButtonsVisibility();
        if (romanFreeSpinsCongratulationsPending) UpdateRomanFreeSpinsTakeButtons();

        if (isFreeGamesFeatureActive && freeGamesFeaturePanel != null)
        {
            bool startActive =
                freeGamesStartPanel != null && freeGamesStartPanel.activeSelf;

            SetFreeGamesPanelState(
                freeGamesFeaturePanel.activeSelf,
                startActive,
                freeGamesMidPanel != null && freeGamesMidPanel.activeSelf,
                freeGamesEndPanel != null && freeGamesEndPanel.activeSelf);
        }

        // OCController applies orientation-specific normal/Free Spins
        // visibility first. Re-apply the captured Bonus presentation state so
        // an orientation change cannot reveal normal UI over the Bonus screen.
        if (romanBonusScreenTransitionActive)
        {
            HideCapturedRomanBonusScreenObjects();
        }
    }

    private void UpdateNewWheelSpinButtonsVisibility()
    {
        if (wheelScreen == null || !wheelScreen.activeInHierarchy || wheelSpinTriggered) return;

        var oc = Object.FindFirstObjectByType<OrientationChange>();
        bool isPortraitMode = (oc != null && oc.CurrentMode == OrientationChange.OrientationMode.MobilePortrait);

        if (wheelSpinButton2) wheelSpinButton2.gameObject.SetActive(!isPortraitMode);
        if (wheelSpinButtonPortrait2) wheelSpinButtonPortrait2.gameObject.SetActive(isPortraitMode);
    }

    private bool IsPortraitMode()
    {
        var orientationController = Object.FindFirstObjectByType<OrientationChange>();
        return orientationController != null &&
            orientationController.CurrentMode == OrientationChange.OrientationMode.MobilePortrait;
    }

    private void UpdateFreeGamesActionButtonsVisibility()
    {
        if (!isFreeGamesFeatureActive) return;

        bool isPortraitMode = IsPortraitMode();
        bool showStart =
            !isFreeGamesEndScreenActive &&
            isFreeGamesAwaitingStartButton &&
            pendingFreeSpins > 0;
        bool showTake = isFreeGamesEndScreenActive;

        if (freeGamesStartButtonLandscape) freeGamesStartButtonLandscape.gameObject.SetActive(showStart && !isPortraitMode);
        if (freeGamesStartButtonPortrait) freeGamesStartButtonPortrait.gameObject.SetActive(showStart && isPortraitMode);
        SetButtonInteractable(freeGamesStartButtonLandscape, freeGamesStartButtonPortrait, showStart);

        if (freeGamesContinueButton)
        {
            freeGamesContinueButton.gameObject.SetActive(showTake);
            freeGamesContinueButton.interactable =
                showTake && isFreeGamesAmountAnimationComplete;
        }

        if (freeGamesTakeButtonLandscape) freeGamesTakeButtonLandscape.gameObject.SetActive(showTake && !isPortraitMode);
        if (freeGamesTakeButtonPortrait) freeGamesTakeButtonPortrait.gameObject.SetActive(showTake && isPortraitMode);
        SetButtonInteractable(
            freeGamesTakeButtonLandscape,
            freeGamesTakeButtonPortrait,
            showTake && isFreeGamesAmountAnimationComplete);
    }

    private void InitializeUI()
    {
        if (soundPanel) soundPanel.SetActive(false);
        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, false);
        if (autoPlayPanelRect) autoPlayPanelRect.anchoredPosition = new Vector2(autoPlayPanelRect.anchoredPosition.x, -600f);
        if (autoPlayPanelRectPortrait) autoPlayPanelRectPortrait.anchoredPosition = new Vector2(autoPlayPanelRectPortrait.anchoredPosition.x, -600f);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);

        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        UpdateSpeedButtonsVisibility(gameManager.currentSpinSpeed);

        isSettingsPanelOpen = false;
        SetGameObjectActive(settingsPanel, settingsPanelPortrait, false);
        if (gameRulesPanel) gameRulesPanel.SetActive(false);
        if (guidePanel) guidePanel.SetActive(false);
        if (uwpWinTween != null) { uwpWinTween.Kill(); uwpWinTween = null; }
        if (starFountain != null) starFountain.StopStarBurst();
        if (universalWinPopup) universalWinPopup.SetActive(false);

        SetFreeGamesPanelState(false, false, false, false);
        orientationController?.SetFreeSpinsBackgroundActive(false);
        StopWheelBonusEffects();
        if (wheelScreen) wheelScreen.SetActive(false);
        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);
        if (transitionBackFilm) transitionBackFilm.gameObject.SetActive(false);
        ResetCascadeJewels();
        UpdatePingDisplay("-- ms");
    }

    /// <summary>
    /// Updates only the Roman cascade-Jewel presentation. It deliberately does
    /// not award Free Spins, change backend state, or subscribe to gameplay.
    /// </summary>
    internal void SetCascadeJewelCount(int count)
    {
        if (cascadeJewelSlots == null) return;

        int visibleCount = Mathf.Clamp(count, 0, cascadeJewelSlots.Length);
        for (int index = 0; index < cascadeJewelSlots.Length; index++)
        {
            Image slot = cascadeJewelSlots[index];
            if (slot != null)
            {
                slot.enabled = index < visibleCount;
            }
        }
    }

    /// <summary>
    /// Clears the presentation-only Roman cascade-Jewel bar for a new paid spin.
    /// </summary>
    internal void ResetCascadeJewels()
    {
        SetCascadeJewelCount(0);
    }

    internal void PlayCascadeJewelFire(int jewelCount)
    {
        StopCascadeFire();
        if (jewelCount <= 0 || cascadeJewelFire == null || !isActiveAndEnabled) return;
        try
        {
            var graphic = cascadeJewelFire;
            graphic.gameObject.SetActive(true);
            graphic.Initialize(false);
            FitCascadeGraphic(graphic);
            string name = "win_" + Mathf.Clamp(jewelCount, 1, 5);
            var animation = graphic.skeletonDataAsset != null ? graphic.skeletonDataAsset.GetSkeletonData(false)?.FindAnimation(name) : null;
            if (!graphic.IsValid || animation == null) { StopCascadeFire(); return; }
            graphic.Skeleton.SetToSetupPose();
            cascadeFireEntry = graphic.AnimationState.SetAnimation(0, animation, false);
            cascadeFireEntry.Complete += OnCascadeFireComplete;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[CascadePresentation] Fire unavailable: " + e.Message, this);
            StopCascadeFire();
        }
    }

    private void OnCascadeFireComplete(Spine.TrackEntry entry) => StopCascadeFire();

    private void StopCascadeFire()
    {
        if (cascadeFireEntry != null) cascadeFireEntry.Complete -= OnCascadeFireComplete;
        cascadeFireEntry = null;
        if (cascadeJewelFire != null && cascadeJewelFire.gameObject.activeSelf)
        {
            if (cascadeJewelFire.IsValid) cascadeJewelFire.AnimationState.ClearTracks();
            cascadeJewelFire.gameObject.SetActive(false);
        }
    }

    internal IEnumerator PlayCascadeCombo(int completedOrdinal, double? stepWin)
    {
        StopCascadeCombo();
        if (!isActiveAndEnabled || cascadeComboBoard == null || cascadeComboNumber == null || cascadeComboAmount == null)
            yield break;
        float slashDelay = 0f;
        try
        {
            cascadeComboBoard.gameObject.SetActive(true);
            cascadeComboBoard.Initialize(false);
            FitCascadeGraphic(cascadeComboBoard);
            string name = completedOrdinal % 2 == 1 ? "combo_right" : "combo_left";
            var animation = cascadeComboBoard.skeletonDataAsset != null
                ? cascadeComboBoard.skeletonDataAsset.GetSkeletonData(false)?.FindAnimation(name) : null;
            if (!cascadeComboBoard.IsValid || animation == null) { StopCascadeCombo(); yield break; }
            cascadeComboNumber.text = FormatComboSpriteText(cascadeComboNumber,
                completedOrdinal.ToString(CultureInfo.InvariantCulture));
            cascadeComboAmount.gameObject.SetActive(stepWin.HasValue);
            if (stepWin.HasValue) cascadeComboAmount.text = FormatComboSpriteText(cascadeComboAmount,
                stepWin.Value.ToString("0.00###############", CultureInfo.InvariantCulture));
            cascadeComboFinished = false;
            cascadeComboBoard.Skeleton.SetToSetupPose();
            cascadeComboEntry = cascadeComboBoard.AnimationState.SetAnimation(0, animation, false);
            cascadeComboEntry.Complete += OnCascadeComboComplete;
            slashDelay = animation.Duration * 0.85f;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[CascadePresentation] Combo board unavailable: " + e.Message, this);
            StopCascadeCombo();
        }
        if (!cascadeComboFinished && slashDelay > 0f)
            yield return new WaitForSeconds(slashDelay);
    }

    private void OnCascadeComboComplete(Spine.TrackEntry entry)
    {
        if (entry == cascadeComboEntry) StopCascadeCombo();
    }

    private static string FormatComboSpriteText(TMP_Text target, string value)
    {
        if (target == null || target.spriteAsset == null) return value;
        var result = new StringBuilder(value.Length * 18);
        foreach (char character in value)
        {
            if (character >= '0' && character <= '9')
                result.Append("<sprite name=\"").Append(character).Append("\">");
            else if (character == '.')
                result.Append("<sprite name=\"dot\">");
            else
                result.Append(character);
        }
        return result.ToString();
    }

    internal void StopCascadeCombo()
    {
        cascadeComboFinished = true;
        if (cascadeComboEntry != null) cascadeComboEntry.Complete -= OnCascadeComboComplete;
        cascadeComboEntry = null;
        if (cascadeComboBoard != null && cascadeComboBoard.gameObject.activeSelf)
        {
            if (cascadeComboBoard.IsValid) cascadeComboBoard.AnimationState.ClearTracks();
            cascadeComboBoard.gameObject.SetActive(false);
        }
    }

    private void StopCascadeVisuals()
    {
        StopCascadeFire();
        StopCascadeCombo();
    }

    private static void FitCascadeGraphic(Spine.Unity.SkeletonGraphic graphic)
    {
        if (graphic == null || !graphic.IsValid || graphic.skeletonDataAsset == null) return;
        var data = graphic.skeletonDataAsset.GetSkeletonData(false);
        Canvas canvas = graphic.canvas;
        float ppu = canvas != null ? canvas.referencePixelsPerUnit : 100f;
        float width = data != null ? data.Width * graphic.skeletonDataAsset.scale * ppu : 0f;
        float height = data != null ? data.Height * graphic.skeletonDataAsset.scale * ppu : 0f;
        if (width <= 0f || height <= 0f) return;
        Rect rect = graphic.rectTransform.rect;
        float fit = Mathf.Min(rect.width / width, rect.height / height);
        graphic.Skeleton.ScaleX = graphic.Skeleton.ScaleY = fit;
    }

    private void StartPortraitJackpotIconAnimations()
    {
        StopPortraitJackpotIconAnimations(true);

        RectTransform[] jackpotIcons =
        {
            grandJackpotIconPortrait,
            majorJackpotIconPortrait,
            minorJackpotIconPortrait,
            miniJackpotIconPortrait
        };

        for (int i = 0; i < jackpotIcons.Length; i++)
        {
            RectTransform icon = jackpotIcons[i];
            if (icon == null || portraitJackpotIconStartPositions.ContainsKey(icon)) continue;

            Vector2 startPosition = icon.anchoredPosition;
            portraitJackpotIconStartPositions.Add(icon, startPosition);

            Tween floatTween = icon
                .DOAnchorPosY(startPosition.y + PortraitJackpotFloatDistance, PortraitJackpotFloatDuration)
                .SetEase(Ease.InOutSine)
                .SetDelay(i * 0.3f)
                .SetLoops(-1, LoopType.Yoyo);

            portraitJackpotIconTweens.Add(floatTween);
        }
    }

    private void StopPortraitJackpotIconAnimations(bool restorePositions)
    {
        foreach (Tween tween in portraitJackpotIconTweens)
        {
            if (tween != null && tween.IsActive()) tween.Kill();
        }
        portraitJackpotIconTweens.Clear();

        if (!restorePositions) return;

        foreach (KeyValuePair<RectTransform, Vector2> entry in portraitJackpotIconStartPositions)
        {
            if (entry.Key != null) entry.Key.anchoredPosition = entry.Value;
        }
        portraitJackpotIconStartPositions.Clear();
    }

    #region Loading & Intro Sequence

    private IEnumerator WaitForInitialization()
    {
        float initializationTimeout = 20f;
        float timer = 0f;
        while (!gameManager.isInitialized && !gameManager.initializationFailed && timer < initializationTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (gameManager.initializationFailed || !gameManager.isInitialized)
        {
            if (gameManager.socketManager != null)
            {
                gameManager.socketManager.SetRaycastBlocker(false);
            }

            if (popupManager != null)
            {
                string errorMsg = gameManager.initializationFailed ? "Game failed to initialize." : "Initialization timed out. Please check your connection.";
                popupManager.ShowErrorPopup("Connection Error", errorMsg, true);
            }
        }
        else
        {
            AudioManager.Instance?.PlayBgMusic();
        }
    }

    #endregion

    #region UI Synchronization Helpers

    private void SetTMPText(TMP_Text text1, TMP_Text text2, string content)
    {
        if (text1) text1.text = content;
        if (text2) text2.text = content;
    }

    private void SetGameObjectActive(GameObject obj1, GameObject obj2, bool active)
    {
        if (obj1) obj1.SetActive(active);
        if (obj2) obj2.SetActive(active);
    }

    private void SetButtonInteractable(Button btn1, Button btn2, bool interactable)
    {
        if (btn1) btn1.interactable = interactable;
        if (btn2) btn2.interactable = interactable;
    }

    private void SetButtonActive(Button btn1, Button btn2, bool active)
    {
        if (btn1) btn1.gameObject.SetActive(active);
        if (btn2) btn2.gameObject.SetActive(active);
    }

    #endregion

    #region Button Setup

    private void SetupButtons()
    {
        // Bet buttons
        if (betPlusButton)  betPlusButton.onClick.AddListener(() => gameManager.IncreaseBet());
        if (betMinusButton) betMinusButton.onClick.AddListener(() => gameManager.DecreaseBet());
        if (betPlusButtonPortrait)  betPlusButtonPortrait.onClick.AddListener(() => gameManager.IncreaseBet());
        if (betMinusButtonPortrait) betMinusButtonPortrait.onClick.AddListener(() => gameManager.DecreaseBet());

        // Spin button
        if (spinButton)
        {
            var holdHandler = spinButton.GetComponent<SpinButtonHoldHandler>();
            if (holdHandler != null)
            {
                holdHandler.OnClick.AddListener(OnSpinButtonPressed);
                holdHandler.OnHoldThreeSeconds.AddListener(OnSpinButtonHeld);
            }
            else
            {
                spinButton.onClick.AddListener(OnSpinButtonPressed);
            }
        }
        if (spinButtonPortrait)
        {
            var holdHandler = spinButtonPortrait.GetComponent<SpinButtonHoldHandler>();
            if (holdHandler != null)
            {
                holdHandler.OnClick.AddListener(OnSpinButtonPressed);
                holdHandler.OnHoldThreeSeconds.AddListener(OnSpinButtonHeld);
            }
            else
            {
                spinButtonPortrait.onClick.AddListener(OnSpinButtonPressed);
            }
        }

        // Stop button
        if (stopButton) stopButton.onClick.AddListener(OnStopButtonPressed);
        if (stopButtonPortrait) stopButtonPortrait.onClick.AddListener(OnStopButtonPressed);

        // Auto spin stop button
        if (autoSpinStopButton)
        {
            autoSpinStopButton.onClick.AddListener(() =>
            {
                if (FreeSpinControlsLocked) return;
                AudioManager.Instance?.PlayAutoplayStop();
                gameManager.StopAutoPlay();
            });
        }
        if (autoSpinStopButtonPortrait)
        {
            autoSpinStopButtonPortrait.onClick.AddListener(() =>
            {
                if (FreeSpinControlsLocked) return;
                AudioManager.Instance?.PlayAutoplayStop();
                gameManager.StopAutoPlay();
            });
        }

        if (autoPlayCloseButton) autoPlayCloseButton.onClick.AddListener(CloseAutoPlayPanel);
        if (autoPlayCloseButtonPortrait) autoPlayCloseButtonPortrait.onClick.AddListener(CloseAutoPlayPanel);

        if (gameQuitButton) gameQuitButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExitButtonPressed(); });
        if (gameQuitButtonPortrait) gameQuitButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExitButtonPressed(); });

        if (expandButton) expandButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExpand(); });
        if (shrinkButton) shrinkButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnShrink(); });
        if (expandButtonPortrait) expandButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExpand(); });
        if (shrinkButtonPortrait) shrinkButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnShrink(); });

        // Take button for universal win popup
        if (uwpTakeButton) uwpTakeButton.onClick.AddListener(OnUniversalWinTakeButtonClicked);
        if (uwpTakeButtonPortrait) uwpTakeButtonPortrait.onClick.AddListener(OnUniversalWinTakeButtonClicked);
        if (freeGamesContinueButton) freeGamesContinueButton.onClick.AddListener(OnFreeGamesTakeButtonClicked);

        // These existing wheel Start buttons are also the orientation-specific
        // Start controls for the Free Games feature.
        if (freeGamesStartButtonLandscape) freeGamesStartButtonLandscape.onClick.AddListener(OnWheelOrFreeGamesStartButtonClicked);
        if (freeGamesStartButtonPortrait) freeGamesStartButtonPortrait.onClick.AddListener(OnWheelOrFreeGamesStartButtonClicked);
        if (wheelSpinButton2) wheelSpinButton2.onClick.AddListener(OnWheelSpinClicked);
        if (wheelSpinButtonPortrait2) wheelSpinButtonPortrait2.onClick.AddListener(OnWheelSpinClicked);

        // Speed buttons setup (Three-layer Toggle)
        if (normalSpeedButton) normalSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Turbo); });
        if (turboSpeedButton)  turboSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.QuickSpin); });
        if (quickSpeedButton)  quickSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Normal); });
        if (normalSpeedButtonPortrait) normalSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Turbo); });
        if (turboSpeedButtonPortrait)  turboSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.QuickSpin); });
        if (quickSpeedButtonPortrait)  quickSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Normal); });
    }

    private void SetupAutoPlayPanel()
    {
        if (autoPlay10Button)       autoPlay10Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(10); });
        if (autoPlay50Button)       autoPlay50Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(50); });
        if (autoPlay100Button)      autoPlay100Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(100); });
        if (autoPlay200Button)      autoPlay200Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(200); });
        if (autoPlay500Button)      autoPlay500Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(500); });
        if (autoPlayInfiniteButton) autoPlayInfiniteButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(-1); });

        if (autoPlay10ButtonPortrait)       autoPlay10ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(10); });
        if (autoPlay50ButtonPortrait)       autoPlay50ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(50); });
        if (autoPlay100ButtonPortrait)      autoPlay100ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(100); });
        if (autoPlay200ButtonPortrait)      autoPlay200ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(200); });
        if (autoPlay500ButtonPortrait)      autoPlay500ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(500); });
        if (autoPlayInfiniteButtonPortrait) autoPlayInfiniteButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(-1); });
    }

    private void SetupSettingsPanel()
    {
        if (settingsOpenButton) settingsOpenButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            if (isSettingsPanelOpen)
                CloseSettingsPanel();
            else
                OpenSettingsPanel();
        });
        if (settingsOpenButtonPortrait) settingsOpenButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            if (isSettingsPanelOpen)
                CloseSettingsPanel();
            else
                OpenSettingsPanel();
        });

        if (settingsCloseButton) settingsCloseButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsCloseButtonPortrait) settingsCloseButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsBgCloseButton) settingsBgCloseButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsBgCloseButtonPortrait) settingsBgCloseButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        // Sound panel buttons & sliders
        if (soundPanelOpenButton) soundPanelOpenButton.onClick.AddListener(OpenSoundPanel);
        if (soundPanelOpenButtonPortrait) soundPanelOpenButtonPortrait.onClick.AddListener(OpenSoundPanel);
        if (soundPanelCloseButton) soundPanelCloseButton.onClick.AddListener(CloseSoundPanel);

        if (musicSlider)
        {
            if (AudioManager.Instance != null) musicSlider.value = AudioManager.Instance.MusicVolume;
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }
        if (sfxSlider)
        {
            if (AudioManager.Instance != null) sfxSlider.value = AudioManager.Instance.SfxVolume;
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }
    }

    private void SetupGameRulesPanel()
    {
        if (gameRulesOpenButton) gameRulesOpenButton.onClick.AddListener(OpenGameRulesPanel);
        if (gameRulesOpenButtonPortrait) gameRulesOpenButtonPortrait.onClick.AddListener(OpenGameRulesPanel);

        if (gameRulesBackButton) gameRulesBackButton.onClick.AddListener(() => { AudioManager.Instance?.PlayPopupClose(); CloseGameRulesPanel(); });
    }

    private void SetupGuidePanel()
    {
        if (guideOpenButton) guideOpenButton.onClick.AddListener(OpenGuidePanel);
        if (guideOpenButtonPortrait) guideOpenButtonPortrait.onClick.AddListener(OpenGuidePanel);

        if (guideBackButton) guideBackButton.onClick.AddListener(() => { AudioManager.Instance?.PlayPopupClose(); CloseGuidePanel(); });
    }

    #endregion

    #region Game Events

    internal void OnGameInitialized()
    {
        currentWinDisplayValue = 0;
        UpdateBetDisplay();
        UpdateBalanceDisplay();
        UpdateWinDisplay(0);

        if (gameManager != null && !gameManager.CanStartPaidSpin)
        {
            SetBetControlsEnabled(false);
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        }
    }

    internal void OnSpinStarted()
    {
        StopCascadeVisuals();
        AudioManager.Instance?.PlaySpinStart();

        if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
            SetBetControlsEnabled(false);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
            if (winTween != null) winTween.Kill();
            winTween = null;
            UpdateWinDisplay(0);
        }

        UpdateBalanceDisplay();

        CloseAutoPlayPanelImmediate();
    }

    internal void OnSpinResultReceived()
    {
        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
    }

    internal void DisableSpinButtonInteraction()
    {
        SetButtonInteractable(spinButton, spinButtonPortrait, false);
    }

    internal void OnSpinStopping(SpinResult result = null)
    {
        UpdateBalanceDisplay();
        if (result != null)
        {
            if (gameManager != null && gameManager.isInFreeSpins)
            {
                // Refresh the server's cumulative total even on a losing spin.
                AnimateWinUpdate(GetRunningFreeGamesWin());
            }
            else
            {
                AnimateWinUpdate(result.FinalWinAmountForDisplay);
            }
        }
    }

    internal void OnSpinCompleted(SpinResult result = null)
    {
        // OnSpinStopping owns the bottom WIN count-up for every spin. Do not
        // snap that tween to its final value when this event follows it.
        UpdateBalanceDisplay();

        if (FreeSpinControlsLocked)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
            UpdateFreeGamesActionButtonsVisibility();
            return;
        }

        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);
        }
        else
        {
            bool hasConfirmedFreeSpinTrigger = result?.freeSpinData != null &&
                result.freeSpinData.isTriggered;
            SetSpinStopButtonStates(
                isSpinningState: false,
                isInteractable: !hasConfirmedFreeSpinTrigger);

            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        }
    }

    internal void EnableControlsAfterWinAnimation()
    {
        if (isSpecialWinActive) return;

        if (FreeSpinControlsLocked)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
            UpdateFreeGamesActionButtonsVisibility();
            return;
        }

        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);
        }
        else
        {
            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        }
    }

    #endregion

    #region Spin Button

    public void OnSpinButtonPressed()
    {
        if (FreeSpinControlsLocked) return;

        if (gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayAutoplayStop();
            gameManager.StopAutoPlay();
            return;
        }

        if (!gameManager.IsSpinning())
        {
            gameManager.RequestSpin();
        }
    }

    private void OnStopButtonPressed()
    {
        if (FreeSpinControlsLocked) return;

        if (gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayAutoplayStop();
            gameManager.StopAutoPlay();
            return;
        }

        if (gameManager.IsSpinning())
        {
            // Rapid-stop cooldown: prevent the player from spamming the stop button
            if (Time.unscaledTime - lastRapidStopTime < rapidStopCooldown)
                return;

            lastRapidStopTime = Time.unscaledTime;
            AudioManager.Instance?.PlaySpinStop();
            gameManager.RequestStop();
        }
    }

    internal void DisableSpinButtonDuringStop()
    {
        if (gameManager != null && gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
            return;
        }

        if (gameManager.isAutoPlaying)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        }
        else
        {
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, true);
            SetButtonInteractable(stopButton, stopButtonPortrait, false);
        }
    }

    internal void SetSpinStopButtonStates(bool isSpinningState, bool isInteractable)
    {
        if (romanFreeSpinsCongratulationsPending)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            UpdateRomanFreeSpinsTakeButtons();
            return;
        }
        // Keep normal play controls locked through the final presentation.
        if (FreeSpinControlsLocked)
        {
            SetBetControlsEnabled(false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            bool showSpinStatus = !isFreeGamesAwaitingStartButton && !isFreeGamesEndScreenActive;
            SetButtonActive(spinButton, spinButtonPortrait, showSpinStatus);
            SetButtonInteractable(spinButton, spinButtonPortrait, false);
            return;
        }

        if (gameManager.currentState == GameState.ShowingWin &&
            !gameManager.isAutoPlaying)
        {
            isInteractable = false;
        }

        if (gameManager.isAutoPlaying)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, isInteractable);
        }
        else
        {
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            
            if (isSpinningState)
            {
                SetButtonActive(spinButton, spinButtonPortrait, false);
                SetButtonActive(stopButton, stopButtonPortrait, true);
                SetButtonInteractable(stopButton, stopButtonPortrait, isInteractable);
            }
            else
            {
                SetButtonActive(stopButton, stopButtonPortrait, false);
                SetButtonActive(spinButton, spinButtonPortrait, true);
                SetButtonInteractable(spinButton, spinButtonPortrait, isInteractable);
            }
        }
    }

    #endregion

    #region Bet Controls

    internal void UpdateBetDisplay()
    {
        if (gameManager.gameConfig == null) return;

        double totalPay = gameManager.GetTotalPay();

        if (betAmountText) betAmountText.text = FormatAmount(totalPay);
        if (betAmountTextPortrait) betAmountTextPortrait.text = "TOTAL PAY : " + FormatAmount(totalPay);

        UpdateBetButtonStates();
        UpdateGameRulesDynamicTexts();
    }

    private void UpdateBetButtonStates()
    {
        SetBetControlsEnabled(gameManager != null && gameManager.HasValidBetConfiguration);
    }

    #endregion

    #region Auto Play Panel

    public void OnSpinButtonHeld()
    {
        if (FreeSpinControlsLocked) return;

        if (gameManager.currentState == GameState.Idle && !gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayButton();
            OpenAutoPlayPanel();
        }
    }

    private void OpenAutoPlayPanel()
    {
        if (FreeSpinControlsLocked) return;

        AudioManager.Instance?.PlayAutoplayPanelOpen();
        if (isSettingsPanelOpen)
            CloseSettingsPanelImmediate();

        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, true);
        if (autoPlayPanelRect)
        {
            autoPlayPanelRect.anchoredPosition = new Vector2(autoPlayPanelRect.anchoredPosition.x, -600f);
            autoPlayPanelRect.DOAnchorPosY(0f, 0.35f).SetEase(Ease.OutCubic);
        }
        if (autoPlayPanelRectPortrait)
        {
            autoPlayPanelRectPortrait.anchoredPosition = new Vector2(autoPlayPanelRectPortrait.anchoredPosition.x, -600f);
            autoPlayPanelRectPortrait.DOAnchorPosY(0f, 0.35f).SetEase(Ease.OutCubic);
        }
    }

    private void CloseAutoPlayPanel()
    {
        AudioManager.Instance?.PlayPopupClose();

        if (autoPlayPanelRect)
        {
            autoPlayPanelRect.DOAnchorPosY(-600f, 0.35f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                if (autoPlayPanel) autoPlayPanel.SetActive(false);
            });
        }
        else
        {
            if (autoPlayPanel) autoPlayPanel.SetActive(false);
        }

        if (autoPlayPanelRectPortrait)
        {
            autoPlayPanelRectPortrait.DOAnchorPosY(-600f, 0.35f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                if (autoPlayPanelPortrait) autoPlayPanelPortrait.SetActive(false);
            });
        }
        else
        {
            if (autoPlayPanelPortrait) autoPlayPanelPortrait.SetActive(false);
        }
    }

    private void StartAutoplayWithRounds(int rounds)
    {
        if (FreeSpinControlsLocked) return;

        CloseAutoPlayPanel();
        gameManager.StartAutoPlay(rounds);
    }

    internal void OnAutoPlayStarted()
    {
        UpdateAutoPlayCount();
        SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        SetBetControlsEnabled(false);
    }

    internal void OnAutoPlayStopped()
    {
        if (FreeSpinControlsLocked)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
            UpdateFreeGamesActionButtonsVisibility();
            return;
        }

        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);

        bool isRoundActive = gameManager.IsSpinning() || gameManager.lastResult != null;

        if (!isRoundActive && !gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        }
        else if (isRoundActive)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        }
    }

    internal void UpdateAutoPlayCount()
    {
        string displayStr = "";
        if (gameManager.autoPlayTotalRounds == -1 || gameManager.autoPlayRemainingRounds < 0)
        {
            displayStr = "∞";
        }
        else
        {
            displayStr = $"{gameManager.autoPlayRemainingRounds}";
        }

        SetTMPText(autoSpinRemainingText, autoSpinRemainingTextPortrait, displayStr);
    }

    #endregion

    #region Spin Speed Universal Toggle Logic

    public void SetSpeedMode(SpinSpeed speed)
    {
        gameManager.SetSpinSpeed(speed);
        UpdateSpeedButtonsVisibility(speed);
    }

    private void UpdateSpeedButtonsVisibility(SpinSpeed speed)
    {
        SetButtonActive(normalSpeedButton, normalSpeedButtonPortrait, speed == SpinSpeed.Normal);
        SetButtonActive(turboSpeedButton, turboSpeedButtonPortrait, speed == SpinSpeed.Turbo);
        SetButtonActive(quickSpeedButton, quickSpeedButtonPortrait, speed == SpinSpeed.QuickSpin);
    }

    #endregion

    #region Sound Panel

    private void OpenSoundPanel()
    {
        AudioManager.Instance?.PlayButton();
        if (soundPanel == null) return;
        soundPanel.SetActive(true);
        if (soundPanelRect != null)
        {
            AnimatePopupOpen(soundPanelRect);
        }
        if (musicSlider && AudioManager.Instance != null)
        {
            musicSlider.value = AudioManager.Instance.MusicVolume;
        }
        if (sfxSlider && AudioManager.Instance != null)
        {
            sfxSlider.value = AudioManager.Instance.SfxVolume;
        }
    }

    private void CloseSoundPanel()
    {
        if (soundPanel == null || !soundPanel.activeSelf) return;
        if (soundPanelRect != null)
        {
            AnimatePopupClose(soundPanelRect, () =>
            {
                soundPanel.SetActive(false);
            });
        }
        else
        {
            soundPanel.SetActive(false);
        }
    }

    private void OnMusicSliderChanged(float val)
    {
        AudioManager.Instance?.SetMusicVolume(val);
    }

    private void OnSfxSliderChanged(float val)
    {
        AudioManager.Instance?.SetSfxVolume(val);
    }

    #endregion

    #region Settings Panel

    private void OpenSettingsPanel()
    {
        if ((autoPlayPanel && autoPlayPanel.activeSelf) || (autoPlayPanelPortrait && autoPlayPanelPortrait.activeSelf))
            CloseAutoPlayPanelImmediate();

        isSettingsPanelOpen = true;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, false);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, true);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, true);

        if (settingsPanel)
        {
            settingsPanel.SetActive(true);
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanel.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(1f, 0.35f);
        }

        if (settingsPanelPortrait)
        {
            settingsPanelPortrait.SetActive(true);
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanelPortrait.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(1f, 0.35f);
        }
    }

    private void CloseSettingsPanel()
    {
        isSettingsPanelOpen = false;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        if (settingsPanel)
        {
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanel.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(0f, 0.35f).OnComplete(() =>
            {
                settingsPanel.SetActive(false);
            });
        }

        if (settingsPanelPortrait)
        {
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanelPortrait.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(0f, 0.35f).OnComplete(() =>
            {
                settingsPanelPortrait.SetActive(false);
            });
        }
    }

    private void CloseSettingsPanelImmediate()
    {
        isSettingsPanelOpen = false;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        if (settingsPanel)
        {
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
            }
            settingsPanel.SetActive(false);
        }

        if (settingsPanelPortrait)
        {
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
            }
            settingsPanelPortrait.SetActive(false);
        }
    }

    private void CloseAutoPlayPanelImmediate()
    {
        if (autoPlayPanelRect) autoPlayPanelRect.localScale = Vector3.one;
        if (autoPlayPanelRectPortrait) autoPlayPanelRectPortrait.localScale = Vector3.one;
        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, false);
    }

    #endregion

    #region Game Rules Panel

    private void OpenGameRulesPanel()
    {
        if (isSettingsPanelOpen)
        {
            CloseSettingsPanelImmediate();
        }
        ShowGameRulesPanel();
    }

    private void ShowGameRulesPanel()
    {
        if (gameRulesPanel == null) return;
        gameRulesPanel.SetActive(true);
        ResetPanelScrollToTop(gameRulesPanel);
    }

    private void CloseGameRulesPanel()
    {
        if (gameRulesPanel == null) return;
        gameRulesPanel.SetActive(false);
    }

    #endregion

    #region Guide Panel

    private void OpenGuidePanel()
    {
        if (isSettingsPanelOpen)
        {
            CloseSettingsPanelImmediate();
        }
        ShowGuidePanel();
    }

    private void ShowGuidePanel()
    {
        if (guidePanel == null) return;
        guidePanel.SetActive(true);
        ResetPanelScrollToTop(guidePanel);
    }

    private static void ResetPanelScrollToTop(GameObject panel)
    {
        ScrollRect scrollRect = panel.GetComponentInChildren<ScrollRect>(true);
        if (scrollRect == null) return;

        Canvas.ForceUpdateCanvases();
        scrollRect.StopMovement();
        scrollRect.verticalNormalizedPosition = 1f;
    }

    private void CloseGuidePanel()
    {
        if (guidePanel == null) return;
        guidePanel.SetActive(false);
    }

    #endregion

    #region Free Spins Flow

    private void InitializeFreeGamesFeaturePanel()
    {
        bool hasAllReferences =
            freeGamesFeaturePanel != null &&
            freeGamesStartPanel != null &&
            freeGamesMidPanel != null &&
            freeGamesEndPanel != null &&
            freeGamesBlackFilm != null &&
            freeGamesBrokenGlass != null &&
            freeGamesStartButtonLandscape != null &&
            freeGamesStartButtonPortrait != null &&
            freeGamesTakeButtonLandscape != null &&
            freeGamesTakeButtonPortrait != null &&
            freeGamesRemainingSpriteText != null &&
            freeGamesGameWinSpriteText != null &&
            freeGamesFeatureWinSpriteText != null &&
            freeGamesTotalWinSpriteText != null;

        if (!hasAllReferences)
        {
            Debug.LogError("One or more explicit Free Games UI references are missing. Falling back to the old free-spin UI.");
            freeGamesFeaturePanel = null;
        }
    }

    private void SetFreeGamesPanelState(bool rootActive, bool startActive, bool midActive, bool endActive)
    {
        if (freeGamesFeaturePanel) freeGamesFeaturePanel.SetActive(rootActive);
        if (freeGamesStartPanel) freeGamesStartPanel.SetActive(startActive);
        if (freeGamesMidPanel) freeGamesMidPanel.SetActive(midActive);
        UpdateFreeGamesMidPresentation(rootActive, midActive);
        if (freeGamesEndPanel) freeGamesEndPanel.SetActive(endActive);

        if (freeGamesBlackFilm)
        {
            if (freeGamesBlackFilm.transform is RectTransform filmRect)
            {
                filmRect.sizeDelta = IsPortraitMode()
                    ? new Vector2(1500f, 3500f)
                    : new Vector2(1920f, 1080f);
            }

            freeGamesBlackFilm.SetActive(rootActive && (startActive || endActive));
        }

        if (freeGamesBrokenGlass) freeGamesBrokenGlass.SetActive(rootActive && endActive);
        if (landscapeGreyFilm) landscapeGreyFilm.SetActive(false);
        if (portraitGreyFilm) portraitGreyFilm.SetActive(false);
    }

    private void UpdateFreeGamesMidPresentation(bool rootActive, bool midActive)
    {
        bool isPortraitMode = IsPortraitMode();

        if (freeGamesMidPanel &&
            freeGamesMidPanel.transform is RectTransform midRect)
        {
            midRect.anchoredPosition = isPortraitMode
                ? new Vector2(810f, 340f)
                : Vector2.zero;
        }

        if (gameLogo)
        {
            gameLogo.SetActive(!romanFreeSpinsScreenActive && !(rootActive && midActive && isPortraitMode));
        }
    }

    internal void OnFreeSpinsStarted(int spins, double triggeringGameWin, bool resumeExisting = false)
    {
        romanFreeSpinsScreenActive = true;
        if (gameLogo != null) gameLogo.SetActive(false);
        orientationController?.SetFreeSpinsBackgroundActive(true);
        StartRomanFreeSpinsText();
        UpdateRomanFreeSpinsRemaining(spins);
        SetBetControlsEnabled(false);
        CloseAutoPlayPanelImmediate();
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);

        // Roman Empire uses the shared reels with OCController's Roman
        // background/frame switch. The legacy FreeGamesPanel is deliberately
        // not activated and no template Start/Mid/End interaction is required.
        gameManager?.StartFirstFreeSpin();
    }

    internal IEnumerator WaitForWinCountUp()
    {
        Tween current = winTween;
        if (current != null && current.IsActive()) yield return current.WaitForCompletion();
    }

    internal void PlayFreeSpinTransition(System.Action onComplete)
    {
        if (freeSpinTransitionCompletion != null)
        {
            Debug.LogWarning("[FreeSpinTransition] Duplicate presentation request ignored.", this);
            return;
        }
        if (!isActiveAndEnabled || freeSpinTransitionGraphic == null || freeSpinTransitionBackdrop == null ||
            freeSpinTransitionGraphic.skeletonDataAsset == null)
        {
            Debug.LogWarning("[FreeSpinTransition] Transition references are missing or unavailable; continuing Free Spins entry.", this);
            onComplete?.Invoke();
            return;
        }
        freeSpinTransitionCompletion = onComplete;
        try
        {
            freeSpinTransitionBackdropTween?.Kill();
            freeSpinTransitionBackdropTween = null;
            Color black = Color.black;
            black.a = 0f;
            freeSpinTransitionBackdrop.color = black;
            freeSpinTransitionBackdrop.gameObject.SetActive(true);
            freeSpinTransitionBackdrop.transform.SetAsLastSibling();
            if (!freeSpinTransitionBackdrop.gameObject.activeInHierarchy || !freeSpinTransitionGraphic.isActiveAndEnabled ||
                freeSpinTransitionGraphic.freeze || freeSpinTransitionGraphic.timeScale <= 0f)
                throw new System.InvalidOperationException("Transition hierarchy or playback is inactive.");
            freeSpinTransitionGraphic.Initialize(false);
            var data = freeSpinTransitionGraphic.skeletonDataAsset.GetSkeletonData(false);
            var animation = data?.FindAnimation("freespin_win");
            if (!freeSpinTransitionGraphic.IsValid || animation == null || animation.Duration <= 0f)
                throw new System.InvalidOperationException("freespin_win animation is unavailable.");
            freeSpinTransitionGraphic.Skeleton.SetToSetupPose();
            freeSpinTransitionEntry = freeSpinTransitionGraphic.AnimationState.SetAnimation(0, animation, false);
            freeSpinTransitionEntry.Complete += OnFreeSpinTransitionComplete;
            // Match the authored tint's fade-in while covering portrait edges too.
            freeSpinTransitionBackdropTween = freeSpinTransitionBackdrop.DOFade(1f, Mathf.Min(0.6667f, animation.Duration));
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("[FreeSpinTransition] Cannot play transition; continuing Free Spins entry: " + exception.Message, this);
            StopFreeSpinTransition(true);
        }
    }

    private void OnFreeSpinTransitionComplete(Spine.TrackEntry entry)
    {
        if (entry != freeSpinTransitionEntry) return;
        entry.Complete -= OnFreeSpinTransitionComplete;
        freeSpinTransitionEntry = null;
        freeSpinTransitionBackdropTween?.Kill();
        freeSpinTransitionBackdropTween = null;
        if (freeSpinTransitionBackdrop != null) freeSpinTransitionBackdrop.color = Color.black;
        System.Action callback = freeSpinTransitionCompletion;
        freeSpinTransitionCompletion = null;
        try
        {
            callback?.Invoke();
        }
        finally
        {
            if (isActiveAndEnabled && freeSpinTransitionBackdrop != null && freeSpinTransitionBackdrop.gameObject.activeSelf)
                freeSpinTransitionBackdropTween = freeSpinTransitionBackdrop.DOFade(0f, 0.15f).OnComplete(() => StopFreeSpinTransition(false));
            else
                StopFreeSpinTransition(false);
        }
    }

    internal void CancelFreeSpinTransition() => StopFreeSpinTransition(false);

    private void StopFreeSpinTransition(bool completePending)
    {
        freeSpinTransitionBackdropTween?.Kill();
        freeSpinTransitionBackdropTween = null;
        if (freeSpinTransitionEntry != null) freeSpinTransitionEntry.Complete -= OnFreeSpinTransitionComplete;
        freeSpinTransitionEntry = null;
        if (freeSpinTransitionGraphic != null && freeSpinTransitionGraphic.IsValid)
            freeSpinTransitionGraphic.AnimationState.ClearTracks();
        if (freeSpinTransitionBackdrop != null) freeSpinTransitionBackdrop.gameObject.SetActive(false);
        System.Action callback = freeSpinTransitionCompletion;
        freeSpinTransitionCompletion = null;
        if (completePending) callback?.Invoke();
    }

    internal void OnFreeSpinsTriggered(int spinsAwarded, double triggeringGameWin = 0, bool resumeExisting = false)
    {
        SetBetControlsEnabled(false);
        CloseAutoPlayPanelImmediate();

        if (freeGamesFeaturePanel == null)
        {
            ShowUniversalWinPopup(WinPopupType.FreeSpinTrigger, 0, spinsAwarded, () =>
            {
                StartFreeSpinsSequence(spinsAwarded);
            });
            if (uwpAutoCloseCoroutine != null)
            {
                StopCoroutine(uwpAutoCloseCoroutine);
                uwpAutoCloseCoroutine = null;
            }
            return;
        }

        pendingFreeSpins = spinsAwarded;
        totalFreeSpinWin = 0;
        freeGamesTriggerWin = System.Math.Max(0, triggeringGameWin);
        freeGamesFeatureWin = 0;
        freeGamesHeldBalance = gameManager != null && gameManager.playerData != null
            ? gameManager.playerData.balance
            : 0;
        isFreeGamesFeatureActive = true;
        isFreeGamesEndScreenActive = false;
        isFreeGamesAmountAnimationComplete = false;
        isFreeGamesRetriggerStart = false;
        isFreeGamesAwaitingStartButton = false;


        if (freeGamesAmountTween != null)
        {
            freeGamesAmountTween.Kill();
            freeGamesAmountTween = null;
        }

        if (resumeExisting)
        {
            if (freeGamesStartAnnouncementCoroutine != null)
            {
                StopCoroutine(freeGamesStartAnnouncementCoroutine);
                freeGamesStartAnnouncementCoroutine = null;
            }

            ShowFreeGamesMidAwaitingStart();
            UpdateBalanceDisplay();
            Debug.Log($"[FreeGames] Restored server session to Mid with {spinsAwarded} games remaining. Waiting for START.");
            return;
        }

        SetFreeGamesPanelState(true, true, false, false);
        Debug.Log($"[FreeGames] Showing Start panel with {spinsAwarded} awarded spins.");

        // Keep Spin as a disabled status button during the announcement.
        // Mid reveals the Start button after the announcement finishes.
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);
        UpdateFreeGamesActionButtonsVisibility();

        UpdateFreeGamesRemainingSprite(spinsAwarded);
        UpdateBalanceDisplay();
        BeginFreeGamesStartAnnouncement();
    }

    internal void OnFreeSpinsRetriggered(int spinsAwarded)
    {
        SetBetControlsEnabled(false);

        // A retrigger keeps the Roman presentation active and resumes the
        // backend-driven sequence without using legacy panel controls.
        gameManager?.ContinueFreeSpinsAfterRetrigger();
    }

    private void BeginFreeGamesStartAnnouncement()
    {
        if (freeGamesStartAnnouncementCoroutine != null)
        {
            StopCoroutine(freeGamesStartAnnouncementCoroutine);
        }

        freeGamesStartAnnouncementCoroutine = StartCoroutine(FreeGamesStartAnnouncementSequence());
    }

    private IEnumerator FreeGamesStartAnnouncementSequence()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, freeGamesStartDisplayDuration));
        freeGamesStartAnnouncementCoroutine = null;

        if (!isFreeGamesFeatureActive || isFreeGamesEndScreenActive || pendingFreeSpins <= 0)
        {
            yield break;
        }

        ShowFreeGamesMidAwaitingStart();
    }

    private void ShowFreeGamesMidAwaitingStart()
    {
        SetFreeGamesPanelState(true, false, true, false);
        isFreeGamesAwaitingStartButton = true;

        SetButtonActive(spinButton, spinButtonPortrait, false);
        SetButtonActive(stopButton, stopButtonPortrait, false);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);

        if (!isFreeGamesRetriggerStart)
        {
            totalFreeSpinsAwarded = Mathf.Max(0,
                gameManager.CurrentFreeGamesState?.totalSpins ?? pendingFreeSpins);
            initialFreeSpins = totalFreeSpinsAwarded;
            UpdateFreeSpinCount(gameManager.freeSpinsUsed, totalFreeSpinsAwarded);
            double runningWin = GetRunningFreeGamesWin();
            UpdateWinDisplay(runningWin, GetWinDecimalPlaces(runningWin));
        }

        UpdateFreeGamesActionButtonsVisibility();
        Debug.Log("[FreeGames] Mid panel ready. Waiting for START before requesting free games.");
    }

    private void OnFreeGamesStartButtonClicked(bool playButtonSound = true)
    {
        if (!isFreeGamesFeatureActive ||
            isFreeGamesEndScreenActive ||
            !isFreeGamesAwaitingStartButton ||
            pendingFreeSpins <= 0) return;

        if (playButtonSound)
            AudioManager.Instance?.PlayButton();
        int spinsToStart = pendingFreeSpins;
        bool resumeAfterRetrigger = isFreeGamesRetriggerStart;
        pendingFreeSpins = 0;
        isFreeGamesRetriggerStart = false;
        isFreeGamesAwaitingStartButton = false;
        SetButtonActive(freeGamesStartButtonLandscape, freeGamesStartButtonPortrait, false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);

        if (resumeAfterRetrigger)
        {
            ContinueFreeSpinsSequence();
        }
        else
        {
            StartFreeSpinsSequence(spinsToStart);
        }
    }

    private void StartFreeSpinsSequence(int spinsAwarded)
    {
        totalFreeSpinWin = 0;
        totalFreeSpinsAwarded = Mathf.Max(0, gameManager.CurrentFreeGamesState?.totalSpins ?? spinsAwarded);
        initialFreeSpins = totalFreeSpinsAwarded;
        
        SetFreeGamesPanelState(true, false, true, false);
        Debug.Log("[FreeGames] START pressed. Beginning automatic free games from Mid.");
        UpdateFreeSpinCount(gameManager.freeSpinsUsed, totalFreeSpinsAwarded);
        double runningWin = GetRunningFreeGamesWin();
        UpdateWinDisplay(runningWin, GetWinDecimalPlaces(runningWin));

        // Show Spin as a disabled status indicator while free games run.
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        gameManager.StartFirstFreeSpin();
    }

    private void ContinueFreeSpinsSequence()
    {
        SetFreeGamesPanelState(true, false, true, false);
        Debug.Log("[FreeGames] START pressed after retrigger. Resuming Mid without resetting the accumulated WIN.");
        UpdateFreeSpinCount(gameManager.freeSpinsUsed, totalFreeSpinsAwarded);

        // Keep the cumulative bottom-bar WIN exactly where the previous spin
        // finished and resume automatic games with the normal disabled Spin.
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        gameManager.ContinueFreeSpinsAfterRetrigger();
    }

    private void StartRomanFreeSpinsText()
    {
        StopRomanFreeSpinsText();
        if (romanFreeSpinsTextGraphic == null || !isActiveAndEnabled)
        {
            Debug.LogWarning("[RomanFreeSpins] Free Spins text graphic is not assigned.", this);
            return;
        }
        try
        {
            var graphic = romanFreeSpinsTextGraphic;
            graphic.gameObject.SetActive(true);
            if (!graphic.isActiveAndEnabled || graphic.freeze || graphic.timeScale <= 0f)
                throw new System.InvalidOperationException("Free Spins text playback is inactive.");
            graphic.Initialize(false);
            var animation = graphic.skeletonDataAsset != null
                ? graphic.skeletonDataAsset.GetSkeletonData(false)?.FindAnimation("free_text_win") : null;
            if (!graphic.IsValid || animation == null) throw new System.InvalidOperationException("free_text_win is unavailable.");
            FitCascadeGraphic(graphic);
            graphic.Skeleton.SetToSetupPose();
            graphic.AnimationState.SetAnimation(0, animation, true);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("[RomanFreeSpins] Cannot play Free Spins text: " + exception.Message, this);
            StopRomanFreeSpinsText();
        }
    }

    private void StopRomanFreeSpinsText()
    {
        if (romanFreeSpinsTextGraphic == null) return;
        if (romanFreeSpinsTextGraphic.IsValid) romanFreeSpinsTextGraphic.AnimationState.ClearTracks();
        romanFreeSpinsTextGraphic.gameObject.SetActive(false);
    }

    private IEnumerator ShowRomanFreeSpinsCongratulations()
    {
        yield return WaitForWinCountUp();
        romanFreeSpinsEndCoroutine = null;
        if (!romanFreeSpinsCongratulationsPending || !isActiveAndEnabled) yield break;
        StopRomanFreeSpinsText();
        StopRomanFreeSpinsCongratulations();
        if (romanFreeSpinsCongratulationsAmount != null)
        {
            bool hasAmount = romanFreeSpinsConfirmedTotal.HasValue;
            romanFreeSpinsCongratulationsAmount.gameObject.SetActive(hasAmount);
            if (hasAmount)
                romanFreeSpinsCongratulationsAmount.text = FormatComboSpriteText(romanFreeSpinsCongratulationsAmount,
                    romanFreeSpinsConfirmedTotal.Value.ToString("0.00###############", CultureInfo.InvariantCulture));
        }
        try
        {
            var graphic = romanFreeSpinsCongratulationsGraphic;
            if (graphic == null) throw new System.InvalidOperationException("Congratulations graphic is not assigned.");
            graphic.gameObject.SetActive(true);
            if (!graphic.isActiveAndEnabled || graphic.freeze || graphic.timeScale <= 0f)
                throw new System.InvalidOperationException("Congratulations playback is inactive.");
            graphic.Initialize(false);
            var data = graphic.skeletonDataAsset != null ? graphic.skeletonDataAsset.GetSkeletonData(false) : null;
            var intro = data?.FindAnimation("in");
            if (!graphic.IsValid || intro == null || data.FindAnimation("loop") == null)
                throw new System.InvalidOperationException("Congratulations in/loop animations are unavailable.");
            FitCascadeGraphic(graphic);
            graphic.Skeleton.SetToSetupPose();
            romanFreeSpinsCongratulationsEntry = graphic.AnimationState.SetAnimation(0, intro, false);
            romanFreeSpinsCongratulationsEntry.Complete += OnRomanFreeSpinsCongratulationsIntroComplete;
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("[RomanFreeSpins] Congratulations unavailable; TAKE remains available: " + exception.Message, this);
            StopRomanFreeSpinsCongratulations();
            romanFreeSpinsTakeReady = true;
            UpdateRomanFreeSpinsTakeButtons();
        }
    }

    private void OnRomanFreeSpinsCongratulationsIntroComplete(Spine.TrackEntry entry)
    {
        if (entry != romanFreeSpinsCongratulationsEntry || !romanFreeSpinsCongratulationsPending) return;
        entry.Complete -= OnRomanFreeSpinsCongratulationsIntroComplete;
        romanFreeSpinsCongratulationsEntry = null;
        try
        {
            romanFreeSpinsCongratulationsGraphic.AnimationState.SetAnimation(0, "loop", true);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("[RomanFreeSpins] Congratulations loop unavailable: " + exception.Message, this);
        }
        romanFreeSpinsTakeReady = true;
        UpdateRomanFreeSpinsTakeButtons();
    }

    private void StopRomanFreeSpinsCongratulations()
    {
        if (romanFreeSpinsCongratulationsEntry != null)
            romanFreeSpinsCongratulationsEntry.Complete -= OnRomanFreeSpinsCongratulationsIntroComplete;
        romanFreeSpinsCongratulationsEntry = null;
        if (romanFreeSpinsCongratulationsGraphic == null) return;
        if (romanFreeSpinsCongratulationsGraphic.IsValid)
            romanFreeSpinsCongratulationsGraphic.AnimationState.ClearTracks();
        romanFreeSpinsCongratulationsGraphic.gameObject.SetActive(false);
    }

    private void UpdateRomanFreeSpinsTakeButtons()
    {
        bool show = romanFreeSpinsCongratulationsPending && romanFreeSpinsTakeReady;
        bool portrait = IsPortraitMode();
        if (uwpTakeButton != null) uwpTakeButton.gameObject.SetActive(show && !portrait);
        if (uwpTakeButtonPortrait != null) uwpTakeButtonPortrait.gameObject.SetActive(show && portrait);
        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, show);
        if (show && uwpTakeButton == null && uwpTakeButtonPortrait == null)
            Debug.LogError("[RomanFreeSpins] TAKE buttons are missing; Free Spins remain locked.", this);
    }

    internal void OnFreeSpinsEnded(double serverTotalRoundWin, int serverTotalSpinsUsed)
    {
        if (romanFreeSpinsCongratulationsPending) return;
        romanFreeSpinsCongratulationsPending = true;
        romanFreeSpinsTakeReady = false;
        romanFreeSpinsConfirmedTotal = gameManager?.CurrentFreeSpinsState?.totalFreeSpinsWin;
        if (!romanFreeSpinsConfirmedTotal.HasValue || double.IsNaN(romanFreeSpinsConfirmedTotal.Value) ||
            double.IsInfinity(romanFreeSpinsConfirmedTotal.Value) || romanFreeSpinsConfirmedTotal.Value < 0d)
        {
            romanFreeSpinsConfirmedTotal = null;
            Debug.LogWarning("[RomanFreeSpins] Final backend Free Spins session total is unavailable; amount hidden.", this);
        }
        SetSpinStopButtonStates(false, false);
        if (isActiveAndEnabled)
            romanFreeSpinsEndCoroutine = StartCoroutine(ShowRomanFreeSpinsCongratulations());
    }

    private void FinishRomanFreeSpinsOnTake()
    {
        if (!romanFreeSpinsCongratulationsPending || !romanFreeSpinsTakeReady) return;
        romanFreeSpinsTakeReady = false;
        romanFreeSpinsCongratulationsPending = false;
        SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
        StopRomanFreeSpinsCongratulations();
        gameManager?.CompleteFreeSpinPresentation();
        orientationController?.SetFreeSpinsBackgroundActive(false);
        romanFreeSpinsScreenActive = false;
        if (gameLogo != null) gameLogo.SetActive(true);
        ClearRomanFreeSpinsRemaining();
        UpdateBalanceDisplay();
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetBetControlsEnabled(true);

        if (gameManager != null && gameManager.ShouldResumeAutoPlay())
        {
            gameManager.ResumeAutoPlay();
        }
    }

    private void ShowFreeGamesEndScreen(double freeSpinWin)
    {
        freeSpinWin = System.Math.Max(0, freeSpinWin);
        isFreeGamesEndScreenActive = true;
        isFreeGamesAmountAnimationComplete = false;
        isFreeGamesAwaitingStartButton = false;
        isSpecialWinActive = true;

        if (freeGamesStartAnnouncementCoroutine != null)
        {
            StopCoroutine(freeGamesStartAnnouncementCoroutine);
            freeGamesStartAnnouncementCoroutine = null;
        }
        SetFreeGamesPanelState(true, false, false, true);
        AnimateFreeGamesEndTitle();
        Debug.Log("[FreeGames] Showing End with the existing BlackFilm and BrokenGlass.");

        SetButtonActive(spinButton, spinButtonPortrait, false);
        SetButtonActive(stopButton, stopButtonPortrait, false);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);

        SetBetControlsEnabled(false);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, false);

        // The existing bottom-bar Take stays visible while the amounts count up.
        UpdateFreeGamesActionButtonsVisibility();

        // Game Win belongs to the base-game spin that triggered Free Games.
        // Feature Win contains everything won during the free-game session.
        ServerFreeGamesState state = gameManager?.CurrentFreeGamesState;
        double gameWin = System.Math.Max(0, state?.gameWin ?? freeGamesTriggerWin);
        double featureWin = System.Math.Max(0, state?.featureWin ?? state?.totalWinCash
            ?? (freeSpinWin + freeGamesFeatureWin));
        double totalWin = System.Math.Max(0, state?.totalWin ?? (gameWin + featureWin));
        SetFreeGamesEndAmounts(0, 0, 0);

        if (freeGamesAmountTween != null) freeGamesAmountTween.Kill();
        float amountDuration = Mathf.Max(0.01f, freeGamesAmountCountDuration);

        Sequence amounts = DOTween.Sequence();
        amounts.Append(DOVirtual.Float(0f, 1f, amountDuration, progress =>
            SetFreeGamesEndAmounts(gameWin * progress, 0, 0))
            .SetEase(Ease.Linear));
        amounts.Append(DOVirtual.Float(0f, 1f, amountDuration, progress =>
            SetFreeGamesEndAmounts(gameWin, featureWin * progress, 0))
            .SetEase(Ease.Linear));
        amounts.Append(DOVirtual.Float(0f, 1f, amountDuration, progress =>
            SetFreeGamesEndAmounts(gameWin, featureWin, totalWin * progress))
            .SetEase(Ease.Linear));
        amounts.OnComplete(() =>
        {
            SetFreeGamesEndAmounts(gameWin, featureWin, totalWin);
            freeGamesAmountTween = null;
            CompleteFreeGamesSummary();
        });
        freeGamesAmountTween = amounts;
    }

    private void CompleteFreeGamesSummary()
    {
        isFreeGamesAmountAnimationComplete = true;
        UpdateFreeGamesActionButtonsVisibility();
    }

    private void AnimateFreeGamesEndTitle()
    {
        if (freeGamesEndTitle == null) return;

        freeGamesEndTitle.DOKill();
        freeGamesEndTitle.localScale = Vector3.zero;
        freeGamesEndTitle
            .DOScale(Vector3.one, 1f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(freeGamesEndTitle.gameObject, LinkBehaviour.KillOnDisable);
    }

    private void SetFreeGamesEndAmounts(double gameWin, double featureWin, double totalWin)
    {
        if (freeGamesGameWinSpriteText) freeGamesGameWinSpriteText.text = FormatSpriteAmount(gameWin);
        if (freeGamesFeatureWinSpriteText) freeGamesFeatureWinSpriteText.text = FormatSpriteAmount(featureWin);
        if (freeGamesTotalWinSpriteText) freeGamesTotalWinSpriteText.text = FormatSpriteAmount(totalWin);
    }

    private void OnFreeGamesTakeButtonClicked()
    {
        if (!isFreeGamesEndScreenActive || !isFreeGamesAmountAnimationComplete) return;

        AudioManager.Instance?.PlayTakeButton();
        if (freeGamesAmountTween != null)
        {
            freeGamesAmountTween.Kill();
            freeGamesAmountTween = null;
        }
        SetButtonInteractable(freeGamesTakeButtonLandscape, freeGamesTakeButtonPortrait, false);
        SetButtonActive(freeGamesTakeButtonLandscape, freeGamesTakeButtonPortrait, false);
        if (freeGamesContinueButton)
        {
            freeGamesContinueButton.interactable = false;
            freeGamesContinueButton.gameObject.SetActive(false);
        }

        isFreeGamesEndScreenActive = false;
        isFreeGamesFeatureActive = false;
        isFreeGamesAmountAnimationComplete = false;
        isSpecialWinActive = false;
        isFreeGamesRetriggerStart = false;
        isFreeGamesAwaitingStartButton = false;
        freeGamesTriggerWin = 0;
        pendingFreeSpins = 0;
        SetFreeGamesPanelState(false, false, false, false);

        // The server has already credited every free-game result. Reveal that
        // authoritative final balance now instead of adding the win a second time.
        if (gameManager != null && gameManager.playerData != null)
        {
            AnimateBalanceUpdate(gameManager.playerData.balance, freeGamesHeldBalance);
        }

        FinishFreeSpinsImmediately();
    }

    private void FinishFreeSpinsImmediately()
    {
        gameManager?.CompleteFreeSpinPresentation();
        orientationController?.SetFreeSpinsBackgroundActive(false);

        // Take closes the feature directly. No black-film transition is needed.
        if (transitionBackFilm != null)
        {
            transitionBackFilm.DOKill();
            transitionBackFilm.alpha = 0f;
            transitionBackFilm.gameObject.SetActive(false);
        }

        UpdateWinDisplay(0);
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetBetControlsEnabled(true);

        if (gameManager != null && gameManager.ShouldResumeAutoPlay())
        {
            gameManager.ResumeAutoPlay();
        }
    }

    private IEnumerator EndFreeSpinsTransitionSequence()
    {
        // 1. Fade in back film
        if (transitionBackFilm != null)
        {
            transitionBackFilm.gameObject.SetActive(true);
            transitionBackFilm.alpha = 0f;
            yield return transitionBackFilm.DOFade(1f, 0.5f).WaitForCompletion();
            yield return new WaitForSeconds(0.2f);
        }

        // 2. Setup main slot UI state behind back film
        // Reset win display for base game after free spins end
        UpdateWinDisplay(0);

        gameManager?.CompleteFreeSpinPresentation();
        orientationController?.SetFreeSpinsBackgroundActive(false);
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetBetControlsEnabled(true);

        // 3. Fade out back film
        if (transitionBackFilm != null)
        {
            yield return transitionBackFilm.DOFade(0f, 0.5f).WaitForCompletion();
            transitionBackFilm.gameObject.SetActive(false);
        }

        // 4. Resume autoplay if it was active before free spins and has leftover rounds
        if (gameManager != null && gameManager.ShouldResumeAutoPlay())
        {
            gameManager.ResumeAutoPlay();
        }
    }

    internal void UpdateFreeSpinCount(int playedSpins, int totalSpins = -1)
    {
        if (totalSpins > 0)
        {
            totalFreeSpinsAwarded = totalSpins;
        }

        int remaining = gameManager != null && gameManager.isInFreeSpins
            ? gameManager.freeSpinsRemaining
            : Mathf.Max(0, totalFreeSpinsAwarded - playedSpins);
        UpdateRomanFreeSpinsRemaining(remaining);
    }

    private void UpdateRomanFreeSpinsRemaining(int remaining)
    {
        if (romanFreeSpinsRemainingText == null)
        {
            return;
        }

        romanFreeSpinsRemainingText.richText = true;
        romanFreeSpinsRemainingText.text = FormatRomanFreeSpinInteger(remaining);
    }

    private void ClearRomanFreeSpinsRemaining()
    {
        if (romanFreeSpinsRemainingText != null)
        {
            romanFreeSpinsRemainingText.text = string.Empty;
        }
    }

    private static string FormatRomanFreeSpinInteger(int value)
    {
        string digits = Mathf.Max(0, value).ToString(CultureInfo.InvariantCulture);
        StringBuilder builder = new StringBuilder(digits.Length * 17);
        foreach (char digit in digits)
        {
            builder.Append("<sprite name=\"").Append(digit).Append("\">");
        }

        return builder.ToString();
    }

    private void UpdateFreeGamesRemainingSprite(int remaining)
    {
        if (freeGamesRemainingSpriteText)
        {
            freeGamesRemainingSpriteText.text = FormatSpriteInteger(Mathf.Max(0, remaining));
        }
    }

    private string FormatSpriteInteger(int value)
    {
        return FormatSpriteCharacters(Mathf.Max(0, value).ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    private string FormatSpriteAmount(double amount)
    {
        string fixedAmount = System.Math.Max(0, amount).ToString(
            "0.00",
            System.Globalization.CultureInfo.InvariantCulture);
        return FormatSpriteCharacters(fixedAmount);
    }

    private string FormatSpriteCharacters(string value)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder(value.Length * 10);
        foreach (char character in value)
        {
            if (character >= '0' && character <= '9')
            {
                builder.Append("<sprite=").Append(character - '0').Append('>');
            }
            else if (character == '.')
            {
                // NUMBERS 2 uses sprite index 10 for the decimal point.
                builder.Append("<sprite=10>");
            }
        }
        return builder.ToString();
    }

    #endregion

    #region Expand / Shrink

    private void InitializeExpandShrink()
    {
        SetExpandShrinkButtons(isExpanded: false);
    }

    private void OnExpand()
    {
        isExpanded = true;
        jsFunctCalls?.RequestExpandGame();
        SetExpandShrinkButtons(isExpanded: true);
    }

    private void OnShrink()
    {
        isExpanded = false;
        jsFunctCalls?.RequestShrinkGame();
        SetExpandShrinkButtons(isExpanded: false);
    }

    private void SetExpandShrinkButtons(bool isExpanded)
    {
        SetButtonActive(expandButton, expandButtonPortrait, !isExpanded);
        SetButtonActive(shrinkButton, shrinkButtonPortrait, isExpanded);
    }

    private void RegisterFullscreenListener()
    {
        jsFunctCalls?.RegisterFullscreenListener(gameObject.name);
    }

    internal void OnFullscreenChanged(string isFullscreen)
    {
        bool newExpandedState = isFullscreen == "1";
        Debug.Log($"[UI] OnFullscreenChanged callback: isFullscreen={isFullscreen}, newState={newExpandedState}");

        if (isExpanded != newExpandedState)
        {
            isExpanded = newExpandedState;
            SetExpandShrinkButtons(isExpanded);
            Debug.Log($"[UI] Button states synced to fullscreen: {(isExpanded ? "EXPANDED" : "SHRINK")}");
        }
    }
    
    #endregion

    #region Popup Animations (Generic)

    private void AnimatePopupOpen(RectTransform popupRect)
    {
        if (!popupRect) return;
        popupRect.localScale = Vector3.zero;
        popupRect.DOScale(1.4f, 0.3f).SetEase(Ease.OutBack);
    }

    private void AnimatePopupClose(RectTransform popupRect, System.Action onComplete)
    {
        if (!popupRect) return;

        AudioManager.Instance?.PlayPopupClose();

        Sequence closeSeq = DOTween.Sequence();
        closeSeq.Append(popupRect.DOScale(1.1f, 0.1f));
        closeSeq.Append(popupRect.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        closeSeq.OnComplete(() =>
        {
            popupRect.localScale = new Vector3(1.4f, 1.4f, 1.4f);
            onComplete?.Invoke();
        });
    }

    #endregion

    #region Display Updates

    internal void UpdatePingDisplay(int pingMs)
    {
        SetTMPText(pingText, pingTextPortrait, $"{pingMs} ms");
    }

    internal void UpdatePingDisplay(string content)
    {
        SetTMPText(pingText, pingTextPortrait, content);
    }

    internal void UpdateJackpotDisplay(JackpotValues values)
    {
        if (values == null) return;

        SetTMPText(grandJackpotText, grandJackpotTextPortrait, FormatJackpotValue(values.grandJackpot));
        SetTMPText(majorJackpotText, majorJackpotTextPortrait, FormatJackpotValue(values.majorJackpot));
        SetTMPText(minorJackpotText, minorJackpotTextPortrait, FormatJackpotValue(values.minorJackpot));
        SetTMPText(miniJackpotText, miniJackpotTextPortrait, FormatJackpotValue(values.miniJackpot));
    }

    private string FormatJackpotValue(string val)
    {
        if (string.IsNullOrEmpty(val)) return "$0.00";
        return val.StartsWith("$") ? val : "$" + val;
    }

    internal void UpdateBalanceDisplay()
    {
        double balanceToDisplay = isFreeGamesFeatureActive
            ? freeGamesHeldBalance
            : gameManager.playerData.balance;
        SetTMPText(balanceText, balanceTextPortrait, "BALANCE : " + FormatAmount(balanceToDisplay));
    }

    private void UpdateWinDisplay(double amount, int? decimalPlaces = null)
    {
        if (decimalPlaces.HasValue)
        {
            currentWinDecimalPlaces = Mathf.Clamp(decimalPlaces.Value, 0, 3);
        }

        currentWinDisplayValue = amount;
        if (winAmountText) winAmountText.text = FormatWinAmount(amount, currentWinDecimalPlaces);
        if (winAmountTextPortrait) winAmountTextPortrait.text = "WIN " + FormatWinAmount(amount, currentWinDecimalPlaces);

        bool showWinText = amount > 0 || (gameManager != null && gameManager.isInFreeSpins);

        if (showWinText)
        {
            SetGameObjectActive(goodLuckObject, goodLuckObjectPortrait, false);
            SetGameObjectActive(winTextObject, winTextObjectPortrait, true);
        }
        else
        {
            SetGameObjectActive(goodLuckObject, goodLuckObjectPortrait, true);
            SetGameObjectActive(winTextObject, winTextObjectPortrait, false);
        }
    }

    private void AnimateBalanceUpdate(double newBalance, double startBalance = -1f, float durationOverride = -1f)
    {
        if (balanceTween != null) balanceTween.Kill();
        hasOptimisticBalance = false;
        double balanceToDisplay = isFreeGamesFeatureActive ? freeGamesHeldBalance : newBalance;
        SetTMPText(balanceText, balanceTextPortrait, "BALANCE : " + FormatAmount(balanceToDisplay));
    }

    private void AnimateWinUpdate(double targetWin, float duration = 0.8f)
    {
        if (winTween != null) winTween.Kill();

        targetWin = System.Math.Max(0, targetWin);
        int targetDecimalPlaces = GetWinDecimalPlaces(targetWin);
        currentWinDecimalPlaces = targetDecimalPlaces;
        double startWin = currentWinDisplayValue;
        if (duration <= 0f || System.Math.Abs(targetWin - startWin) < 0.000001d)
        {
            UpdateWinDisplay(targetWin, targetDecimalPlaces);
            winTween = null;
            return;
        }

        winTween = DOTween.To(
                () => currentWinDisplayValue,
                value => UpdateWinDisplay(value, targetDecimalPlaces),
                targetWin,
                duration)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                UpdateWinDisplay(targetWin, targetDecimalPlaces);
                winTween = null;
            });
    }

    internal void PresentConfirmedPaidSpinWin(double total)
    {
        if (double.IsNaN(total) || double.IsInfinity(total) || total < 0d) return;
        AnimateWinUpdate(total);
    }

    #endregion

    #region Helper Methods

    private string FormatAmount(double amount)
    {
        return amount.ToString("0.###");
    }

    private string FormatWinAmount(double amount, int decimalPlaces)
    {
        string format = decimalPlaces > 0
            ? "0." + new string('0', decimalPlaces)
            : "0";
        return amount.ToString(format, System.Globalization.CultureInfo.InvariantCulture);
    }

    private int GetWinDecimalPlaces(double amount)
    {
        double rounded = System.Math.Round(System.Math.Abs(amount), 3);
        string value = rounded.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        int decimalPoint = value.IndexOf('.');
        return decimalPoint >= 0 ? value.Length - decimalPoint - 1 : 0;
    }

    private double GetRunningFreeGamesWin()
    {
        ServerFreeGamesState state = gameManager?.CurrentFreeGamesState;
        if (state?.totalWin != null)
            return System.Math.Max(0, state.totalWin.Value);

        double freeGamesWin = gameManager != null ? gameManager.CurrentFreeSpinWin : 0;
        return System.Math.Max(0, freeGamesTriggerWin + freeGamesWin + freeGamesFeatureWin);
    }

    private void SetBetControlsEnabled(bool enabled)
    {
        bool allowChanges = enabled && !FreeSpinControlsLocked;
        SetButtonInteractable(betPlusButton, betPlusButtonPortrait, allowChanges);
        SetButtonInteractable(betMinusButton, betMinusButtonPortrait, allowChanges);
    }

    #endregion

    #region Dynamic Game Rules Updates

    private void UpdateGameRulesDynamicTexts()
    {
        if (gameManager.gameConfig == null) return;

        if (totalLineCountText != null)
        {
            totalLineCountText.text = gameManager.gameConfig.paylineCount.ToString();
        }
        if (totalLineCountTextPortrait != null)
        {
            totalLineCountTextPortrait.text = gameManager.gameConfig.paylineCount.ToString();
        }

        TMP_Text[] multiplierTexts = {
            ruleSymbol0Text, ruleSymbol1Text, ruleSymbol2Text, ruleSymbol3Text,
            ruleSymbol4Text, ruleSymbol5Text, ruleSymbol6Text, ruleSymbol7Text,
            ruleSymbol8Text, ruleSymbol9Text
        };

        if (gameManager.gameConfig.symbols == null) return;

        int multiplierBlockCount = Mathf.Min(InfoPageMultiplierSymbolIds.Length, multiplierTexts.Length);
        for (int i = 0; i < multiplierBlockCount; i++)
        {
            TMP_Text multiplierText = multiplierTexts[i];
            if (multiplierText == null) continue;

            SymbolInfo symbol = gameManager.gameConfig.symbols.Find(
                candidate => candidate.id == InfoPageMultiplierSymbolIds[i]);

            if (symbol == null || symbol.multipliers == null || symbol.multipliers.Count == 0)
                continue;

            multiplierText.text = ReplaceInfoPageMultiplierValues(
                multiplierText.text,
                symbol);
        }
    }

    private static string ReplaceInfoPageMultiplierValues(
        string formattedText, SymbolInfo symbol)
    {
        if (string.IsNullOrEmpty(formattedText) ||
            symbol?.multipliers == null ||
            symbol.multipliers.Count == 0)
            return formattedText;

        return Regex.Replace(
            formattedText,
            @"(?m)^([ \t]*)([2-5])([xX][ \t]+)([-+]?(?:\d+(?:\.\d*)?|\.\d+))",
            match =>
            {
                int matches = int.Parse(
                    match.Groups[2].Value,
                    CultureInfo.InvariantCulture);

                int index = matches - symbol.minMatch;
                if (index < 0 || index >= symbol.multipliers.Count)
                    return match.Value;

                string value = symbol.multipliers[index]
                    .ToString("0.###", CultureInfo.InvariantCulture);

                return match.Groups[1].Value +
                       match.Groups[2].Value +
                       match.Groups[3].Value +
                       value;
            });
    }

    #endregion

    #region Cleanup

    private void OnDestroy()
    {
        UnregisterRomanBonusGameListeners();
        StopRomanBonusUiSequence();
        StopPortraitJackpotIconAnimations(true);
        if (balanceTween != null) balanceTween.Kill();
        if (winTween != null) winTween.Kill();
        if (freeGamesAmountTween != null) freeGamesAmountTween.Kill();
        DOTween.KillAll();
    }

    #endregion

    #region Connection Popup Management

    private void OnExitButtonPressed()
    {
        if (popupManager != null)
        {
            popupManager.ShowExitGamePopup();
        }
        else if (gameManager != null)
        {
            gameManager.ExitGame();
        }
    }

    #endregion

    #region Bonus Game

    /// <summary>
    /// Opens the existing Roman Bonus Game root. Results, rewards, and rounds
    /// are supplied by a future backend adapter and are never generated here.
    /// </summary>
    public void OpenBonusGame()
    {
        if (romanBonusGameRoot == null)
        {
            Debug.LogWarning("[RomanBonusUI] Cannot open Bonus Game because its root reference is missing.");
            return;
        }

        // Do not replace the pre-Bonus visibility snapshot or reset a round
        // when a duplicate open request is received.
        if (romanBonusScreenTransitionActive)
        {
            Debug.Log("[RomanBonusUI] Ignoring duplicate Bonus Game open request.");
            return;
        }

        CaptureRomanBonusScreenTransition();
        HideCapturedRomanBonusScreenObjects();
        romanBonusScreenTransitionActive = true;

        if (!romanBonusGameRoot.activeSelf)
        {
            romanBonusGameRoot.SetActive(true);
        }

        RomanBonusSelectedOptionIndex = -1;
        RomanBonusRemainingLives = 0;
        RomanBonusBackendConfirmedTotalWin = 0d;
        romanBonusPendingPresentation = false;
        EnsureRomanBonusThisWinText();
        if (romanBonusThisWinText != null) romanBonusThisWinText.gameObject.SetActive(false);
        romanBonusCollectContinueRequested = false;
        CacheRomanBonusQuestionMarkSprites();
        ResetRomanBonusMysteryOptionSprites();
        SetRomanBonusOptionsVisible(false);
        SetRomanBonusOptionButtonsInteractable(false);
        SetRomanBonusStartButtonVisual(romanBonusOrangeStartSprite, "orange Start");
        SetRomanBonusStartButtonInteractable(true);
        SetRomanBonusState(RomanBonusGameUiState.Ready);
    }

    /// <summary>
    /// Handles the orange Start click and presents one selection round. This
    /// does not request or generate a Bonus outcome.
    /// </summary>
    public void BeginBackendConfirmedRound()
    {
        if (RomanBonusState != RomanBonusGameUiState.Ready)
        {
            return;
        }

        RomanBonusSelectedOptionIndex = -1;
        romanBonusCollectContinueRequested = false;
        ResetRomanBonusMysteryOptionSprites();
        SetRomanBonusStartButtonVisual(romanBonusGreyButtonSprite, "grey disabled");
        SetRomanBonusOptionsVisible(true);
        SetRomanBonusStartButtonInteractable(false);
        StartRomanBonusQuestionAnimations();
        SetRomanBonusOptionButtonsInteractable(true);
        SetRomanBonusState(RomanBonusGameUiState.AwaitingSelection);
    }

    /// <summary>
    /// Accepts only a confirmation supplied by a future backend adapter. This
    /// intentionally does not infer reveal artwork, rewards, or next rounds.
    /// </summary>
    public void ApplyConfirmedSelectionResult(int confirmedOptionIndex)
    {
        Debug.LogWarning("[RomanBonusUI] A confirmed selection requires explicit reveal artwork. " +
            "Call ApplyConfirmedSelectionResult(optionIndex, revealArtwork) after the backend confirms the result.");
    }

    /// <summary>
    /// Applies a backend-confirmed choice using explicit UI artwork supplied by
    /// the future backend adapter. The selected option index is validated but
    /// never used to infer a shield or sword outcome.
    /// </summary>
    public void ApplyConfirmedSelectionResult(int confirmedOptionIndex, RomanBonusRevealArtwork revealArtwork)
    {
        if (RomanBonusState != RomanBonusGameUiState.AwaitingBackendResult ||
            confirmedOptionIndex != RomanBonusSelectedOptionIndex ||
            romanBonusMysteryOptionImages == null ||
            confirmedOptionIndex < 0 || confirmedOptionIndex >= romanBonusMysteryOptionImages.Length)
        {
            Debug.LogWarning("[RomanBonusUI] Ignored a confirmation that does not match the pending option.");
            return;
        }

        Sprite revealSprite = GetRomanBonusRevealSprite(revealArtwork);
        if (revealSprite == null || !HasRomanBonusRevealReferences())
        {
            Debug.LogWarning("[RomanBonusUI] Cannot reveal all three options because an Image or sword/shield sprite is missing.");
            return;
        }

        StopRomanBonusQuestionAnimations();
        SetRomanBonusState(RomanBonusGameUiState.Revealing);
        int decorativeIndex = 0;
        for (int index = 0; index < romanBonusMysteryOptionImages.Length; index++)
        {
            // Only the selected sprite reflects the backend outcome. The other
            // two are a fixed decorative sword-then-shield arrangement.
            romanBonusMysteryOptionImages[index].sprite = index == confirmedOptionIndex
                ? revealSprite
                : decorativeIndex++ == 0 ? romanBonusSwordFullSprite : romanBonusShieldFullSprite;
        }
        BonusGameConfirmedSelectionApplied?.Invoke(confirmedOptionIndex);
        SetRomanBonusState(RomanBonusGameUiState.ReadyForNextRound);
        SetRomanBonusStartButtonInteractable(true);
    }

    internal bool ApplyRomanBonusPick(int optionIndex, double prize, double total, bool gameOver)
    {
        RomanBonusRevealArtwork artwork = prize > 0 ? RomanBonusRevealArtwork.SwordFull : RomanBonusRevealArtwork.ShieldFull;
        if (RomanBonusState != RomanBonusGameUiState.AwaitingBackendResult ||
            optionIndex != RomanBonusSelectedOptionIndex || romanBonusMysteryOptionImages == null ||
            optionIndex < 0 || optionIndex >= romanBonusMysteryOptionImages.Length ||
            !HasRomanBonusRevealReferences() || GetRomanBonusRevealSprite(artwork) == null ||
            romanBonusTotalWinAmountText == null || romanBonusStartButton == null)
            return false;
        ApplyConfirmedSelectionResult(optionIndex, artwork);
        return true;
    }

    // Called only for a validated backend pick. Keep the authoritative total
    // available immediately, without changing the amount visible on screen.
    internal void StoreRomanBonusPendingPresentation(double prize, double total, bool gameOver)
    {
        romanBonusPendingPrize = prize;
        romanBonusPendingTotal = total;
        RomanBonusBackendConfirmedTotalWin = total;
        romanBonusPendingPresentation = true;
    }

    internal void PresentRomanBonusPending(System.Action onComplete)
    {
        if (!romanBonusPendingPresentation || romanBonusUiSequenceCoroutine != null ||
            RomanBonusState != RomanBonusGameUiState.AwaitingCollectConfirmation)
            return;

        romanBonusPendingPresentation = false;
        EnsureRomanBonusThisWinText();
        if (romanBonusThisWinText != null)
        {
            romanBonusThisWinText.text = "THIS WIN: " + romanBonusPendingPrize.ToString("0.00################", CultureInfo.InvariantCulture);
            romanBonusThisWinText.gameObject.SetActive(true);
        }
        UpdateBackendConfirmedTotalWin(romanBonusPendingTotal);
        if (romanBonusPendingPrize > 0)
            PlayRomanBonusCoinShower();
        romanBonusUiSequenceCoroutine = StartCoroutine(ShowRomanBonusPrizeThenContinue(onComplete));
    }

    private IEnumerator ShowRomanBonusPrizeThenContinue(System.Action onComplete)
    {
        float remaining = romanBonusCoinShower != null && romanBonusCoinShower.gameObject.activeSelf
            ? Mathf.Max(0f, romanBonusCoinShowerEndTime - Time.realtimeSinceStartup) : 0f;
        yield return new WaitForSecondsRealtime(Mathf.Max(2f, remaining));
        if (romanBonusThisWinText != null) romanBonusThisWinText.gameObject.SetActive(false);
        romanBonusUiSequenceCoroutine = null;
        onComplete?.Invoke();
    }

    private void EnsureRomanBonusThisWinText()
    {
        if (romanBonusThisWinText != null || romanBonusTotalWinAmountText == null) return;
        Transform parent = romanBonusTotalWinAmountText.transform.parent;
        if (parent == null) return;
        Transform existing = parent.Find("ThisWinAmount");
        if (existing != null)
        {
            romanBonusThisWinText = existing.GetComponent<TMP_Text>();
            if (romanBonusThisWinText == null)
                Debug.LogWarning("[RomanBonusUI] ThisWinAmount exists but has no TMP text component.");
            return;
        }

        // Reuse the existing Total Win font/material while keeping its display
        // separate. This single runtime child is reused for every Bonus round.
        romanBonusThisWinText = Instantiate(romanBonusTotalWinAmountText, parent);
        romanBonusThisWinText.gameObject.name = "ThisWinAmount";
        romanBonusThisWinText.raycastTarget = false;
        romanBonusThisWinText.enableAutoSizing = false;
        romanBonusThisWinText.fontSize = 26f;
        romanBonusThisWinText.alignment = TextAlignmentOptions.Center;
        RectTransform rect = romanBonusThisWinText.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(147f, 90f);
        rect.sizeDelta = new Vector2(320f, 42f);
        romanBonusThisWinText.text = string.Empty;
        romanBonusThisWinText.gameObject.SetActive(false);
    }

    private bool HasRomanBonusRevealReferences()
    {
        if (romanBonusMysteryOptionImages == null || romanBonusMysteryOptionImages.Length != 3 ||
            romanBonusSwordFullSprite == null || romanBonusShieldFullSprite == null)
            return false;

        foreach (Image optionImage in romanBonusMysteryOptionImages)
        {
            if (optionImage == null)
                return false;
        }

        return true;
    }

    internal void ShowRomanBonusPickAmount(double prize, bool gameOver)
    {
        if (romanBonusTotalWinAmountText != null)
            romanBonusTotalWinAmountText.text = (gameOver ? RomanBonusBackendConfirmedTotalWin : prize)
                .ToString("0.00################", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Called only after a backend-confirmed Collect/Continue result authorizes
    /// another round. It never changes lives, wins, or outcomes locally.
    /// </summary>
    public void PrepareNextBonusRound()
    {
        if (RomanBonusState != RomanBonusGameUiState.AwaitingCollectConfirmation)
        {
            Debug.LogWarning("[RomanBonusUI] Ignored next-round preparation because Collect/Continue has not been requested.");
            return;
        }

        RomanBonusSelectedOptionIndex = -1;
        romanBonusCollectContinueRequested = false;
        ResetRomanBonusMysteryOptionSprites();
        SetRomanBonusOptionsVisible(true);
        SetRomanBonusStartButtonVisual(romanBonusGreyButtonSprite, "grey disabled");
        SetRomanBonusStartButtonInteractable(false);
        StartRomanBonusQuestionAnimations();
        SetRomanBonusOptionButtonsInteractable(true);
        SetRomanBonusState(RomanBonusGameUiState.AwaitingSelection);
    }

    /// <summary>Stores a backend-confirmed remaining-lives value without local progression.</summary>
    public void UpdateRemainingLives(int backendRemainingLives)
    {
        RomanBonusRemainingLives = Mathf.Max(0, backendRemainingLives);
        if (romanBonusMultiplierText != null)
        {
            string digits = RomanBonusRemainingLives.ToString(CultureInfo.InvariantCulture);
            var text = new System.Text.StringBuilder("×");
            foreach (char digit in digits)
                text.Append("<sprite name=\"").Append(digit).Append("\">");
            romanBonusMultiplierText.text = text.ToString();
        }
    }

    internal void BeginRomanBonusCompletion(System.Action onComplete)
    {
        StopRomanBonusUiSequence();
        SetRomanBonusStartButtonInteractable(false);
        romanBonusUiSequenceCoroutine = StartCoroutine(CompleteRomanBonusAfterDelay(onComplete));
    }

    private IEnumerator CompleteRomanBonusAfterDelay(System.Action onComplete)
    {
        float remaining = romanBonusCoinShower != null && romanBonusCoinShower.gameObject.activeSelf
            ? Mathf.Max(0f, romanBonusCoinShowerEndTime - Time.realtimeSinceStartup) : 0f;
        yield return new WaitForSecondsRealtime(Mathf.Max(2f, remaining));
        romanBonusUiSequenceCoroutine = null;
        onComplete?.Invoke();
    }

    private float romanBonusCoinShowerEndTime;

    private void PlayRomanBonusCoinShower()
    {
        if (romanBonusCoinShower == null || romanBonusCoinShower.skeletonDataAsset == null)
            return;

        StopRomanBonusCoinShower();
        try
        {
            romanBonusCoinShower.gameObject.SetActive(true);
            romanBonusCoinShower.Initialize(false);
            var data = romanBonusCoinShower.skeletonDataAsset.GetSkeletonData(false);
            var animation = data?.FindAnimation("bonus_coin_shower");
            if (animation == null || romanBonusCoinShower.AnimationState == null)
            {
                Debug.LogWarning("[RomanBonus] Coin shower animation is unavailable.");
                StopRomanBonusCoinShower();
                return;
            }

            var entry = romanBonusCoinShower.AnimationState.SetAnimation(0, animation, false);
            romanBonusCoinShowerEndTime = Time.realtimeSinceStartup + animation.Duration;
            entry.Complete += OnRomanBonusCoinShowerComplete;
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning($"[RomanBonus] Coin shower could not play: {exception.Message}");
            StopRomanBonusCoinShower();
        }
    }

    private void OnRomanBonusCoinShowerComplete(Spine.TrackEntry entry)
    {
        entry.Complete -= OnRomanBonusCoinShowerComplete;
        StopRomanBonusCoinShower();
    }

    private void StopRomanBonusCoinShower()
    {
        romanBonusCoinShowerEndTime = 0f;
        if (romanBonusCoinShower == null) return;
        if (romanBonusCoinShower.gameObject.activeSelf)
        {
            if (romanBonusCoinShower.IsValid)
                romanBonusCoinShower.AnimationState.ClearTracks();
            romanBonusCoinShower.gameObject.SetActive(false);
        }
    }

    /// <summary>Displays a backend-confirmed accumulated Bonus win only.</summary>
    public void UpdateBackendConfirmedTotalWin(double backendTotalWin)
    {
        RomanBonusBackendConfirmedTotalWin = System.Math.Max(0d, backendTotalWin);
        if (romanBonusTotalWinAmountText != null)
        {
            romanBonusTotalWinAmountText.text = RomanBonusBackendConfirmedTotalWin.ToString(
                "0.00", CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Ends the UI-only Bonus presentation and restores its normal inactive state.</summary>
    public void EndBonusGame()
    {
        StopRomanBonusQuestionAnimations();
        StopRomanBonusCoinShower();
        if (!romanBonusScreenTransitionActive &&
            (romanBonusGameRoot == null || !romanBonusGameRoot.activeSelf))
        {
            return;
        }

        StopRomanBonusUiSequence();
        SetRomanBonusOptionButtonsInteractable(false);
        SetRomanBonusStartButtonInteractable(false);
        romanBonusCollectContinueRequested = false;
        SetRomanBonusState(RomanBonusGameUiState.Completed);

        if (romanBonusGameRoot != null)
        {
            romanBonusGameRoot.SetActive(false);
        }

        RestoreRomanBonusScreenTransition();
    }

    private void CaptureRomanBonusScreenTransition()
    {
        romanBonusVisibilitySnapshot.Clear();

        // Scene-level roots. gameScreen is MainCanvas/BG/SlotBG and therefore
        // hides the physical reels and the normal SlotObject/frame together.
        CaptureRomanBonusVisibility(gameScreen, "SlotBG");
        CaptureRomanBonusVisibility(romanBonusLandscapeBackground, "Landscape background");
        CaptureRomanBonusVisibility(romanBonusPortraitBackground, "Portrait background");
        CaptureRomanBonusVisibility(romanBonusFreeSpinsLandscapeBackground, "Free Spins landscape background");
        CaptureRomanBonusVisibility(romanBonusFreeSpinsPortraitBackground, "Free Spins portrait background");
        CaptureRomanBonusVisibility(romanBonusCurtains, "Curtains");
        CaptureRomanBonusVisibility(gameLogo, "Game logo");

        // Existing UIManager references cover normal-game controls and normal
        // overlays without introducing hierarchy searches or new UI objects.
        CaptureRomanBonusVisibility(betAmountText, "Bet amount");
        CaptureRomanBonusVisibility(betAmountTextPortrait, "Portrait bet amount");
        CaptureRomanBonusVisibility(betPlusButton, "Bet plus");
        CaptureRomanBonusVisibility(betMinusButton, "Bet minus");
        CaptureRomanBonusVisibility(betPlusButtonPortrait, "Portrait bet plus");
        CaptureRomanBonusVisibility(betMinusButtonPortrait, "Portrait bet minus");
        CaptureRomanBonusVisibility(balanceText, "Balance");
        CaptureRomanBonusVisibility(balanceTextPortrait, "Portrait balance");
        CaptureRomanBonusVisibility(winAmountText, "Win amount");
        CaptureRomanBonusVisibility(winAmountTextPortrait, "Portrait win amount");
        CaptureRomanBonusVisibility(winTextObject, "Win label");
        CaptureRomanBonusVisibility(winTextObjectPortrait, "Portrait win label");
        CaptureRomanBonusVisibility(goodLuckObject, "Good luck");
        CaptureRomanBonusVisibility(goodLuckObjectPortrait, "Portrait good luck");
        CaptureRomanBonusVisibility(spinButton, "Spin button");
        CaptureRomanBonusVisibility(stopButton, "Stop button");
        CaptureRomanBonusVisibility(spinButtonPortrait, "Portrait spin button");
        CaptureRomanBonusVisibility(stopButtonPortrait, "Portrait stop button");
        CaptureRomanBonusVisibility(autoSpinStopButton, "Autoplay stop");
        CaptureRomanBonusVisibility(autoSpinStopButtonPortrait, "Portrait autoplay stop");
        CaptureRomanBonusVisibility(autoPlayPanel, "Autoplay panel");
        CaptureRomanBonusVisibility(autoPlayPanelPortrait, "Portrait autoplay panel");
        CaptureRomanBonusVisibility(settingsPanel, "Settings panel");
        CaptureRomanBonusVisibility(settingsPanelPortrait, "Portrait settings panel");
        CaptureRomanBonusVisibility(settingsOpenButton, "Settings button");
        CaptureRomanBonusVisibility(settingsOpenButtonPortrait, "Portrait settings button");
        CaptureRomanBonusVisibility(soundPanel, "Sound panel");
        CaptureRomanBonusVisibility(soundPanelOpenButton, "Sound button");
        CaptureRomanBonusVisibility(soundPanelOpenButtonPortrait, "Portrait sound button");
        CaptureRomanBonusVisibility(gameRulesPanel, "Rules panel");
        CaptureRomanBonusVisibility(gameRulesOpenButton, "Rules button");
        CaptureRomanBonusVisibility(gameRulesOpenButtonPortrait, "Portrait rules button");
        CaptureRomanBonusVisibility(guidePanel, "Guide panel");
        CaptureRomanBonusVisibility(guideOpenButton, "Guide button");
        CaptureRomanBonusVisibility(guideOpenButtonPortrait, "Portrait guide button");
        CaptureRomanBonusVisibility(universalWinPopup, "Universal win popup");
        CaptureRomanBonusVisibility(cascadeJewelBar, "Cascade Jewel bar");
        CaptureRomanBonusVisibility(romanFreeSpinsRemainingText, "Roman Free Spins counter");
    }

    private void CaptureRomanBonusVisibility(Object componentOrGameObject, string description)
    {
        GameObject target = componentOrGameObject switch
        {
            GameObject gameObject => gameObject,
            Component component => component.gameObject,
            _ => null
        };

        if (target == null)
        {
            Debug.LogWarning($"[RomanBonusUI] Transition reference is missing: {description}.");
            return;
        }

        if (target == romanBonusGameRoot || romanBonusGameRoot.transform.IsChildOf(target.transform))
        {
            Debug.LogWarning($"[RomanBonusUI] Ignored invalid transition target '{description}' because it contains the Bonus Game root.");
            return;
        }

        if (!romanBonusVisibilitySnapshot.ContainsKey(target))
        {
            romanBonusVisibilitySnapshot.Add(target, target.activeSelf);
        }
    }

    private void HideCapturedRomanBonusScreenObjects()
    {
        foreach (KeyValuePair<GameObject, bool> visibility in romanBonusVisibilitySnapshot)
        {
            if (visibility.Key != null)
            {
                visibility.Key.SetActive(false);
            }
        }
    }

    private void RestoreRomanBonusScreenTransition()
    {
        if (!romanBonusScreenTransitionActive && romanBonusVisibilitySnapshot.Count == 0)
        {
            return;
        }

        foreach (KeyValuePair<GameObject, bool> visibility in romanBonusVisibilitySnapshot)
        {
            if (visibility.Key != null)
            {
                visibility.Key.SetActive(visibility.Value);
            }
        }

        romanBonusVisibilitySnapshot.Clear();
        romanBonusScreenTransitionActive = false;
    }

    private void RegisterRomanBonusGameListeners()
    {
        if (romanBonusListenersRegistered)
        {
            return;
        }

        if (romanBonusStartButton != null)
        {
            romanBonusStartButton.onClick.AddListener(OnRomanBonusStartButtonClicked);
        }

        if (romanBonusMysteryOptionButtons != null)
        {
            romanBonusOptionClickHandlers = new UnityEngine.Events.UnityAction[romanBonusMysteryOptionButtons.Length];
            for (int index = 0; index < romanBonusMysteryOptionButtons.Length; index++)
            {
                int optionIndex = index;
                Button optionButton = romanBonusMysteryOptionButtons[index];
                if (optionButton == null)
                {
                    continue;
                }

                romanBonusOptionClickHandlers[index] = () => OnRomanBonusOptionSelected(optionIndex);
                optionButton.onClick.AddListener(romanBonusOptionClickHandlers[index]);
            }
        }

        romanBonusListenersRegistered = true;
    }

    private void UnregisterRomanBonusGameListeners()
    {
        if (!romanBonusListenersRegistered)
        {
            return;
        }

        if (romanBonusStartButton != null)
        {
            romanBonusStartButton.onClick.RemoveListener(OnRomanBonusStartButtonClicked);
        }

        if (romanBonusMysteryOptionButtons != null && romanBonusOptionClickHandlers != null)
        {
            for (int index = 0; index < romanBonusMysteryOptionButtons.Length &&
                index < romanBonusOptionClickHandlers.Length; index++)
            {
                Button optionButton = romanBonusMysteryOptionButtons[index];
                if (optionButton != null && romanBonusOptionClickHandlers[index] != null)
                {
                    optionButton.onClick.RemoveListener(romanBonusOptionClickHandlers[index]);
                }
            }
        }

        romanBonusOptionClickHandlers = null;
        romanBonusListenersRegistered = false;
    }

    private void OnRomanBonusOptionSelected(int optionIndex)
    {
        if (RomanBonusState != RomanBonusGameUiState.AwaitingSelection ||
            romanBonusMysteryOptionButtons == null || optionIndex < 0 ||
            optionIndex >= romanBonusMysteryOptionButtons.Length)
        {
            return;
        }

        RomanBonusSelectedOptionIndex = optionIndex;
        StopRomanBonusQuestionAnimations();
        SetRomanBonusOptionButtonsInteractable(false);
        SetRomanBonusState(RomanBonusGameUiState.SelectionPending);
        SetRomanBonusState(RomanBonusGameUiState.AwaitingBackendResult);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.Log($"[RomanBonusQuestionSelected] optionIndex={optionIndex}");
#endif
        BonusGameSelectionRequested?.Invoke(optionIndex);
    }

    private void OnRomanBonusStartButtonClicked()
    {
        if (RomanBonusState == RomanBonusGameUiState.Ready)
        {
            BeginBackendConfirmedRound();
            return;
        }

        if (RomanBonusState == RomanBonusGameUiState.ReadyForNextRound)
        {
            RequestRomanBonusCollectOrContinue();
        }
    }

    private void RequestRomanBonusCollectOrContinue()
    {
        if (romanBonusCollectContinueRequested || RomanBonusState != RomanBonusGameUiState.ReadyForNextRound)
        {
            return;
        }

        romanBonusCollectContinueRequested = true;
        SetRomanBonusStartButtonInteractable(false);
        SetRomanBonusState(RomanBonusGameUiState.AwaitingCollectConfirmation);
        BonusGameCollectContinueRequested?.Invoke(RomanBonusSelectedOptionIndex);
    }

    private void SetRomanBonusOptionsVisible(bool visible)
    {
        if (romanBonusMysteryOptionImages == null)
        {
            return;
        }

        foreach (Image optionImage in romanBonusMysteryOptionImages)
        {
            if (optionImage != null)
            {
                optionImage.gameObject.SetActive(visible);
            }
        }
    }

    private void SetRomanBonusOptionButtonsInteractable(bool interactable)
    {
        if (romanBonusMysteryOptionButtons == null)
        {
            return;
        }

        foreach (Button optionButton in romanBonusMysteryOptionButtons)
        {
            if (optionButton != null)
            {
                optionButton.transition = Selectable.Transition.None;
                optionButton.interactable = interactable;
            }
        }
    }

    private void SetRomanBonusStartButtonInteractable(bool interactable)
    {
        if (romanBonusStartButton != null)
        {
            romanBonusStartButton.interactable = interactable;
        }
    }

    private void SetRomanBonusStartButtonVisual(Sprite sprite, string stateDescription)
    {
        if (romanBonusStartButtonImage == null && romanBonusStartButton != null)
        {
            romanBonusStartButtonImage = romanBonusStartButton.GetComponent<Image>();
        }

        if (romanBonusStartButtonImage == null || sprite == null)
        {
            Debug.LogWarning($"[RomanBonusUI] Cannot show the {stateDescription} button visual because its Image or sprite reference is missing.");
            return;
        }

        romanBonusStartButtonImage.sprite = sprite;
        romanBonusStartButtonImage.color = Color.white;

        // The grey artwork already represents its disabled state. Disable Color
        // Tint so Unity does not additionally darken or fade that sprite.
        if (romanBonusStartButton != null)
        {
            romanBonusStartButton.transition = Selectable.Transition.None;
        }
    }

    private void StartRomanBonusQuestionAnimations()
    {
        if (romanBonusQuestionMarkAnimators == null || romanBonusQuestionMarkAnimators.Length != 3)
            return;
        foreach (Animator animator in romanBonusQuestionMarkAnimators)
        {
            if (animator == null || animator.runtimeAnimatorController == null) continue;
            animator.enabled = true;
            animator.Play("QuestionMarkLoop", 0, 0f);
        }
    }

    private void StopRomanBonusQuestionAnimations()
    {
        if (romanBonusQuestionMarkAnimators == null) return;
        for (int i = 0; i < romanBonusQuestionMarkAnimators.Length; i++)
        {
            Animator animator = romanBonusQuestionMarkAnimators[i];
            if (animator == null || !animator.enabled) continue;
            Image option = romanBonusMysteryOptionImages != null && i < romanBonusMysteryOptionImages.Length
                ? romanBonusMysteryOptionImages[i] : null;
            Sprite frame = option != null ? option.sprite : null;
            animator.enabled = false;
            if (option != null) option.sprite = frame;
        }
    }

    private void CacheRomanBonusQuestionMarkSprites()
    {
        if (romanBonusMysteryOptionImages == null || romanBonusQuestionMarkSprites != null)
        {
            return;
        }

        romanBonusQuestionMarkSprites = new Sprite[romanBonusMysteryOptionImages.Length];
        for (int index = 0; index < romanBonusMysteryOptionImages.Length; index++)
        {
            if (romanBonusMysteryOptionImages[index] != null)
            {
                romanBonusQuestionMarkSprites[index] = romanBonusMysteryOptionImages[index].sprite;
            }
        }
    }

    private void ResetRomanBonusMysteryOptionSprites()
    {
        CacheRomanBonusQuestionMarkSprites();
        if (romanBonusMysteryOptionImages == null || romanBonusQuestionMarkSprites == null)
        {
            return;
        }

        int optionCount = Mathf.Min(romanBonusMysteryOptionImages.Length, romanBonusQuestionMarkSprites.Length);
        for (int index = 0; index < optionCount; index++)
        {
            if (romanBonusMysteryOptionImages[index] != null && romanBonusQuestionMarkSprites[index] != null)
            {
                romanBonusMysteryOptionImages[index].sprite = romanBonusQuestionMarkSprites[index];
            }
        }
    }

    private Sprite GetRomanBonusRevealSprite(RomanBonusRevealArtwork revealArtwork)
    {
        switch (revealArtwork)
        {
            case RomanBonusRevealArtwork.SwordHalf:
                return romanBonusSwordHalfSprite;
            case RomanBonusRevealArtwork.SwordFull:
                return romanBonusSwordFullSprite;
            case RomanBonusRevealArtwork.ShieldHalf:
                return romanBonusShieldHalfSprite;
            case RomanBonusRevealArtwork.ShieldFull:
                return romanBonusShieldFullSprite;
            default:
                return null;
        }
    }

    private void SetRomanBonusState(RomanBonusGameUiState state)
    {
        RomanBonusState = state;
        RomanBonusStateChanged?.Invoke(state);
    }

    private void StopRomanBonusUiSequence()
    {
        if (romanBonusUiSequenceCoroutine != null)
        {
            StopCoroutine(romanBonusUiSequenceCoroutine);
            romanBonusUiSequenceCoroutine = null;
        }
    }

    internal void TriggerUSpinBonus(USpinResultData resultData, System.Action onComplete)
    {
        StartCoroutine(USpinBonusSequence(resultData, onComplete));
    }

    private bool wheelSpinTriggered = false;

    private void OnWheelOrFreeGamesStartButtonClicked()
    {
        if (isFreeGamesFeatureActive && !isFreeGamesEndScreenActive && pendingFreeSpins > 0)
        {
            OnFreeGamesStartButtonClicked();
            return;
        }

        OnWheelSpinClicked();
    }

    private void OnWheelSpinClicked()
    {
        if (wheelSpinTriggered) return;
        wheelSpinTriggered = true;
        SetButtonInteractable(wheelSpinButton, wheelSpinButtonPortrait, false);
        SetButtonInteractable(wheelSpinButton2, wheelSpinButtonPortrait2, false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);
    }

    private IEnumerator USpinBonusSequence(USpinResultData resultData, System.Action onComplete)
    {
        // 1. Fade in back film
        if (transitionBackFilm != null)
        {
            transitionBackFilm.gameObject.SetActive(true);
            transitionBackFilm.alpha = 0f;
            yield return transitionBackFilm.DOFade(1f, 0.5f).WaitForCompletion();
            yield return new WaitForSeconds(0.5f);
        }
        
        // 2. Open spin wheel screen
        wheelSpinTriggered = false;
        if (wheelScreen) wheelScreen.SetActive(true);
        StartWheelBonusEffects();
        
        // Hide normal spin/stop buttons, show wheel spin button
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        SetButtonActive(spinButton, spinButtonPortrait, false);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, true);
        SetButtonInteractable(wheelSpinButton, wheelSpinButtonPortrait, true);
        UpdateNewWheelSpinButtonsVisibility();
        SetButtonInteractable(wheelSpinButton2, wheelSpinButtonPortrait2, true);

        // 3. Fade out back film
        if (transitionBackFilm != null)
        {
            yield return transitionBackFilm.DOFade(0f, 0.5f).WaitForCompletion();
            transitionBackFilm.gameObject.SetActive(false);
        }

        // 4. Wait for user to click wheel spin
        yield return new WaitUntil(() => wheelSpinTriggered);

        // No controller-driven wheel animation is used here.
        yield return new WaitForSeconds(0.5f);

        // 6. Handle the two possibilities
        if (resultData.type == "FREE_GAMES")
        {
            // Show freespin trigger popup BEFORE backfilm transition
            bool takePressed = false;
            ShowUniversalWinPopup(WinPopupType.FreeSpinTrigger, 0, resultData.freeGamesAwarded, () =>
            {
                takePressed = true;
            });
            yield return new WaitUntil(() => takePressed);

            // Blackfilm transition fade in to cover the screen
            if (transitionBackFilm != null)
            {
                transitionBackFilm.gameObject.SetActive(true);
                transitionBackFilm.alpha = 0f;
                yield return transitionBackFilm.DOFade(1f, 0.5f).WaitForCompletion();
                yield return new WaitForSeconds(0.5f);
            }
            
            // Turn off wheel screen behind blackfilm
            StopWheelBonusEffects();
            if (wheelScreen) wheelScreen.SetActive(false);
            
            // Setup free spin mode/UI behind blackfilm
            if (gameManager != null)
            {
                if (gameManager.isInFreeSpins)
                {
                    gameManager.freeSpinsRemaining += resultData.freeGamesAwarded;
                    int updatedTotalSpins = totalFreeSpinsAwarded + resultData.freeGamesAwarded;
                    UpdateFreeSpinCount(gameManager.freeSpinsUsed, updatedTotalSpins);
                }
                else
                {
                    if (gameManager.isAutoPlaying)
                    {
                        int prevTotal = gameManager.autoPlayTotalRounds;
                        int prevRemaining = gameManager.autoPlayRemainingRounds;
                        gameManager.StopAutoPlay();
                        gameManager.wasAutoPlayingBeforeFreeSpins = true;
                        gameManager.savedAutoPlayTotalRounds = prevTotal;
                        gameManager.savedAutoPlayRemainingRounds = (prevTotal != -1) ? (prevRemaining - 1) : -1;
                    }

                    gameManager.isInFreeSpins = true;
                    gameManager.freeSpinsRemaining = resultData.freeGamesAwarded;
                    gameManager.freeSpinsUsed = 0;
                    initialFreeSpins = resultData.freeGamesAwarded;
                    totalFreeSpinsAwarded = resultData.freeGamesAwarded;
                    
                    UpdateFreeSpinCount(0, resultData.freeGamesAwarded);
                    UpdateWinDisplay(0);
                    
                    SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);
                    SetBetControlsEnabled(false);
                    SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);

                    if (gameManager.lastResult != null && gameManager.lastResult.freeSpinData != null)
                    {
                        gameManager.lastResult.freeSpinData.isTriggered = false;
                    }
                }
            }

            // Blackfilm transition fade out revealing free spin setup
            if (transitionBackFilm != null)
            {
                yield return transitionBackFilm.DOFade(0f, 0.5f).WaitForCompletion();
                transitionBackFilm.gameObject.SetActive(false);
            }
        }
        else // MULTIPLIER / CREDITS
        {
            if (gameManager != null && gameManager.isInFreeSpins)
            {
                freeGamesFeatureWin += System.Math.Max(0, resultData.winInCash);
            }

            bool takePressed = false;
            ShowUniversalWinPopup(WinPopupType.RegularWin, resultData.winInCash, 0, () =>
            {
                takePressed = true;
            });
            yield return new WaitUntil(() => takePressed);

            if (gameManager != null && gameManager.lastResult != null)
            {
                double prevBalance = gameManager.playerData.balance;
                gameManager.playerData.balance += resultData.winInCash;

                double targetWin = gameManager.isInFreeSpins
                    ? GetRunningFreeGamesWin()
                    : gameManager.lastResult.winAmount + resultData.winInCash;
                AnimateWinUpdate(targetWin);
                AnimateBalanceUpdate(gameManager.playerData.balance, prevBalance);
            }
            
            if (transitionBackFilm != null)
            {
                transitionBackFilm.gameObject.SetActive(true);
                transitionBackFilm.alpha = 0f;
                yield return transitionBackFilm.DOFade(1f, 0.5f).WaitForCompletion();
                yield return new WaitForSeconds(0.5f);
            }
            
            StopWheelBonusEffects();
            if (wheelScreen) wheelScreen.SetActive(false);
            
            if (transitionBackFilm != null)
            {
                yield return transitionBackFilm.DOFade(0f, 0.5f).WaitForCompletion();
                transitionBackFilm.gameObject.SetActive(false);
            }
        }

        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, false);
        SetButtonActive(wheelSpinButton2, wheelSpinButtonPortrait2, false);
        if (gameManager == null || !gameManager.isInFreeSpins)
        {
            if (gameManager != null && gameManager.isAutoPlaying)
            {
                OnAutoPlayStarted();
            }
            else
            {
                SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
            }
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);
        }

        onComplete?.Invoke();
    }

    #endregion

    #region Universal Win Popup

    internal void ShowUniversalWinPopup(WinPopupType type, double winAmount, int freeSpinCount = 0, System.Action onTakePressed = null)
    {
        if (universalWinPopup == null) return;

        isSpecialWinActive = true;
        universalWinPopupCallback = onTakePressed;

        if (uwpWinTween != null)
        {
            uwpWinTween.Kill();
            uwpWinTween = null;
        }

        if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(false);
        if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(false);
        if (uwpWinAmountText) uwpWinAmountText.gameObject.SetActive(false);
        if (uwpFreeSpinCountText) uwpFreeSpinCountText.gameObject.SetActive(false);
        if (uwpFreeSpinObject) uwpFreeSpinObject.SetActive(false);

        switch (type)
        {
            case WinPopupType.FreeSpinTrigger:
                if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(true);
                if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(true);
                if (uwpFreeSpinCountText)
                {
                    uwpFreeSpinCountText.gameObject.SetActive(true);
                    uwpFreeSpinCountText.text = freeSpinCount.ToString();
                }
                if (uwpFreeSpinObject) uwpFreeSpinObject.SetActive(true);
                break;

            case WinPopupType.RegularWin:
                if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(true);
                if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(true);
                if (uwpWinAmountText)
                {
                    uwpWinAmountText.gameObject.SetActive(true);
                    uwpWinAmountText.text = FormatAmount(winAmount);
                }
                break;

            case WinPopupType.MoneyBagCollect:
                if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(true);
                if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(true);
                if (uwpWinAmountText)
                {
                    uwpWinAmountText.gameObject.SetActive(true);
                    uwpWinAmountText.text = FormatAmount(winAmount);
                }
                break;

            case WinPopupType.FreeSpinComplete:
                if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(true);
                if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(true);
                if (uwpWinAmountText)
                {
                    uwpWinAmountText.gameObject.SetActive(true);
                    uwpWinAmountText.text = FormatAmount(winAmount);
                }
                break;
        }

        if (uwpWinAmountText)
        {
            RectTransform winAmountRect = uwpWinAmountText.GetComponent<RectTransform>();
            if (winAmountRect != null)
            {
                Vector2 pos = winAmountRect.anchoredPosition;
                pos.y = -90f;
                winAmountRect.anchoredPosition = pos;
            }
        }

        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);

        SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, true);
        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, true);

        universalWinPopup.SetActive(true);
        if (universalWinPopupRect)
        {
            universalWinPopupRect.localScale = Vector3.zero;
            Sequence openSeq = DOTween.Sequence();
            openSeq.Append(universalWinPopupRect.DOScale(1.2f, 0.5f).SetEase(Ease.OutCubic));
            openSeq.Append(universalWinPopupRect.DOScale(1f, 0.3f).SetEase(Ease.InOutSine));
        }

        if (starFountain != null) starFountain.PlayStarBurst();

        if (uwpWinAmountText != null && uwpWinAmountText.gameObject.activeSelf && winAmount > 0)
        {
            int decimals = GetDecimalPlaces(winAmount);
            string formatStr = decimals > 0 ? "0." + new string('0', decimals) : "0";

            uwpWinAmountText.text = (0.0).ToString(formatStr);

            const float countUpDuration = 1.0f;

            uwpWinTween = DOVirtual.Float(0f, (float)winAmount, countUpDuration, (val) =>
            {
                if (uwpWinAmountText != null)
                {
                    uwpWinAmountText.text = val.ToString(formatStr);
                }
            }).OnComplete(() =>
            {
                if (uwpWinAmountText != null)
                {
                    uwpWinAmountText.text = FormatAmount(winAmount);
                }
                uwpWinTween = null;
            });
        }

        if (uwpAutoCloseCoroutine != null) StopCoroutine(uwpAutoCloseCoroutine);
        uwpAutoCloseCoroutine = StartCoroutine(AutoCloseUniversalWinPopup());
    }

    private int GetDecimalPlaces(double amount)
    {
        double rounded = System.Math.Round(amount, 4);
        string str = rounded.ToString(System.Globalization.CultureInfo.InvariantCulture);
        int dotIndex = str.IndexOf('.');
        if (dotIndex < 0) return 0;
        return str.Length - dotIndex - 1;
    }

    private IEnumerator AutoCloseUniversalWinPopup()
    {
        yield return new WaitForSeconds(uwpAutoCloseDelay);
        uwpAutoCloseCoroutine = null;
        CloseUniversalWinPopup();
    }

    private void OnUniversalWinTakeButtonClicked()
    {
        if (romanFreeSpinsCongratulationsPending)
        {
            FinishRomanFreeSpinsOnTake();
            return;
        }
        if (isFreeGamesEndScreenActive)
        {
            OnFreeGamesTakeButtonClicked();
            return;
        }

        AudioManager.Instance?.PlayTakeButton();
        CloseUniversalWinPopup();
    }

    private void CloseUniversalWinPopup()
    {
        if (universalWinPopup == null || !universalWinPopup.activeSelf) return;

        if (uwpWinTween != null)
        {
            uwpWinTween.Kill();
            uwpWinTween = null;
        }

        if (starFountain != null) starFountain.StopStarBurst();

        if (uwpAutoCloseCoroutine != null)
        {
            StopCoroutine(uwpAutoCloseCoroutine);
            uwpAutoCloseCoroutine = null;
        }

        System.Action callback = universalWinPopupCallback;
        universalWinPopupCallback = null;

        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, false);

        if (universalWinPopupRect)
        {
            Sequence closeSeq = DOTween.Sequence();
            closeSeq.Append(universalWinPopupRect.DOScale(1.1f, 0.1f));
            closeSeq.Append(universalWinPopupRect.DOScale(0f, 0.2f).SetEase(Ease.InBack));
            closeSeq.OnComplete(() =>
            {
                universalWinPopupRect.localScale = Vector3.one;
                universalWinPopup.SetActive(false);

                SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
                isSpecialWinActive = false;
                EnableControlsAfterWinAnimation();

                callback?.Invoke();
            });
        }
        else
        {
            universalWinPopup.SetActive(false);
            SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
            isSpecialWinActive = false;
            EnableControlsAfterWinAnimation();

            callback?.Invoke();
        }
    }

    #endregion

    #region Bonus Wheel Effects

    internal void StartWheelBonusEffects()
    {
        var oc = Object.FindFirstObjectByType<OrientationChange>();
        
        if (wheelCoinFountain != null)
        {
            wheelCoinFountain.PlayStarBurst();
        }

        if (wheelAnticlockwiseRotatingObject != null)
        {
            if (wheelAnticlockwiseRotationTween != null)
            {
                wheelAnticlockwiseRotationTween.Kill();
                wheelAnticlockwiseRotationTween = null;
            }

            // Continuous anticlockwise rotation (positive Z rotation 0 to 360 degrees)
            wheelAnticlockwiseRotationTween = wheelAnticlockwiseRotatingObject
                .DORotate(new Vector3(0f, 0f, 360f), wheelRotationDuration, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Incremental);
        }

        // Title object popping loop animation (1 -> 1.2 -> 1 scale in loop)
        List<Transform> titlesToAnimate = new List<Transform>();
        if (wheelTitleTransform != null) titlesToAnimate.Add(wheelTitleTransform);
        if (wheelTitleTransformPortrait != null) titlesToAnimate.Add(wheelTitleTransformPortrait);
        if (wheelTitleObjects != null)
        {
            foreach (var t in wheelTitleObjects)
            {
                if (t != null && !titlesToAnimate.Contains(t)) titlesToAnimate.Add(t);
            }
        }

        if (wheelTitleTweens == null) wheelTitleTweens = new List<Tween>();
        else wheelTitleTweens.Clear();

        if (wheelTitleInitialScales == null) wheelTitleInitialScales = new Dictionary<Transform, Vector3>();

        foreach (var t in titlesToAnimate)
        {
            if (t == null) continue;
            t.DOKill();
            if (!wheelTitleInitialScales.ContainsKey(t))
            {
                wheelTitleInitialScales[t] = t.localScale;
            }
            Vector3 initScale = wheelTitleInitialScales[t];
            t.localScale = initScale;

            Tween titleTween = t.DOScale(initScale * 1.2f, 0.6f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);

            wheelTitleTweens.Add(titleTween);
        }
    }

    internal void StopWheelBonusEffects()
    {
        if (wheelCoinFountain != null)
        {
            wheelCoinFountain.StopStarBurst();
        }

        if (wheelAnticlockwiseRotationTween != null)
        {
            wheelAnticlockwiseRotationTween.Kill();
            wheelAnticlockwiseRotationTween = null;
        }

        if (wheelTitleTweens != null)
        {
            foreach (var tween in wheelTitleTweens)
            {
                if (tween != null && tween.IsActive())
                {
                    tween.Kill();
                }
            }
            wheelTitleTweens.Clear();
        }

        if (wheelTitleInitialScales != null)
        {
            foreach (var kvp in wheelTitleInitialScales)
            {
                if (kvp.Key != null)
                {
                    kvp.Key.DOKill();
                    kvp.Key.localScale = kvp.Value;
                }
            }
        }
    }

    #endregion
}
