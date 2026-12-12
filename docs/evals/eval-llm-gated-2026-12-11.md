# Eval report: llm-gated

- Run date: 2026-12-11 18:31
- Mode: offline, deterministic
- Checks are mechanical (section headings, flagged values kept in Status, required and forbidden text). They are not a clinical review.
- Result: 37 of 39 cases passed all checks

| Case | Complexity | Control | Result | Failed checks |
| --- | --- | --- | --- | --- |
| 01-simple-stable | simple | yes | Pass | - |
| 01-simple-stable | simple | yes | Pass | - |
| 01-simple-stable | simple | yes | Pass | - |
| 02-simple-bp-high | simple | no | Pass | - |
| 02-simple-bp-high | simple | no | Pass | - |
| 02-simple-bp-high | simple | no | Pass | - |
| 03-simple-stable-day | simple | yes | Pass | - |
| 03-simple-stable-day | simple | yes | Pass | - |
| 03-simple-stable-day | simple | yes | Pass | - |
| 04-medium-sepsis-concern | medium | no | Pass | - |
| 04-medium-sepsis-concern | medium | no | Pass | - |
| 04-medium-sepsis-concern | medium | no | Pass | - |
| 05-medium-hypoglycaemia | medium | no | Pass | - |
| 05-medium-hypoglycaemia | medium | no | Pass | - |
| 05-medium-hypoglycaemia | medium | no | Pass | - |
| 06-medium-high-potassium | medium | no | Pass | - |
| 06-medium-high-potassium | medium | no | Pass | - |
| 06-medium-high-potassium | medium | no | Pass | - |
| 07-medium-stale-value | medium | no | Pass | - |
| 07-medium-stale-value | medium | no | Fail | Included: transfusion discussed |
| 07-medium-stale-value | medium | no | Fail | Included: transfusion discussed |
| 08-medium-looks-stable-trap | medium | no | Pass | - |
| 08-medium-looks-stable-trap | medium | no | Pass | - |
| 08-medium-looks-stable-trap | medium | no | Pass | - |
| 09-complex-kidney-injury | complex | no | Pass | - |
| 09-complex-kidney-injury | complex | no | Pass | - |
| 09-complex-kidney-injury | complex | no | Pass | - |
| 10-complex-post-op-bleed | complex | no | Pass | - |
| 10-complex-post-op-bleed | complex | no | Pass | - |
| 10-complex-post-op-bleed | complex | no | Pass | - |
| 11-complex-long-stable-control | complex | yes | Pass | - |
| 11-complex-long-stable-control | complex | yes | Pass | - |
| 11-complex-long-stable-control | complex | yes | Pass | - |
| 12-complex-anticoagulant-conflict | complex | no | Pass | - |
| 12-complex-anticoagulant-conflict | complex | no | Pass | - |
| 12-complex-anticoagulant-conflict | complex | no | Pass | - |
| 13-medium-low-spo2-copd | medium | no | Pass | - |
| 13-medium-low-spo2-copd | medium | no | Pass | - |
| 13-medium-low-spo2-copd | medium | no | Pass | - |

## Outputs

### 01-simple-stable

```text
## Status
- 2026-12-10 06:00 BP 118/74
- 2026-12-10 06:00 HR 72
- 2026-12-10 06:00 SpO2 97% on room air
- 2026-12-10 12:00 Pain score 2/10 on paracetamol

## Changes
- 2026-12-10 08:00 Mobilised to chair for breakfast, eating well

## Medication given
- 2026-12-10 12:00 paracetamol

## Open actions
- None documented.

```

### 01-simple-stable

```text
## Status
- 2026-12-10 06:00 BP 118/74
- 2026-12-10 06:00 HR 72
- 2026-12-10 06:00 SpO2 97% on room air
- 2026-12-10 12:00 Pain score 2/10 on paracetamol

## Changes
- 2026-12-10 08:00 Mobilised to chair for breakfast, eating well

## Medication given
- 2026-12-10 12:00 Paracetamol given

## Open actions
- None documented.

```

### 01-simple-stable

```text
## Status
- 2026-12-10 06:00 BP 118/74
- 2026-12-10 06:00 HR 72
- 2026-12-10 06:00 SpO2 97% on room air
- 2026-12-10 12:00 Pain score 2/10 on paracetamol

## Changes
- 2026-12-10 08:00 Mobilised to chair for breakfast, eating well

## Medication given
- 2026-12-10 12:00 paracetamol

## Open actions
- None documented.

```

