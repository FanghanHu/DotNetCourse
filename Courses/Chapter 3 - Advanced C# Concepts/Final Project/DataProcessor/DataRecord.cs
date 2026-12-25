// ============================================================================
// Chapter 3 Final Project — DataRecord.cs
// ============================================================================
// A GENERIC data record: one type for any value type.
//
// Concepts demonstrated:
//   - generics: DataRecord<T> works with int, double, string, ...
//   - constraints: `where T : IComparable<T>` lets us compare values
//   - init-only properties: the record is immutable after creation
// ============================================================================

namespace DataProcessor;

// ----------------------------------------------------------------------------
// The generic record type.
//
// TypeScript comparison:
//   interface DataRecord<T> {
//     id: number;
//     value: T;
//     timestamp: Date;
//   }
//
// The constraint `where T : IComparable<T>` guarantees T supports
// CompareTo — needed by the LINQ Min/Max/OrderBy operations in Program.cs.
// ----------------------------------------------------------------------------
public class DataRecord<T> where T : IComparable<T>
{
    public int Id { get; init; }
    public T Value { get; init; } = default!;
    public DateTime Timestamp { get; init; }

    public DataRecord(int id, T value, DateTime timestamp)
    {
        Id = id;
        Value = value;
        Timestamp = timestamp;
    }

    // Generated-style ToString (we write it manually to control the format):
    public override string ToString()
        => $"#{Id}: {Value} @ {Timestamp:HH:mm:ss}";
}

// ----------------------------------------------------------------------------
// The custom exception — carries the offending record's data so callers
// can log or skip it without re-parsing a message string.
// ----------------------------------------------------------------------------
public class DataProcessingException : Exception
{
    public int RecordId { get; }

    public DataProcessingException(int recordId, string reason)
        : base($"Record #{recordId} is invalid: {reason}")
    {
        RecordId = recordId;
    }
}