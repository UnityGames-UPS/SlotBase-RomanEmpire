using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

#region Server Communication Models

[Serializable]
public class InitData
{
    public string id = "initData";
    public ServerGameData gameData;
    public ServerFeatures features;
    public ServerUIData uiData;
    public ServerPlayer player;
    public JackpotData jackpotData;
}

[Serializable]
public class JackpotData
{
    public JackpotValues values;//jackpotfeature

}

[Serializable]
public class JackpotValues
{
    public string miniJackpot;
    public string minorJackpot;
    public string majorJackpot;
    public string grandJackpot;
}

[Serializable]
public class JackpotSyncData
{
    public string gameId;
    public JackpotValues values;
}

[Serializable]
public class ServerGameData
{
    public List<List<int>> lines;
    public List<double> bets;
    public int totalLines;
    public ServerMatrixDimensions matrix;
}

[Serializable]
public class ServerMatrixDimensions
{
    public int x;
    public int y;
}

[Serializable]
public class ServerFeatures
{
    public USpinFeature uSpin;
    public MoneyBagFeature moneyBag;
    public FreeGamesFeature freeGames;
    // Roman Empire Bonus Game configuration. All members are nullable where
    // omission must remain distinguishable from an explicit backend value.
    public ServerBonusGameFeature bonusGame;
    public List<ServerComboTier> comboTiers;
    public int betMultiplier;
    public int maxWinMultiplier;
    public int minWinMultiplier;
}

[Serializable]
public class ServerBonusGameFeature
{
    public bool? enabled;
    public int? requiredCount;
    public List<int> triggerReels;
    public int? optionsCount;
    // The current live init payload may omit this. Do not infer it from the
    // Roman client sprite mapping; a trigger is authoritative only when the
    // backend supplies this ID.
    public int? symbolId;
}

[Serializable]
public class ServerComboTier
{
    public int combo;
    public int freeSpins;
}

[Serializable]
public class USpinFeature
{
    public bool enabled;
    public int minTrigger;
    public int symbolId;
    public List<USpinSegment> segments;
}

[Serializable]
public class USpinSegment
{
    public int sliceIndex;
    public string type;
    public double multiplier;
    public int freeGames;
}

[Serializable]
public class MoneyBagFeature
{
    public bool enabled;
    public int minTrigger;
    public int symbolId;
    public int bagCount;
}

[Serializable]
public class FreeGamesFeature
{
    public bool enabled;
    public bool retrigger;
    public double multiplier = 1;
    public int spinsCount;
    public int maxFreeSpins;
    public int triggerCount;
    public int extraWildCount;
    public int wildStackHeight;
    public int retriggerSpinsCount;
}

[Serializable]
public class ExtraSpinsData
{
    [JsonProperty("2")] public int _2; // Keep for safety/compatibility with UI
    [JsonProperty("3")] public int _3;
    [JsonProperty("4")] public int _4;
    [JsonProperty("5")] public int _5;
}

[Serializable]
public class ServerUIData
{
    public PaylineData paylines;
}

[Serializable]
public class PaylineData
{
    public List<ServerSymbolInfo> symbols;
}

[Serializable]
public class ServerSymbolInfo
{
    public int id;
    public string name;
    public List<double> multiplier;
    public string description;
}


[Serializable]
public class ServerPlayer
{
    public double balance;
}

// ============================================================================
// FIXED: Server Response Models - Must match actual server JSON structure
// ============================================================================

[Serializable]
public class ServerSpinResponse
{
    public string id = "ResultData";
    public bool success;
    public List<List<string>> matrix; // Root level matrix sent by server
    public ServerPlayerBalance player;
    public ServerPayload payload;
}

[Serializable]
public class ServerPlayerBalance
{
    public double? balance; // Nullable because server sends null
}

[Serializable]
public class ServerPayload
{
    public double? betAmountPerLine;
    public double? totalBetAmount;
    // Nullable so an omitted backend field remains distinguishable from a
    // legitimate zero-win response.
    public double? winAmount;
    public List<ServerLineWin> lineWins;
    // Roman Empire cascade data. The server owns all outcomes, including the
    // order of cascade steps and their individual payouts.
    public int combosCount;
    public List<ServerCascade> cascades;
    public double? grandTotalWin;
    [JsonProperty("scatterWinAmount")]
    public double scatterWin;
    public double? outBalance;
    public int activeLines;
    public int freeSpinsRemaining;
    public bool isFreeSpinActive;
    [JsonProperty("isFreeSpinTriggered")]
    public bool? isFreeSpinsTriggered;
    public int? freeSpinsAwarded;
    // Roman Empire's current SPIN contract. Its nullable values distinguish
    // an omitted state from an explicit false or zero supplied by the server.
    public ServerFreeSpinsState freeSpins;
    public ServerFreeGamesState freeGames;
    // Roman Empire Bonus Game session state. Nullable values preserve the
    // distinction between an omitted Bonus object and explicit false/zero
    // values supplied by the backend.
    public ServerBonusGameState bonusGame;
    public double globalMultiplier = 1;
}

[Serializable]
public class ServerBonusGameState
{
    public bool? triggered;
    public bool? inBonus;
    public int? livesRemaining;
    public double? winTotal;
    public ServerBonusLastPick lastPick;
}

[Serializable]
public class ServerBonusLastPick
{
    public int? selectedIndex;
    public double? prize;
    public bool? isGameOver;
}

[Serializable]
public class ServerFreeSpinsState
{
    public bool? triggered;
    public int? awarded;
    public int? played;
    public int? remaining;
    public bool? inFreeSpins;
    public double? totalFreeSpinsWin;
}

