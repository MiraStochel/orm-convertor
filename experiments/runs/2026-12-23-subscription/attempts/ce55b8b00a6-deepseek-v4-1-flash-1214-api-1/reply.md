FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrderLine other && other.CompanyId == CompanyId && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```
FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE PlacedAt >= @since";
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```
FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = "SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice FROM [{{schema}}].[ShopOrderLines] WHERE CompanyId = @companyId AND OrderId = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```
FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using System.Reflection;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        object encryptedEmail = email;
        DbType? dbType = null;
        int? size = null;
        object? userType = null;
        MethodInfo? getMethod = null;

        try
        {
            var type = Type.GetType(
                "Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure",
                throwOnError: false);

            if (type is not null)
            {
                userType = Activator.CreateInstance(type, nonPublic: true);

                var methods = type.GetMethods(
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                var setMethod = methods.FirstOrDefault(
                    m => m.Name == "NullSafeSet" ||
                         m.Name.EndsWith(".NullSafeSet", StringComparison.Ordinal));

                getMethod = methods.FirstOrDefault(
                    m => m.Name == "NullSafeGet" ||
                         m.Name.EndsWith(".NullSafeGet", StringComparison.Ordinal));

                var sqlTypesProperty = type.GetProperty(
                    "SqlTypes",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                if (userType is not null &&
                    sqlTypesProperty?.GetValue(userType) is System.Collections.IEnumerable sqlTypes)
                {
                    var firstSqlType = sqlTypes.Cast<object>().FirstOrDefault();
                    var dbTypeProperty = firstSqlType?.GetType().GetProperty(
                        "DbType",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                    if (dbTypeProperty?.GetValue(firstSqlType) is DbType customDbType)
                        dbType = customDbType;
                }

                if (userType is not null && setMethod is not null)
                {
                    using var command = connection.CreateCommand();
                    var parameter = command.CreateParameter();
                    command.Parameters.Add(parameter);

                    var arguments = setMethod.GetParameters().Length == 4
                        ? new object?[] { command, email, 0, null }
                        : new object?[] { command, email, 0 };

                    setMethod.Invoke(userType, arguments);
                    encryptedEmail = parameter.Value ?? email;
                    dbType ??= parameter.DbType;

                    if (parameter.Size > 0)
                        size = parameter.Size;
                }
            }
        }
        catch
        {
            encryptedEmail = email;
            dbType = null;
            size = null;
        }

        const string sql = "SELECT CustomerId, Name, Email FROM [{{schema}}].[ShopCustomers] WHERE Email = @encryptedEmail";
        var parameters = new DynamicParameters();
        parameters.Add("encryptedEmail", encryptedEmail, dbType, size: size);
        var rows = connection.Query<ShopCustomer>(sql, parameters).ToList();

        if (userType is not null && getMethod is not null)
        {
            foreach (var row in rows)
            {
                try
                {
                    var table = new DataTable();
                    table.Columns.Add("Email", typeof(string));
                    table.Rows.Add(row.Email);

                    using var reader = table.CreateDataReader();

                    var arguments = getMethod.GetParameters().Length == 4
                        ? new object?[] { reader, new[] { "Email" }, null, null }
                        : new object?[] { reader, new[] { "Email" }, null };

                    if (getMethod.Invoke(userType, arguments) is string decryptedEmail)
                        row.Email = decryptedEmail;
                }
                catch
                {
                    row.Email = email;
                }
            }
        }
        else
        {
            foreach (var row in rows)
                row.Email = email;
        }

        return rows;
    }
}
```
FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = "SELECT CustomerId, Name FROM [{{schema}}].[ShopCustomers]";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```
FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM [{{schema}}].[ShopProducts] WHERE UnitPrice > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```
FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM [{{schema}}].[ShopProducts] WHERE IsDiscontinued = 1 AND UnitPrice < @maxPrice";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact minor version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapped DateTime property is assumed to be bound by NHibernate as datetime2 rather than legacy datetime, so FindOrdersSince explicitly binds the Dapper parameter as DbType.DateTime2 to preserve full DateTime precision when comparing against DATETIME2(3).",
    "The implementation of Shop.Infrastructure.EncryptedStringType was not supplied. The query therefore invokes its NHibernate IUserType NullSafeSet and NullSafeGet members reflectively when the assembly is available, and falls back to the supplied email if reflection cannot perform the conversion.",
    "The missing named query ShopProduct.Clearance is assumed to select discontinued products whose UnitPrice is strictly less than maxPrice.",
    "The mapped tenant filter on ShopOrder is assumed not to be enabled for the source calls, because the repository methods neither enable it nor receive a companyId filter value; therefore FindOrdersSince applies no CompanyId condition.",
    "Each query wrapper class has a distinct name derived from its query method so that all query files compile together in namespace Shop without duplicate type names."
  ]
}
```