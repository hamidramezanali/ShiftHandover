# Shift handover prototype

CGM IN-01 case study, **Task 2 — Shift handover summary**. A C# console prototype
turns timestamped notes for one synthetic patient into four summary sections:
Status, Changes, Medication given, Open actions. A separate **Source values — preserved**
block copies every note containing digits unchanged, including normal values and doses.

Input must already contain one patient's notes for the intended shift. The app does not
identify patients or select a shift window. Data is synthetic only. Output is a draft
for review; the numeric-source guarantee does not establish AI clinical accuracy.

See [demo and delivery checklist](docs/demo-checklist.md) and
[AI work log](docs/ai-work-log.md). No UI or FHIR integration is required for this case.

## Run

Requires the .NET 10 SDK. Run from the repository root. Visual Studio debugging also
requires a version that supports .NET 10; the SDK command line can run independently.
Stop a running debug session before rebuilding to avoid locked files.

```powershell
dotnet build -warnaserror
dotnet test
dotnet run --project src\Handover.Cli -- summarize data\cases\02-simple-bp-high
dotnet run --project src\Handover.Cli -- eval
```

LLM mode uses the selected provider. Existing OpenAI settings still work; OpenAI is
the default when `LLM_PROVIDER` is unset. Keep your key in `OPENAI_API_KEY`.

```powershell
$env:LLM_PROVIDER = "openai"
$env:LLM_MODEL = "gpt-4o-mini"
dotnet run --project src\Handover.Cli -- summarize data\cases\02-simple-bp-high --llm
```

For local Ollama/Qwen, start your separately installed Ollama server and choose a model
already available there. This app does not install Ollama or download models.

```powershell
$env:LLM_PROVIDER = "ollama"
$env:LLM_MODEL = "qwen3:8b" # Replace with your installed model name.
dotnet run --project src\Handover.Cli -- summarize data\cases\02-simple-bp-high --llm
dotnet run --project src\Handover.Cli -- eval --llm
```

| Setting | Purpose |
| --- | --- |
| `LLM_PROVIDER` | `openai` (default) or `ollama`; names are case insensitive |
| `LLM_MODEL` | Model override for the selected provider |
| `OPENAI_MODEL` | OpenAI model when `LLM_MODEL` is unset; default `gpt-4o-mini` |
| `OLLAMA_MODEL` | Ollama model when `LLM_MODEL` is unset; default `qwen3:8b` |
| `OPENAI_API_KEY` | Required for OpenAI; never sent to Ollama |
| `LLM_ENDPOINT` | Optional OpenAI-compatible base URL, including `/v1/` |
| `OLLAMA_ENDPOINT` | Used for Ollama when `LLM_ENDPOINT` is unset; default `http://localhost:11434/v1/` |

Set these in your Visual Studio debug profile's environment variables when debugging.
PowerShell environment settings affect programs launched from that PowerShell session.
Unset a generic override to use the provider-specific setting again.

`summarize --llm` falls back with a reason if configuration is invalid, a provider
request fails (except cancellation), or verification rejects both drafts. `eval --llm`
rejects invalid provider configuration before starting; model/runtime failures are
reported through its usual gate log. No automatic switch to another online provider occurs.

The selected model/server must support chat and JSON-schema output. Unsupported output
goes through the same rejection/fallback path. Local-model quality has not been evaluated.

To add another provider, register a function returning `IChatClient` in
`src/Handover.Cli/LlmProviderFactory.cs`:

```csharp
Register("another-provider", settings => /* create that SDK's IChatClient adapter */);
```

Then select that name with `LLM_PROVIDER` and set `LLM_MODEL`. Add provider-specific
settings/validation as needed; the prompt, summarizer, verifier and gate do not change.
The factory owns and disposes created clients. See `LlmProviderTests` for a working
mock registration, not a real provider call.

## Design

- **Offline baseline first.** `RuleBasedSummarizer` copies timestamped note lines into the four sections.
  It runs with no key and is the fallback for handled provider errors or rejected drafts.
  Cancellation propagates rather than invoking fallback.
- **One AI boundary.** `LlmSummarizer` uses `Microsoft.Extensions.AI` `IChatClient`. `Handover.Core` does not
  reference OpenAI. Provider clients are wired only in `Handover.Cli/LlmProviderFactory.cs`.
- **Versioned prompt.** `prompts/handover.v1.md`.
- **Protect all numeric source notes.** `SourceValuePreserver` selects every note whose
  text contains a digit (not its timestamp) and copies the full timestamped note unchanged.
  The final output marks these as **Source values — preserved**, following the four summary
  sections. Normal readings, doses, unlabelled repeat values and unknown formats all remain.
  Thresholds do not control this protection. The block is assigned by C#, never by AI, on
  accepted AI, fallback and direct offline paths. The verifier compares it exactly against
  the original numeric notes, including order and duplicates.
