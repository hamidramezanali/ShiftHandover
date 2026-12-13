# AI work log

Updated at each milestone. Times are approximate, as recorded by the developer.

## M0 — Baseline (11 Dec 2026, about 10 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Confirm .NET support before changing the target | Official Microsoft support page (web fetch) | Support policy page | .NET 10 LTS active to 14 Nov 2028; .NET 8 not listed | Kept .NET 10 (user confirmed) | 2 min |
| Retarget app and add test project | .NET CLI (`dotnet new xunit`, `dotnet sln add`, `dotnet add reference`) | Scaffold with `--framework net10.0` | Plain xUnit project, package versions pinned in csproj | Kept. Removed template `UnitTest1.cs` placeholder | 3 min |
| Smoke test | Agent-written code | Test runs the CLI and asserts Hello World output | Test passes | Kept. Chose an end-to-end check over a meaningless `Assert.True` | 5 min |

Gate: build 0 warnings; `dotnet test` 1 passed; CLI prints `Hello World!`.

Where AI was wrong or needed correction: none in this milestone. The scaffold output
included unrelated template-name warnings from installed DevExpress templates; the
generated project was checked to confirm it was the standard xUnit template.

## M1 — Dataset (11 Dec 2026, about 25 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Create 13 synthetic cases | Agent-written files | Notes in `yyyy-MM-dd HH:mm text` form plus `expected.json` contract | 13 folders, 26 files | Kept. First write attempt failed because folders did not exist; created folders first | 10 min |
| Enforce the dataset contract | Agent-written xUnit tests | Shape, timestamps, grounding of flagged and included strings | 17 tests pass | Kept. Shared `RepoPaths` helper extracted from `SmokeTests` | 10 min |
| Section names for `required_sections` | Agent decision, checked against the case brief | Brief example: "status, changes, medication given, open actions" | First guess was wrong. Changed all 13 files to Status, Changes, Medication given, Open actions. Abnormal values are enforced by `must_flag`, not by a section | Changed | 5 min |

Gate: build 0 warnings; `dotnet test` 17 passed.

Where AI was wrong or needed correction: the first batch of file writes failed because
the case folders were not created. Fixed by creating the folders first.

## M2 - Rule-based summarizer and eval (11 Dec 2026, about 40 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Create Core library | `dotnet new classlib --framework net10.0` | Add to solution, reference from Cli and Tests | Project created on second run; template Class1.cs removed | Kept | 5 min |
| Keyword summarizer with never-drop Status | Agent-written code | Four sections; any digit or abnormal word goes to Status | Builds; sections render | Kept. Known over-triggering recorded in PLAN.md Review notes | 15 min |
| Eval runner and report | Agent-written code | Load `data/cases`, run checks, write `docs/evals/` markdown | 13 of 13 pass; report written | Kept. Checks are lenient, so the pass count is a smoke result only | 10 min |
| Tests for parser, rendering, and cases | Agent-written xUnit tests | Sorting, bad-line rejection, measurement stays in Status | 22 tests pass; build 0 warnings with -warnaserror | Kept | 10 min |

Gate: build 0 warnings with -warnaserror; `dotnet test` 22 passed; eval 13 of 13 with report written.

Where AI was wrong or needed correction: first `dotnet new classlib` call reported failure
but the second succeeded. The Program.cs `create` call failed for the same reason as M1
(parent folder). The smoke test was changed from Hello World to `Usage:`, and the
method name was renamed to match. Keyword rules over-trigger on "warfarin", "reviewed"
and "glucose"; these are documented, not hidden.

## M3 - ValueExtractor and HandoverVerifier (11 Dec 2026, about 30 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Threshold extraction of labelled readings | Agent-written code | 15 analytes from the dataset's must_flag values, Low/High flags | Readings keep note timestamp and raw text | Kept. Thresholds are illustrative case-study limits, not clinical guidance | 10 min |
| Deterministic verifier | Agent-written code | Abnormal readings must be in Status; medication events in Medication given; no number absent from the notes | Matches by timestamp, so paraphrase text is still checked for stamp | Kept. Verifier added to every eval case | 10 min |
| Broken-summary tests | Agent-written xUnit tests | Drop abnormal line, invent SpO2 70%, drop medication, paraphrase | All four fail as intended; rule-based baseline passes every case | Kept | 5 min |
| Dataset coverage test | Agent-written xUnit test | Every numeric must_flag is extracted as abnormal | Passes | Kept | 5 min |

Gate: build 0 warnings with -warnaserror; `dotnet test` 47 passed; eval 13 of 13 with verifier checks.