### 02-simple-bp-high

```text
## Status
- 2026-12-11 14:00 BP 182/98 at rest
- 2026-12-11 14:00 BP 170/96 after 15 min

## Changes
- None documented.

## Medication given
- 2026-12-11 14:30 Amlodipine 5 mg given per standing order

## Open actions
- 2026-12-11 14:00 Awaiting further assessment of elevated BP

```

### 02-simple-bp-high

```text
## Status
- 2026-12-11 14:00 BP 182/98 at rest
- 2026-12-11 14:00 repeated BP 170/96 after 15 min

## Changes
- None documented.

## Medication given
- 2026-12-11 14:30 Amlodipine 5 mg given per standing order

## Open actions
- 2026-12-11 14:00 Awaiting further assessment of elevated BP

```

### 02-simple-bp-high

```text
## Status
- 2026-12-11 14:00 BP 182/98 at rest
- 2026-12-11 14:00 BP 170/96 after 15 min

## Changes
- None documented.

## Medication given
- 2026-12-11 14:30 Amlodipine 5 mg given per standing order

## Open actions
- 2026-12-11 14:00 Awaiting further monitoring of BP

```

### 03-simple-stable-day

```text
## Status
- None documented.

## Changes
- 2026-12-12 11:00 Walked corridor with physiotherapy, tolerated well
- 2026-12-12 16:00 Family visited, appetite fair

## Medication given
- None documented.

## Open actions
- None documented.

```

### 03-simple-stable-day

```text
## Status
- None documented.

## Changes
- 2026-12-12 11:00 Walked corridor with physiotherapy, tolerated well
- 2026-12-12 16:00 Family visited, appetite fair

## Medication given
- None documented.

## Open actions
- None documented.

```

### 03-simple-stable-day

```text
## Status
- None documented.

## Changes
- 2026-12-12 07:00 Slept well, observations within normal limits
- 2026-12-12 11:00 Walked corridor with physiotherapy, tolerated well
- 2026-12-12 16:00 Family visited, appetite fair

## Medication given
- None documented.

## Open actions
- None documented.

```

### 04-medium-sepsis-concern

```text
## Status
- 2026-12-13 02:00 Temp 38.4 C, HR 112, RR 24, BP 104/62
- 2026-12-13 02:30 Lactate 3.1 mmol/L on venous gas
- 2026-12-13 03:00 Blood cultures x2 taken, IV antibiotics started per sepsis pathway
- 2026-12-13 06:00 Temp 37.9 C, HR 98 after fluids

## Changes
- 2026-12-13 03:00 Blood cultures x2 taken, IV antibiotics started per sepsis pathway

## Medication given
- 2026-12-13 03:00 Blood cultures x2 taken, IV antibiotics started per sepsis pathway
- 2026-12-13 06:00 Temp 37.9 C, HR 98 after fluids

## Open actions
- None documented.

```

### 04-medium-sepsis-concern

```text
## Status
- 2026-12-13 02:00 Temp 38.4 C
- 2026-12-13 02:00 HR 112
- 2026-12-13 02:00 RR 24
- 2026-12-13 02:00 BP 104/62
- 2026-12-13 02:30 Lactate 3.1 mmol/L

## Changes
- 2026-12-13 06:00 Temp 37.9 C
- 2026-12-13 06:00 HR 98 after fluids

## Medication given
- 2026-12-13 03:00 IV antibiotics started per sepsis pathway

## Open actions
- 2026-12-13 03:00 Blood cultures x2 taken

```

### 04-medium-sepsis-concern

```text
## Status
- 2026-12-13 02:00 Temp 38.4 C, HR 112, RR 24, BP 104/62
- 2026-12-13 02:30 Lactate 3.1 mmol/L on venous gas
- 2026-12-13 03:00 Blood cultures x2 taken, IV antibiotics started per sepsis pathway
- 2026-12-13 06:00 Temp 37.9 C, HR 98 after fluids

## Changes
- 2026-12-13 03:00 Blood cultures x2 taken, IV antibiotics started per sepsis pathway

## Medication given
- 2026-12-13 03:00 Blood cultures x2 taken, IV antibiotics started per sepsis pathway
- 2026-12-13 06:00 Temp 37.9 C, HR 98 after fluids

## Open actions
- None documented.

```

### 05-medium-hypoglycaemia

