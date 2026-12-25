# Chapter 3 Final Project - Data Processor

## Project overview

Build a console-based **Data Processor** that demonstrates advanced C# concepts:

- Generics
- LINQ
- Async/await
- Exception handling

## What the application does

The Data Processor reads data from multiple sources (simulated), processes it using LINQ, and handles errors gracefully. It demonstrates:

1. Reading data asynchronously
2. Processing data with LINQ
3. Using generics for reusable processing logic
4. Handling exceptions when data is invalid

## Requirements

### Data model

- A generic `DataRecord<T>` class with:
  - An `Id` (int)
  - A `Value` (of type T)
  - A `Timestamp` (DateTime)

- A custom exception `DataProcessingException` for invalid data

### Features

1. **Load Data**
   - Simulate loading data from multiple sources (use `Task.Delay` to simulate I/O)
   - Return a `List<DataRecord<T>>`

2. **Process Data**
   - Use LINQ to filter, transform, and aggregate the data
   - Example: filter records where Value > threshold, then sum or average

3. **Handle Errors**
   - Some records may have invalid data (e.g., negative values)
   - Throw `DataProcessingException` for invalid records
   - Catch and log the error, continue processing valid records

4. **Generate Report**
   - Create a summary report with statistics (count, average, min, max)
   - Display the report

## Starter code

This folder should contain:

- A console project scaffolded with `dotnet new console`
- A `DataRecord.cs` file with the generic class
- A `DataProcessingException.cs` file for the custom exception
- `Program.cs` with the main application logic

## How to run

```bash
dotnet run
```

## Learning objectives

By completing this project, you will have practiced:

- Using generics to create reusable data structures
- Writing LINQ queries to process collections
- Using `async`/`await` for simulated I/O
- Creating and handling custom exceptions
- Combining multiple advanced C# concepts

## Next steps

After completing this project, you are ready for [Chapter 4 - Building Web APIs with ASP.NET Core](../Chapter%204%20-%20Building%20Web%20APIs%20with%20ASP.NET%20Core/Readme.md).