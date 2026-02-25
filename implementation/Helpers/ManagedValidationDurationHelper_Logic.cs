// Step 6 — Plan Section 5: ManagedValidationDurationHelper: policy-first, then config.
// Reference logic to REPLACE the CompliantValue block in:
// src/dev/Services/Express/Server.Common/Helpers/ManagedValidationDurationHelper.cs
//
// REMOVE: reading mvRule.Properties[SDPRuleProperties.CompliantValue], the string split/parse loop,
//         and any population of mvDurationMap from CompliantValue.
// ADD: call GetExpectedMVDurationMinutesFromPolicy() and use its return value; fallback to config if it returns null or <= 0.

using System.Text.Json;
using Microsoft.Azure.Deployment.Express.Server.Common.Policies.SDP;

// --- Replace the CompliantValue block with: ---

double? policyMinutes = GetExpectedMVDurationMinutesFromPolicy(mvRule, isRingOrchestration, isRegionsInRingOrchestration, rolloutType);
if (policyMinutes.HasValue && policyMinutes.Value > 0)
{
    extendedMVDuration = policyMinutes.Value;
}
else
{
    // Config fallback: 24h Normal, 6h Emergency
    extendedMVDuration = string.Equals(rolloutType, RegionAgnosticRolloutType.Emergency, StringComparison.OrdinalIgnoreCase)
        ? 6 * 60.0
        : 24 * 60.0;
}

// --- Add this method to your helper class (or a shared util): ---

/// <summary>
/// Read ManagedValidationDurations from the rule, pick slot by orchestration + rollout type, parse ISO 8601 to minutes.
/// Returns null if policy/property missing or invalid (caller should fall back to config).
/// </summary>
private static double? GetExpectedMVDurationMinutesFromPolicy(
    SDPRule mvRule,
    bool isRingOrchestration,
    bool isRegionsInRingOrchestration,
    string rolloutType)
{
    if (mvRule?.Properties == null ||
        !mvRule.Properties.TryGetValue(SDPRuleProperties.ManagedValidationDurations, out object? raw) ||
        raw == null)
        return null;

    ManagedValidationDurations? mvDurations = null;
    try
    {
        string json = raw is JsonElement je ? je.GetRawText() : raw as string;
        if (!string.IsNullOrEmpty(json))
            mvDurations = JsonSerializer.Deserialize<ManagedValidationDurations>(json);
    }
    catch
    {
        return null;
    }

    if (mvDurations == null) return null;

    OrchestrationDurations? orchestration = isRingOrchestration ? mvDurations.Rings
        : isRegionsInRingOrchestration ? mvDurations.RegionsInRing
        : mvDurations.Regions;
    if (orchestration == null) return null;

    bool isEmergency = string.Equals(rolloutType, RegionAgnosticRolloutType.Emergency, StringComparison.OrdinalIgnoreCase);
    string? iso8601 = isEmergency ? orchestration.Emergency : orchestration.Normal;
    if (string.IsNullOrEmpty(iso8601)) return null;

    double minutes = ParseIso8601DurationToMinutes(iso8601);
    return minutes > 0 ? minutes : null;
}

/// <summary>Parse ISO 8601 duration (e.g. PT24H, PT6H, PT30M) to total minutes.</summary>
private static double ParseIso8601DurationToMinutes(string iso8601)
{
    if (string.IsNullOrWhiteSpace(iso8601) || !iso8601.StartsWith("PT", StringComparison.OrdinalIgnoreCase))
        return 0;
    double total = 0;
    string s = iso8601.Substring(2);
    int i = 0;
    while (i < s.Length)
    {
        int start = i;
        while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
        if (i == start) break;
        if (!double.TryParse(s.Substring(start, i - start), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double value))
            break;
        if (i >= s.Length) break;
        char u = char.ToUpperInvariant(s[i++]);
        if (u == 'H') total += value * 60;
        else if (u == 'M') total += value;
        else if (u == 'S') total += value / 60.0;
    }
    return total;
}
