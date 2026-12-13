# Shift handover prototype — AI-built, gate-driven plan

## Goal

CGM case Task 2: draft a per-patient shift handover from timestamped synthetic
nursing notes. The output has a fixed structure (status, changes, medication
given, open actions), and abnormal values must never be dropped.

The AI is a real component of the product, not a side feature:

- An LLM drafts the handover through one swappable `IChatClient` boundary.
- A deterministic verifier checks every draft against the source notes.
- A draft that fails verification is rejected and the offline baseline is shown
  instead, with the reason.
- An evaluation harness runs the 12+ synthetic cases and writes a report.

The repository is the source of truth. The agent builds, tests and evaluates each
milestone against its gate, and records the result in files, not in chat.

## Operating model

- **Gate-driven.** A milestone is done only when its gate is green:
  `dotnet build` with zero warnings, `dotnet test`, and `dotnet run -- eval`
  where the milestone says so. The agent then writes the report and the work-log
  entry, and moves to the next milestone.
- **No per-step chat approval.** The user reviews asynchronously by reading
  `docs/evals/` reports, `docs/ai-work-log.md` and this file. Comments go under
  **Review notes** below. Review notes do not block the next milestone unless
  they reverse a decision in the Decisions table.
- **Stop conditions.** The agent stops only when:
  1. a gate still fails after two focused fix attempts;
  2. a decision is needed that is not covered by the Decisions table;
  3. a step needs real patient data, an API key or an installation outside this
     repository.
- **Time budget.** Target about 3 hours total. Record actual time per milestone
  in the work log.
- **Evidence.** Mock, offline, injected-failure and live-model runs are reported
  separately. Nothing is claimed that was not run.

## Decisions

| Area | Decision | Reason |
| --- | --- | --- |
| Framework | Target `net10.0` (LTS). Confirmed by user 11 Dec 2026. Support table checked 11 Dec 2026: .NET 10 LTS active to 14 Nov 2028; .NET 8 not listed. | Official support policy at dotnet.microsoft.com (page updated 8 Dec 2026). |
| Tests | xUnit project `tests/Handover.Tests`. Confirmed by user 11 Dec 2026. | Common, simple, runs with `dotnet test`. |
| AI abstraction | `Microsoft.Extensions.AI` `IChatClient` | Provider-neutral; the OpenAI client plugs in behind it. |
| Default provider | Offline deterministic baseline | Demo and tests work without a key. |
| Live provider | OpenAI via environment variables: `OPENAI_API_KEY` (key), `OPENAI_MODEL` (model, default `gpt-4o-mini`) | No secrets in source, chat or logs. Model is configurable without code changes. Check current API docs at M4. |
| Output contract | Structured output (JSON schema) from the LLM, parsed into `HandoverSummary` | Makes the verifier checks possible. Prose is also rendered for the reader. |
| Prompt | Versioned file `prompts/handover.v1.md`, referenced in the report | Prompt changes are visible and comparable. |
| Local Qwen/Ollama | User requested provider switching on 13 Dec 2026. Registered alongside OpenAI through IChatClient. | Local OpenAI-compatible endpoint; no new dependencies or installation. |
| Packages | `Microsoft.Extensions.AI.Abstractions` 11.1.0, `Microsoft.Extensions.AI.OpenAI` 11.1.0 (prerelease), `OpenAI` 2.15.0. Checked 12 Dec 2026 with `dotnet list package --outdated` (NuGet feed). Test packages (coverlet, Test.Sdk, xunit.runner.visualstudio) have newer majors and were not upgraded. | Pinned, reviewed versions. Upgrading the test packages is a separate task. |
| Digit rule | Replaced by threshold flags from `ValueExtractor` (`config/clinical-terms.json`). A note goes to Status on a flagged reading, an abnormal word, or an alarm term. Unclassified notes still fall back to Status. | Closes the M2 review note on digit over-triggering. Non-threshold numeric abnormals now rely on keywords; this is a known limit. |
| Fix-round rules (M4) | One retry with verifier feedback. Word-boundary lexicons with negation dropped. Full-timestamp stamps (date-only stamps fixed 12 Dec 2026). Structured output parsed from `response.Text` with System.Text.Json. | Makes the verifier checks possible and keeps retries bounded. |
| Required content (M7) | Discussion, decision, escalation and referral notes must appear in **Changes**. Checked by `HandoverVerifier` (`DroppedDiscussion`) using `discussionTerms`. | Closes the M4 open item. Routine activity content (for example "mobilised to chair") is not gated; see the live regression in the M7 report. |
| Data | Synthetic only, in `data/cases/` | Case requirement. |

