# Step 9 — GlobalSDPPolicy.json (Azure-Express-Internal)

**Repo:** Azure-Express-Internal (separate from Azure-Express).  
**Plan Section 8:** Update GlobalSDPPolicy.json (Azure-Express-Internal).

## What to do

1. Open the `managedValidationDuration` rule in `GlobalSDPPolicy.json` (under the appropriate SDPPolicies path for your org).
2. Under that rule’s **Properties**, add the **ManagedValidationDurations** JSON object.
3. Use the same structure as in `GlobalSDPPolicy_managedValidationDuration_snippet.json`:

```json
"ManagedValidationDurations": {
  "Rings": { "Normal": "PT24H", "Emergency": "PT6H" },
  "RegionsInRing": { "Normal": "PT24H", "Emergency": "PT6H" },
  "Regions": { "Normal": "PT24H", "Emergency": "PT6H" }
}
```

4. Durations are ISO 8601 (e.g. `PT24H`, `PT6H`, `PT10H`). Adjust Normal/Emergency per org if needed.
5. Do **not** use `CompliantValue` for MV duration.
