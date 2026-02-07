# Upwork Scraper Orchestrator (WPF + MVVM)

A portfolio-ready **agentic tool orchestrator**: a WPF (MVVM) desktop app that runs a Python Upwork scraper/enricher as a **tool** and presents **live logs + structured results**.

## Architecture
- **WPF UI (orchestrator):** configuration, run control, progress, logs, results table, export
- **Python tool:** scraping + enrichment (kept isolated so it can be swapped)
- **Contract:** JSON config in → JSON results out (plus streamed STDOUT logs)

```
WPF Orchestrator
  ├─ SettingsService (local config)
  ├─ ScraperRunnerService (Process execution)
  ├─ UiLogStream (observable log sink)
  └─ ResultsViewer (DataGrid + export)
            │
            ▼
Python tool (tools/scraper/run_scraper.py)
  ├─ reads run_config.json
  └─ writes results.json
```

## Quickstart (Windows)
### 1) Open the solution
- Open `UpworkScraper.sln` in Visual Studio 2022+
- Build / run `UpworkScraper.App`

### 2) Point the app at Python
This starter repo ships with a **mock** Python tool at:
- `tools/scraper/run_scraper.py`

You can replace it with your real scraper (Apify/OpenAI, etc.) as long as it:
- accepts `--config` and `--out`
- writes results to `results.json`

### 3) Run
- Fill settings on the **Settings** tab
- Click **Run**
- Watch logs live on the **Logs** tab
- View results on the **Results** tab

## Security / portfolio notes
- Secrets are never committed. Use the Settings tab (stored locally in AppData).
- `.gitignore` blocks common credential artifacts and scraper outputs.

## Tech
- WPF (.NET 8)
- MVVM: CommunityToolkit.Mvvm
- DI/Host: Microsoft.Extensions.Hosting

## Roadmap ideas (nice portfolio upgrades)
- Add SQLite run history + dedupe
- Add a “Verifier” pass that scores listings
- Add GitHub Actions CI + unit tests with a mocked runner