[Serializable]
public class ServerCascade
{
    public int comboIndex;
    // Server format: [row][column], three rows by five reel columns.
    public List<List<string>> matrix;
    public List<ServerCascadeLineWin> lineWins;
    public double? winAmount;
    public List<ServerGridPosition> removedPositions;
    public List<ServerNewSymbol> newSymbolsFilled;
}

[Serializable]
public class ServerCascadeLineWin
{
    public int lineIndex;
    public int symbolId;
    public string symbolName;
    public int matchLength;
    public List<ServerGridPosition> matchedPositions;
    public List<int> symbolIds;
    public double basePayout;
    public double winInCredits;
    public double winInCash;
    public double lineMultiplier;
}

[Serializable]
public class ServerGridPosition
{
    public int row;
    public int col;
}

[Serializable]
public class ServerNewSymbol
{
    public int row;
    public int col;
    public int symbolId;
}

[Serializable]
public class ServerFreeGamesState
{
    public bool triggered;
    public bool retriggered;
    public bool active;
    public bool isCompleted;
    public int spinsRemaining;
    public int totalSpins;
    public double? totalWinCash;
    public double? gameWin;
    public double? featureWin;
    public double? totalWin;
    public double multiplier = 1;
}

[Serializable]
public class ServerLineWin
{
    public int lineIndex;
    public List<ServerLineWinPosition> positions;
    public string symbolId;
    public string symbolName;
    public double payout;
    public int matchCount;
}

[Serializable]
public class ServerLineWinPosition
{
    // Server format: [row, column]
    public List<int> position;
}

[Serializable]
public class ServerUSpinResult
{
    public bool triggered;
    public ServerUSpinResultDetail result;
}

[Serializable]
public class ServerUSpinResultDetail
{
    public int sliceIndex;
    public string type;
    public double multiplierAwarded;
    public int freeGamesAwarded;
    public double winInCash;
}

[Serializable]
public class ServerMoneyBagResult
{
    public bool triggered;
    public ServerMoneyBagResultDetail result;
}

[Serializable]
public class ServerMoneyBagResultDetail
{
    public int pickedIndex;
    public List<int> revealed;
    public int creditsAwarded;
    public double winInCash;
}

[Serializable]
public class ServerFreeGamesResult
{
    public bool triggered;
    public int totalAwarded;
    public int played;
    public double totalFreeGamesWin;
}

// ============================================================================
// Client-Side Spin Request
// ============================================================================

[Serializable]
public class SpinRequest
{
    public string type = "SPIN";
    public SpinPayload payload;
}

[Serializable]
public class SpinPayload
{
    public int betIndex;
    public bool isFreeSpin;
}

[Serializable]
public class JackpotOpenRequest
{
    public string type = "JACKPOT_OPEN";
    public JackpotOpenPayload payload = new JackpotOpenPayload();
}

[Serializable]
public class JackpotOpenPayload
{
  public string tier;
}


#endregion

#region Game Configuration (Client Side Converted)

[Serializable]
public class GameConfig
{
    public int reelCount = 5;
    public int rowCount = 3;
    public int symbolCount = 12;
    public int paylineCount;
    public List<List<int>> paylines;
    public bool hasValidPaylineConfiguration;
    public string paylineConfigurationError;
    public List<double> availableBets = new List<double>();
    public bool hasValidBetConfiguration;
    public string betConfigurationError;
    public bool hasSupportedMatrixConfiguration = true;
    public string matrixConfigurationError;
    public List<SymbolInfo> symbols;

    public int wildSymbolId = 0;
    public int scatterSymbolId = 1;
    public int initialFreeSpins = 8;
    public FreeGamesFeature freeGames;
    public ServerBonusGameFeature bonusGame;
    public List<ComboTier> comboTiers = new List<ComboTier>();

    public int MinimumComboThreshold
    {
        get
        {
            int minimum = 0;
            if (comboTiers == null) return minimum;

            foreach (ComboTier tier in comboTiers)
            {
                if (tier == null || tier.combo <= 0) continue;
                if (minimum == 0 || tier.combo < minimum) minimum = tier.combo;
            }

            return minimum;
        }
    }

    public int MaximumComboThreshold
    {
        get
        {
            int maximum = 0;
            if (comboTiers == null) return maximum;

            foreach (ComboTier tier in comboTiers)
            {
                if (tier != null && tier.combo > maximum) maximum = tier.combo;
            }

            return maximum;
        }
    }

    public bool TryGetFreeSpinsForCombo(int combo, out int freeSpins)
    {
        freeSpins = 0;
        if (comboTiers == null) return false;

        foreach (ComboTier tier in comboTiers)
        {
            if (tier != null && tier.combo == combo)
            {
                freeSpins = tier.freeSpins;
                return true;
            }
        }

        return false;
    }
}

[Serializable]
public class ComboTier
{
    public int combo;
    public int freeSpins;
}

[Serializable]
public class SymbolInfo
{
    public int id;
    public string name;
    public string description;
    public List<double> multipliers;
    public bool isWild;
    public bool isScatter;
    public int minMatch;
}

#endregion

#region Player & Game State (Client Side)

[Serializable]
public class PlayerData
{
    public double balance;
    public int currentBetIndex;
}

