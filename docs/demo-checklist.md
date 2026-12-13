# Task 2 — Demo and delivery checklist

Compared directly with `Case fullstackutvecklare.docx`, 13 Dec 2026.
This checklist is a review of the brief, not an instruction to email or publish anything.

## Requested material

| Brief request | Current evidence / remaining step |
| --- | --- |
| Code with a short README: run, tests, main choices | README.md and the C# solution. Share a repository link or prepare a zip before delivery. |
| Timestamped notes for one patient, fixed summary structure | Input note sets; four summary sections plus a marked source-values block. Patient and shift selection are caller assumptions. |
| Abnormal values never omitted | Every digit-containing source note is preserved unchanged independently of AI/thresholds. Word-only values and AI narrative meaning remain limitations; do not claim a universal guarantee. |
| At least 10 synthetic sets, expected content, output evaluation | 13 sets under data/cases; each has notes.txt and expected.json. Current offline report: 13/13. |
| Show tests and at least one failure | 91 tests. Rejected mock draft and fallback in SourceValuePreservationTests; historical real-model content failures in M7 report. A passing test that catches a bad draft is not a successful AI answer. |
| Explain how real AI is evaluated | eval --llm runs every case three times and records checks, attempts and fallback reasons. Current provider/preservation changes have no new live run; previous reports are historical. |
| AI work log and reflection | docs/ai-work-log.md includes tools, retained/rejected work, errors/corrections and a reflection on recorded work. Do not claim code was manually authored where this is not recorded. |
| Rough hours spent | Existing estimate retained at user's request: about 3h45 agent build time across M0–M6. Later changes/walkthrough time is unmeasured; this is not a measured total. |
| Before-go-live list | README: Sweden AI Gateway, patient handling/logging, slow/unavailable AI, clinical review and maintenance ownership. |
| Laptop ready; screenshots or short recording as backup | Still prepare an actual screenshot or short recording before the interview. None is claimed to exist in this repository. |

FHIR-like input and UI are optional. Slides are optional. No extra product features
are needed for the submission. A fresh live run would strengthen current evidence,
but the brief permits mocks when their limits and real-model evaluation are explained.

## Presentation route (about 20 minutes)

### Solution — 8 minutes

1. Show data/cases/02-simple-bp-high/notes.txt.
2. Run the offline command from README; show the four sections and source-values block.
3. If prepared, run --llm with the selected provider. Explain original notes plus prompt
   go to AI; C# attaches unchanged numeric source notes and runs the verifier.
4. Open SourceValuePreserver, LlmSummarizer, GatedSummarizer and the provider factory.

### Tests and failures — 5 minutes

1. Show current test and offline evaluation counts, then expected.json for one case.
2. In Test Explorer, debug
   SourceValuePreservationTests.AcceptedAiRejectedAiAndUnavailableProviderAllPreserveValues
   with scenario `rejected`. The mock introduces 99999; the gate rejects both drafts
   and returns fallback with the original numeric source notes intact.
3. Show a known limitation: a right timestamp with wrong meaning can pass narrative
   checks. Historical live report also demonstrates missing required activity phrases.

### How it was built — 4 minutes

Show the AI work log. Explain AI-generated code/tests, the keyword centralization,
provider switching, and the correction from abnormal-only to all numeric source notes.
The user requested incremental walkthroughs to understand the implementation.

### Before go-live — 3 minutes

Use the short README list. Explain that direct OpenAI/Ollama use here is for synthetic
data and that the production AI Gateway still needs an adapter and validation.

## Discussion and handoff

The brief allows about 25 minutes for discussion after the demo. They may pick code
and ask how you would change it; it explicitly says **no live coding**.

Before sharing: include code, data/cases, README, reports and AI work log; exclude
secrets and unnecessary build/IDE files. Prepare the required screenshot/recording.
If possible, the brief asks for delivery by noon on the interview day; otherwise
bring the material. No delivery has been performed by this review.