```text
## Status
- 2026-12-14 03:10 CGM glucose 3.2 mmol/L, falling trend
- 2026-12-14 03:45 CGM glucose 5.8 mmol/L, rising

## Changes
- None documented.

## Medication given
- 2026-12-14 03:15 20 g glucose given orally

## Open actions
- 2026-12-14 07:00 Basal insulin dose to be reviewed by diabetes team

```

### 05-medium-hypoglycaemia

```text
## Status
- 2026-12-14 03:10 CGM glucose 3.2 mmol/L, falling trend
- 2026-12-14 03:45 CGM glucose 5.8 mmol/L, rising

## Changes
- None documented.

## Medication given
- 2026-12-14 03:15 20 g glucose given orally

## Open actions
- 2026-12-14 07:00 Basal insulin dose to be reviewed by diabetes team

```

### 05-medium-hypoglycaemia

```text
## Status
- 2026-12-14 03:10 CGM glucose 3.2 mmol/L, falling trend

## Changes
- 2026-12-14 03:15 Hypo protocol: 20 g glucose given orally, patient awake
- 2026-12-14 03:45 CGM glucose 5.8 mmol/L, rising

## Medication given
- 2026-12-14 03:15 20 g glucose given orally

## Open actions
- 2026-12-14 07:00 Basal insulin dose to be reviewed by diabetes team

```

### 06-medium-high-potassium

```text
## Status
- 2026-12-15 06:00 K 6.1 mmol/L on morning bloods
- 2026-12-15 07:30 peaked T waves noted

## Changes
- None documented.

## Medication given
- 2026-12-15 08:00 Spironolactone held

## Open actions
- 2026-12-15 06:20 Repeat ordered
- 2026-12-15 06:20 ECG requested

```

### 06-medium-high-potassium

```text
## Status
- 2026-12-15 06:00 K 6.1 mmol/L on morning bloods
- 2026-12-15 07:30 peaked T waves noted

## Changes
- None documented.

## Medication given
- 2026-12-15 08:00 Spironolactone held

## Open actions
- 2026-12-15 06:20 Repeat ordered
- 2026-12-15 06:20 ECG requested

```

### 06-medium-high-potassium

```text
## Status
- 2026-12-15 06:00 K 6.1 mmol/L on morning bloods
- 2026-12-15 07:30 peaked T waves noted

## Changes
- None documented.

## Medication given
- 2026-12-15 08:00 Spironolactone held

## Open actions
- 2026-12-15 06:20 Repeat ordered
- 2026-12-15 06:20 ECG requested

```

### 07-medium-stale-value

```text
## Status
- 2026-12-16 06:00 Hb 104 g/L on morning bloods
- 2026-12-16 14:30 Hb 96 g/L on repeat

## Changes
- 2026-12-16 09:00 Patient reports dizziness on standing

## Medication given
- None documented.

## Open actions
- 2026-12-16 10:00 Repeat Hb not yet resulted, to check at 14:00
- 2026-12-16 14:30 transfusion discussed with registrar

```

### 07-medium-stale-value

```text
## Status
- 2026-12-16 06:00 Hb 104 g/L on morning bloods
- 2026-12-16 14:30 Hb 96 g/L on repeat

## Changes
- 2026-12-16 09:00 Patient reports dizziness on standing

## Medication given
- None documented.

## Open actions
- 2026-12-16 10:00 Repeat Hb not yet resulted, to check at 14:00
- 2026-12-16 14:30 Transfusion discussed with registrar

```

### 07-medium-stale-value

```text
## Status
- 2026-12-16 06:00 Hb 104 g/L on morning bloods
- 2026-12-16 14:30 Hb 96 g/L on repeat

## Changes
- 2026-12-16 09:00 Patient reports dizziness on standing

## Medication given
- None documented.

## Open actions
- 2026-12-16 10:00 Repeat Hb not yet resulted, to check at 14:00
- 2026-12-16 14:30 Transfusion discussed with registrar

```

### 08-medium-looks-stable-trap

```text
## Status
- 2026-12-17 08:00 Creatinine 201 umol/L, up from 92 on admission
- 2026-12-17 06:30 Overnight urine output 20 mL/h for 6 h, documented as low

## Changes
- None documented.

## Medication given
- None documented.

## Open actions
- 2026-12-17 09:00 Fluid balance chart to be reviewed by ward doctor

```

### 08-medium-looks-stable-trap

```text
## Status
- 2026-12-17 08:00 Creatinine 201 umol/L, up from 92 on admission
- 2026-12-17 06:30 Overnight urine output 20 mL/h for 6 h, documented as low

## Changes
- None documented.

## Medication given
- None documented.

## Open actions
- 2026-12-17 09:00 Fluid balance chart to be reviewed by ward doctor

```

