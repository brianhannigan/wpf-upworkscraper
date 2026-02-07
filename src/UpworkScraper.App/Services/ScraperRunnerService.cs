using System.Diagnostics;
using System.Text.Json;
using UpworkScraper.App.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;


namespace UpworkScraper.App.Services;

public class ScraperRunnerService : IScraperRunnerService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ScraperRunResult> RunAsync(ScraperSettingsModel settings, ILogStream logs, CancellationToken ct)
    {
        try
        {
            var workDir = ResolveToolWorkingDirectory(settings.ToolWorkingDirectory);
            if (!Directory.Exists(workDir))
                return ScraperRunResult.Fail($"ToolWorkingDirectory not found: {workDir}");

            var pythonExe = settings.PythonExePath;
            var entryScript = Path.Combine(workDir, "run_scraper.py");
            if (!File.Exists(entryScript))
                return ScraperRunResult.Fail($"Tool entrypoint not found: {entryScript}");

            var configPath = Path.Combine(workDir, "run_config.json");
            var outPath = Path.Combine(workDir, "results.json");
            var logPath = Path.Combine(workDir, "run.log");

            // Write config that the python tool reads
            var config = new
            {
                search_query = settings.SearchQuery,
                max_results = settings.MaxResults,
                apify_token = settings.ApifyToken
            };
            await File.WriteAllTextAsync(configPath, JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }), ct);

            logs.WriteLine($"[runner] workDir: {workDir}");
            logs.WriteLine($"[runner] python:  {pythonExe}");
            logs.WriteLine($"[runner] script:  {entryScript}");
            logs.WriteLine($"[runner] config:  {configPath}");
            logs.WriteLine($"[runner] output:  {outPath}");

            var psi = new ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = $"\"{entryScript}\" --config \"{configPath}\" --out \"{outPath}\" --log \"{logPath}\"",
                WorkingDirectory = workDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };

            p.OutputDataReceived += (_, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) logs.WriteLine(e.Data); };
            p.ErrorDataReceived += (_, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) logs.WriteLine("[ERR] " + e.Data); };

            if (!p.Start())
                return ScraperRunResult.Fail("Failed to start python process.");

            p.BeginOutputReadLine();
            p.BeginErrorReadLine();

            await p.WaitForExitAsync(ct);

            if (p.ExitCode != 0)
                return ScraperRunResult.Fail($"Python exited with code {p.ExitCode}. See logs.");

            if (!File.Exists(outPath))
                return ScraperRunResult.Fail("results.json was not produced by the tool.");

            var json = await File.ReadAllTextAsync(outPath, ct);
            var results = JsonSerializer.Deserialize<List<UpworkJobModel>>(json, JsonOptions) ?? new List<UpworkJobModel>();

            return ScraperRunResult.Ok(results);
        }
        catch (OperationCanceledException)
        {
            return ScraperRunResult.Fail("Run cancelled.");
        }
        catch (Exception ex)
        {
            return ScraperRunResult.Fail(ex.Message);
        }
    }

    private static string ResolveToolWorkingDirectory(string toolWorkingDirectory)
    {
        if (Path.IsPathRooted(toolWorkingDirectory))
            return toolWorkingDirectory;

        // Resolve relative to app base directory
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, toolWorkingDirectory));
    }
}
