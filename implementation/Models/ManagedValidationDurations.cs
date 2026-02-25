// Reference implementation — copy into Azure-Express:
// src/dev/Services/Express/Server.Common/policies/sdp/ManagedValidationDurations.cs
// (or server.common\policies\sdp\ManagedValidationDurations.cs)
// KT: Use namespace Microsoft.Azure.Deployment.Express.Server.Common.Policies.SDP (or your repo's convention).

using System.Text.Json.Serialization;

namespace Microsoft.Azure.Deployment.Express.Server.Common.Policies.SDP
{
    /// <summary>
    /// Root object for the ManagedValidationDurations property on the managedValidationDuration rule.
    /// Matches JSON: { "Rings": { "Normal": "PT24H", "Emergency": "PT6H" }, ... }
    /// </summary>
    public class ManagedValidationDurations
    {
        [JsonPropertyName("Rings")]
        public OrchestrationDurations? Rings { get; set; }

        [JsonPropertyName("RegionsInRing")]
        public OrchestrationDurations? RegionsInRing { get; set; }

        [JsonPropertyName("Regions")]
        public OrchestrationDurations? Regions { get; set; }
    }

    /// <summary>
    /// Normal and Emergency durations per orchestration type (ISO 8601, e.g. PT24H, PT6H).
    /// </summary>
    public class OrchestrationDurations
    {
        [JsonPropertyName("Normal")]
        public string? Normal { get; set; }

        [JsonPropertyName("Emergency")]
        public string? Emergency { get; set; }
    }
}
