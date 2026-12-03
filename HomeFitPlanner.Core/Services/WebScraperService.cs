using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using HomeFitPlanner.Core.DataStructures.Arrays;
using HomeFitPlanner.Core.Models;

namespace HomeFitPlanner.Core.Services;

public class ScrapedExerciseDto
{
    public string Name { get; set; } = string.Empty;
    public string MuscleGroup { get; set; } = "FullBody";
    public int Difficulty { get; set; } = 2;
    public string Equipment { get; set; } = "None";
    public int Sets { get; set; } = 3;
    public int Reps { get; set; } = 12;
    public int Minutes { get; set; } = 4;
    public string Tips { get; set; } = string.Empty;
}

public class WebScrapeResult
{
    public string Source { get; set; } = string.Empty;
    public bool UsedOfflineFallback { get; set; }
    public int ExtractedCount => Items.Count;
    public CustomArray<ScrapedExerciseDto> Items { get; set; } = new();
}

/// <summary>
/// Hand-written HTML Web Page Scraper (Week 4: Scrap the data from the web pages).
/// Parses HTML tables / exercise cards using tag scanning and StringSanitizer,
/// with optional live HTTP retrieval and built-in offline fitness HTML catalog.
/// </summary>
public static class WebScraperService
{
    public const string SampleFitnessCatalogHtml = """
    <html>
      <head><title>HomeFit Open Exercise Directory</title></head>
      <body>
        <h1>Bodyweight & Home Fitness Catalog</h1>
        <table id="exercise-catalog">
          <thead>
            <tr><th>Name</th><th>Muscle</th><th>Difficulty</th><th>Equipment</th><th>Sets</th><th>Reps</th><th>Minutes</th><th>Tips</th></tr>
          </thead>
          <tbody>
            <tr><td>Pike Push-up</td><td>Shoulders</td><td>3</td><td>None</td><td>3</td><td>8</td><td>4</td><td>Hinge hips high in an inverted V to target deltoids.</td></tr>
            <tr><td>Bulgarian Split Squat</td><td>Legs</td><td>3</td><td>ChairOrBench</td><td>3</td><td>10</td><td>5</td><td>Rest rear foot on a sturdy chair and lower vertically.</td></tr>
            <tr><td>Superman Hold</td><td>Back</td><td>2</td><td>Mat</td><td>3</td><td>12</td><td>3</td><td>Lift chest and thighs gently off the mat without neck strain.</td></tr>
            <tr><td>Hollow Body Hold</td><td>Core</td><td>3</td><td>Mat</td><td>3</td><td>10</td><td>4</td><td>Press lower back flat against the floor while extending limbs.</td></tr>
            <tr><td>Dumbbell Hammer Curl</td><td>Arms</td><td>2</td><td>Dumbbells</td><td>3</td><td>12</td><td>4</td><td>Keep palms facing inward throughout the curl.</td></tr>
            <tr><td>Resistance Band Face Pull</td><td>Shoulders</td><td>2</td><td>ResistanceBands</td><td>3</td><td>15</td><td>4</td><td>Pull band toward forehead while squeezing shoulder blades.</td></tr>
          </tbody>
        </table>
      </body>
    </html>
    """;

