# Agent working agreement

## Purpose and current scope

Build the CGM Task 2 shift handover prototype in C#: an AI-drafted, verified
handover from synthetic nursing notes. Read `PLAN.md` before working. It holds the
goal, decisions, architecture, milestone gates and the **Review notes** section.
The active app is a console CLI with `summarize <case-dir>`, `eval` and `eval --llm` commands. Do not restore the archived solution.

Agentic work means taking ownership of implementation, testing and evaluation
within the milestone gates. It does not mean adding an agent framework to the
product.

## Gate-driven milestones

1. Take the first milestone in `PLAN.md` whose status is not done. Read the
   **Review notes** first. Do not build ahead.
2. Implement the smallest readable change that meets the milestone scope.
   Make routine decisions autonomously. Decisions not in the Decisions table
   are a stop condition (see `PLAN.md`).
3. Run the gate: build with zero warnings, `dotnet test`, and `dotnet run -- eval`
   where the milestone requires it. Fix failures within the milestone, with at
   most two focused fix attempts before stopping.
4. When an eval runs, write a dated report to `docs/evals/`. Add the milestone
   entry to `docs/ai-work-log.md`: tools used, what was kept or rejected, where AI
   was wrong, and time spent.
5. Mark the milestone done in `PLAN.md` and continue to the next one without
   waiting for chat approval.

Keep agent verification separate from human review. Never claim a person has
tested or reviewed something unless it is written in **Review notes**. If a
review note reports a failure, repair the current milestone, re-run its gate and
record the result before moving on.

## Current, supported technology

- Before selecting/upgrading a framework, package, SDK, model or API, check its
  current official documentation and support policy. Do not rely on memory.
- Check the installed .NET SDKs and Visual Studio compatibility. Distinguish the
  newest stable release from the current LTS release; prefer a supported stable
  choice suited to this small case, and explain the choice briefly.
- Record the version, check date and official source in `PLAN.md`. Recheck when
  making the actual decision; a previous check is not a permanent guarantee.
- Use the stable C# version provided by the chosen SDK, not preview features.
- Use current provider documentation for the OpenAI API and local Ollama/Qwen
  integration when those steps are reached. Keep models configurable.
- Add dependencies only when needed. Pin reviewed package versions. Do not add
  infrastructure, machine-wide installations, or unrelated upgrades as side work.

Official starting points:
- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy)
- [Installed .NET versions](https://learn.microsoft.com/en-us/dotnet/core/install/how-to-detect-installed-versions)
- [OpenAI API documentation](https://developers.openai.com/api/docs/)
- [Ollama documentation](https://docs.ollama.com/)

## Keep the implementation understandable

- Start with one console project. Add a class, interface or project only when the
  current step needs it; explain its responsibility before adding it.
- Input is readable, timestamped synthetic nursing text. Do not require the user
  to supply JSON, evidence IDs, preassigned sections or abnormal-value flags.
- AI should draft a useful summary from those notes. If internal structured data
  becomes useful, explain its transformation and purpose before introducing it.
- Never claim arbitrary clinical prose can be fully verified by a simple numeric
  check. Check against the original source, explain limits and expose failures.
- Use only synthetic/public material; no patient or employer data. Never print,
  save to source, or request API keys in chat. Respect the existing-key preference.
- No complex UI, database, hidden scaffolding, broad refactors, automatic commits,
  deployment or parallel feature work. Later debug views should be concise.

## Reporting and evidence

Do not invent checks, timings, model results or manual review. Distinguish mocked,
offline, injected-failure and live-model runs. On a documentation-only step, verify
the files and scope; do not introduce a test suite just for Markdown.
