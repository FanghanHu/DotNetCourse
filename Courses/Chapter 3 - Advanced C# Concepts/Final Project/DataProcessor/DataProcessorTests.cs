// ============================================================================
// Chapter 3 Final Project — Data Processor Tests
// ============================================================================
// These tests verify that your Processor methods work correctly.
// Do NOT modify this file — only fill in the stubs in `Processor.cs`.
//
// Run the tests with:
//     dotnet test
//
// Each test corresponds to one TODO in Processor.cs. Read the test to
// understand what the method should do, then implement it.
// ============================================================================

namespace DataProcessor.Tests;

public class DataProcessorTests
{
    // A small dataset used by most tests (matches the sensor readings from
    // the chapter examples — two of these values are invalid/negative):
    private static List<DataRecord<double>> BuildTestRecords() => new()
    {
        new DataRecord<double>(1, 21.5, DateTime.UtcNow),
        new DataRecord<double>(2, -5.0, DateTime.UtcNow),    // invalid: negative
        new DataRecord<double>(3, 22.1, DateTime.UtcNow),
        new DataRecord<double>(4, 99.9, DateTime.UtcNow),
        new DataRecord<double>(5, -0.5, DateTime.UtcNow)     // invalid: negative
    };

    // ----------------------------------------------------------------------------
    // Test 1: ValidateRecord
    // ----------------------------------------------------------------------------
    // ValidateRecord must throw DataProcessingException for negative values
    // and return normally for valid ones.
    [Fact]
    public void ValidateRecord_ThrowsForNegativeValues()
    {
        DataRecord<double> valid = new(1, 21.5, DateTime.UtcNow);
        DataRecord<double> invalid = new(2, -5.0, DateTime.UtcNow);

        // Valid record: no exception
        Processor.ValidateRecord(valid);   // should not throw

        // Invalid record: throws with the record's id and reason
        DataProcessingException ex = Assert.Throws<DataProcessingException>(
            () => Processor.ValidateRecord(invalid));
        Assert.Equal(2, ex.RecordId);
    }

    // ----------------------------------------------------------------------------
    // Test 2: ValidateAll
    // ----------------------------------------------------------------------------
    // ValidateAll must skip invalid records (never let the exception escape)
    // and return only the valid ones, in their original order.
    [Fact]
    public void ValidateAll_SkipsInvalidRecords()
    {
        List<DataRecord<double>> valid = Processor.ValidateAll(BuildTestRecords());

        // 5 records, 2 invalid → 3 valid, in order
        Assert.Equal(3, valid.Count);
        Assert.Equal(new[] { 1, 3, 4 }, valid.Select(r => r.Id));

        // All-negative list → empty
        List<DataRecord<double>> allBad = new()
        {
            new DataRecord<double>(1, -1.0, DateTime.UtcNow)
        };
        Assert.Empty(Processor.ValidateAll(allBad));
    }

    // ----------------------------------------------------------------------------
    // Test 3: AboveThreshold (generics + LINQ)
    // ----------------------------------------------------------------------------
    // AboveThreshold must filter strictly-greater records, sorted descending.
    [Fact]
    public void AboveThreshold_FiltersAndSortsDescending()
    {
        List<DataRecord<double>> valid = Processor.ValidateAll(BuildTestRecords());

        List<DataRecord<double>> above = Processor.AboveThreshold(valid, 20.0);

        // 21.5, 22.1, 99.9 → sorted descending: 99.9, 22.1, 21.5
        Assert.Equal(3, above.Count);
        Assert.Equal(new double[] { 99.9, 22.1, 21.5 }, above.Select(r => r.Value));

        // Threshold above everything → empty
        Assert.Empty(Processor.AboveThreshold(valid, 1000.0));
    }

    // ----------------------------------------------------------------------------
    // Test 4: BuildStats
    // ----------------------------------------------------------------------------
    // BuildStats must produce a Stats record with count, min, max, average —
    // and handle the empty case without throwing.
    [Fact]
    public void BuildStats_ComputesStatistics()
    {
        List<DataRecord<double>> valid = Processor.ValidateAll(BuildTestRecords());
        // Valid values: 21.5, 22.1, 99.9 → sum 143.5, average 47.8333...

        Stats stats = Processor.BuildStats(valid);

        Assert.Equal(3, stats.Count);
        Assert.Equal(21.5, stats.Min);
        Assert.Equal(99.9, stats.Max);
        Assert.Equal(143.5 / 3, stats.Average, precision: 6);

        // Empty list → zeros/nulls, NOT an exception
        Stats empty = Processor.BuildStats(new List<DataRecord<double>>());
        Assert.Equal(0, empty.Count);
        Assert.Null(empty.Min);
        Assert.Null(empty.Max);
        Assert.Equal(0, empty.Average);
    }

    // ----------------------------------------------------------------------------
    // Test 5: LoadAsync (async/await)
    // ----------------------------------------------------------------------------
    // LoadAsync must actually wait (asynchronously) before returning the data.
    [Fact]
    public async Task LoadAsync_WaitsThenReturnsData()
    {
        List<DataRecord<double>> data = BuildTestRecords();

        DateTime start = DateTime.UtcNow;
        List<DataRecord<double>> result = await Processor.LoadAsync(data, delayMs: 100);
        long elapsedMs = (long)(DateTime.UtcNow - start).TotalMilliseconds;

        // The data comes back unchanged...
        Assert.Same(data, result);

        // ...but only after waiting ~100ms (a synchronous "shortcut" fails
        // this — use await Task.Delay, not Thread.Sleep or nothing).
        Assert.True(elapsedMs >= 90,
            $"LoadAsync returned after only {elapsedMs}ms — it must await Task.Delay({100}).");
    }
}