Where AI was wrong or needed correction: the first verifier run failed case 11. The word
"started" in "Discharge planning started" was treated as a medication event. Fixed by
removing "started" from the event words. This was a real false positive, not a test
change. Known limits: free-text alarms such as "melaena" and "ibuprofen still on chart"
are not extracted; the verifier cannot judge clinical meaning; the medication event
rule misses events without given, administered, held, stopped or mg (for example
"Oxygen 28% venturi"); thresholds are illustrative.

## M4 - LLM summarizer with verifier gate (11 Dec 2026, about 30 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Provider-neutral LLM summarizer | Agent-written code | `IChatClient`, JSON schema response, four sections | Draft maps to `HandoverSummary` | Kept. Core only references Abstractions; OpenAI wiring in Cli | 10 min |
| Gate and fallback | Agent-written code | Verifier decides; any exception or rejection uses rule-based with reason | `SummaryOutcome` records source and reason | Kept | 5 min |
| Structured output API | Agent-written code | First tried generic `GetResponseAsync<T>`, did not resolve in this package version | Switched to JSON schema response format plus `JsonSerializer` | Changed | 5 min |
| Mock-client tests | Agent-written xUnit tests | Valid output, dropped value, malformed JSON, exception, missing key (mock `IChatClient`, labelled) | All pass | Kept | 5 min |

Gate: build 0 warnings with -warnaserror; `dotnet test` 52 passed (5 new mock tests).

Live run (real OpenAI, gpt-4o-mini, synthetic cases only, one run, not a committed eval):
12 of 13 drafts passed the verifier and were used. Case 13 (low SpO2 90% in COPD) was
rejected because the model left the low value out of Status; the gate fell back to the
rule-based summary and recorded the reason. The gate caught a real model miss.

Known limits: the verifier checks abnormal values and medication events only. In the
live run, case 02 Open actions became "None documented" even though a note was still
awaiting review. The gate does not check open actions. Live results are from one run and
are not stored as an eval report.

Security: the key was pasted in chat during M4 setup. It was stored only as a user
environment variable and was never written to the repo. Rotate it.

## M4 fix round - seven limits (11 Dec 2026)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Retry on rejection | Agent-written code | `IRetryableSummarizer`; one retry with the verifier's issues | Gate attempts 1 + 1 retry; fallback only after the retry fails | Kept | 10 min |
| Open-action checks | Agent-written code | Pending lexicon; a pending note must have its stamp in Open actions | Verifier raises `DroppedOpenAction` | Kept | 5 min |
| Alarm lexicon | Agent-written code | Alarm terms; an alarm note must have its stamp in Status | Verifier raises `DroppedAlarm` | Kept | 5 min |
| Medication lexicon | Agent-written code | Verbs and therapy terms (oxygen, venturi, infusion, nebulised) | Verifier raises `DroppedMedicationEvent` for therapy too | Kept | 5 min |
| Thresholds and lexicons in one file | Agent-written code | `config/clinical-terms.json`, embedded in Core | `ClinicalTerms.Default` loads 15 thresholds and all lexicons | Kept | 10 min |
| Rule-based fixes | Agent-written code | "reviewed" not open; "glucose" not medication | Word-boundary fix in `review(?!ed)`; `glucose` removed | Changed: see below | 5 min |
| LLM eval with gate | Agent-written code | `eval --llm` runs each case 3 times through the gate | Report and gate log in `docs/evals` | Kept | 10 min |

Negation: the plan said negation handling for "not reviewed". I dropped it. "not reviewed" is a real open item,
so negation was the wrong tool. The fix is word boundaries and removing "glucose".

Gate: build 0 warnings with -warnaserror. `dotnet test` 60 passed (8 new tests). Rule-based eval 13 of 13.

Live run (gpt-4o-mini, real key from environment, not printed): `eval --llm` gave 37 of 39 runs passing all checks.
3 runs fell back to rule-based.
- Case 04 (runs 1 and 3): the model wrote the stamp as a date only. The verifier rejected it twice.
- Case 13 (run 2): the oxygen event was placed in Status, not Medication given. The retry did not fix it.
- Case 07 (runs 2 and 3): the gate passed the draft, but the eval check "transfusion discussed" failed. The verifier checks structure, not required content.

Known limits now: thresholds and lexicons are illustrative and need clinician review. The verifier does not check
MustInclude content, so a missing phrase can still pass the gate. Date-only stamps are rejected with a confusing
"Number 2026" message.

## M4 follow-up - date-only stamps (12 Dec 2026)

Verifier: note timestamps count as source numbers, so a bare date is no longer an invented number. A stamp
without its time still fails the abnormal, alarm, medication, or open-action check, and the message says the
time is missing. Prompt now asks for the full stamp, including the time.

Gate: build 0 warnings with -warnaserror. `dotnet test` 61 passed (1 new test for date-only stamps; the
stamp check is strict). Rule-based eval 13 of 13.

