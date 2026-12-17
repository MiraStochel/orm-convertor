FILE: ShopQueries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class ShopQueries
{
    public static IEnumerable<dynamic> FindCustomersInCity(IDbConnection connection, string city) =>
        connection.Query(@"SELECT c.CustomerId, c.Name FROM {{schema}}.Customers AS c WHERE c.City = @city", new { city });
}
```
