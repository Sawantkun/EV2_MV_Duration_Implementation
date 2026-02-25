// Step 7 — Plan Section 6: Wire SDP policy into the flow (RegionAgnosticDeploymentProcessor).
// Wiring: ensure SDP policy is passed into ManagedValidationDurationHelper and ManagedValidationDurationRule.
// File: src/dev/Services/Express/.../RegionAgnostic/RegionAgnosticDeploymentProcessor.cs (or equivalent).

// 1. Ensure the customer's SDP policy is available in the processor (e.g. loaded from rollout context or policy service).
//    Example (adapt to your actual API):
//    SDPPolicy sdpPolicy = await GetSDPPolicyForRollout(rolloutContext);
//    or: SDPPolicy sdpPolicy = rolloutContext.SDPPolicy;

// 2. When creating or invoking ManagedValidationDurationHelper, pass sdpPolicy:
//    Example (signature from screenshot already has sdpPolicy = null):
//    var helper = new ManagedValidationDurationHelper(
//        registrationConfigProvider,
//        serviceTreeTableAccessor,
//        configurationProvider,
//        traceLogger,
//        isRingOrchestration: ...,
//        isRegionsInRingOrchestration: ...,
//        sdpPolicy: sdpPolicy   // pass the loaded policy, not null, when available
//    );

// 3. When evaluating ManagedValidationDurationRule, pass the same policy (or the resolved rule) so the rule
//    can read ManagedValidationDurations from rule.Properties:
//    rule.EvaluateRule(context, sdpPolicy: sdpPolicy);
//    (Update the rule's EvaluateRule signature to accept sdpPolicy if it doesn't already.)

// 4. Ensure orchestration type (Rings / RegionsInRing / Regions) and rollout type (Normal / Emergency)
//    are available where Helper and Rule are called so they can select the correct duration slot.