    public static async Task<WebScrapeResult> ScrapeFromUrlOrFallbackAsync(string? url = null)
    {
        if (!string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri))
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(4) };
                client.DefaultRequestHeaders.UserAgent.ParseAdd("HomeFitPlanner-DSA-Scraper/1.0");
                string html = await client.GetStringAsync(uri).ConfigureAwait(false);
                var parsed = ScrapeExercisesFromHtml(html, uri.ToString());
                if (parsed.Items.Count > 0)
                {
                    parsed.UsedOfflineFallback = false;
                    return parsed;
                }
            }
            catch
            {
                // Fall back gracefully to local HTML catalog when offline or blocked
            }
        }

        var fallback = ScrapeExercisesFromHtml(SampleFitnessCatalogHtml, "Built-in Fitness HTML Directory (Offline Snapshot)");
        fallback.UsedOfflineFallback = true;
        return fallback;
    }

    public static WebScrapeResult ScrapeExercisesFromHtml(string html, string sourceLabel = "HTML Document")
    {
        var result = new WebScrapeResult { Source = sourceLabel };
        if (string.IsNullOrWhiteSpace(html)) return result;

        int pos = 0;
        string lower = StringSanitizer.ManualToLower(html);

        while (true)
        {
            int trStart = lower.IndexOf("<tr", pos, StringComparison.Ordinal);
            if (trStart < 0) break;
            int trOpenEnd = lower.IndexOf('>', trStart);
            if (trOpenEnd < 0) break;
            int trEnd = lower.IndexOf("</tr>", trOpenEnd, StringComparison.Ordinal);
            if (trEnd < 0) break;

            string rowHtml = html.Substring(trOpenEnd + 1, trEnd - trOpenEnd - 1);
            var cells = ExtractTagContents(rowHtml, "td");

            if (cells.Count >= 2)
            {
                var dto = new ScrapedExerciseDto
                {
                    Name = StringSanitizer.CleanAlphaNumericAndSpaces(cells[0]),
                    MuscleGroup = cells.Count > 1 ? StringSanitizer.ManualTrim(cells[1]) : "FullBody",
                    Difficulty = cells.Count > 2 && int.TryParse(cells[2], out int d) ? Math.Clamp(d, 1, 5) : 2,
                    Equipment = cells.Count > 3 ? StringSanitizer.ManualTrim(cells[3]) : "None",
                    Sets = cells.Count > 4 && int.TryParse(cells[4], out int s) ? Math.Clamp(s, 1, 6) : 3,
                    Reps = cells.Count > 5 && int.TryParse(cells[5], out int r) ? Math.Clamp(r, 5, 30) : 12,
                    Minutes = cells.Count > 6 && int.TryParse(cells[6], out int m) ? Math.Clamp(m, 1, 15) : 4,
                    Tips = cells.Count > 7 ? StringSanitizer.ManualTrim(cells[7]) : "Scraped from HTML exercise directory."
                };

                if (!string.IsNullOrWhiteSpace(dto.Name))
                {
                    result.Items.Add(dto);
                }
            }

            pos = trEnd + 5;
        }

        return result;
    }

    public static int ImportIntoDataManager(DataManager dm, CustomArray<ScrapedExerciseDto> items)
    {
        int imported = 0;
        for (int i = 0; i < items.Count; i++)
        {
            var dto = items[i];
            if (dm.FindExerciseByName(dto.Name) != null) continue;

            Enum.TryParse<MuscleGroup>(dto.MuscleGroup, true, out var muscle);
            Enum.TryParse<EquipmentType>(dto.Equipment, true, out var equip);

            var ex = new Exercise
            {
                Id = "scraped_" + Guid.NewGuid().ToString("N").Substring(0, 6),
                Name = dto.Name,
                MuscleGroup = muscle,
                Type = ExerciseType.Strength,
                Difficulty = dto.Difficulty,
                Equipment = equip,
                DefaultSets = dto.Sets,
                DefaultReps = dto.Reps,
                TimeMinutes = dto.Minutes,
                Tips = dto.Tips,
                Instructions = new[] { dto.Tips },
                MuscleBenefit = 75,
                WeightLossBenefit = 70,
                StayFitBenefit = 80,
                CardioBenefit = 55
            };

            dm.AddCustomExercise(ex);
            imported++;
        }
        return imported;
    }

    private static CustomArray<string> ExtractTagContents(string html, string tagName)
    {
        var results = new CustomArray<string>();
        string lower = StringSanitizer.ManualToLower(html);
        string openTag = "<" + tagName;
        string closeTag = "</" + tagName + ">";
        int pos = 0;

        while (true)
        {
            int start = lower.IndexOf(openTag, pos, StringComparison.Ordinal);
            if (start < 0) break;
            int openEnd = lower.IndexOf('>', start);
            if (openEnd < 0) break;
            int end = lower.IndexOf(closeTag, openEnd, StringComparison.Ordinal);
            if (end < 0) break;

            string inner = html.Substring(openEnd + 1, end - openEnd - 1);
            results.Add(StripHtmlTags(inner));
            pos = end + closeTag.Length;
        }

        return results;
    }

    public static string StripHtmlTags(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;
        var sb = new StringBuilder(raw.Length);
        bool inTag = false;
        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            if (c == '<') { inTag = true; continue; }
            if (c == '>') { inTag = false; continue; }
            if (!inTag) sb.Append(c);
        }
        return StringSanitizer.ManualTrim(sb.ToString());
    }
}
