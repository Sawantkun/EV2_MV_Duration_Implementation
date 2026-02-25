// Step 5 — Plan Section 4: ManagedValidationDurationRule: read from policy and evaluate.
// Reference logic for ManagedValidationDurationRule.EvaluateRule (or equivalent) in Azure-Express.
// File: locate ManagedValidationDurationRule.cs (e.g. under policies/sdp or Server.Common).

using System.Text.Json;
using Microsoft.Azure.Deployment.Express.Server.Common.Policies.SDP;

// --- Inside EvaluateRule (or the method that sets compliance for MV duration): ---

// 1. Obtain the SDP policy (or the managedValidationDuration rule) for the current rollout context.
//    The processor must pass it in (see RegionAgnosticDeploymentProcessor_Wiring.cs).

// 2. Resolve expected duration from policy, then fallback to config.
double expectedMinutes;
var mvRule = sdpPolicy?.Rules?.FirstOrDefault(r => r.Name.Equals(SDPRuleName.ManagedValidation, StringComparison.OrdinalIgnoreCase));
double? fromPolicy = GetExpectedMVDurationFromRule(mvRule, orchestrationType, rolloutType);
if (fromPolicy.HasValue && fromPolicy.Value > 0)
{
    expectedMinutes = fromPolicy.Value;
}
else
{
    // Config fallback: 24h Normal, 6h Emergency
    expectedMinutes = string.Equals(rolloutType, "Emergency", StringComparison.OrdinalIgnoreCase) ? 6 * 60 : 24 * 60;
}

// 3. Get actual MV duration from your context (e.g. from rollout stage or MV result).
double actualMinutes = GetActualMVDurationMinutes(context); // your existing way to get actual duration

// 4. Set compliance: compliant if actual ran at least as long as expected.
IsCompliant = actualMinutes >= expectedMinutes;

// --- Helper (add to rule class or shared): ---

private static double? GetExpectedMVDurationFromRule(
    SDPRule? mvRule,
    string orchestrationType,  // "Rings" | "RegionsInRing" | "Regions"
    string rolloutType)       // "Normal" | "Emergency"
{
    if (mvRule?.Properties == null ||
        !mvRule.Properties.TryGetValue(SDPRuleProperties.ManagedValidationDurations, out object? raw) ||
        raw == null)
        return null;

    ManagedValidationDurations? d = null;
    try
    {
        string json = raw is JsonElement je ? je.GetRawText() : raw as string;
        if (!string.IsNullOrEmpty(json))
            d = JsonSerializer.Deserialize<ManagedValidationDurations>(json);
    }
    catch { return null; }
    if (d == null) return null;

    OrchestrationDurations? orch = orchestrationType switch
    {
        _ when string.Equals(orchestrationType, "Rings", StringComparison.OrdinalIgnoreCase) => d.Rings,
        _ when string.Equals(orchestrationType, "RegionsInRing", StringComparison.OrdinalIgnoreCase) => d.RegionsInRing,
        _ => d.Regions
    };
    if (orch == null) return null;

    string? iso = string.Equals(rolloutType, "Emergency", StringComparison.OrdinalIgnoreCase) ? orch.Emergency : orch.Normal;
    if (string.IsNullOrEmpty(iso)) return null;

    double min = ParseIso8601ToMinutes(iso);
    return min > 0 ? min : null;
}

private static double ParseIso8601ToMinutes(string iso8601)
{
    if (string.IsNullOrWhiteSpace(iso8601) || !iso8601.StartsWith("PT", StringComparison.OrdinalIgnoreCase)) return 0;
    double total = 0;
    string s = iso8601.Substring(2);
    int i = 0;
    while (i < s.Length)
    {
        int start = i;
        while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
        if (i == start) break;
        if (!double.TryParse(s.Substring(start, i - start), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double v)) break;
        if (i >= s.Length) break;
        char u = char.ToUpperInvariant(s[i++]);
        if (u == 'H') total += v * 60;
        else if (u == 'M') total += v;
        else if (u == 'S') total += v / 60.0;
    }
    return total;
}