## Architecture (added only when a milestone needs it)

- `src/Handover.Cli` — `summarize <case-dir>` and `eval` commands.
- `src/Handover.Core` — `ShiftNotes`, `HandoverSummary`, `ValueExtractor`
  (regex for vitals and labs, compared with thresholds in config),
  `IHandoverSummarizer`, `RuleBasedSummarizer`, `LlmSummarizer` (on `IChatClient`),
  `IRetryableSummarizer`, `GatedSummarizer` (verifier gate with one retry and
  fallback), `UnavailableSummarizer` (shows the reason when no live client is
  configured), `HandoverVerifier`, `ClinicalTerms` (loads `config/clinical-terms.json`),
  `EvalRunner`, `EvalReport`.
- `config/clinical-terms.json` — thresholds and lexicons (illustrative until clinician review).
- `prompts/handover.v1.md` — the prompt.
- `data/cases/NN-name/` — `notes.txt` (timestamped input) and `expected.json`
  (required sections, values that must be flagged, facts that must appear,
  values that must not appear).
- `tests/Handover.Tests` — unit tests for extraction, verifier and fallback.
- `docs/evals/` — one dated Markdown report per eval run.
- `docs/ai-work-log.md` — the AI work log, updated in every milestone.

## Milestones and gates

Status is updated by the agent when the gate is green.

| Milestone | Scope | Gate | Budget | Status |
| --- | --- | --- | --- | --- |
| M0 | Baseline: target `net10.0`, verify installed SDK, add `Handover.Tests`, keep Hello World output | Build with zero warnings; one passing smoke test; app runs | 10 min | Done 11 Dec 2026 — build 0 warnings; `dotnet test` 1 passed; CLI prints Hello World |
| M1 | Dataset: 13 synthetic note sets (3 simple, 6 medium, 4 complex; 3 controls with no abnormal values, one stale value case, one "looks stable" trap with abnormal numbers) with `expected.json` | `DatasetTests`: all cases load, have required fields, timestamps are valid, every flagged or included string is grounded in the notes, and at least 10 have flagged values | 30 min | Done 11 Dec 2026 — build 0 warnings; `dotnet test` 17 passed (1 smoke, 3 dataset facts, 13 per-case) |
| M2 | `RuleBasedSummarizer` produces the four sections; `summarize` and `eval` commands; first eval report | `dotnet run -- eval` writes `docs/evals/` report; baseline sections present in all 13 cases | 20 min | Done (22 tests pass; eval 13 of 13) |
| M3 | `ValueExtractor` and `HandoverVerifier`: detects dropped flagged values, invented numbers and dropped medication; tests include a deliberately broken summary | Tests pass, including the broken-summary failure case; report lists known limits (free-text abnormalities are not guaranteed) | 25 min | Done (47 tests pass; verifier in eval for all 13 cases) |
| M4 | `LlmSummarizer` on `IChatClient`, prompt file, OpenAI provider from env var, verifier gate and fallback to baseline with reason | Unit tests with a fake `IChatClient` (labelled as mock) pass; live run only if key is present, reported separately; no key in repo | 35 min | Done. Fix round done: retry with verifier feedback, open-action/alarm/therapy checks, `config/clinical-terms.json`, `eval --llm`. Date-only stamp follow-up done (12 Dec 2026). Required-content gap closed by M7. Open: clinician review of thresholds and lexicons |
| M5 | Eval at scale: run all cases in offline and live modes; report per-case pass/fail and failure analysis for at least one case; optional LLM-as-judge is secondary and labelled as such | Report committed in `docs/evals/` with real results, including failures | 20 min | Done 12 Dec 2026. Offline 13 of 13; live gated 39 of 39 runs (0 fallbacks); earlier live run 37 of 39 analysed. See [docs/evals/m5-summary-2026-12-12.md](docs/evals/m5-summary-2026-12-12.md). LLM-as-judge not run (optional, secondary) |
| M6 | Submission pack: README (run, test, design, privacy, "before go-live" list), finalised work log with hours | Commands in README executed successfully; work log complete | 20 min | Done 12 Dec 2026. README rewritten; build, test, summarize and eval commands run successfully; work log has M5 and M6 entries |
| M7 | Required-content gate: discussion, decision, escalation and referral lines must appear in Changes. Digit rule replaced by threshold flags. Prompt rule added. Section 4 doc fixes | Build 0 warnings; `dotnet test` passes (64); offline eval 13 of 13; live report written | 40 min | Done 12 Dec 2026 for the gate. Live run `eval --llm`: **31 of 39 runs**, 0 fallbacks, down from 39 of 39 before M7. Failures are routine-activity lines in cases 01, 03 and 07, not discussion lines. Regression unresolved; see the M7 report and Review notes |

