using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] internal SocketIOManager socketManager;
    [SerializeField] internal UIManager uiManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private SlotView slotView;

    internal GameConfig gameConfig;
    internal PlayerData playerData;
    internal SpinResult lastResult;

    internal GameState currentState;
    internal SpinSpeed currentSpinSpeed;

    internal int currentBetIndex;
    internal double currentBetAmount;

    internal bool isAutoPlaying;
    internal int autoPlayTotalRounds;
    internal int autoPlayRemainingRounds;
    internal bool wasAutoPlayingBeforeFreeSpins;
    internal int savedAutoPlayRemainingRounds;
    internal int savedAutoPlayTotalRounds;

    internal bool isInFreeSpins;
    internal int freeSpinsRemaining;
    internal int freeSpinsUsed;
    internal bool waitingForFreeSpinStart;
    internal double CurrentFreeSpinWin => totalFreeSpinWin;
    internal ServerFreeGamesState CurrentFreeGamesState { get; private set; }
    internal ServerFreeSpinsState CurrentFreeSpinsState { get; private set; }
    private bool isFreeSpinPresentationPending;
    private bool freeSpinEntryTransitionActive;
    internal bool AreFreeSpinControlsLocked =>
        isInFreeSpins ||
        waitingForFreeSpinStart ||
        isFreeSpinPresentationPending ||
        lastResult?.freeSpinData?.isTriggered == true ||
        (lastResult?.isFreeSpinActive == true && lastResult.serverSpinsRemaining > 0);

    private int totalFreeSpinsAwarded;
    private double totalFreeSpinWin;

    internal bool isInitialized;
    internal bool initializationFailed;

    private Coroutine spinCoroutine;
    private bool stopRequested;
    private bool cascadeSequenceActive;
    private bool cascadeSequenceApplied;
    private bool cascadeContinuationIssued;
    private int paidSpinJewelCount;
    private readonly HashSet<int> processedPaidSpinJewelSteps = new HashSet<int>();
    private bool jewelReferenceWarningLogged;
    private bool jewelCapacityWarningLogged;
    private int requestedBetIndex = -1;
    private double requestedTotalBetAmount;
    private bool hasPendingBetReconciliation;
    private bool configurationErrorReported;
    // The backend-confirmed Bonus session remains active until a future Bonus
    // completion response is integrated. It prevents this paid-spin lifecycle
    // from advancing underneath the existing Bonus UI.
    private bool isBonusGameSessionActive;
    private bool bonusGameOpenIssued;
    private bool romanBonusSelectionBridgeSubscribed;
    private int? pendingRomanBonusSelection;
    private bool romanBonusGameOver;

    internal bool HasValidBetConfiguration =>
        gameConfig != null && gameConfig.hasValidBetConfiguration &&
        gameConfig.availableBets != null && gameConfig.availableBets.Count > 0;
    internal bool HasSupportedMatrixConfiguration =>
        gameConfig != null && gameConfig.hasSupportedMatrixConfiguration;
    internal bool HasValidPaylineConfiguration =>
        gameConfig != null && gameConfig.hasValidPaylineConfiguration;
    internal bool CanStartPaidSpin =>
        HasValidBetConfiguration && HasSupportedMatrixConfiguration && HasValidPaylineConfiguration;

    #region Initialization

    private void Start()
    {
        currentState = GameState.Initializing;
        currentSpinSpeed = SpinSpeed.Normal;
        waitingForFreeSpinStart = false;
        isInitialized = false;
        initializationFailed = false;
        SubscribeRomanBonusSelectionBridge();
    }

    private void OnDestroy()
    {
        uiManager?.CancelFreeSpinTransition();
        UnsubscribeRomanBonusSelectionBridge();
    }

    private void SubscribeRomanBonusSelectionBridge()
    {
        if (romanBonusSelectionBridgeSubscribed || uiManager == null)
        {
            return;
        }

        uiManager.BonusGameSelectionRequested += OnRomanBonusSelectionRequested;
        uiManager.BonusGameCollectContinueRequested += OnRomanBonusCollectContinue;
        romanBonusSelectionBridgeSubscribed = true;
    }

    private void UnsubscribeRomanBonusSelectionBridge()
    {
        if (!romanBonusSelectionBridgeSubscribed)
        {
            return;
        }

        if (uiManager != null)
        {
            uiManager.BonusGameSelectionRequested -= OnRomanBonusSelectionRequested;
            uiManager.BonusGameCollectContinueRequested -= OnRomanBonusCollectContinue;
        }

        romanBonusSelectionBridgeSubscribed = false;
    }

    private void OnRomanBonusSelectionRequested(int optionIndex)
    {
        if (!isBonusGameSessionActive)
        {
            Debug.LogWarning("[RomanBonusSelectionBridge] Ignored selection because no backend-confirmed Bonus session is active.");
            return;
        }

        if (pendingRomanBonusSelection.HasValue || romanBonusGameOver)
            return;

        int? configuredOptionCount = gameConfig?.bonusGame?.optionsCount;
        if (configuredOptionCount.HasValue &&
            (configuredOptionCount.Value <= 0 || optionIndex < 0 || optionIndex >= configuredOptionCount.Value))
        {
            Debug.LogWarning($"[RomanBonusSelectionBridge] Ignored optionIndex={optionIndex}; configured optionsCount={configuredOptionCount.Value}.");
            return;
        }

        Debug.Log($"[RomanBonusSelectionBridge] optionIndex={optionIndex} sessionActive=true");
        pendingRomanBonusSelection = optionIndex;
        if (socketManager == null || !socketManager.ForwardRomanBonusSelection(optionIndex))
            Debug.LogError("[RomanBonus] Selection was not sent; selection remains locked pending recovery.");
    }

    internal bool HandleRomanBonusResponse(ServerSpinResponse response)
    {
        if (!isBonusGameSessionActive) return false;
        if (!pendingRomanBonusSelection.HasValue)
        {
            Debug.LogWarning("[RomanBonus] Ignored unexpected result during Bonus session.");
            return true;
        }
        var state = response?.payload?.bonusGame;
        var pick = state?.lastPick;
        if (response?.success != true || pick?.selectedIndex != pendingRomanBonusSelection ||
            !pick.prize.HasValue || double.IsNaN(pick.prize.Value) || double.IsInfinity(pick.prize.Value) || pick.prize.Value < 0 ||
            !state.livesRemaining.HasValue || state.livesRemaining.Value < 0 ||
            (!pick.isGameOver.HasValue && state.inBonus != false && state.livesRemaining.Value != 0) ||
            !state.winTotal.HasValue || double.IsNaN(state.winTotal.Value) || double.IsInfinity(state.winTotal.Value) || state.winTotal.Value < 0)
        {
            Debug.LogError("[RomanBonus] Invalid or mismatched selection response; selection remains locked.");
            return true;
        }
        // The backend field is named livesRemaining, but represents chances.
        // Any explicit completion signal prevents another selection.
        bool completed = pick.isGameOver == true || state.inBonus == false || state.livesRemaining.Value == 0;
        if (uiManager == null || !uiManager.ApplyRomanBonusPick(pick.selectedIndex.Value, pick.prize.Value, state.winTotal.Value, completed))
        {
            Debug.LogError("[RomanBonus] Unable to present selection response; selection remains locked.");
            return true;
        }
        uiManager.UpdateRemainingLives(state.livesRemaining.Value);
        uiManager.StoreRomanBonusPendingPresentation(pick.prize.Value, state.winTotal.Value, completed);
        if (response.player?.balance.HasValue == true && playerData != null)
        {
            playerData.balance = response.player.balance.Value;
            // ProcessSpinResult later restores the triggering spin's PlayerData.
            // Keep that pending snapshot synchronized with the backend balance.
            if (lastResult?.playerData != null)
                lastResult.playerData.balance = response.player.balance.Value;
            uiManager.UpdateBalanceDisplay();
        }
        romanBonusGameOver = completed;
        pendingRomanBonusSelection = null;
        return true;
    }

    private void OnRomanBonusCollectContinue(int optionIndex)
    {
        if (!isBonusGameSessionActive || pendingRomanBonusSelection.HasValue) return;
        uiManager.PresentRomanBonusPending(FinishRomanBonusPrizePresentation);
    }

    private void FinishRomanBonusPrizePresentation()
    {
        if (!isBonusGameSessionActive || pendingRomanBonusSelection.HasValue) return;
        if (romanBonusGameOver)
            CompleteRomanBonusGame();
        else
            uiManager.PrepareNextBonusRound();
    }

    private void CompleteRomanBonusGame()
    {
        if (!isBonusGameSessionActive || !romanBonusGameOver || pendingRomanBonusSelection.HasValue)
            return;
        uiManager.EndBonusGame();
        isBonusGameSessionActive = false;
        bonusGameOpenIssued = false;
        romanBonusGameOver = false;
        currentState = GameState.Idle;
        ResumeAfterSpecialFeature();
    }

    internal void OnInitDataReceived(GameConfig config, PlayerData player)
    {
        int previouslySelectedBetIndex = currentBetIndex;
        gameConfig = config;
        playerData = player;

        if (HasValidBetConfiguration)
        {
            currentBetIndex = Mathf.Clamp(previouslySelectedBetIndex, 0, gameConfig.availableBets.Count - 1);
            UpdateBetAmount();
        }
        else
        {
            currentBetIndex = 0;
            currentBetAmount = 0d;
        }

        if (!CanStartPaidSpin)
        {
            ReportUnsupportedConfiguration();
        }
        WarnIfComboTiersExceedJewelCapacity();

        isInitialized = true;
        currentState = GameState.Idle;

        uiManager.OnGameInitialized();
    }

    #endregion

    #region Bet Management

    internal void IncreaseBet()
    {
        if (currentState != GameState.Idle || isAutoPlaying || AreFreeSpinControlsLocked) return;
        if (!HasValidBetConfiguration)
        {
            ReportUnsupportedConfiguration();
            return;
        }

        int maxIndex = gameConfig.availableBets.Count - 1;
        int nextIndex = currentBetIndex + 1;
        if (nextIndex > maxIndex)
        {
            nextIndex = 0;
        }

        if (nextIndex == maxIndex)
        {
            AudioManager.Instance?.PlayMaxBetReached();
        }
        else
        {
            AudioManager.Instance?.PlayBetPlusMinus();
        }

        SetBetIndex(nextIndex);
    }

    internal void DecreaseBet()
    {
        if (currentState != GameState.Idle || isAutoPlaying || AreFreeSpinControlsLocked) return;
        if (!HasValidBetConfiguration)
        {
            ReportUnsupportedConfiguration();
            return;
        }

        int maxIndex = gameConfig.availableBets.Count - 1;
        int nextIndex = currentBetIndex - 1;
        if (nextIndex < 0)
        {
            nextIndex = maxIndex;
        }

        if (nextIndex == maxIndex)
        {
            AudioManager.Instance?.PlayMaxBetReached();
        }
        else
        {
            AudioManager.Instance?.PlayBetPlusMinus();
        }

        SetBetIndex(nextIndex);
    }

    internal void SetBetIndex(int index)
    {
        if (currentState != GameState.Idle || isAutoPlaying || AreFreeSpinControlsLocked) return;
        if (!HasValidBetConfiguration)
        {
            ReportUnsupportedConfiguration();
            return;
        }
        if (index < 0 || index >= gameConfig.availableBets.Count)
        {
            Debug.LogWarning($"[Bet] Ignoring invalid backend bet index {index}.");
            return;
        }

        currentBetIndex = index;
        UpdateBetAmount();
        uiManager.UpdateBetDisplay();
        if (slotView != null) slotView.OnBetChanged();
    }

    private void UpdateBetAmount()
    {
        if (!HasValidBetConfiguration)
        {
            currentBetAmount = 0d;
            return;
        }

        currentBetIndex = Mathf.Clamp(currentBetIndex, 0, gameConfig.availableBets.Count - 1);
        currentBetAmount = gameConfig.availableBets[currentBetIndex];
    }

    #endregion

    #region Spin Control
    
    internal void RequestSpin()
    {
        if (isBonusGameSessionActive) return;
        if (waitingForFreeSpinStart) return;
        if (AreFreeSpinControlsLocked && !isInFreeSpins) return;

        if (currentState != GameState.Idle) return;
        if (!socketManager.isConnected) return;

        if (!isInFreeSpins && !CanStartPaidSpin)
        {
            ReportUnsupportedConfiguration();
            return;
        }

        double totalPay = GetTotalPay();
        if (!isInFreeSpins && playerData.balance < totalPay)
        {
            if (popupManager != null)
            {
                popupManager.ShowInsufficientFundsError();
            }
            return;
        }

        StartSpin();
    }

    internal void RequestStop()
    {
        if (currentState == GameState.Spinning || currentState == GameState.Stopping)
        {
            if (isAutoPlaying)
            {
                StopAutoPlay();
            }
            else if (!isInFreeSpins)
            {
                stopRequested = true;
                slotView?.RequestManualStop();
                uiManager.DisableSpinButtonDuringStop();
            }
        }
    }

    private void StartSpin()
    {
        if (lastResult != null)
        {
            ProcessSpinResult();
        }

        lastResult = null;
        currentState = GameState.Spinning;
        stopRequested = false;

        // Jewel collection belongs to one paid spin and its entire cascade
        // chain. Free-spin cascades do not contribute to this presentation.
        if (!isInFreeSpins)
        {
            ResetPaidSpinJewels();
        }

        // Deduct total pay from balance on spin start (except in free spins)
        if (!isInFreeSpins)
        {
            playerData.balance -= GetTotalPay();
            if (playerData.balance < 0) playerData.balance = 0;

            requestedBetIndex = currentBetIndex;
            requestedTotalBetAmount = currentBetAmount;
            hasPendingBetReconciliation = true;
        }

        uiManager.OnSpinStarted();

        if (slotView != null)
        {
            slotView.StartSpin();
        }

        socketManager.SendSpinRequest(currentBetIndex, isInFreeSpins);

        if (spinCoroutine != null)
            StopCoroutine(spinCoroutine);
        spinCoroutine = StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        while (lastResult == null)
        {
            yield return null;
        }

        currentState = GameState.Stopping;

        if (slotView != null && lastResult.resultMatrix != null)
        {
            if (stopRequested)
            {
                slotView.StopSpinTogether(lastResult.resultMatrix, OnReelsStoppedComplete);
            }
            else if (currentSpinSpeed == SpinSpeed.QuickSpin)
            {
                slotView.QuickStop(lastResult.resultMatrix, OnReelsStoppedComplete);
            }
            else
            {
                slotView.StopSpin(lastResult.resultMatrix, OnReelsStoppedComplete);
            }
        }
        else
        {
            OnReelsStoppedComplete();
        }
    }

    private void OnReelsStoppedComplete()
    {
        if (lastResult != null)
        {
            playerData = new PlayerData
            {
                balance = lastResult.playerData != null ? lastResult.playerData.balance : playerData.balance,
                currentBetIndex = lastResult.playerData != null ? lastResult.playerData.currentBetIndex : currentBetIndex
            };
        }

        if (ShouldProcessCascades())
        {
            if (cascadeSequenceActive)
            {
                Debug.LogWarning("[CascadeDebug] Ignoring duplicate reel-stop callback while a cascade sequence is active.");
                return;
            }

            Debug.Log($"[CascadeDebug] Entering cascade path with {lastResult.cascades.Count} step(s).");
            currentState = GameState.ShowingWin;
            cascadeSequenceActive = true;
            StartCoroutine(ProcessCascadeSequence(lastResult.cascades));
            return;
        }

        Debug.Log($"[CascadeDebug] Cascade path skipped: result={lastResult != null}, " +
            $"valid={lastResult?.isCascadeDataValid ?? false}, " +
            $"count={lastResult?.cascades?.Count ?? 0}.");
        ContinueAfterReelsStopped();
    }

    private IEnumerator ProcessCascadeSequence(IReadOnlyList<CascadeStep> cascades)
    {
        bool appliedAllSteps = slotView != null && cascades != null && cascades.Count > 0;
        int completedPresentations = 0;

        for (int stepIndex = 0; appliedAllSteps && stepIndex < cascades.Count; stepIndex++)
        {
            CascadeStep nextStep = stepIndex + 1 < cascades.Count ? cascades[stepIndex + 1] : null;
            Debug.Log($"[CascadeDebug] Sequence starting step {stepIndex + 1} of {cascades.Count}.");

            bool stepApplied = false;
            yield return StartCoroutine(slotView.PlayCascadeStepPresentation(
                cascades[stepIndex],
                nextStep,
                stepIndex,
                OnCascadeBreakStarted,
                uiManager != null
                    ? () => uiManager.PlayCascadeCombo(completedPresentations + 1, cascades[stepIndex].winAmount)
                    : (System.Func<IEnumerator>)null,
                uiManager != null ? uiManager.StopCascadeCombo : (System.Action)null,
                success => stepApplied = success));

            if (!stepApplied)
            {
                appliedAllSteps = false;
                Debug.LogError($"[CascadeDebug] Sequence rejected at step {stepIndex + 1}; retaining the last valid grid.");
                break;
            }

            completedPresentations++;

            Debug.Log($"[CascadeDebug] Sequence completed step {stepIndex + 1} of {cascades.Count}.");
        }

        cascadeSequenceActive = false;
        cascadeSequenceApplied = appliedAllSteps;
        Debug.Log($"[CascadeDebug] Cascade path completed. Applied={cascadeSequenceApplied}.");

        if (!cascadeContinuationIssued)
        {
            cascadeContinuationIssued = true;
            ContinueAfterReelsStopped();
        }

        yield break;
    }

    private void OnCascadeBreakStarted(int stepIndex)
    {
        if (isInFreeSpins || stepIndex < 0 || !processedPaidSpinJewelSteps.Add(stepIndex))
            return;

        // The backend's final total can be presented during the first validated
        // cascade without assuming whether individual cascade amounts add up.
        if (stepIndex == 0 && lastResult?.grandTotalWin.HasValue == true)
            uiManager?.PresentConfirmedPaidSpinWin(lastResult.grandTotalWin.Value);

        paidSpinJewelCount++;
        uiManager?.PlayCascadeJewelFire(paidSpinJewelCount);

        if (uiManager == null || !uiManager.HasCascadeJewelPresentationReferences)
        {
            if (!jewelReferenceWarningLogged)
            {
                jewelReferenceWarningLogged = true;
                Debug.LogWarning("[CascadeJewels] Jewel bar references are missing. " +
                    "Cascade gameplay will continue without Jewel presentation.");
            }

            return;
        }

        uiManager.SetCascadeJewelCount(paidSpinJewelCount);
    }

    private void ResetPaidSpinJewels()
    {
        paidSpinJewelCount = 0;
        processedPaidSpinJewelSteps.Clear();
        uiManager?.ResetCascadeJewels();
    }

    private void ReconcileBackendBet(SpinResult result)
    {
        if (!hasPendingBetReconciliation) return;

        hasPendingBetReconciliation = false;
        if (result?.totalBetAmount == null) return;

        double confirmedAmount = result.totalBetAmount.Value;
        if (System.Math.Abs(confirmedAmount - requestedTotalBetAmount) <= 0.000001d)
            return;

        Debug.LogWarning($"[Bet] Backend totalBetAmount differs from the requested denomination: " +
            $"index={requestedBetIndex}, selected={requestedTotalBetAmount:0.###}, " +
            $"confirmed={confirmedAmount:0.###}. The backend amount remains authoritative.");
    }

    private void ReportUnsupportedConfiguration()
    {
        if (configurationErrorReported) return;

        configurationErrorReported = true;
        string reason = !HasValidBetConfiguration
            ? gameConfig?.betConfigurationError ?? "Valid backend bet denominations are unavailable."
            : !HasSupportedMatrixConfiguration
                ? gameConfig?.matrixConfigurationError ?? "The backend matrix is not supported by the current 5x3 reel layout."
                : gameConfig?.paylineConfigurationError ?? "Valid backend paylines are unavailable.";
        string message = $"[GameConfig] Paid spins are disabled: {reason}";
        Debug.LogError(message);
        popupManager?.ShowServerError(message);
    }

    private void WarnIfComboTiersExceedJewelCapacity()
    {
        int highestMilestone = gameConfig?.MaximumComboThreshold ?? 0;
        int jewelCapacity = uiManager?.CascadeJewelSlotCapacity ?? 0;
        if (jewelCapacity <= 0 || highestMilestone <= jewelCapacity || jewelCapacityWarningLogged)
            return;

        jewelCapacityWarningLogged = true;
        Debug.LogWarning($"[CascadeJewels] Backend combo milestone {highestMilestone} exceeds " +
            $"the assigned Jewel UI capacity of {jewelCapacity}. The bar will clamp its presentation.");
    }

    private bool ShouldProcessCascades()
    {
        return lastResult != null &&
            lastResult.isCascadeDataValid &&
            lastResult.cascades != null &&
            lastResult.cascades.Count > 0;
    }

    private void ContinueAfterReelsStopped()
    {

        if (lastResult != null && lastResult.FinalWinAmountForDisplay > 0 && lastResult.winLines != null && lastResult.winLines.Count > 0)
        {
            bool isFreeSpinTrigger = lastResult.freeSpinData != null && lastResult.freeSpinData.isTriggered;

            currentState = GameState.ShowingWin;
            uiManager.OnSpinStopping(lastResult);
            uiManager.OnSpinCompleted(lastResult);

            if (!isFreeSpinTrigger)
            {
                AudioManager.Instance?.PlayNormalWin();
            }

            // Root winLines describe the original stopped matrix. Once cascades
            // have committed a later grid, showing them over that grid would be
            // misleading; cascade-step presentation will be added separately.
            if (slotView != null && !cascadeSequenceApplied)
            {
                slotView.ShowWinLineAnimation(lastResult.winLines, OnWinAnimationComplete);
            }
            else
            {
                if (cascadeSequenceApplied)
                    Debug.Log("[CascadeDebug] Skipping root win-line presentation after a completed cascade sequence.");
                OnWinAnimationComplete();
            }
        }
        else
        {
            uiManager.OnSpinStopping(lastResult);
            currentState = GameState.Idle;
            OnWinAnimationComplete();
        }
    }

    private void OnWinAnimationComplete()
    {
        if (currentState == GameState.ShowingWin)
            currentState = GameState.Idle;

        uiManager.EnableControlsAfterWinAnimation();
        StartCoroutine(ProcessSpecialFeaturesAfterWin());
    }

    private IEnumerator ProcessSpecialFeaturesAfterWin()
    {
        // Wait for an active feature presentation before continuing.
        while (uiManager.IsSpecialWinActive)
        {
            yield return null;
        }

        if (lastResult != null && lastResult.freeSpinData != null && lastResult.freeSpinData.isTriggered)
        {
            // Roman Empire Free Spins are backend-authoritative. Do not play the
            // inherited scatter presentation before entering the feature.
            ProcessSpinResult();
            yield break;
        }

        if (TryOpenBackendConfirmedBonusGame())
        {
            yield break;
        }

        ResumeAfterSpecialFeature();
    }

    /// <summary>
    /// Opens the Roman Bonus UI only for an explicit backend-confirmed session.
    /// Visual symbol diagnostics never authorize this path.
    /// </summary>
    private bool TryOpenBackendConfirmedBonusGame()
    {
        ServerBonusGameState bonusState = lastResult?.bonusGame;
        if (bonusState?.triggered != true || bonusState.inBonus != true)
        {
            return false;
        }

        if (bonusGameOpenIssued)
        {
            Debug.LogWarning("[RomanBonus] Ignored a duplicate backend Bonus trigger while the session is active.");
            return true;
        }

        bonusGameOpenIssued = true;
        isBonusGameSessionActive = true;

        if (isAutoPlaying)
        {
            StopAutoPlay();
        }

        // There is no Bonus GameState enum yet; ShowingWin is the existing
        // non-spinnable feature presentation state and blocks RequestSpin.
        currentState = GameState.ShowingWin;
        uiManager?.DisableSpinButtonInteraction();
        uiManager?.OpenBonusGame();

        if (bonusState.livesRemaining.HasValue)
        {
            uiManager?.UpdateRemainingLives(bonusState.livesRemaining.Value);
        }
        else
        {
            Debug.LogWarning("[RomanBonus] Backend-confirmed Bonus trigger omitted livesRemaining.");
        }

        if (bonusState.winTotal.HasValue)
        {
            uiManager?.UpdateBackendConfirmedTotalWin(bonusState.winTotal.Value);
        }
        else
        {
            Debug.LogWarning("[RomanBonus] Backend-confirmed Bonus trigger omitted winTotal.");
        }

        Debug.Log($"[RomanBonus] Opened backend-confirmed Bonus UI: livesRemaining=" +
            $"{FormatNullable(bonusState.livesRemaining)}, winTotal={FormatNullable(bonusState.winTotal)}.");
        return true;
    }

    private void ResumeAfterSpecialFeature()
    {
        if (isAutoPlaying || isInFreeSpins)
        {
            StartCoroutine(DelayBeforeNextRound());
        }
        else
        {
            ProcessSpinResult();
        }
    }

    private IEnumerator DelayBeforeNextRound()
    {
        float delayTime = currentSpinSpeed == SpinSpeed.QuickSpin ? 0.3f : 0.5f;
        yield return new WaitForSeconds(delayTime);

        // Keep feature presentations in control of when the next round can start.
        while (uiManager.IsSpecialWinActive)
        {
            yield return null;
        }

        ProcessSpinResult();
    }

    internal void OnSpinResultReceived(SpinResult result)
    {
        bool receivedDuringFreeSpins = isInFreeSpins;
        ReconcileBackendBet(result);
        lastResult = result;
        cascadeSequenceActive = false;
        cascadeSequenceApplied = false;
        cascadeContinuationIssued = false;
        Debug.Log($"[CascadeDebug] SpinResult received: cascades={result?.cascades?.Count ?? 0}, " +
            $"isCascadeDataValid={result?.isCascadeDataValid ?? false}.");
        CurrentFreeGamesState = result?.freeGames;
        CurrentFreeSpinsState = result?.freeSpins;

        // Diagnostic-only Roman Bonus pattern inspection. It runs once when a
        // paid-spin result arrives, before reel/cascade presentation begins;
        // it deliberately has no UI, request, award, or state-transition side
        // effects.
        if (!receivedDuringFreeSpins)
        {
            DiagnoseRomanBonusTriggerPatterns(result);
        }

        if (!receivedDuringFreeSpins)
        {
            ServerFreeGamesState state = result?.freeGames;
            ServerFreeSpinsState romanState = result?.freeSpins;
            Debug.Log($"[FreeSpins] Paid-spin result: " +
                $"freeGames={(state == null ? "<missing>" : "present")}, " +
                $"triggered={(state == null ? "<missing>" : state.triggered.ToString())}, " +
                $"retriggered={(state == null ? "<missing>" : state.retriggered.ToString())}, " +
                $"active={(state == null ? "<missing>" : state.active.ToString())}, " +
                $"spinsRemaining={(state == null ? "<missing>" : state.spinsRemaining.ToString())}, " +
                $"isFreeSpinTriggered={(result?.rawIsFreeSpinTriggered.HasValue == true ? result.rawIsFreeSpinTriggered.Value.ToString() : "<missing>")}, " +
                $"freeSpinsAwarded={(result?.rawFreeSpinsAwarded.HasValue == true ? result.rawFreeSpinsAwarded.Value.ToString() : "<missing>")}, " +
                $"freeSpins.triggered={FormatNullable(romanState?.triggered)}, " +
                $"freeSpins.awarded={FormatNullable(romanState?.awarded)}, " +
                $"freeSpins.played={FormatNullable(romanState?.played)}, " +
                $"freeSpins.remaining={FormatNullable(romanState?.remaining)}, " +
                $"freeSpins.inFreeSpins={FormatNullable(romanState?.inFreeSpins)}, " +
                $"freeSpins.totalFreeSpinsWin={FormatNullable(romanState?.totalFreeSpinsWin)}, " +
                $"combosCount={result?.combosCount.ToString() ?? "<missing>"}.");
        }

        if (result?.freeSpinData != null && result.freeSpinData.isTriggered)
        {
            uiManager?.DisableSpinButtonInteraction();
        }

        if (isInFreeSpins)
        {
            ApplyFreeGamesState(result);
        }
    }

    /// <summary>
    /// Reports backend-configuration-driven Bonus-symbol patterns on the
    /// stopped matrix and each backend cascade pre-removal matrix. This is not
    /// a Bonus Game trigger: the backend has not yet supplied an explicit
    /// Bonus-session field in the parsed SPIN contract.
    /// </summary>
    private void DiagnoseRomanBonusTriggerPatterns(SpinResult result)
    {
        ServerBonusGameFeature bonusConfig = gameConfig?.bonusGame;
        if (bonusConfig == null)
        {
            Debug.Log("[RomanBonusTrigger] config=missing; no authoritative Bonus pattern validation was performed. explicitBackendTrigger=unparsed.");
            return;
        }

        if (!bonusConfig.enabled.HasValue)
        {
            Debug.LogWarning("[RomanBonusTrigger] config.enabled=missing; no authoritative Bonus pattern validation was performed. explicitBackendTrigger=unparsed.");
            return;
        }

        if (!bonusConfig.enabled.Value)
        {
            Debug.Log("[RomanBonusTrigger] config=available enabled=false; pattern validation skipped. explicitBackendTrigger=unparsed.");
            return;
        }

        if (!TryGetRomanBonusValidationConfiguration(
                bonusConfig,
                out int bonusSymbolId,
                out List<int> triggerReels,
                out string configurationError))
        {
            Debug.LogWarning($"[RomanBonusTrigger] config=enabled but invalid: {configurationError} Pattern validation skipped; no symbol ID was assumed. explicitBackendTrigger=unparsed.");
            return;
        }

        var reportedMatches = new HashSet<string>();
        int matchCount = 0;
        int matrixStagesChecked = 0;

        matchCount += DiagnoseRomanBonusMatrix(
            result?.resultMatrix,
            "initial-result",
            bonusSymbolId,
            triggerReels,
            reportedMatches,
            ref matrixStagesChecked);

        if (result?.cascades != null)
        {
            for (int stepIndex = 0; stepIndex < result.cascades.Count; stepIndex++)
            {
                CascadeStep step = result.cascades[stepIndex];
                matchCount += DiagnoseRomanBonusMatrix(
                    step?.matrix,
                    $"cascade-{stepIndex + 1}-pre-removal",
                    bonusSymbolId,
                    triggerReels,
                    reportedMatches,
                    ref matrixStagesChecked);
            }
        }

        Debug.Log($"[RomanBonusTrigger] config=enabled symbolId={bonusSymbolId} source=features.bonusGame.symbolId " +
            $"requiredCount={bonusConfig.requiredCount.Value} triggerReels=[{string.Join(",", triggerReels)}] " +
            $"matrixStages={matrixStagesChecked} qualifyingPatterns={matchCount} " +
            "finalPostRefillMatrix=not-provided explicitBackendTrigger=not-present-in-current-SpinResult.");
    }

    private bool TryGetRomanBonusValidationConfiguration(
        ServerBonusGameFeature bonusConfig,
        out int bonusSymbolId,
        out List<int> triggerReels,
        out string error)
    {
        bonusSymbolId = -1;
        triggerReels = null;
        error = null;

        if (!bonusConfig.requiredCount.HasValue || bonusConfig.requiredCount.Value <= 0)
        {
            error = "features.bonusGame.requiredCount is missing or is not positive.";
            return false;
        }

        if (bonusConfig.triggerReels == null || bonusConfig.triggerReels.Count == 0)
        {
            error = "features.bonusGame.triggerReels is missing or empty.";
            return false;
        }

        if (bonusConfig.triggerReels.Count != bonusConfig.requiredCount.Value)
        {
            error = $"requiredCount={bonusConfig.requiredCount.Value} does not match triggerReels.Count={bonusConfig.triggerReels.Count}.";
            return false;
        }

        if (!bonusConfig.symbolId.HasValue)
        {
            error = "features.bonusGame.symbolId is missing; the client will not assume Roman sprite ID 8 is backend-authoritative.";
            return false;
        }

        if (!HasValidPaylineConfiguration || !HasSupportedMatrixConfiguration || gameConfig.reelCount <= 0 || gameConfig.rowCount <= 0)
        {
            error = "the configured matrix or active paylines are unavailable.";
            return false;
        }

        if (bonusConfig.symbolId.Value == gameConfig.wildSymbolId)
        {
            error = $"features.bonusGame.symbolId ({bonusConfig.symbolId.Value}) equals the configured Wild symbol ID.";
            return false;
        }

        if (gameConfig.symbols == null || !gameConfig.symbols.Exists(symbol => symbol != null && symbol.id == bonusConfig.symbolId.Value))
        {
            error = $"features.bonusGame.symbolId ({bonusConfig.symbolId.Value}) is not present in backend uiData.paylines.symbols.";
            return false;
        }

        var uniqueReels = new HashSet<int>();
        foreach (int reelIndex in bonusConfig.triggerReels)
        {
            if (reelIndex < 0 || reelIndex >= gameConfig.reelCount || !uniqueReels.Add(reelIndex))
            {
                error = $"triggerReels contains invalid or duplicate reel index {reelIndex} for {gameConfig.reelCount} configured reels.";
                return false;
            }
        }

        bonusSymbolId = bonusConfig.symbolId.Value;
        triggerReels = new List<int>(bonusConfig.triggerReels);
        return true;
    }

    private int DiagnoseRomanBonusMatrix(
        List<List<int>> matrix,
        string stage,
        int bonusSymbolId,
        List<int> triggerReels,
        HashSet<string> reportedMatches,
        ref int matrixStagesChecked)
    {
        if (!IsConfiguredRomanBonusMatrix(matrix))
        {
            Debug.LogWarning($"[RomanBonusTrigger] stage={stage} skipped because its matrix does not match the configured [reel][row] dimensions.");
            return 0;
        }

        matrixStagesChecked++;
        int matchesInStage = 0;
        for (int paylineIndex = 0; paylineIndex < gameConfig.paylines.Count; paylineIndex++)
        {
            List<int> payline = gameConfig.paylines[paylineIndex];
            bool qualifies = true;
            var positions = new List<string>(triggerReels.Count);

            foreach (int reelIndex in triggerReels)
            {
                int rowIndex = payline[reelIndex];
                if (matrix[reelIndex][rowIndex] != bonusSymbolId)
                {
                    qualifies = false;
                    break;
                }

                positions.Add($"({reelIndex},{rowIndex})");
            }

            if (!qualifies)
                continue;

            string matchKey = $"line={paylineIndex};positions={string.Join("|", positions)}";
            if (!reportedMatches.Add(matchKey))
                continue;

            matchesInStage++;
            Debug.Log($"[RomanBonusTrigger] qualifyingPattern stage={stage} payline={paylineIndex} " +
                $"symbolId={bonusSymbolId} positions=[{string.Join(",", positions)}] " +
                "classification=visual-config-pattern explicitBackendTrigger=unparsed.");
        }

        return matchesInStage;
    }

    private bool IsConfiguredRomanBonusMatrix(List<List<int>> matrix)
    {
        if (matrix == null || gameConfig == null || matrix.Count != gameConfig.reelCount)
            return false;

        for (int reelIndex = 0; reelIndex < matrix.Count; reelIndex++)
        {
            if (matrix[reelIndex] == null || matrix[reelIndex].Count != gameConfig.rowCount)
                return false;
        }

        return true;
    }

    private void ApplyFreeGamesState(SpinResult result)
    {
        ServerFreeSpinsState romanState = result.freeSpins;
        ServerFreeGamesState state = result.freeGames;

        if (romanState != null)
        {
            if (result.freeSpinData?.isTriggered == true && result.freeSpinData.spinsAwarded > 0)
            {
                // payload.freeSpins.awarded is an explicit backend retrigger
                // increment while a feature session is already active.
                totalFreeSpinsAwarded += result.freeSpinData.spinsAwarded;
            }

            if (romanState.totalFreeSpinsWin.HasValue)
            {
                totalFreeSpinWin = System.Math.Max(0, romanState.totalFreeSpinsWin.Value);
            }
            else
            {
                totalFreeSpinWin += result.winAmount;
            }

            if (romanState.remaining.HasValue)
            {
                freeSpinsRemaining = Mathf.Max(0, romanState.remaining.Value);
            }

            freeSpinsUsed = romanState.played.HasValue
                ? Mathf.Max(0, romanState.played.Value)
                : Mathf.Max(0, totalFreeSpinsAwarded - freeSpinsRemaining);
        }
        else if (state != null)
        {
            int previousTotal = totalFreeSpinsAwarded;
            totalFreeSpinsAwarded = Mathf.Max(0, state.totalSpins);

            if (state.retriggered && result.freeSpinData != null)
            {
                result.freeSpinData.spinsAwarded =
                    Mathf.Max(0, totalFreeSpinsAwarded - previousTotal);
            }

            totalFreeSpinWin = System.Math.Max(0, state.featureWin ?? state.totalWinCash
                ?? (totalFreeSpinWin + result.winAmount));
        }
        else
        {
            if (result.freeSpinData?.isTriggered == true)
            {
                totalFreeSpinsAwarded += Mathf.Max(0, result.freeSpinData.spinsAwarded);
            }

            totalFreeSpinWin += result.winAmount;
        }

        if (romanState == null)
        {
            freeSpinsRemaining = result.serverSpinsRemaining;
            freeSpinsUsed = Mathf.Max(0, totalFreeSpinsAwarded - freeSpinsRemaining);
        }

        bool isRetrigger = result.freeSpinData?.isTriggered == true
            && result.freeSpinData.spinsAwarded > 0;

        // Roman payload.freeSpins supplies the authoritative remaining count on
        // every response, including an explicit retrigger. Legacy presentation
        // retains its previous announcement behavior.
        if (!isRetrigger || romanState != null)
        {
            uiManager.UpdateFreeSpinCount(freeSpinsUsed, totalFreeSpinsAwarded);
        }
    }

    private void ProcessSpinResult()
    {
        playerData = lastResult.playerData;

        uiManager.OnSpinCompleted(lastResult);

        bool isFreeSpinRetrigger =
            isInFreeSpins &&
            lastResult.freeSpinData != null &&
            lastResult.freeSpinData.isTriggered &&
            lastResult.freeSpinData.spinsAwarded > 0;
        int retriggeredSpins = isFreeSpinRetrigger
            ? lastResult.freeSpinData.spinsAwarded
            : 0;

        int serverSpinsRemaining = lastResult.serverSpinsRemaining;
        bool hasBackendRemaining = lastResult.freeSpins?.remaining.HasValue == true || lastResult.freeGames != null;
        if (isInFreeSpins && hasBackendRemaining && freeSpinsRemaining != serverSpinsRemaining)
        {
            freeSpinsRemaining = serverSpinsRemaining;
        }

        bool hasActiveServerSession =
            lastResult.isFreeSpinActive &&
            lastResult.serverSpinsRemaining > 0;
        bool hasFreeSpinTrigger = lastResult.freeSpinData?.isTriggered == true;

        if (!isInFreeSpins && (hasActiveServerSession || hasFreeSpinTrigger))
        {
            StartFreeSpins(lastResult.freeSpinData?.spinsAwarded ?? lastResult.serverSpinsRemaining);
            lastResult = null;
            return;
        }

        if (isFreeSpinRetrigger)
        {
            // The server has already included the newly awarded games in the
            // remaining count. Pause here so Start can be shown again without
            // resetting the accumulated feature win or session state.
            waitingForFreeSpinStart = true;
            currentState = GameState.Idle;
            lastResult = null;
            uiManager.OnFreeSpinsRetriggered(retriggeredSpins);
            return;
        }

        lastResult = null;

        if (isAutoPlaying && !isInFreeSpins)
        {
            if (autoPlayTotalRounds != -1)
            {
                autoPlayRemainingRounds--;
            }

            uiManager.UpdateAutoPlayCount();

            if (autoPlayTotalRounds != -1 && autoPlayRemainingRounds <= 0)
            {
                currentState = GameState.Idle;
                StopAutoPlay();
            }
            else
            {
                // Before requesting the next spin, verify the player can still afford it.
                // If not, stop autoplay (restores all UI) then show the popup.
                double totalPay = GetTotalPay();
                if (playerData.balance < totalPay)
                {
                    currentState = GameState.Idle;
                    StopAutoPlay();
                    if (popupManager != null) popupManager.ShowInsufficientFundsError();
                }
                else
                {
                    currentState = GameState.Idle;
                    RequestSpin();
                }
            }
        }
        else if (isInFreeSpins)
        {
            if (hasBackendRemaining && freeSpinsRemaining <= 0)
            {
                EndFreeSpins(totalFreeSpinWin, freeSpinsUsed);
            }
            else
            {
                currentState = GameState.Idle;
                StartCoroutine(DelayBeforeNextFreeSpin());
            }
        }
        else
        {
            currentState = GameState.Idle;
        }
    }

    #endregion

    #region Spin Speed Control

    internal void SetSpinSpeed(SpinSpeed speed)
    {
        currentSpinSpeed = speed;
        slotView?.OnSpinSpeedChanged(speed);
    }

    #endregion



    #region Auto Play

    internal void StartAutoPlay(int rounds)
    {
        if (isBonusGameSessionActive || currentState != GameState.Idle || AreFreeSpinControlsLocked) return;
        if (!CanStartPaidSpin)
        {
            ReportUnsupportedConfiguration();
            return;
        }

        // Check balance BEFORE locking any UI — if insufficient, show popup and bail.
        double totalPay = GetTotalPay();
        if (playerData.balance < totalPay)
        {
            if (popupManager != null) popupManager.ShowInsufficientFundsError();
            return;
        }

        isAutoPlaying = true;
        autoPlayTotalRounds = rounds;
        autoPlayRemainingRounds = rounds;
        wasAutoPlayingBeforeFreeSpins = false;

        uiManager.OnAutoPlayStarted();
        RequestSpin();
    }

    internal void StopAutoPlay()
    {
        isAutoPlaying = false;
        autoPlayRemainingRounds = 0;
        wasAutoPlayingBeforeFreeSpins = false;

        uiManager.OnAutoPlayStopped();
    }

    internal bool ShouldResumeAutoPlay()
    {
        return wasAutoPlayingBeforeFreeSpins && (savedAutoPlayTotalRounds == -1 || savedAutoPlayRemainingRounds > 0);
    }

    internal void ResumeAutoPlay()
    {
        if (isBonusGameSessionActive || AreFreeSpinControlsLocked || !ShouldResumeAutoPlay()) return;

        int remaining = savedAutoPlayRemainingRounds;
        int total = savedAutoPlayTotalRounds;
        wasAutoPlayingBeforeFreeSpins = false;

        if (currentState != GameState.Idle) return;
        if (!CanStartPaidSpin)
        {
            ReportUnsupportedConfiguration();
            return;
        }

        double totalPay = GetTotalPay();
        if (playerData.balance < totalPay)
        {
            if (popupManager != null) popupManager.ShowInsufficientFundsError();
            return;
        }

        isAutoPlaying = true;
        autoPlayTotalRounds = total;
        autoPlayRemainingRounds = remaining;

        uiManager.OnAutoPlayStarted();
        RequestSpin();
    }

    #endregion

    #region Free Spins

    private void StartFreeSpins(int spins)
    {
        if (freeSpinEntryTransitionActive) return;
        freeSpinEntryTransitionActive = true;
        isFreeSpinPresentationPending = true;
        ServerFreeGamesState state = CurrentFreeGamesState;
        ServerFreeSpinsState romanState = CurrentFreeSpinsState;
        bool resumeExisting = romanState?.inFreeSpins == true ||
            (state?.active == true && !state.isCompleted);

        isInFreeSpins = true;
        freeSpinsRemaining = Mathf.Max(0, romanState?.remaining ?? state?.spinsRemaining ?? spins);
        totalFreeSpinsAwarded = Mathf.Max(0, romanState?.awarded ?? state?.totalSpins ?? spins);
        freeSpinsUsed = romanState?.played.HasValue == true
            ? Mathf.Max(0, romanState.played.Value)
            : Mathf.Max(0, totalFreeSpinsAwarded - freeSpinsRemaining);
        totalFreeSpinWin = System.Math.Max(0, romanState?.totalFreeSpinsWin
            ?? state?.featureWin ?? state?.totalWinCash ?? 0);
        waitingForFreeSpinStart = true;
        AudioManager.Instance?.PlayFreeSpinBg();

        int prevTotal = autoPlayTotalRounds;
        int prevRemaining = autoPlayRemainingRounds;

        if (isAutoPlaying)
        {
            StopAutoPlay();
            wasAutoPlayingBeforeFreeSpins = true;
            savedAutoPlayTotalRounds = prevTotal;
            savedAutoPlayRemainingRounds = (prevTotal != -1) ? (prevRemaining - 1) : -1;
        }

        double triggeringGameWin = System.Math.Max(0,
            CurrentFreeGamesState?.gameWin ?? lastResult?.FinalWinAmountForDisplay ?? 0);
        currentState = GameState.Idle;
        StartCoroutine(BeginFreeSpinsAfterTransition(freeSpinsRemaining, triggeringGameWin, resumeExisting));
    }

    private IEnumerator BeginFreeSpinsAfterTransition(int spins, double triggeringGameWin, bool resumeExisting)
    {
        if (uiManager != null) yield return uiManager.WaitForWinCountUp();
        if (!freeSpinEntryTransitionActive || !isInFreeSpins || !waitingForFreeSpinStart) yield break;
        if (uiManager == null)
        {
            Debug.LogWarning("[FreeSpinTransition] UIManager is missing; cannot present Free Spins.");
            freeSpinEntryTransitionActive = false;
            yield break;
        }
        uiManager.PlayFreeSpinTransition(() =>
        {
            if (this == null || !freeSpinEntryTransitionActive || !isInFreeSpins || !waitingForFreeSpinStart) return;
            freeSpinEntryTransitionActive = false;
            uiManager.OnFreeSpinsStarted(spins, triggeringGameWin, resumeExisting);
        });
    }

    private static string FormatNullable<T>(T? value) where T : struct
    {
        return value.HasValue ? value.Value.ToString() : "<missing>";
    }

    internal void StartFirstFreeSpin()
    {
        if (!isInFreeSpins || !waitingForFreeSpinStart || freeSpinEntryTransitionActive) return;

        waitingForFreeSpinStart = false;
        // The backend-confirmed award has completed its start presentation.
        // Clear the paid-spin Jewel collection before the first free-spin request.
        ResetPaidSpinJewels();

        StartCoroutine(DelayBeforeFirstFreeSpin());
    }

    internal void ContinueFreeSpinsAfterRetrigger()
    {
        if (!isInFreeSpins || !waitingForFreeSpinStart) return;

        waitingForFreeSpinStart = false;
        currentState = GameState.Idle;
        StartCoroutine(DelayBeforeFirstFreeSpin());
    }


    private IEnumerator DelayBeforeFirstFreeSpin()
    {
        yield return new WaitForSeconds(0.5f);
        RequestSpin();
    }

    private IEnumerator DelayBeforeNextFreeSpin()
    {
        yield return new WaitForSeconds(0.3f);

        // Preserve the free-game presentation lock between rounds.
        while (uiManager.IsSpecialWinActive)
        {
            yield return null;
        }

        RequestSpin();
    }

    private void EndFreeSpins(double totalRoundWin, int totalSpinsUsed)
    {
        isFreeSpinPresentationPending = true;
        isInFreeSpins = false;
        freeSpinsRemaining = 0;
        totalFreeSpinsAwarded = 0;
        AudioManager.Instance?.PlayMainBg();

        currentState = GameState.Idle;
        uiManager.OnFreeSpinsEnded(totalRoundWin, totalSpinsUsed);
    }

    internal void CompleteFreeSpinPresentation()
    {
        isFreeSpinPresentationPending = false;
    }

    #endregion

    #region Connection Events

    internal void OnDisconnected()
    {
        if (spinCoroutine != null)
        {
            StopCoroutine(spinCoroutine);
            spinCoroutine = null;
        }

        wasAutoPlayingBeforeFreeSpins = false;
        if (isAutoPlaying)
        {
            StopAutoPlay();
        }

        currentState = GameState.Idle;
        // Note: The disconnection popup is shown by SocketIOManager.OnSocketDisconnected()
        // to avoid duplicates. GameManager only cleans up state here.
    }

    internal void ExitGame()
    {
        socketManager.CloseSocket();

    }

    #endregion

    #region Helper Methods

    internal double GetTotalPay()
    {
        return HasValidBetConfiguration ? currentBetAmount : 0d;
    }

    internal bool CanAffordBet()
    {
        double totalPay = GetTotalPay();
        return playerData.balance >= totalPay;
    }

    internal bool IsSpinning()
    {
        return currentState == GameState.Spinning || currentState == GameState.Stopping;
    }

    /// <summary>
    /// Returns true if at least one scatter symbol appears anywhere in the result matrix.
    /// Uses the server-configured scatterSymbolId (default 12) as the reference ID.
    /// </summary>
    private bool ResultMatrixHasScatter(List<List<int>> matrix)
    {
        if (matrix == null) return false;

        int scatterId = gameConfig != null ? gameConfig.scatterSymbolId : 1;

        foreach (var col in matrix)
        {
            if (col == null) continue;
            foreach (int sym in col)
            {
                if (sym == scatterId) return true;
            }
        }

        return false;
    }

    #endregion
}