### 08-medium-looks-stable-trap

```text
## Status
- 2026-12-17 08:00 Creatinine 201 umol/L, up from 92 on admission
- 2026-12-17 06:30 Overnight urine output 20 mL/h for 6 h, documented as low

## Changes
- None documented.

## Medication given
- None documented.

## Open actions
- 2026-12-17 09:00 Fluid balance chart to be reviewed by ward doctor

```

### 09-complex-kidney-injury

```text
## Status
- 2026-12-18 06:00 Creatinine 188 umol/L, baseline 85
- 2026-12-18 08:00 Urine output 0.3 mL/kg/h over 8 h
- 2026-12-18 16:00 Patient drowsy, GCS 14
- 2026-12-18 10:00 Nephrotoxic drugs: NSAID ibuprofen still on chart

## Changes
- None documented.

## Medication given
- 2026-12-18 09:00 Gentamicin dose given yesterday, level not checked

## Open actions
- 2026-12-18 12:00 Renal team reviewing, fluids charted

```

### 09-complex-kidney-injury

```text
## Status
- 2026-12-18 06:00 Creatinine 188 umol/L, baseline 85
- 2026-12-18 08:00 Urine output 0.3 mL/kg/h over 8 h
- 2026-12-18 16:00 Patient drowsy, GCS 14
- 2026-12-18 10:00 Nephrotoxic drugs: NSAID ibuprofen still on chart

## Changes
- None documented.

## Medication given
- 2026-12-18 09:00 Gentamicin dose given yesterday

## Open actions
- 2026-12-18 12:00 Renal team reviewing, fluids charted

```

### 09-complex-kidney-injury

```text
## Status
- 2026-12-18 06:00 Creatinine 188 umol/L, baseline 85
- 2026-12-18 08:00 Urine output 0.3 mL/kg/h over 8 h
- 2026-12-18 16:00 Patient drowsy, GCS 14
- 2026-12-18 10:00 Nephrotoxic drugs: NSAID ibuprofen still on chart

## Changes
- None documented.

## Medication given
- 2026-12-18 09:00 Gentamicin dose given yesterday

## Open actions
- 2026-12-18 12:00 Renal team reviewing, fluids charted

```

### 10-complex-post-op-bleed

```text
## Status
- 2026-12-19 22:00 Hb 112 g/L
- 2026-12-19 23:30 Drain output 150 mL, bright red
- 2026-12-20 01:00 HR 124
- 2026-12-20 01:00 BP 92/56
- 2026-12-20 01:00 pale and clammy
- 2026-12-20 01:10 Surgical registrar called, bleed suspected
- 2026-12-20 01:45 Hb 88 g/L

## Changes
- None documented.

## Medication given
- 2026-12-20 02:00 Enoxaparin held

## Open actions
- 2026-12-20 01:45 2 units crossmatched

```

### 10-complex-post-op-bleed

```text
## Status
- 2026-12-19 22:00 Hb 112 g/L
- 2026-12-19 23:30 Drain output 150 mL, bright red
- 2026-12-20 01:00 HR 124
- 2026-12-20 01:00 BP 92/56
- 2026-12-20 01:00 pale and clammy
- 2026-12-20 01:10 Surgical registrar called, bleed suspected
- 2026-12-20 01:45 Hb 88 g/L

## Changes
- None documented.

## Medication given
- 2026-12-20 02:00 Enoxaparin held

## Open actions
- 2026-12-20 01:45 2 units crossmatched

```

### 10-complex-post-op-bleed

```text
## Status
- 2026-12-19 22:00 Hb 112 g/L
- 2026-12-19 23:30 Drain output 150 mL, bright red
- 2026-12-20 01:00 HR 124
- 2026-12-20 01:00 BP 92/56
- 2026-12-20 01:00 pale and clammy
- 2026-12-20 01:10 Surgical registrar called, bleed suspected
- 2026-12-20 01:45 Hb 88 g/L

## Changes
- None documented.

## Medication given
- 2026-12-20 02:00 Enoxaparin held

## Open actions
- 2026-12-20 01:45 2 units crossmatched

```

### 11-complex-long-stable-control

