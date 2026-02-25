// Step 4 — Add this constant to your existing SDPRuleProperties class in Azure-Express
// (e.g. dev/common/models/policies/SDPRuleProperties.cs).
// Plan: Section 3 — SDPRuleProperties: add property name constant.

namespace Microsoft.Azure.Deployment.Express.Server.Common.Policies.SDP
{
    public static class SDPRuleProperties
    {
        // ... existing constants (e.g. CompliantValue) ...

        /// <summary>
        /// Property name for the structured MV durations (JSON object) on the managedValidationDuration rule.
        /// Do not use CompliantValue for MV duration.
        /// </summary>
        public const string ManagedValidationDurations = "ManagedValidationDurations";
    }
}
