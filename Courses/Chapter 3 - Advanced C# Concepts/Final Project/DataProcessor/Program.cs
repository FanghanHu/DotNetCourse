// ============================================================================
// Chapter 3 Final Project — Data Processor (Program.cs)
// ============================================================================
// Combines everything from Chapter 3:
//   - Generics: DataRecord<T> (Course 1)
//   - LINQ: filter/transform/aggregate pipelines (Course 2)
//   - Async/await: simulated multi-source loading with Task.WhenAll (Course 3)
//   - Exceptions: custom DataProcessingException, per-record error handling
//
// The app "loads" sensor readings and order amounts from two simulated
// sources IN PARALLEL, validates them (throwing on bad data), processes
// the valid ones with LINQ, and prints a statistics report.
//
// Read DataRecord.cs first — it holds the data model and the exception.
// ============================================================================

using DataProcessor;

// ----------------------------------------------------------------------------
// Feature 1: Load data asynchronously from multiple sources
// ----------------------------------------------------------------------------
// Each source is simulated with Task.Delay (no network needed — course
// rule: examples run offline). Task.WhenAll runs both loads in parallel,
// like Promise.all in JavaScript.
Console.WriteLine("Loading data from 2 sources (in parallel)...");

Task<List<DataRecord<double>>> sensorsTask = LoadSensorReadingsAsync();
Task<List<DataRecord<double>>> ordersTask = LoadOrderAmountsAsync();

List<DataRecord<double>> sensorRecords = await sensorsTask;
List<DataRecord<double>> orderRecords = await ordersTask;

Console.WriteLine($"  Loaded {sensorRecords.Count} sensor records, {orderRecords.Count} order records");

// ----------------------------------------------------------------------------
// Feature 3: Handle errors — validate each record
// ----------------------------------------------------------------------------
// Some records are intentionally invalid (negative values). We validate
// with a method that THROWS DataProcessingException, catch it per record,
// log the problem, and keep processing the valid ones.
List<DataRecord<double>> validSensors = ValidateRecords(sensorRecords);
List<DataRecord<double>> validOrders = ValidateRecords(orderRecords);

int invalidCount = (sensorRecords.Count + orderRecords.Count)
                 - (validSensors.Count + validOrders.Count);
Console.WriteLine($"\nValidated: {validSensors.Count + validOrders.Count} ok, {invalidCount} rejected");

// ----------------------------------------------------------------------------
// Feature 2: Process data with LINQ
// ----------------------------------------------------------------------------
// Generic helper: works for ANY DataRecord<T> — sensors or orders.
// This is generics + LINQ combined: T is decided by the caller.
Console.WriteLine("\nProcessing sensor readings above threshold...");
ProcessAndReport(validSensors, threshold: 20.0, label: "Sensor readings");

Console.WriteLine("\nProcessing order amounts...");
ProcessAndReport(validOrders, threshold: 50.0, label: "Order amounts");

// ----------------------------------------------------------------------------
// Feature 4: Combined report across both sources
// ----------------------------------------------------------------------------
// Concat merges two sequences; LINQ aggregates over the merged result.
List<DataRecord<double>> all = validSensors.Concat(validOrders).ToList();
PrintReport(all, "ALL RECORDS");

// ----------------------------------------------------------------------------
// Local functions (must precede type declarations — Chapter 2 rule)
// ----------------------------------------------------------------------------

// Simulated I/O source #1: temperature sensors, some readings corrupt.
async Task<List<DataRecord<double>>> LoadSensorReadingsAsync()
{
    await Task.Delay(150);   // stands in for a real API/database call

    return new List<DataRecord<double>>
    {
        new DataRecord<double>(1, 21.5, DateTime.UtcNow),
        new DataRecord<double>(2, -5.0, DateTime.UtcNow),    // invalid: negative
        new DataRecord<double>(3, 22.1, DateTime.UtcNow),
        new DataRecord<double>(4, 99.9, DateTime.UtcNow),
        new DataRecord<double>(5, -0.5, DateTime.UtcNow)     // invalid: negative
    };
}

// Simulated I/O source #2: order amounts, one corrupt.
async Task<List<DataRecord<double>>> LoadOrderAmountsAsync()
{
    await Task.Delay(100);

    return new List<DataRecord<double>>
    {
        new DataRecord<double>(101, 120.00, DateTime.UtcNow),
        new DataRecord<double>(102, 45.50, DateTime.UtcNow),
        new DataRecord<double>(103, -10.00, DateTime.UtcNow),  // invalid: negative
        new DataRecord<double>(104, 300.75, DateTime.UtcNow)
    };
}

// Validate every record; throw DataProcessingException on bad data.
// Returns only the valid records — errors are logged, never fatal.
List<DataRecord<double>> ValidateRecords(List<DataRecord<double>> records)
{
    List<DataRecord<double>> valid = new();

    foreach (DataRecord<double> record in records)
    {
        try
        {
            Validate(record);
            valid.Add(record);
        }
        catch (DataProcessingException ex)
        {
            // Catch narrowly, log, and CONTINUE — one bad record shouldn't
            // kill the whole pipeline. (Like a per-item try/catch in JS.)
            Console.WriteLine($"  [skip] {ex.Message}");
        }
    }

    return valid;
}

// Throws when the record's value is not usable.
void Validate(DataRecord<double> record)
{
    if (record.Value < 0)
    {
        throw new DataProcessingException(record.Id, $"negative value {record.Value}");
    }
}

// ----------------------------------------------------------------------------
// The generic processing pipeline — the heart of the project.
// ----------------------------------------------------------------------------
// T is constrained to IComparable<T> so LINQ's Min/Max/OrderBy work.
// The same method processes sensors, orders, or anything else.
void ProcessAndReport<T>(List<DataRecord<T>> records, T threshold, string label)
    where T : IComparable<T>
{
    // LINQ pipeline: filter → sort → project. Read it like English:
    // "from records, where value compares greater than threshold,
    //  ordered by value descending, select the record."
    List<DataRecord<T>> above = records
        .Where(r => r.Value.CompareTo(threshold) > 0)
        .OrderByDescending(r => r.Value)
        .ToList();

    Console.WriteLine($"  {label} above {threshold}: {above.Count} of {records.Count}");
    foreach (DataRecord<T> record in above)
    {
        Console.WriteLine($"    {record}");
    }

    PrintReport(records, label);
}

// Statistics report using LINQ aggregates (Count/Min/Max/Average/Sum).
void PrintReport<T>(List<DataRecord<T>> records, string label) where T : IComparable<T>
{
    if (records.Count == 0)
    {
        Console.WriteLine($"\n=== {label} ===\n  (no data)");
        return;
    }

    // For the numeric report we need Sum/Average, which require INumber<T>.
    // We can't compute those on an arbitrary IComparable<T>, so this
    // report only prints count/min/max — a nice example of how constraints
    // shape what you can do with T.
    List<T> values = records.Select(r => r.Value).ToList();

    Console.WriteLine($"\n=== {label} REPORT ===");
    Console.WriteLine($"  Count: {records.Count}");
    Console.WriteLine($"  Min:   {values.Min()}");
    Console.WriteLine($"  Max:   {values.Max()}");
    Console.WriteLine($"  First: {values.First()}");
    Console.WriteLine($"  Last:  {values.Last()}");
}