- **Deterministic gate.** AI narrative still receives the existing required section timestamp
  checks and invented-number check, with one correction retry before rule-based fallback.
  The former abnormal-only exact-reading check has been superseded by the protected block.
  Preserving source values does not validate AI clinical meaning or numerical associations.
  Values written entirely in words are not selected by this simple digit-based rule.
- **Config in one file.** Thresholds and clinical lexicons are in
  [config/clinical-terms.json](config/clinical-terms.json), embedded in `Handover.Core`.
- **Evals.** `eval` runs the 13 cases offline. `eval --llm` runs each case three times through the gate.
  Reports go to [docs/evals/](docs/evals/).

Project layout: `src/Handover.Core` (logic), `src/Handover.Cli` (commands), `tests/Handover.Tests` (xUnit),
`data/cases/` (synthetic cases with `notes.txt` and `expected.json`), `docs/` (reports and work log).

## Results

Current verification, 13 Dec 2026:

- 91 tests passed, zero compiler warnings, using `dotnet test -c Release -warnaserror`.
- Offline evaluation: **13/13** synthetic cases passed. Each case has `notes.txt` and
  `expected.json` describing required content. [Current offline report](docs/evals/eval-rule-based-2026-12-13.md).
- Source preservation and mock AI/fallback evidence:
  [value-preservation report](docs/evals/verifier-value-preservation-2026-12-13.md).

Historical live evaluation, **before the current provider/source-protection changes**:
31/39 runs passed on 12 Dec 2026 with gpt-4o-mini; no fallbacks. Eight runs missed
required activity phrases. Earlier results and failure analysis are in
[M5 summary](docs/evals/m5-summary-2026-12-12.md) and
[M7 live report](docs/evals/eval-llm-gated-2026-12-12.md).
These are not live-model validation of the current code. Local Qwen has not been evaluated.

To demonstrate a rejected draft without a key or network:

```powershell
dotnet test -c Release --filter "FullyQualifiedName~SourceValuePreservationTests.AcceptedAiRejectedAiAndUnavailableProviderAllPreserveValues"
```

This test uses a mock AI response: one scenario invents `99999`, fails verification
twice and uses rule-based fallback. The test passes because it confirms the intended
handling of that deliberately bad draft. Debug it to inspect the rejection and fallback.

The checks are deliberately limited: AI narrative is mostly checked by section
timestamps and global number membership. Right timestamp/wrong meaning or a number
borrowed from another note can pass. Word-only quantities are not in the protected
digit-based block. Whole-fallback narrative verification is not performed. Preserved
source notes keep evidence available; they do not prove clinical quality.

## Privacy

- Case data is synthetic and stored in `data/cases/`.
- The API key is read from the `OPENAI_API_KEY` environment variable. It is never stored in the repository,
  logs or reports. LLM runs send synthetic notes to the selected endpoint. Local Ollama
  uses localhost by default; changing the endpoint changes where notes are sent.
- The offline mode sends nothing outside the machine.

## Before go-live (not done)

- Replace direct provider access with the case brief's AI Gateway in Sweden. The
  provider factory is the extension point; the gateway itself is not integrated.
- Add controlled patient/shift selection, access controls, and a retention policy.
  Avoid patient note text and secrets in application logs; decide what audit evidence is needed.
- Define timeout/cancellation behavior and test slow/unavailable services with users.
  Make fallback and mandatory clinical review visible in the real product.
- Clinician review of every threshold, lexicon and required-content item in `config/` and `data/cases/`.
  All of them are illustrative.
- Required-content check, partly done. Discussion, decision, escalation and referral lines are gated (M7).
  Routine activity content (for example "mobilised to chair", "walked corridor", "dizziness on standing") is
  not gated and was missing in 8 of 39 live runs after M7. Decide whether to gate it or accept the limit.
- Medication placement check for therapy events like oxygen. Today this relies on the medication lexicon
  and may miss a misplaced event.
- More live runs and a larger case set before any claim about reliability.
- Review of the lexicons for over-triggering (for example "warfarin" and "repeat").
- Security review of the key handling. The key was pasted into a chat during development and must be rotated.
- Governance: who owns the prompt, the thresholds and the eval reports.

## Hours

The work log records about 3 hours 45 minutes of agent build time across M0 to M6 (per-milestone estimates). Wall-clock
time, including review, is not recorded.