[Serializable]
public class SpinResult
{
    public List<List<int>> resultMatrix;  // Client uses int matrix
    public double? betAmountPerLine;
    public double? totalBetAmount;
    public bool balanceIsAuthoritative;
    // winAmount is retained for legacy consumers that expect a non-null
    // per-spin value. backendWinAmount preserves whether the field existed.
    public double winAmount;
    public double? backendWinAmount;
    public List<WinLine> winLines;
    // Cascade data is retained for a later presentation phase. Matrices use
    // the same [reel column][visible row] convention as resultMatrix.
    public int combosCount;
    public List<CascadeStep> cascades = new List<CascadeStep>();
    // Roman response samples provide this as the completed cascade-chain total.
    // It is preferred for the regular WIN display only when the field exists.
    public double? grandTotalWin;
    public double FinalWinAmountForDisplay => grandTotalWin ?? winAmount;
    public bool HasAuthoritativeFinalWin => grandTotalWin.HasValue;
    // False means one or more backend cascade entries failed validation and
    // were intentionally excluded from cascades. The base spin remains valid.
    public bool isCascadeDataValid = true;
    public PlayerData playerData;
    public FreeSpinData freeSpinData;
    public bool? rawIsFreeSpinTriggered;
    public int? rawFreeSpinsAwarded;
    public ScatterData scatterData;
    // Preferred Roman Empire feature-session state when payload.freeSpins is
    // present. freeGames remains available for legacy response compatibility.
    public ServerFreeSpinsState freeSpins;
    public ServerFreeGamesState freeGames;
    public ServerBonusGameState bonusGame;
    public int serverSpinsRemaining;
    public bool isFreeSpinActive;
    public int activeLines;
    public double scatterWin;
    public double globalMultiplier = 1;
}

[Serializable]
public class WinLine
{
    public int lineId;
    public int symbolId;
    public List<int> positions;  // Flat list: [row * 5 + col]
    public double winAmount;
}

[Serializable]
public class CascadeStep
{
    public int comboIndex;
    public List<List<int>> matrix;
    public List<CascadeLineWin> lineWins = new List<CascadeLineWin>();
    public double? winAmount;
    public List<GridPosition> removedPositions = new List<GridPosition>();
    public List<CascadeReplacement> newSymbolsFilled = new List<CascadeReplacement>();
}

[Serializable]
public class CascadeLineWin
{
    public int lineIndex;
    public int symbolId;
    public string symbolName;
    public int matchLength;
    public List<GridPosition> matchedPositions = new List<GridPosition>();
    public List<int> symbolIds = new List<int>();
    public double basePayout;
    public double winInCredits;
    public double winInCash;
    public double lineMultiplier;
}

[Serializable]
public class GridPosition
{
    public int row;
    public int col;
}

[Serializable]
public class CascadeReplacement
{
    public int row;
    public int col;
    public int symbolId;
}

[Serializable]
public class FreeSpinData
{
    public bool isTriggered;
    public int spinsAwarded;
    public int remainingSpins;
    public bool isBought;
}

[Serializable]
public class ScatterData
{
    public bool isTriggered;
    public int scatterCount;
    public double winAmount;
}

[Serializable]
public class OverlayScatterData
{
    public bool isTriggered;
    public int count;
    public int extraSpins;
    public List<List<int>> positions;
}

[Serializable]
public class USpinResultData
{
    public bool triggered;
    public int sliceIndex;
    public string type;
    public double multiplierAwarded;
    public int freeGamesAwarded;
    public double winInCash;
}

[Serializable]
public class MoneyBagResultData
{
    public bool triggered;
    public int pickedIndex;
    public List<int> revealed;
    public int creditsAwarded;
    public double winInCash;
}

#endregion

#region Platform Communication

[Serializable]
public class AuthData
{
    public string token;
    public string socketURL;
    public string nameSpace;
}

#endregion

#region Enums

public enum GameState
{
    Initializing,
    Idle,
    Spinning,
    Stopping,
    ShowingWin,
    FreeSpinMode
}

public enum SpinSpeed
{
    Normal,
    Turbo,
    QuickSpin
}

public enum WinPopupType
{
    RegularWin = 0,       // Normal credit win
    FreeSpinTrigger = 2,  // Free spins awarded by Scatter symbols
    MoneyBagCollect = 3,  // Money bag feature collect
    FreeSpinComplete = 4  // All free spins completed
}

#endregion

#region Helper Classes for Conversion

/// <summary>
/// Converts server data to client GameConfig
/// </summary>
public static class InitDataConverter
{
    private const int RomanReelCount = 5;
    private const int RomanVisibleRowCount = 3;
    private const int RomanSymbolCount = 9;
    private static bool comboTierConfigurationWarningLogged;

