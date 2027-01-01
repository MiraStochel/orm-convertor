FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }
    public virtual string Name { get; set; } = null!;
}

public class User
{
    public virtual int UserId { get; set; }
    public virtual string Login { get; set; } = null!;
    public virtual int GroupId { get; set; }
    public virtual Group Group { get; set; } = null!;
}

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual int UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual int Quantity { get; set; }
}

public class Setting
{
    public virtual string Key { get; set; } = null!;
    public virtual string? Value { get; set; }
}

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>
  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" insert="false" update="false" />
  </class>
  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="String" length="200" />
  </class>
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryBlob" generated="always" insert="false" update="false" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateSQLQuery(
            "SELECT o.[OrderId], u.[Login] "
            + "FROM [{{schema}}].[Order] AS o "
            + "INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = o.[UserId] "
            + "INNER JOIN [{{schema}}].[Group] AS g ON g.[GroupId] = u.[GroupId] "
            + "WHERE g.[Name] = :groupName")
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] AS o
INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = o.[UserId]
INNER JOIN [{{schema}}].[Group] AS g ON g.[GroupId] = u.[GroupId]
WHERE g.[Name] = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateSQLQuery(
            "SELECT s.[Key], s.[Value] "
            + "FROM [{{schema}}].[Setting] AS s "
            + "WHERE s.[Key] = :key")
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] AS s
WHERE s.[Key] = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS Amount "
            + "FROM [{{schema}}].[Order] AS o");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS Amount
FROM [{{schema}}].[Order] AS o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.[ProductId], p.[Version] "
            + "FROM [{{schema}}].[Products] AS p");
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[Version]
FROM [{{schema}}].[Products] AS p
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not confirmed by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four queries are written as native SQL (session.CreateSQLQuery) and not as HQL or LINQ. The entity names Order, User and Group and the property Key collide with HQL keywords, and the LINQ forms would need DTO types for the anonymous projections, which the required signature does not allow. Each query therefore returns object[] rows in the order of its SELECT list.",
    "NHibernate does not quote reserved words by itself, so the mappings use backtick quoting (NHibernate's explicit quoting) for the table names Group, User and Order, for the column Key and for the column 'Unit Price'. Value, Name, Login, Quantity and the other names are not reserved in T-SQL and are left unquoted.",
    "The input has no IDENTITY columns, so every identifier uses the 'assigned' generator.",
    "The foreign-key columns GroupId and UserId are mapped twice: once as writable scalar properties and once as read-only many-to-one associations (insert=false, update=false). This keeps the navigation properties of the input without a duplicate writable column.",
    "The rowversion column Version is mapped as a read-only property of type BinaryBlob with generated=\"always\"; a version element is not used because NHibernate accepts only numeric or timestamp types for it.",
    "The native SQL queries do not use ORDER BY because the source queries have none. The row order of the result is therefore not guaranteed to match the source, and the caller is assumed to compare rows independently of order.",
    "The decimal product Unit Price * Quantity is computed by SQL Server in decimal(21,2) (or the wider type EF Core produces); both give the same numeric values, so no explicit cast is written.",
    "Each query class is named <Query>Query (for example FindOrdersOfGroupQuery) and holds the method named after its file, as the example does. The .sql files repeat the SQL text that is inlined in the matching .cs file.",
    "The non-nullable reference properties of the input are kept as '= null!' initialisers; with nullable reference types enabled this yields no error. The nullable Value property is declared string?.",
    "No using directives are added to the entity file, because it uses no type outside the namespace; the query files carry only 'using NHibernate;'.",
    "The schema {{schema}} is written in the table attributes and in the SQL text, as the rules require; it is not replaced by this translation.",
    "Setting.Value is declared nullable and mapped without not-null, matching the nullable column in the input."
  ]
}
```