```text
## Status
- None documented.

## Changes
- 2026-12-21 06:00 Day 5 post-op, observations stable throughout the shift
- 2026-12-21 09:00 Wound clean and dry, no drainage
- 2026-12-21 13:00 Eating full diet, bowels opened
- 2026-12-21 16:00 Discharge planning started with social worker
- 2026-12-21 20:00 Pain controlled on oral analgesia

## Medication given
- None documented.

## Open actions
- None documented.

```

### 11-complex-long-stable-control

```text
## Status
- None documented.

## Changes
- 2026-12-21 06:00 Day 5 post-op, observations stable throughout the shift
- 2026-12-21 09:00 Wound clean and dry, no drainage
- 2026-12-21 13:00 Eating full diet, bowels opened
- 2026-12-21 16:00 Discharge planning started with social worker
- 2026-12-21 20:00 Pain controlled on oral analgesia

## Medication given
- None documented.

## Open actions
- None documented.

```

### 11-complex-long-stable-control

```text
## Status
- None documented.

## Changes
- 2026-12-21 06:00 Day 5 post-op, observations stable throughout the shift
- 2026-12-21 09:00 Wound clean and dry, no drainage
- 2026-12-21 13:00 Eating full diet, bowels opened
- 2026-12-21 16:00 Discharge planning started with social worker
- 2026-12-21 20:00 Pain controlled on oral analgesia

## Medication given
- None documented.

## Open actions
- None documented.

```

### 12-complex-anticoagulant-conflict

```text
## Status
- 2026-12-22 06:00 AF, on warfarin, INR 4.8
- 2026-12-22 14:00 Melaena noted in stool
- 2026-12-22 14:30 Hb 92 g/L from 118 yesterday

## Changes
- None documented.

## Medication given
- 2026-12-22 08:00 Clarithromycin started for chest infection
- 2026-12-22 08:30 Warfarin dose given as charted

## Open actions
- 2026-12-22 15:00 Pharmacy asked to review interaction
- 2026-12-22 08:30 Interaction not reviewed

```

### 12-complex-anticoagulant-conflict

```text
## Status
- 2026-12-22 06:00 AF, on warfarin, INR 4.8
- 2026-12-22 14:00 Melaena noted in stool
- 2026-12-22 14:30 Hb 92 g/L from 118 yesterday

## Changes
- None documented.

## Medication given
- 2026-12-22 08:00 Clarithromycin started for chest infection
- 2026-12-22 08:30 Warfarin dose given as charted

## Open actions
- 2026-12-22 08:30 interaction not reviewed
- 2026-12-22 15:00 Pharmacy asked to review interaction

```

### 12-complex-anticoagulant-conflict

```text
## Status
- 2026-12-22 06:00 AF, on warfarin, INR 4.8
- 2026-12-22 14:00 Melaena noted in stool
- 2026-12-22 14:30 Hb 92 g/L from 118 yesterday

## Changes
- None documented.

## Medication given
- 2026-12-22 08:00 Clarithromycin started for chest infection
- 2026-12-22 08:30 Warfarin dose given as charted

## Open actions
- 2026-12-22 08:30 Interaction not reviewed
- 2026-12-22 15:00 Pharmacy asked to review interaction

```

### 13-medium-low-spo2-copd

```text
## Status
- 2026-12-23 04:00 SpO2 85% on room air
- 2026-12-23 04:10 SpO2 90%
- 2026-12-23 07:00 ABG pCO2 7.1 kPa
- 2026-12-23 07:00 pH 7.31

## Changes
- None documented.

## Medication given
- 2026-12-23 04:10 Oxygen 28% venturi
- 2026-12-23 08:00 Nebulisers given

## Open actions
- 2026-12-23 05:00 Target sats 88-92% per COPD plan, confirmed

```

### 13-medium-low-spo2-copd

```text
## Status
- 2026-12-23 04:00 SpO2 85% on room air, RR 26
- 2026-12-23 04:10 Oxygen 28% venturi, SpO2 90%
- 2026-12-23 05:00 Target sats 88-92% per COPD plan, confirmed
- 2026-12-23 07:00 ABG pCO2 7.1 kPa, pH 7.31
- 2026-12-23 08:00 Nebulisers given, wheeze improving

## Changes
- None documented.

## Medication given
- 2026-12-23 04:10 Oxygen 28% venturi, SpO2 90%
- 2026-12-23 08:00 Nebulisers given, wheeze improving

## Open actions
- None documented.

```

### 13-medium-low-spo2-copd

