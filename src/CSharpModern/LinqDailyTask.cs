
using System;
using System.Collections.Generic;
using System.Linq;

public class LinqDailyTask
{
  // 1. Enum MovementType
  private enum MovementType
  {
    In,
    Out
  }

  // 2. Record StockMovement
  private record StockMovement(
      string Id,
      string Product,
      MovementType Type,
      int Quantity,
      DateTime Date
  );

  public static void Run()
  {
    Console.WriteLine("\n===== LINQ DAILY TASK 2 =====");

    // 3. Dummy Data
    List<StockMovement> stockMovements = new()
        {
            new("SM001", "Laptop", MovementType.In, 10, new DateTime(2026, 11, 1)),
            new("SM002", "Laptop", MovementType.Out, 3, new DateTime(2026, 11, 2)),
            new("SM003", "Mouse", MovementType.In, 50, new DateTime(2026, 11, 3)),
            new("SM004", "Mouse", MovementType.Out, 10, new DateTime(2026, 11, 4)),
            new("SM005", "Keyboard", MovementType.In, 25, new DateTime(2026, 11, 5)),
            new("SM006", "Keyboard", MovementType.Out, 5, new DateTime(2026, 11, 6)),
            new("SM007", "Monitor", MovementType.In, 15, new DateTime(2026, 11, 7)),
            new("SM008", "Monitor", MovementType.Out, 4, new DateTime(2026, 11, 8)),
            new("SM009", "Laptop", MovementType.In, 5, new DateTime(2026, 11, 9)),
            new("SM010", "Mouse", MovementType.Out, 8, new DateTime(2026, 11, 10)),
            new("SM011", "Keyboard", MovementType.In, 12, new DateTime(2026, 11, 11)),
            new("SM012", "Monitor", MovementType.Out, 2, new DateTime(2026, 11, 12))
        };

    // 4. Display Stock Movements
    Console.WriteLine("\n--- STOCK MOVEMENTS ---");

    foreach (var movement in stockMovements)
    {
      Console.WriteLine(
          $"{movement.Id} | {movement.Product} | " +
          $"{movement.Type} | {movement.Quantity} | " +
          $"{movement.Date:dd/MM/yyyy}"
      );
    }

    // 5. Calculate Stock Balance Per Product
    Console.WriteLine("\n--- STOCK BALANCE PER PRODUCT ---");

    var saldoPerProducts = stockMovements
        .GroupBy(s => s.Product)
        .Select(group => new
        {
          Product = group.Key,

          StockIn = group
                .Where(s => s.Type == MovementType.In)
                .Sum(s => s.Quantity),

          StockOut = group
                .Where(s => s.Type == MovementType.Out)
                .Sum(s => s.Quantity),

          Balance = group.Sum(s =>
                  s.Type == MovementType.In
                      ? s.Quantity
                      : -s.Quantity
            )
        })
        .OrderBy(result => result.Balance)
        .ToList();

    foreach (var product in saldoPerProducts)
    {
      Console.WriteLine(
          $"{product.Product,-10} | " +
          $"In: {product.StockIn,3} | " +
          $"Out: {product.StockOut,3} | " +
          $"Balance: {product.Balance,3}"
      );
    }

    // 6. Products Below Minimum Stock
    Console.WriteLine("\n--- BELOW MINIMUM STOCK ---");

    int minimumStock = 10;

    var lowStockProducts = saldoPerProducts
        .Where(product => product.Balance < minimumStock);

    foreach (var product in lowStockProducts)
    {
      Console.WriteLine(
          $"{product.Product} | Balance: {product.Balance}"
      );
    }

    // 7. Deferred Execution Experiment
    Console.WriteLine("\n--- DEFERRED EXECUTION ---");

    var numbers = new List<int> { 1, 2, 3, 4, 5 };

    var query = numbers.Where(number =>
    {
      Console.WriteLine($"Filtering number: {number}");
      return number > 2;
    });

    // Query declaration does not execute Where().
    Console.WriteLine("\nQuery created.");

    // First enumeration
    Console.WriteLine("\nFirst enumeration:");

    foreach (var number in query)
    {
      Console.WriteLine($"Result: {number}");
    }

    // Second enumeration
    Console.WriteLine("\nSecond enumeration:");

    foreach (var number in query)
    {
      Console.WriteLine($"Result: {number}");
    }

    // Add new data
    numbers.Add(6);

    // Third enumeration after adding data
    Console.WriteLine("\nThird enumeration after adding 6:");

    foreach (var number in query)
    {
      Console.WriteLine($"Result: {number}");
    }

    // Materialize query using ToList()
    var materializedQuery = numbers
        .Where(number =>
        {
          Console.WriteLine($"ToList filtering: {number}");
          return number > 2;
        })
        .ToList();

    Console.WriteLine("\nToList() completed.");

    // Add another number after ToList()
    numbers.Add(7);

    // Enumerate materialized query
    Console.WriteLine("\nEnumeration after ToList():");

    foreach (var number in materializedQuery)
    {
      Console.WriteLine($"Result: {number}");
    }

    // 8. Deferred Execution Findings:
    //
    // 1. Creating query:
    //    Where() is not executed. No filtering messages appear.
    //
    // 2. First enumeration:
    //    Where() executes 5 times because numbers contains 5 items.
    //
    // 3. Second enumeration:
    //    Where() executes another 5 times.
    //    The query is executed again, not cached.
    //
    // 4. After adding number 6:
    //    Where() executes 6 times.
    //    The new item is included because the query is deferred.
    //
    // 5. Calling ToList():
    //    Where() executes immediately 6 times.
    //    The results are stored in a new List<int>.
    //
    // 6. After adding number 7:
    //    Enumerating materializedQuery does not execute Where() again.
    //    Number 7 is not included because ToList() already materialized
    //    the query before number 7 was added.
  }
}
