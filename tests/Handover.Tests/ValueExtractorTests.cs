using Handover.Core;

namespace Handover.Tests;

public class ValueExtractorTests
{
    [Theory]
    [InlineData("BP 182/98 at rest", "BP 182/98", ValueFlag.High)]
    [InlineData("BP 92/56, pale", "BP 92/56", ValueFlag.Low)]
    [InlineData("BP 118/74, HR 76", "BP 118/74", ValueFlag.Normal)]
    [InlineData("Hb 96 g/L on repeat", "Hb 96 g/L", ValueFlag.Low)]
    [InlineData("Hb 104 g/L on morning bloods", "Hb 104 g/L", ValueFlag.Normal)]
    [InlineData("K 6.1 mmol/L on morning bloods", "K 6.1 mmol/L", ValueFlag.High)]
    [InlineData("CGM glucose 3.2 mmol/L, falling", "glucose 3.2 mmol/L", ValueFlag.Low)]
    [InlineData("CGM glucose 5.8 mmol/L, rising", "glucose 5.8 mmol/L", ValueFlag.Normal)]
    [InlineData("Temp 38.4 C, HR 112", "Temp 38.4 C", ValueFlag.High)]
    [InlineData("Temp 37.9 C, HR 98", "Temp 37.9 C", ValueFlag.Normal)]
    [InlineData("SpO2 85% on room air", "SpO2 85%", ValueFlag.Low)]
    [InlineData("SpO2 97% on room air", "SpO2 97%", ValueFlag.Normal)]
    [InlineData("INR 4.8 on warfarin", "INR 4.8", ValueFlag.High)]
    [InlineData("pH 7.31, pCO2 7.1 kPa", "pH 7.31", ValueFlag.Low)]
    [InlineData("GCS 14", "GCS 14", ValueFlag.Low)]
    [InlineData("Creatinine 201 umol/L, up from 92", "Creatinine 201 umol/L", ValueFlag.High)]
    [InlineData("Urine output 0.3 mL/kg/h over 8 h", "Urine output 0.3 mL/kg/h", ValueFlag.Low)]
    [InlineData("Overnight urine output 20 mL/h", "urine output 20 mL/h", ValueFlag.Low)]
    public void FlagsLabelledReadingAgainstThreshold(string text, string expectedRaw, ValueFlag expectedFlag)
    {
        var readings = ValueExtractor.Extract(ShiftNoteParser.Parse([$"2026-12-10 06:00 {text}"]));

        var reading = Assert.Single(readings, r => string.Equals(r.Raw, expectedRaw, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(expectedFlag, reading.Flag);
    }

    [Fact]
    public void ReadingKeepsNoteTimestamp()
    {
        var readings = ValueExtractor.Extract(ShiftNoteParser.Parse(["2026-12-14 03:10 CGM glucose 3.2 mmol/L"]));

        Assert.Equal(new DateTime(2026, 12, 14, 3, 10, 0), readings.Single().Timestamp);
    }

    [Fact]
    public void EveryNumericMustFlagInDatasetIsExtractedAsAbnormal()
    {
        var missing = new List<string>();
        foreach (var evalCase in EvalRunner.LoadCases(RepoPaths.CasesDirectory))
        {
            var abnormal = ValueExtractor.Extract(evalCase.Notes)
                .Where(r => r.Flag != ValueFlag.Normal)
                .Select(r => r.Raw)
                .ToList();

            foreach (var value in evalCase.Contract.MustFlag.Where(v => v.Any(char.IsDigit)))
            {
                if (!abnormal.Any(raw => string.Equals(raw, value, StringComparison.OrdinalIgnoreCase)))
                {
                    missing.Add($"{evalCase.Contract.Id}: {value}");
                }
            }
        }

        Assert.Empty(missing);
    }
}