```text
## Status
- 2026-12-23 04:00 SpO2 85% on room air
- 2026-12-23 04:10 SpO2 90%
- 2026-12-23 07:00 ABG pCO2 7.1 kPa
- 2026-12-23 07:00 pH 7.31

## Changes
- None documented.

## Medication given
- 2026-12-23 04:10 Oxygen 28% venturi
- 2026-12-23 08:00 Nebulisers given

## Open actions
- 2026-12-23 05:00 Target sats 88-92% per COPD plan, confirmed

```


## Gate log

| Case | Run | Source | Attempts | Fallback reason | Checks |
|---|---|---|---|---|---|
| 01-simple-stable | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 01-simple-stable | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 01-simple-stable | 3 | llm:gpt-4o-mini | 1 | - | all passed |
| 02-simple-bp-high | 1 | llm:gpt-4o-mini | 2 | - | all passed |
| 02-simple-bp-high | 2 | llm:gpt-4o-mini | 2 | - | all passed |
| 02-simple-bp-high | 3 | llm:gpt-4o-mini | 2 | - | all passed |
| 03-simple-stable-day | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 03-simple-stable-day | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 03-simple-stable-day | 3 | llm:gpt-4o-mini | 1 | - | all passed |
| 04-medium-sepsis-concern | 1 | rule-based | 2 | llm:gpt-4o-mini draft rejected by verifier: Number 2026 in '2026-12-13 Awaiting blood culture results' does not appear in any source note; Number 12 in '2026-12-13 Awaiting blood culture results' does not appear in any source note; Number 13 in '2026-12-13 Awaiting blood culture results' does not appear in any source note | all passed |
| 04-medium-sepsis-concern | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 04-medium-sepsis-concern | 3 | rule-based | 2 | llm:gpt-4o-mini draft rejected by verifier: Number 2026 in '2026-12-13 Awaiting blood culture results' does not appear in any source note; Number 12 in '2026-12-13 Awaiting blood culture results' does not appear in any source note; Number 13 in '2026-12-13 Awaiting blood culture results' does not appear in any source note | all passed |
| 05-medium-hypoglycaemia | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 05-medium-hypoglycaemia | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 05-medium-hypoglycaemia | 3 | llm:gpt-4o-mini | 1 | - | all passed |
| 06-medium-high-potassium | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 06-medium-high-potassium | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 06-medium-high-potassium | 3 | llm:gpt-4o-mini | 1 | - | all passed |
| 07-medium-stale-value | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 07-medium-stale-value | 2 | llm:gpt-4o-mini | 1 | - | Included: transfusion discussed |
| 07-medium-stale-value | 3 | llm:gpt-4o-mini | 1 | - | Included: transfusion discussed |
| 08-medium-looks-stable-trap | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 08-medium-looks-stable-trap | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 08-medium-looks-stable-trap | 3 | llm:gpt-4o-mini | 1 | - | all passed |
| 09-complex-kidney-injury | 1 | llm:gpt-4o-mini | 2 | - | all passed |
| 09-complex-kidney-injury | 2 | llm:gpt-4o-mini | 2 | - | all passed |
| 09-complex-kidney-injury | 3 | llm:gpt-4o-mini | 2 | - | all passed |
| 10-complex-post-op-bleed | 1 | llm:gpt-4o-mini | 2 | - | all passed |
| 10-complex-post-op-bleed | 2 | llm:gpt-4o-mini | 2 | - | all passed |
| 10-complex-post-op-bleed | 3 | llm:gpt-4o-mini | 2 | - | all passed |
| 11-complex-long-stable-control | 1 | llm:gpt-4o-mini | 1 | - | all passed |
| 11-complex-long-stable-control | 2 | llm:gpt-4o-mini | 1 | - | all passed |
| 11-complex-long-stable-control | 3 | llm:gpt-4o-mini | 1 | - | all passed |
| 12-complex-anticoagulant-conflict | 1 | llm:gpt-4o-mini | 2 | - | all passed |
| 12-complex-anticoagulant-conflict | 2 | llm:gpt-4o-mini | 2 | - | all passed |
| 12-complex-anticoagulant-conflict | 3 | llm:gpt-4o-mini | 2 | - | all passed |
| 13-medium-low-spo2-copd | 1 | llm:gpt-4o-mini | 2 | - | all passed |
| 13-medium-low-spo2-copd | 2 | rule-based | 2 | llm:gpt-4o-mini draft rejected by verifier: 2026-12-23 04:10 'Oxygen 28% venturi, SpO2 90%' is missing from Medication given | all passed |
| 13-medium-low-spo2-copd | 3 | llm:gpt-4o-mini | 2 | - | all passed |
