// ============================================================================
// Chapter 3 Final Project — YOUR TASK: fill in the missing code below.
// ============================================================================
// This is the FINAL PROJECT for Chapter 3. It combines everything you've
// learned:
//   - Generics (Course 1)
//   - LINQ (Course 2)
//   - Async/await (Course 3)
//   - Exception handling (Course 4)
//
// Each method below is a stub that throws NotImplementedException. Your job
// is to replace each stub with real code so that the tests in
// `DataProcessorTests.cs` pass.
//
// The data model (generic DataRecord<T> class and the custom
// DataProcessingException) is in `DataRecord.cs` — read it first.
//
// When you think you're done, run:
//
//     dotnet test
//
// All tests must pass. Good luck!
// ============================================================================

namespace DataProcessor;

public static class Processor
{
    // ----------------------------------------------------------------------------
    // TODO #1: ValidateRecord
    // ----------------------------------------------------------------------------
    // Validate a single record: if its Value is less than zero, throw a
    // DataProcessingException (use the constructor that takes the record's
    // Id and a reason string). If the value is valid, simply return
    // (do nothing).
    //
    // Example: ValidateRecord(new DataRecord<double>(1, -5.0, DateTime.UtcNow))
    //   → throws DataProcessingException
    //
    // Hint: `if (record.Value < 0) throw new DataProcessingException(...)`.
    // ----------------------------------------------------------------------------
    public static void ValidateRecord<T>(DataRecord<T> record) where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #2: ValidateAll
    // ----------------------------------------------------------------------------
    // Validate every record in the list and return a NEW list containing
    // only the valid ones.
    //
    // Key requirement: one bad record must NOT stop the whole pipeline.
    // Call ValidateRecord inside a try/catch per record — when a
    // DataProcessingException is caught, skip that record and continue
    // with the next one. (Never let the exception escape this method.)
    //
    // Example: ValidateAll(recordsWithTwoNegatives) returns only the valid
    // records — the two invalid ones are silently skipped.
    //
    // Hint: loop over the records; try { ValidateRecord(r); valid.Add(r); }
    // catch (DataProcessingException) { /* skip */ }
    // ----------------------------------------------------------------------------
    public static List<DataRecord<T>> ValidateAll<T>(List<DataRecord<T>> records) where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: AboveThreshold
    // ----------------------------------------------------------------------------
    // Return a new list containing only the records whose Value is STRICTLY
    // greater than the threshold, ordered by Value from highest to lowest.
    //
    // Example: AboveThreshold(records, 20.0) with values
    //   [10, 21.5, 99.9, 22.1]  →  [99.9, 22.1, 21.5]
    //
    // Hint: because T only guarantees IComparable<T>, compare with
    // `r.Value.CompareTo(threshold) > 0` — not `r.Value > threshold`.
    // Then `.OrderByDescending(r => r.Value)`.
    // ----------------------------------------------------------------------------
    public static List<DataRecord<T>> AboveThreshold<T>(List<DataRecord<T>> records, T threshold)
        where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #4: BuildStats
    // ----------------------------------------------------------------------------
    // Build a Stats record (defined at the bottom of this file) for the
    // given records:
    //   - Count: how many records
    //   - Min / Max: the smallest and largest Value (null when the list
    //     is empty)
    //   - Average: the mean of all Values (0 when the list is empty)
    //
    // Hint: `records.Select(r => (double)(object)r.Value)` converts the
    // values to double (all the tests use double records). Then use LINQ's
    // Min(), Max(), and Average(). For empty lists Min/Max throw — guard
    // with a check and use null.
    // ----------------------------------------------------------------------------
    public static Stats BuildStats<T>(List<DataRecord<T>> records) where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #5: LoadAsync
    // ----------------------------------------------------------------------------
    // An async method that simulates loading data from a source:
    //   1. Wait asynchronously for `delayMs` milliseconds
    //      (use `await Task.Delay(delayMs)` — this stands in for real I/O
    //      like a database or API call)
    //   2. Return the `data` list
    //
    // The test awaits your method and checks both the returned data and
    // that at least `delayMs` elapsed — a non-async "shortcut" that
    // returns immediately will fail the timing assertion.
    // ----------------------------------------------------------------------------
    public static async Task<List<DataRecord<double>>> LoadAsync(List<DataRecord<double>> data, int delayMs)
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// The Stats record — immutable data carrier for report results.
// (Records were introduced in Chapter 2, Course 4.)
//
// Min and Max are `double?` (nullable) so an empty record set can report
// "no minimum" instead of throwing — Average is 0 for empty sets.
// ----------------------------------------------------------------------------
public record Stats(int Count, double? Min, double? Max, double Average);