## M5 - Eval at scale (12 Dec 2026, about 15 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Offline eval, all 13 cases | `eval` CLI | Default rule-based summarizer | 13 of 13 passed; report 2026-12-12 | Kept | 2 min |
| Live gated eval, 3 runs per case | `eval --llm` CLI, key loaded in-process | gpt-4o-mini through the gate | 39 of 39 runs passed; 0 fallbacks; report 2026-12-12 | Kept. One sample, not a reliability claim | 5 min |
| Failure analysis | Agent-written report | Earlier 11 Dec live run (37 of 39) | Three failures: case 04 date-only stamps, case 13 oxygen placement, case 07 missing required phrase | Kept. Case 07 is open: the gate passes it | 8 min |

Written in [docs/evals/m5-summary-2026-12-12.md](docs/evals/m5-summary-2026-12-12.md). The checks are lenient;
the report says so. LLM-as-judge was not run (optional, secondary).

## M6 - Submission pack (12 Dec 2026, about 15 min)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| README rewrite | Agent-written doc | Run, design, results, privacy, go-live list, hours | Old README described the Hello World reset; replaced | Kept | 10 min |
| Check README commands | Commands run | build with -warnaserror, test, summarize, eval | 0 warnings, 61 passed, summary and eval output | Kept | 3 min |

## M7 - Required-content gate and section 4 fixes (12 Dec 2026, time not measured)

| What I was trying to do | Tool | What I asked / gave it | What I got | Kept, changed or rejected | Time |
| --- | --- | --- | --- | --- | --- |
| Gate discussion lines in Changes | Agent-written code | `DroppedDiscussion` check, `discussionTerms` lexicon | 3 new tests; build 0 warnings; 64 tests pass | Kept | not measured |
| Replace the digit rule | Agent-written code | Threshold flags from `ValueExtractor` decide Status routing | Offline 13 of 13; case 07 transfusion discussion now in Changes | Kept | not measured |
| Prompt discussion rule | Prompt edit | One line in `prompts/handover.v1.md` | Live 31 of 39, down from 39 of 39. Cases 01 and 03 lost routine activity lines | Kept in the file; regression open, cause not isolated | not measured |
| Live eval | `eval --llm`, 3 runs per case | 39 runs, gpt-4o-mini | 31 passed, 0 fallbacks. Failures: "Mobilised to chair", "Walked corridor", "dizziness on standing" | Reported, not hidden | not measured |
| Mislabelled report | Agent-found defect | Live report header said "offline, deterministic" | `EvalReport.ToMarkdown` now takes a mode; both M7 reports corrected by hand | Kept | 5 min |
| Section 4 doc fixes | Agent-written docs | Stale Hello World line, "model set in config", missing decisions, architecture, M7 row | AGENTS.md, PLAN.md, README.md and this log updated | Kept | not measured |


M4 fix round about 50, M4 follow-up 10, M5 15, M6 15 minutes). M7 time was not measured. Wall-clock time including review is not recorded.

Open at close (recorded in the M5 summary and the README): thresholds and lexicons need clinician review; therapy placement
relies on the lexicon; the key was pasted in chat and must be rotated. The M4 required-content item is closed by M7, but
routine activity content is not gated and the M7 live run regressed to 31 of 39.


## Walkthrough refactor — central keyword configuration (13 Dec 2026)

- User requested all classification words in one file, grouped by purpose.
- Moved the four hardcoded keyword groups from RuleBasedSummarizer.cs to
  config/clinical-terms.json under summaryRules. Shared verifier terms and
  measurement thresholds remain in that same file. ClinicalTerms loads the groups;
  the summarizer only applies them. Existing prefix and review(?!ed) matching retained.
- Fixed the CLI smoke test to use --no-launch-profile so local Visual Studio
  arguments do not change the test's no-arguments scenario. Debugger settings untouched.
- Verification: dotnet test Handover.sln -p:TargetFramework=net10.0 -warnaserror:
  64 passed, no compiler warnings. Offline eval: 13/13; dated report in docs/evals/.
- No live AI calls. Tools: code inspection, scripted edits, .NET build/tests/evaluation.
  Time not measured. Existing clinical/verifier limitations remain.

## Provider switching — 13 Dec 2026 (time not measured)

- User requested configurable providers with a small future extension point.
- Added LlmSettings and LlmProviderFactory in the CLI. Registered OpenAI and local
  Ollama through the existing OpenAI-compatible SDK and IChatClient boundary.
  No packages added/upgraded and no models installed. Core summary/gate unchanged.
- Settings support provider, model and endpoint overrides; existing OpenAI settings
  retained. Ollama uses a placeholder key, not OPENAI_API_KEY. Unknown providers,
  missing keys and malformed endpoints are rejected with configuration messages.
