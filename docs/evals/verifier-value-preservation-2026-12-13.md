# All numeric source notes preserved — 13 Dec 2026

This replaces the earlier abnormal-only approach following the user's correction.
Offline and mock evidence only; no live AI calls.

## Final flow

1. Select original notes with any digit in Text (timestamps excluded from selection).
2. Copy their complete Display text to HandoverSummary.SourceValues in source order.
3. Before accepting AI output, require SourceValues to equal the selected originals.
4. Attach the same block on fallback and direct offline paths.
5. Render four summary sections followed by 'Source values — preserved'.

No clinical threshold decides what to keep. This includes normal values, doses,
unlabelled repeats, unfamiliar measurements, units and narrative context. It may
also conservatively keep irrelevant numbers or digits inside words.

## Evidence

- `dotnet test Handover.sln -c Release -warnaserror --nologo`: 91 passed, zero warnings.
- Offline eval: all 13 synthetic cases passed; dated offline report refreshed.
- BP console run visibly preserves BP 118/74, HR 76, SpO2 97%, BP 182/98,
  unlabelled repeat 170/96 after 15 min and Amlodipine 5 mg.
- 17 new test cases cover all-source preservation, order/duplicates, timestamp-only
  exclusion, tampered values/units/times/missing/extra lines, and offline plus mocked
  accepted/rejected/unavailable AI paths. Replaced the 14 narrower tests.
- AI can omit numeric notes from narrative while the C# source block retains them.

## Walkthrough

- SourceValuePreserver.Extract: note.Text.Any(char.IsDigit), then copy note.Display.
- GatedSummarizer: Attach before Verify and after calling fallback.
- RuleBasedSummarizer: Attach for direct offline use.
- HandoverVerifier: SequenceEqual(expected numeric source notes, Ordinal).
- HandoverSummary.Render: append the clearly marked source-values block.

## Limits

The rule covers notes containing digits, not quantities written entirely in words.
It preserves what the source says, without confirming clinical truth, and does not
prove every AI statement or numeric association correct. Existing narrative checks
still have their known limits. Whole-fallback verification is not added; the source
block is attached deterministically and tested in the fallback path.
Previous live model reports do not validate this changed prompt/output.
