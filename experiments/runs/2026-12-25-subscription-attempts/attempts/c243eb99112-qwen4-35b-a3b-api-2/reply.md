FILE: Group.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Shop;

public class User
{
    public virtual int UserId { get; set; }

    public virtual string Login { get; set; } = null!;

    public virtual int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual int UserId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual int Quantity { get; set; }
}
```

FILE: Setting.cs | CSharpEntity
```csharp
namespace Shop;

public class Setting
{
    public virtual string Key { get; set; } = null!;

    public virtual string? Value { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int ProductId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual byte[] Version { get; set; } = null!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop"
                   auto-import="true"
                   default-lazy="false">

  <class name="Group" table="[{{schema}}].[Group]">
    <id name="GroupId" column="[GroupId]">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="[Name]" type="String" length="50" not-null="true"/>
  </class>

  <class name="User" table="[{{schema}}].[User]">
    <id name="UserId" column="[UserId]">
      <generator class="assigned"/>
    </id>
    <property name="Login" column="[Login]" type="String" length="50" not-null="true"/>
    <property name="GroupId" column="[GroupId]" not-null="true"/>
    <many-to-one name="Group" class="Group" column="[GroupId]"
                 not-null="true" insert="false" update="false" lazy="false"/>
  </class>

  <class name="Order" table="[{{schema}}].[Order]">
    <id name="OrderId" column="[OrderId]">
      <generator class="assigned"/>
    </id>
    <property name="UserId" column="[UserId]" not-null="true"/>
    <property name="UnitPrice" column="[Unit Price]" type="Decimal"
              precision="10" scale="2" not-null="true"/>
    <property name="Quantity" column="[Quantity]" not-null="true"/>
    <many-to-one name="User" class="User" column="[UserId]"
                 not-null="true" insert="false" update="false" lazy="false"/>
  </class>

  <class name="Setting" table="[{{schema}}].[Setting]">
    <id name="Key" column="[Key]" type="String" length="50">
      <generator class="assigned"/>
    </id>
    <property name="Value" column="[Value]" type="String" length="200"/>
  </class>

  <class name="Product" table="[{{schema}}].[Products]">
    <id name="ProductId" column="[ProductId]">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="[Name]" type="String" length="100" not-null="true"/>
    <property name="Version" column="[Version]" type="Binary" length="8" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroup
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        string sql = @"SELECT [o].[OrderId] AS [OrderId], [u].[Login] AS [Login]
FROM [{{schema}}].[Order] AS [o]
INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [o].[UserId]
INNER JOIN [{{schema}}].[Group] AS [g] ON [g].[GroupId] = [u].[GroupId]
WHERE [g].[Name] = :groupName";

        return session.CreateSQLQuery(sql).SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT [o].[OrderId] AS [OrderId], [u].[Login] AS [Login]
FROM [{{schema}}].[Order] AS [o]
INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [o].[UserId]
INNER JOIN [{{schema}}].[Group] AS [g] ON [g].[GroupId] = [u].[GroupId]
WHERE [g].[Name] = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValue
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        string sql = @"SELECT [s].[Key] AS [Key], [s].[Value] AS [Value]
FROM [{{schema}}].[Setting] AS [s]
WHERE [s].[Key] = :key";

        return session.CreateSQLQuery(sql).SetString("key", key);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT [s].[Key] AS [Key], [s].[Value] AS [Value]
FROM [{{schema}}].[Setting] AS [s]
WHERE [s].[Key] = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmounts
{
    public static IQuery FindLineAmounts(ISession session)
    {
        string sql = @"SELECT [o].[OrderId] AS [OrderId], [o].[Unit Price] * [o].[Quantity] AS [Amount]
FROM [{{schema}}].[Order] AS [o]";

        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT [o].[OrderId] AS [OrderId], [o].[Unit Price] * [o].[Quantity] AS [Amount]
FROM [{{schema}}].[Order] AS [o]
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersions
{
    public static IQuery FindProductVersions(ISession session)
    {
        string sql = @"SELECT [p].[ProductId] AS [ProductId], [p].[Version] AS [Version]
FROM [{{schema}}].[Products] AS [p]";

        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT [p].[ProductId] AS [ProductId], [p].[Version] AS [Version]
FROM [{{schema}}].[Products] AS [p]
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this assistant interface, model name reported as best known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart among the allowed roles (CSharpEntity, XML, CSharpQuery, CSharpLinqQuery, HqlQuery, SqlQuery), so it was not emitted; the ISession parameter of each query method replaces the DbContext, and its DbSets are replaced by the mapped entity classes in Shop.hbm.xml.",
    "All four queries are written as native SQL (ISession.CreateSQLQuery) instead of HQL/LINQ: 'Order' and 'Group' are reserved words both in T-SQL and in the HQL/Query Lexer, and with hbm2ddl.keywords = none NHibernate does not quote them, so HQL-generated SQL would be invalid. Native SQL keeps the exact projection order, the exact column list and the bracket quoting under our control.",
    "Because hbm2ddl.keywords = none, every table and column name is written explicitly with T-SQL bracket quoting - in the mapping's table/column attributes (the schema is embedded in the table attribute, e.g. table=\"[{{schema}}].[Order]\", so no separate schema attribute and no dialect qualification is involved) and in the SQL text.",
    "The mapping document carries no assembly attribute, as the rules require; the caller supplies the assembly that holds the Shop.* classes.",
    "The entity classes are mapped with the id generators 'assigned' and with insert=\"false\" update=\"false\" on the many-to-one associations; the scalar GroupId/UserId properties and the associations share the foreign-key columns. No query in the input writes, so no INSERT/UPDATE SQL is generated; the duplicate column mapping therefore never reaches the database.",
    "Product.Version (SQL Server ROWVERSION, EF [Timestamp]) is mapped as an ordinary property of NHibernate type Binary with length 8, not with a <version> element: NHibernate's 'Timestamp' type maps to System.DateTime, and the input only reads this column. The native query returns the rowversion value as byte[], the same as EF Core.",
    "Order.UnitPrice is mapped as Decimal with precision 10 and scale 2, matching the column type and EF's [Precision(10, 2)].",
    "FindOrdersOfGroup uses INNER JOINs: the source navigation chain o.User.Group.Name passes through required (non-nullable) reference navigations and the foreign keys are enforced by the schema, so left joins would return the same rows.",
    "No ORDER BY was added to any query, because the source LINQ queries carry none; rows are expected to be compared as the same multiset (or in the same natural order).",
    "String parameters are bound with IQuery.SetString(name, value) so that the parameter is typed as a string without a user-supplied type name.",
    "The .sql files hold the SQL text exactly as embedded in the corresponding C# files; they are documentation of the statement and are not read at run time, since a .sql file is not compiled into the assembly."
  ]
}
```