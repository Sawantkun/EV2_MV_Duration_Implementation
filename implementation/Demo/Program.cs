// Step 8 & 10 — Build and test: deserialize ManagedValidationDurations and verify ISO 8601 parsing.
// Run: dotnet run --project implementation/Demo/Ev2MVDurationDemo.csproj

using System.Globalization;
using System.Text.Json;
using Microsoft.Azure.Deployment.Express.Server.Common.Policies.SDP;

// Snippet is copied to output dir by csproj; else look in implementation folder
string snippetPath = Path.Combine(AppContext.BaseDirectory, "GlobalSDPPolicy_managedValidationDuration_snippet.json");
if (!File.Exists(snippetPath))
    snippetPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "GlobalSDPPolicy_managedValidationDuration_snippet.json"));
if (!File.Exists(snippetPath))
    snippetPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "GlobalSDPPolicy_managedValidationDuration_snippet.json"));
if (!File.Exists(snippetPath))
{
    Console.WriteLine("ERROR: GlobalSDPPolicy_managedValidationDuration_snippet.json not found.");
    return 1;
}

string json = await File.ReadAllTextAsync(snippetPath);
using var doc = JsonDocument.Parse(json);
JsonElement props = doc.RootElement.GetProperty("Properties");
JsonElement mvDurationsEl = props.GetProperty("ManagedValidationDurations");

var mvDurations = JsonSerializer.Deserialize<ManagedValidationDurations>(mvDurationsEl.GetRawText());
if (mvDurations == null)
{
    Console.WriteLine("ERROR: Failed to deserialize ManagedValidationDurations.");
    return 1;
}

double ParseIso8601ToMinutes(string iso8601)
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
        if (!double.TryParse(s.Substring(start, i - start), NumberStyles.Any, CultureInfo.InvariantCulture, out double v)) break;
        if (i >= s.Length) break;
        char u = char.ToUpperInvariant(s[i++]);
        if (u == 'H') total += v * 60;
        else if (u == 'M') total += v;
        else if (u == 'S') total += v / 60.0;
    }
    return total;
}

Console.WriteLine("OK: Deserialized ManagedValidationDurations —");
if (mvDurations.Rings != null)
{
    Console.WriteLine($"  Rings.Normal={mvDurations.Rings.Normal} -> {ParseIso8601ToMinutes(mvDurations.Rings.Normal ?? ""):F0} min");
    Console.WriteLine($"  Rings.Emergency={mvDurations.Rings.Emergency} -> {ParseIso8601ToMinutes(mvDurations.Rings.Emergency ?? ""):F0} min");
}
if (mvDurations.RegionsInRing != null)
{
    Console.WriteLine($"  RegionsInRing.Normal={mvDurations.RegionsInRing.Normal} -> {ParseIso8601ToMinutes(mvDurations.RegionsInRing.Normal ?? ""):F0} min");
    Console.WriteLine($"  RegionsInRing.Emergency={mvDurations.RegionsInRing.Emergency} -> {ParseIso8601ToMinutes(mvDurations.RegionsInRing.Emergency ?? ""):F0} min");
}
if (mvDurations.Regions != null)
{
    Console.WriteLine($"  Regions.Normal={mvDurations.Regions.Normal} -> {ParseIso8601ToMinutes(mvDurations.Regions.Normal ?? ""):F0} min");
    Console.WriteLine($"  Regions.Emergency={mvDurations.Regions.Emergency} -> {ParseIso8601ToMinutes(mvDurations.Regions.Emergency ?? ""):F0} min");
}

Console.WriteLine("\nConfig fallback: Normal=24h (1440 min), Emergency=6h (360 min).");
Console.WriteLine("Policy-first then config fallback is implemented in Helper and Rule reference files.");
return 0;