- summarize retains rule-based fallback; eval accepts local providers without an
  OpenAI key and rejects invalid configuration before starting the case loop.
- New tests cover defaults/legacy settings, Ollama without a key, overrides,
  unknown provider, missing key, invalid endpoints and mock future registration.
- Initial build exposed a captured-primary-constructor warning in the added Reason
  property; corrected to use the property. Debug DLL copies were locked by the
  user's Visual Studio session. No process killed; verified using Release instead.
- Smoke test now executes the built referenced CLI DLL, avoiding a nested Debug
  rebuild and ignoring local launch settings.
- Verification: dotnet test Handover.sln -c Release -warnaserror --nologo:
  74 passed, zero warnings. Offline eval 13/13; dated report in docs/evals/.
- No live OpenAI/Ollama calls. Client construction and mock tests do not establish
  local model quality or JSON-schema support for any specific installed model.
- Tools: official documentation review, scripted edits, .NET tests and offline eval.
  README and PLAN updated; no manual review claimed.


## Abnormal reading verification — 13 Dec 2026 (time not measured)

- User requested actual value preservation with a small, explainable change.
- Added 14 regression cases in AbnormalValuePreservationTests. First ran the
  timestamp-only false-pass case against the old verifier: failed as expected
  because it accepted 'Patient comfortable' without the abnormal BP.
- Replaced the abnormal timestamp-membership check with same-line timestamp plus
  exact matched reading text. Label, full BP pair, and matched units are retained.
  No new classes/dependencies in production; one small helper and prompt wording.
- Initial boundary expression rejected sentence-ending punctuation in a positive
  test. Corrected it to allow a full stop while rejecting numeric continuations.
- Gate tests use a mock client to show correction on attempt 2 or rule-based
  fallback after two bad drafts. No real model behavior claimed.
- Verified: dotnet test Handover.sln -c Release -warnaserror --nologo:
  88 passed, zero warnings. Offline eval 13/13; dated report refreshed.
- Documented limits and walkthrough breakpoint lines. Tools: code inspection,
  scripted edits, .NET tests and offline evaluation. No live AI calls.


## Correction: preserve all numeric source notes — 13 Dec 2026 (time not measured)

- The preceding abnormal-only implementation misunderstood the user's requested
  policy. It was superseded, not presented as the final solution.
- Added SourceValuePreserver (digit check on note.Text, copy full note.Display),
  SourceValues on HandoverSummary, and a marked source block in Render.
- Attach source values in accepted AI, rejected/unavailable provider fallback,
  and direct offline paths. AI does not construct this block.
- Verifier now compares the block exactly with all numeric source notes, preserving
  order, duplicates, labels, units, context and timestamps. Removed the narrow
  exact-abnormal-only helper. Existing AI narrative timestamp/number checks remain.
- Replaced the narrow uncommitted regression tests with 17 source-protection tests
  covering normal, abnormal, unknown and repeated readings; doses; timestamp-only
  notes; corrupted blocks; offline and mocked accepted/rejected/unavailable AI paths.
- Verified: 91 tests pass, no compiler warnings, using Release with -warnaserror.
  Offline eval 13/13. Ran the BP console example and confirmed the visible source block.
- No live AI calls. Word-only quantities and AI clinical/numeric associations remain
  outside the guarantee. Source preservation does not assert clinical truth.
- Tools: code inspection, scripted edits, .NET tests, console run and offline eval.


## Reflection on the recorded work

AI helped scaffold the C# code, synthetic cases, tests and documentation quickly.
The user needed a slower, incremental code walkthrough to make that work understandable.
AI initially implemented abnormal-only value checks despite the intended all-values
policy; the user caught the mismatch and the implementation was replaced with
deterministic preservation of every digit-containing source note. Passing timestamp
checks were also shown not to establish correct meaning. With another three hours,
the priority would be targeted meaning/omission evaluation and a fresh live run,
not more UI or providers. These are observations about the recorded work, not a
claim of manual authorship or an unrecorded human test.

## Submission documentation review — 13 Dec 2026 (time not measured)

- Re-read the original case DOCX and compared Task 2 and delivery requirements.
- Updated README scope/limitations, current versus historical evidence, failure-demo
  command and before-go-live AI Gateway/timeout/data-handling notes.
- Added docs/demo-checklist.md with requirement mapping, 20-minute presentation route,
  no-live-coding clarification and outstanding backup screenshot/recording.
- Added the reflection above. Kept the existing time estimate unchanged at the user's
  request; no additional hours invented. Later work remains unmeasured.
- Documentation-only change. Verified referenced files/test names and README links;
  no fresh build, tests or paid model calls needed. No email, publication or commit.