    internal static GameConfig ConvertToGameConfig(InitData serverData)
    {
        if (serverData?.gameData == null || serverData.uiData?.paylines?.symbols == null)
        {
            throw new ArgumentException("Initialization payload is missing gameData or uiData.paylines.symbols.");
        }

        bool hasValidBets = TryGetValidatedBackendBets(
            serverData.gameData.bets,
            out List<double> backendBets,
            out string betConfigurationError);
        bool hasSupportedMatrix = TryValidateRomanMatrixConfiguration(
            serverData.gameData.matrix,
            out string matrixConfigurationError);
        bool hasValidPaylines = TryGetValidatedBackendPaylines(
            serverData.gameData.lines,
            serverData.gameData.totalLines,
            serverData.gameData.matrix,
            out List<List<int>> backendPaylines,
            out string paylineConfigurationError);

        var config = new GameConfig
        {
            reelCount = 5,
            rowCount = RomanVisibleRowCount,
            symbolCount = serverData.uiData.paylines.symbols.Count,
            paylineCount = hasValidPaylines ? backendPaylines.Count : 0,
            paylines = backendPaylines,
            hasValidPaylineConfiguration = hasValidPaylines,
            paylineConfigurationError = paylineConfigurationError,
            availableBets = backendBets,
            hasValidBetConfiguration = hasValidBets,
            betConfigurationError = betConfigurationError,
            hasSupportedMatrixConfiguration = hasSupportedMatrix,
            matrixConfigurationError = matrixConfigurationError,
            symbols = new List<SymbolInfo>(),
            initialFreeSpins = serverData.features?.freeGames?.spinsCount ?? 8,
            freeGames = serverData.features?.freeGames,
            bonusGame = serverData.features?.bonusGame,
            comboTiers = ConvertComboTiers(serverData.features?.comboTiers)
        };

        foreach (var serverSymbol in serverData.uiData.paylines.symbols)
        {
            string symbolName = serverSymbol.name ?? string.Empty;
            bool isWild = symbolName.IndexOf("wild", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isScatter = symbolName.IndexOf("scatter", StringComparison.OrdinalIgnoreCase) >= 0;
            var reversedMultipliers = serverSymbol.multiplier != null
                ? serverSymbol.multiplier.AsEnumerable().Reverse().ToList()
                : new List<double>();

            var symbolInfo = new SymbolInfo
            {
                id = serverSymbol.id,
                name = symbolName,
                description = serverSymbol.description,
                multipliers = reversedMultipliers,
                isWild = isWild,
                isScatter = isScatter,
                minMatch = reversedMultipliers.Count > 0 ? 6 - reversedMultipliers.Count : 0
            };

            config.symbols.Add(symbolInfo);

            if (isWild) config.wildSymbolId = symbolInfo.id;
            if (isScatter) config.scatterSymbolId = symbolInfo.id;
        }

        return config;
    }

    private static bool TryGetValidatedBackendBets(
        List<double> serverBets,
        out List<double> validatedBets,
        out string error)
    {
        validatedBets = new List<double>();
        error = null;
        if (serverBets == null || serverBets.Count == 0)
        {
            error = "game:init gameData.bets is missing or empty.";
            return false;
        }

        for (int index = 0; index < serverBets.Count; index++)
        {
            double bet = serverBets[index];
            if (double.IsNaN(bet) || double.IsInfinity(bet) || bet <= 0d)
            {
                error = $"game:init gameData.bets[{index}] is not a positive finite amount.";
                validatedBets.Clear();
                return false;
            }

            // Preserve server order and therefore the backend bet-index mapping.
            validatedBets.Add(bet);
        }

        return true;
    }

    private static bool TryValidateRomanMatrixConfiguration(
        ServerMatrixDimensions serverMatrix,
        out string error)
    {
        error = null;
        if (serverMatrix == null)
        {
            error = "game:init gameData.matrix is missing; the required 5x3 layout cannot be verified.";
            return false;
        }

        if (serverMatrix.x != RomanReelCount || serverMatrix.y != RomanVisibleRowCount)
        {
            error = $"game:init matrix is {serverMatrix.x}x{serverMatrix.y}, but this client supports only " +
                $"{RomanReelCount}x{RomanVisibleRowCount}.";
            return false;
        }

        return true;
    }

    private static bool TryGetValidatedBackendPaylines(
        List<List<int>> serverPaylines,
        int declaredTotalLines,
        ServerMatrixDimensions serverMatrix,
        out List<List<int>> validatedPaylines,
        out string error)
    {
        validatedPaylines = new List<List<int>>();
        error = null;

        if (serverMatrix == null || serverMatrix.x <= 0 || serverMatrix.y <= 0)
        {
            error = "game:init gameData.matrix is required before paylines can be validated.";
            return false;
        }

        if (serverPaylines == null || serverPaylines.Count == 0)
        {
            error = "game:init gameData.lines is missing or empty.";
            return false;
        }

        if (declaredTotalLines <= 0 || declaredTotalLines != serverPaylines.Count)
        {
            error = $"game:init gameData.totalLines ({declaredTotalLines}) does not match " +
                $"the supplied gameData.lines count ({serverPaylines.Count}).";
            return false;
        }

        for (int lineIndex = 0; lineIndex < serverPaylines.Count; lineIndex++)
        {
            List<int> line = serverPaylines[lineIndex];
            if (line == null || line.Count != serverMatrix.x)
            {
                error = $"game:init gameData.lines[{lineIndex}] must contain exactly " +
                    $"{serverMatrix.x} row entries.";
                validatedPaylines.Clear();
                return false;
            }

            for (int column = 0; column < line.Count; column++)
            {
                int row = line[column];
                if (row < 0 || row >= serverMatrix.y)
                {
                    error = $"game:init gameData.lines[{lineIndex}][{column}] is row {row}; " +
                        $"valid rows are 0-{serverMatrix.y - 1}.";
                    validatedPaylines.Clear();
                    return false;
                }
            }

            // Copy rather than retaining a mutable server collection reference.
            validatedPaylines.Add(new List<int>(line));
        }

        return true;
    }

    private static List<ComboTier> ConvertComboTiers(List<ServerComboTier> serverTiers)
    {
        var convertedTiers = new List<ComboTier>();
        if (serverTiers == null || serverTiers.Count == 0)
        {
            LogComboTierConfigurationWarningOnce(
                "[ComboTiers] game:init contains no valid features.comboTiers configuration. " +
                "Jewel collection will continue without local milestone information.");
            return convertedTiers;
        }

        var seenCombos = new HashSet<int>();
        bool hasInvalidEntry = false;
        foreach (ServerComboTier serverTier in serverTiers)
        {
            if (serverTier == null || serverTier.combo <= 0 || serverTier.freeSpins <= 0)
            {
                hasInvalidEntry = true;
                continue;
            }

            if (!seenCombos.Add(serverTier.combo))
            {
                hasInvalidEntry = true;
                continue;
            }

            convertedTiers.Add(new ComboTier
            {
                combo = serverTier.combo,
                freeSpins = serverTier.freeSpins
            });
        }

        convertedTiers.Sort((left, right) => left.combo.CompareTo(right.combo));

        if (hasInvalidEntry)
        {
            LogComboTierConfigurationWarningOnce(
                "[ComboTiers] Ignored invalid or duplicate features.comboTiers entries from game:init.");
        }

        if (convertedTiers.Count == 0)
        {
            LogComboTierConfigurationWarningOnce(
                "[ComboTiers] game:init did not contain any usable features.comboTiers entries. " +
                "Jewel collection will continue without local milestone information.");
        }

        return convertedTiers;
    }

    private static void LogComboTierConfigurationWarningOnce(string message)
    {
        if (comboTierConfigurationWarningLogged) return;

        comboTierConfigurationWarningLogged = true;
        UnityEngine.Debug.LogWarning(message);
    }

    internal static PlayerData ConvertToPlayerData(ServerPlayer serverPlayer, int defaultBetIndex = 0)
    {
        return new PlayerData
        {
            balance = serverPlayer.balance,
            currentBetIndex = defaultBetIndex
        };
    }

    /// <summary>
    /// Converts server response to client SpinResult
    /// </summary>
    internal static SpinResult ConvertServerResponseToSpinResult(ServerSpinResponse serverResponse, double currentBalance, GameConfig gameConfig)
    {
        if (serverResponse?.payload == null)
        {
            throw new ArgumentException("Spin response is missing payload data.");
        }

        double? backendWinAmount = serverResponse.payload.winAmount;
        if (!serverResponse.payload.grandTotalWin.HasValue && backendWinAmount.HasValue)
        {
            UnityEngine.Debug.LogWarning(
                "[Win] Spin response omitted grandTotalWin; retaining the legacy winAmount display " +
                "until the backend contract defines the final-win fallback.");
        }
        bool balanceIsAuthoritative = serverResponse.player?.balance.HasValue == true ||
            serverResponse.payload.outBalance.HasValue;
        double newBalance = serverResponse.player?.balance
            ?? serverResponse.payload.outBalance
            ?? CalculateNewBalance(currentBalance, backendWinAmount ?? 0d);
        if (!balanceIsAuthoritative)
        {
            UnityEngine.Debug.LogWarning(
                "[Balance] Spin response omitted player.balance and payload.outBalance; using a local fallback.");
        }
        List<List<int>> resultMatrix = ConvertMatrix(serverResponse.matrix, gameConfig);
        List<WinLine> winLines = ConvertWinningLines(serverResponse.payload.lineWins, gameConfig);
        List<CascadeStep> cascades = ConvertCascades(
            serverResponse.payload.cascades,
            serverResponse.payload.combosCount,
            gameConfig,
            out bool isCascadeDataValid);
        UnityEngine.Debug.Log(
            $"[CascadeDebug] Converted cascade count: {cascades.Count}, " +
            $"isCascadeDataValid: {isCascadeDataValid}.");
        int scatterCount = CountSymbol(resultMatrix, gameConfig?.scatterSymbolId ?? 1);
        FreeSpinData freeSpinData = ConvertFreeSpinData(serverResponse.payload);
        bool isFreeSpinTriggered = freeSpinData != null && freeSpinData.isTriggered;

        // Roman Empire symbol ID 1 is Gladiator, not a scatter. Do not turn
        // inherited scatterWinAmount data into a synthetic WinLine, because
        // that would present Gladiator symbols as a false scatter win.

        var result = new SpinResult
        {
            resultMatrix = resultMatrix,
            betAmountPerLine = serverResponse.payload.betAmountPerLine,
            totalBetAmount = serverResponse.payload.totalBetAmount,
            balanceIsAuthoritative = balanceIsAuthoritative,
            winAmount = backendWinAmount ?? 0d,
            backendWinAmount = backendWinAmount,
            winLines = winLines,
            combosCount = serverResponse.payload.combosCount,
            cascades = cascades,
            grandTotalWin = serverResponse.payload.grandTotalWin,
            isCascadeDataValid = isCascadeDataValid,

            playerData = new PlayerData
            {
                balance = newBalance,
                currentBetIndex = 0
            },

            freeSpinData = freeSpinData,
            rawIsFreeSpinTriggered = serverResponse.payload.isFreeSpinsTriggered,
            rawFreeSpinsAwarded = serverResponse.payload.freeSpinsAwarded,

            scatterData = (serverResponse.payload.scatterWin > 0 || isFreeSpinTriggered)
                ? new ScatterData
                {
                    isTriggered = isFreeSpinTriggered,
                    scatterCount = scatterCount,
                    winAmount = serverResponse.payload.scatterWin
                }
                : null,

            freeSpins = serverResponse.payload.freeSpins,
            freeGames = serverResponse.payload.freeGames,
            bonusGame = serverResponse.payload.bonusGame,
            serverSpinsRemaining = serverResponse.payload.freeSpins?.remaining.HasValue == true
                ? Math.Max(0, serverResponse.payload.freeSpins.remaining.Value)
                : serverResponse.payload.freeGames?.isCompleted == true
                    ? 0
                    : Math.Max(0, serverResponse.payload.freeGames?.spinsRemaining
                        ?? serverResponse.payload.freeSpinsRemaining),
            isFreeSpinActive = serverResponse.payload.freeSpins?.inFreeSpins
                ?? (serverResponse.payload.freeGames != null
                    ? serverResponse.payload.freeGames.active && !serverResponse.payload.freeGames.isCompleted
                    : serverResponse.payload.isFreeSpinActive),
            activeLines = serverResponse.payload.activeLines,
            scatterWin = serverResponse.payload.scatterWin,
            globalMultiplier = serverResponse.payload.globalMultiplier > 0
                ? serverResponse.payload.globalMultiplier
                : 1
        };

        return result;
    }

    private static List<CascadeStep> ConvertCascades(
        List<ServerCascade> serverCascades,
        int combosCount,
        GameConfig gameConfig,
        out bool isCascadeDataValid)
    {
        isCascadeDataValid = true;
        var cascades = new List<CascadeStep>();

        if (serverCascades == null || serverCascades.Count == 0)
        {
            if (combosCount > 0)
            {
                UnityEngine.Debug.LogError(
                    $"[Cascade] Server reported combosCount {combosCount}, but supplied no cascade steps.");
                isCascadeDataValid = false;
            }

            return cascades;
        }

        for (int cascadeIndex = 0; cascadeIndex < serverCascades.Count; cascadeIndex++)
        {
            if (TryConvertCascade(serverCascades[cascadeIndex], cascadeIndex, gameConfig, out CascadeStep cascade))
            {
                // Preserve the backend-provided sequence; do not sort by comboIndex.
                cascades.Add(cascade);
            }
            else
            {
                isCascadeDataValid = false;
            }
        }

        return cascades;
    }

    private static bool TryConvertCascade(
        ServerCascade serverCascade,
        int cascadeListIndex,
        GameConfig gameConfig,
        out CascadeStep cascade)
    {
        cascade = null;
        string context = $"[Cascade {cascadeListIndex}]";

        if (serverCascade == null)
        {
            UnityEngine.Debug.LogError($"{context} Step is null.");
            return false;
        }

        if (!TryConvertRomanCascadeMatrix(serverCascade.matrix, context, out List<List<int>> matrix))
            return false;

        if (!TryConvertCascadeLineWins(serverCascade.lineWins, context, gameConfig, out List<CascadeLineWin> lineWins) ||
            !TryConvertPositions(serverCascade.removedPositions, context, "removedPositions", out List<GridPosition> removedPositions) ||
            !TryConvertReplacements(serverCascade.newSymbolsFilled, context, out List<CascadeReplacement> newSymbolsFilled))
            return false;

        cascade = new CascadeStep
        {
            comboIndex = serverCascade.comboIndex,
            matrix = matrix,
            lineWins = lineWins,
            winAmount = serverCascade.winAmount,
            removedPositions = removedPositions,
            newSymbolsFilled = newSymbolsFilled
        };
        return true;
    }

    private static bool TryConvertRomanCascadeMatrix(
        List<List<string>> serverMatrix,
        string context,
        out List<List<int>> matrix)
    {
        matrix = null;
        if (serverMatrix == null || serverMatrix.Count != RomanVisibleRowCount)
        {
            UnityEngine.Debug.LogError(
                $"{context} matrix must be {RomanVisibleRowCount}x{RomanReelCount} [row][column]; " +
                $"received {serverMatrix?.Count ?? 0} rows.");
            return false;
        }

        for (int row = 0; row < RomanVisibleRowCount; row++)
        {
            if (serverMatrix[row] == null || serverMatrix[row].Count != RomanReelCount)
            {
                UnityEngine.Debug.LogError(
                    $"{context} matrix row {row} must contain {RomanReelCount} symbols; " +
                    $"received {serverMatrix[row]?.Count ?? 0}.");
                return false;
            }
        }

        matrix = new List<List<int>>(RomanReelCount);
        for (int column = 0; column < RomanReelCount; column++)
        {
            var reel = new List<int>(RomanVisibleRowCount);
            for (int row = 0; row < RomanVisibleRowCount; row++)
            {
                string rawSymbolId = serverMatrix[row][column];
                if (!int.TryParse(rawSymbolId, out int symbolId) || !IsRomanSymbolId(symbolId))
                {
                    UnityEngine.Debug.LogError(
                        $"{context} matrix symbol at row {row}, col {column} is '{rawSymbolId}', " +
                        $"but Roman Empire IDs must be 0-{RomanSymbolCount - 1}.");
                    matrix = null;
                    return false;
                }

                reel.Add(symbolId);
            }
            matrix.Add(reel);
        }

        return true;
    }

    private static bool TryConvertCascadeLineWins(
        List<ServerCascadeLineWin> serverLineWins,
        string context,
        GameConfig gameConfig,
        out List<CascadeLineWin> lineWins)
    {
        lineWins = new List<CascadeLineWin>();
        if (serverLineWins == null) return true;

        for (int index = 0; index < serverLineWins.Count; index++)
        {
            ServerCascadeLineWin serverLineWin = serverLineWins[index];
            string lineContext = $"{context} lineWins[{index}]";
            if (serverLineWin == null || !IsRomanSymbolId(serverLineWin.symbolId))
            {
                UnityEngine.Debug.LogWarning(
                    $"{lineContext} was skipped because it has an invalid symbolId. " +
                    $"Roman Empire IDs must be 0-{RomanSymbolCount - 1}.");
                continue;
            }

            if (!IsConfiguredPaylineIndex(serverLineWin.lineIndex, gameConfig))
            {
                UnityEngine.Debug.LogWarning(
                    $"{lineContext} was skipped because lineIndex {serverLineWin.lineIndex} is outside " +
                    "the configured backend payline range.");
                continue;
            }

            if (serverLineWin.matchedPositions == null)
            {
                UnityEngine.Debug.LogWarning($"{lineContext} was skipped because matchedPositions is missing.");
                continue;
            }

            if (!TryConvertPositions(serverLineWin.matchedPositions, lineContext, "matchedPositions", out List<GridPosition> matchedPositions))
            {
                UnityEngine.Debug.LogWarning($"{lineContext} was skipped because matchedPositions is invalid.");
                continue;
            }

            var symbolIds = new List<int>();
            if (serverLineWin.symbolIds != null)
            {
                for (int symbolIndex = 0; symbolIndex < serverLineWin.symbolIds.Count; symbolIndex++)
                {
                    int symbolId = serverLineWin.symbolIds[symbolIndex];
                    if (!IsRomanSymbolId(symbolId))
                    {
                        UnityEngine.Debug.LogWarning(
                            $"{lineContext} was skipped because symbolIds[{symbolIndex}] is {symbolId}; " +
                            $"Roman Empire IDs must be 0-{RomanSymbolCount - 1}.");
                        symbolIds.Clear();
                        break;
                    }
                    symbolIds.Add(symbolId);
                }
            }

            if (serverLineWin.symbolIds != null && symbolIds.Count != serverLineWin.symbolIds.Count)
                continue;

            lineWins.Add(new CascadeLineWin
            {
                lineIndex = serverLineWin.lineIndex,
                symbolId = serverLineWin.symbolId,
                symbolName = serverLineWin.symbolName,
                matchLength = serverLineWin.matchLength,
                matchedPositions = matchedPositions,
                symbolIds = symbolIds,
                basePayout = serverLineWin.basePayout,
                winInCredits = serverLineWin.winInCredits,
                winInCash = serverLineWin.winInCash,
                lineMultiplier = serverLineWin.lineMultiplier
            });
        }

        return true;
    }

    private static bool TryConvertPositions(
        List<ServerGridPosition> serverPositions,
        string context,
        string fieldName,
        out List<GridPosition> positions)
    {
        positions = new List<GridPosition>();
        if (serverPositions == null) return true;

        for (int index = 0; index < serverPositions.Count; index++)
        {
            ServerGridPosition position = serverPositions[index];
            if (position == null || !IsRomanPosition(position.row, position.col))
            {
                UnityEngine.Debug.LogError(
                    $"{context} {fieldName}[{index}] must be row 0-{RomanVisibleRowCount - 1}, " +
                    $"col 0-{RomanReelCount - 1}.");
                return false;
            }

            positions.Add(new GridPosition { row = position.row, col = position.col });
        }

        return true;
    }

    private static bool TryConvertReplacements(
        List<ServerNewSymbol> serverReplacements,
        string context,
        out List<CascadeReplacement> replacements)
    {
        replacements = new List<CascadeReplacement>();
        if (serverReplacements == null) return true;

        for (int index = 0; index < serverReplacements.Count; index++)
        {
            ServerNewSymbol replacement = serverReplacements[index];
            if (replacement == null || !IsRomanPosition(replacement.row, replacement.col) ||
                !IsRomanSymbolId(replacement.symbolId))
            {
                UnityEngine.Debug.LogError(
                    $"{context} newSymbolsFilled[{index}] must contain row 0-{RomanVisibleRowCount - 1}, " +
                    $"col 0-{RomanReelCount - 1}, and symbolId 0-{RomanSymbolCount - 1}.");
                return false;
            }

            replacements.Add(new CascadeReplacement
            {
                row = replacement.row,
                col = replacement.col,
                symbolId = replacement.symbolId
            });
        }

        return true;
    }

    private static bool IsRomanPosition(int row, int col)
    {
        return row >= 0 && row < RomanVisibleRowCount && col >= 0 && col < RomanReelCount;
    }

    private static bool IsRomanSymbolId(int symbolId)
    {
        return symbolId >= 0 && symbolId < RomanSymbolCount;
    }

    private static FreeSpinData ConvertFreeSpinData(ServerPayload payload)
    {
        ServerFreeSpinsState romanState = payload.freeSpins;
        if (romanState != null)
        {
            // A Roman award must be explicit. Do not promote comboCount or a
            // session-active flag into a locally inferred Free Spins trigger.
            if (romanState.triggered == true && romanState.awarded.GetValueOrDefault() > 0)
            {
                return new FreeSpinData
                {
                    isTriggered = true,
                    spinsAwarded = romanState.awarded.Value,
                    remainingSpins = Math.Max(0, romanState.remaining ?? 0),
                    isBought = false
                };
            }

            if (romanState.triggered == true)
            {
                UnityEngine.Debug.LogWarning(
                    "[FreeSpins] payload.freeSpins.triggered was true, but awarded was missing or not positive. " +
                    "The client will not start a Free Spins session without an explicit backend award.");
            }
        }

        ServerFreeGamesState state = payload.freeGames;
        bool rootTriggered = payload.isFreeSpinsTriggered == true;
        bool triggered = state != null
            ? state.triggered || state.retriggered || rootTriggered
            : rootTriggered;

        if (!triggered) return null;

        return new FreeSpinData
        {
            isTriggered = true,
            // Retrigger awards are the change in totalSpins, resolved against
            // the previous session total by GameManager.
            spinsAwarded = state == null
                ? Math.Max(0, payload.freeSpinsAwarded ?? 0)
                : state.retriggered
                    ? 0
                    : Math.Max(0, state.totalSpins > 0
                        ? state.totalSpins
                        : payload.freeSpinsAwarded ?? 0),
            remainingSpins = Math.Max(0, state?.spinsRemaining ?? payload.freeSpinsRemaining),
            isBought = false
        };
    }

    private static List<List<int>> ConvertMatrix(List<List<string>> serverMatrix, GameConfig gameConfig)
    {
        int rowCount = gameConfig != null ? gameConfig.rowCount : 3;

        if (serverMatrix == null || serverMatrix.Count == 0)
        {
            UnityEngine.Debug.LogError("Invalid server matrix: matrix is null or empty");
            return GenerateDefaultMatrix(rowCount);
        }

        int totalRows = serverMatrix.Count;
        int totalCols = serverMatrix[0]?.Count ?? 0;

        var matrix = new List<List<int>>();

        for (int col = 0; col < totalCols; col++)
        {
            var column = new List<int>();
            for (int row = 0; row < totalRows; row++)
            {
                if (serverMatrix[row] == null || col >= serverMatrix[row].Count)
                {
                    UnityEngine.Debug.LogError($"Invalid server data at row {row}, col {col}");
                    column.Add(0);
                    continue;
                }

                string symbolStr = serverMatrix[row][col];
                if (!int.TryParse(symbolStr, out int symbolId))
                {
                    UnityEngine.Debug.LogError($"Failed to parse symbol: {symbolStr}");
                    column.Add(0);
                    continue;
                }

                column.Add(symbolId);
            }
            matrix.Add(column);
        }

        return matrix;
    }

    private static List<List<int>> GenerateDefaultMatrix(int rowCount)
    {
        var matrix = new List<List<int>>();
        for (int col = 0; col < 5; col++)
        {
            var column = new List<int>();
            for (int row = 0; row < rowCount; row++)
            {
                column.Add(0);
            }
            matrix.Add(column);
        }
        return matrix;
    }

    private static List<WinLine> ConvertWinningLines(List<ServerLineWin> serverLineWins, GameConfig gameConfig)
    {
        var winLines = new List<WinLine>();
        if (serverLineWins == null) return winLines;

        int reelCount = gameConfig?.reelCount ?? RomanReelCount;
        int rowCount = gameConfig?.rowCount ?? RomanVisibleRowCount;
        for (int lineWinIndex = 0; lineWinIndex < serverLineWins.Count; lineWinIndex++)
        {
            ServerLineWin serverLineWin = serverLineWins[lineWinIndex];
            string context = $"[Spin lineWins[{lineWinIndex}]]";
            if (serverLineWin == null || !IsConfiguredPaylineIndex(serverLineWin.lineIndex, gameConfig))
            {
                UnityEngine.Debug.LogWarning(
                    $"{context} was skipped because its lineIndex is outside the configured backend payline range.");
                continue;
            }

            var flatPositions = new List<int>();
            bool positionsAreValid = true;
            if (serverLineWin.positions == null)
            {
                UnityEngine.Debug.LogWarning($"{context} was skipped because positions is missing.");
                continue;
            }

            for (int positionIndex = 0; positionIndex < serverLineWin.positions.Count; positionIndex++)
            {
                ServerLineWinPosition positionData = serverLineWin.positions[positionIndex];
                if (positionData?.position == null || positionData.position.Count != 2)
                {
                    UnityEngine.Debug.LogWarning($"{context} positions[{positionIndex}] must contain [row, col].");
                    positionsAreValid = false;
                    break;
                }

                int row = positionData.position[0];
                int column = positionData.position[1];
                if (row < 0 || row >= rowCount || column < 0 || column >= reelCount)
                {
                    UnityEngine.Debug.LogWarning(
                        $"{context} positions[{positionIndex}] is row {row}, col {column}; " +
                        $"outside the configured {reelCount}x{rowCount} matrix.");
                    positionsAreValid = false;
                    break;
                }
                flatPositions.Add(row * reelCount + column);
            }

            if (!positionsAreValid) continue;

            int.TryParse(serverLineWin.symbolId, out int symbolId);

            winLines.Add(new WinLine
            {
                lineId = serverLineWin.lineIndex,
                symbolId = symbolId,
                positions = flatPositions,
                winAmount = serverLineWin.payout
            });
        }

        return winLines;
    }

    private static bool IsConfiguredPaylineIndex(int lineIndex, GameConfig gameConfig)
    {
        return gameConfig != null &&
            gameConfig.hasValidPaylineConfiguration &&
            gameConfig.paylines != null &&
            lineIndex >= 0 &&
            lineIndex < gameConfig.paylines.Count;
    }

    private static int CountSymbol(List<List<int>> matrix, int symbolId)
    {
        if (matrix == null) return 0;
        return matrix.Sum(column => column?.Count(symbol => symbol == symbolId) ?? 0);
    }

    private static List<int> FindSymbolPositions(List<List<int>> matrix, int symbolId)
    {
        var positions = new List<int>();
        if (matrix == null) return positions;

        int reelCount = matrix.Count;
        for (int column = 0; column < matrix.Count; column++)
        {
            if (matrix[column] == null) continue;
            for (int row = 0; row < matrix[column].Count; row++)
            {
                if (matrix[column][row] == symbolId)
                {
                    positions.Add(row * reelCount + column);
                }
            }
        }

        return positions;
    }

    private static double CalculateNewBalance(double currentBalance, double winAmount)
    {
        // Paid spins are deducted optimistically when the spin starts. Free spins
        // have no deduction, so the same fallback is correct for both modes.
        return currentBalance + winAmount;
    }
}

#endregion