Total target: about 160 minutes.

## Backlog (only if time remains)

- Live evaluation of local Qwen/Ollama (provider wiring implemented; no model run yet).
- FHIR-like input structure.
- Simple debug view of verifier decisions.

## Review notes

Add comments here. The agent reads them at the start of each milestone.

- M2 known limits (recorded, not tuned away): the eval checks are lenient, because
  `must_include` is a substring match on copied note lines. Keyword over-triggering
  is visible in the output: "warfarin" puts an INR line in Medication given; "reviewed"
  matches "not reviewed" in Open actions; "glucose" is a medication keyword. A line
  with any digit always goes to Status. M3 should replace the digit rule with
  thresholds from `ValueExtractor`. Treat 13 of 13 as a smoke-level result, not clinical quality.
- M7 update (closes the digit-rule note above): the digit rule is replaced by threshold flags. Open for
  decision: the M7 live run (31 of 39) regressed from 39 of 39. Choose between accepting and documenting it,
  re-running with the discussion prompt line reverted to test whether it is the cause, or adding a check
  for routine activity content.


## Walkthrough maintenance — 13 Dec 2026

All keyword lists now live in config/clinical-terms.json: summaryRules contains
abnormalTerms, changeTerms, medicationTerms and openActionPatterns. Existing shared
verifier groups are unchanged. This is a configuration refactor, not a classification
or safety-policy change. Verified: 64 tests pass and offline eval 13/13.


## Provider switching — 13 Dec 2026

User-authorized extension: LLM_PROVIDER selects openai (default) or ollama;
LLM_MODEL overrides provider model defaults. LlmSettings reads configuration,
LlmProviderFactory registers client builders and owns their lifetime. Future
providers can register another IChatClient builder. Existing OPENAI_MODEL and
OPENAI_API_KEY behavior retained. Offline remains the default without --llm.
eval --llm now uses the same provider selection and does not require an OpenAI
key when using Ollama. Core prompt, verification and retry policy unchanged.

Official documentation checked 13 Dec 2026:
- https://docs.ollama.com/api/openai-compatibility (local /v1/ endpoint, placeholder key, structured output).
- https://github.com/openai/openai-dotnet (OpenAIClientOptions.Endpoint for compatible endpoints).
Retained .NET 10 and existing pinned OpenAI 2.15.0 / Microsoft.Extensions.AI.OpenAI
11.1.0; no package upgrades or installs. Visual Studio Debug outputs were locked;
verification uses Release on the installed .NET 10 SDK. No IDE upgrade performed.
74 tests pass with warnings treated as errors, including 10 new provider cases.
Tests are mocks/client construction only, not live OpenAI or Qwen evaluation.


## Preserve all numeric source notes — 13 Dec 2026

User correction: the intended policy protects ALL numeric source notes, not only
readings detected as abnormal. The earlier narrow exact-reading fix was superseded.
SourceValuePreserver selects note.Text.Any(char.IsDigit) and copies note.Display
unchanged. Timestamps alone do not trigger preservation. Normal readings, doses,
unlabelled repeat values and unfamiliar formats are included with full context.

HandoverSummary.SourceValues is assigned only by application code. The AI gate
attaches it before verification and on fallback; RuleBasedSummarizer attaches it
for direct offline use. Render appends a marked source block after the four AI
sections. HandoverVerifier requires exact equality with the expected numeric notes,
including order/duplicates. Existing AI section-timestamp and invented-number checks
remain; the narrower exact-abnormal-reading helper has been removed.

Limits: numbers written only in words are not captured. The presence of original
facts does not establish truth or prevent every incorrect AI narrative interpretation.
The fallback receives the source block deterministically; the full narrative verifier
is still not rerun on fallback. No thresholds, packages or providers changed.

Verified: 91 tests pass, zero compiler warnings (Release, -warnaserror);
offline eval 13/13. Console example shows normal BP, repeated 170/96 and dose 5 mg
in the marked source block. Mock accepted/rejected/unavailable provider paths tested.
No live model calls. See docs/evals/verifier-value-preservation-2026-12-13.md.
