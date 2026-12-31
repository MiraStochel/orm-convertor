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
  <class name="Group" schema="{{schema}}" table="`Group`">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" schema="{{schema}}" table="`User`">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" insert="false" update="false" />
  </class>

  <class name="Order" schema="{{schema}}" table="`Order`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Setting" schema="{{schema}}" table="`Setting`">
    <id name="Key" column="`Key`" type="String">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" schema="{{schema}}" table="`Products`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="Binary" not-null="true" />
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
                "SELECT [o].[OrderId] AS [OrderId], [u].[Login] AS [Login] FROM [{{schema}}].[Order] AS [o] INNER JOIN [{{schema}}].[User] AS [u] ON [o].[UserId] = [u].[UserId] INNER JOIN [{{schema}}].[Group] AS [g] ON [u].[GroupId] = [g].[GroupId] WHERE [g].[Name] = :groupName")
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT [o].[OrderId] AS [OrderId], [u].[Login] AS [Login]
FROM [{{schema}}].[Order] AS [o]
INNER JOIN [{{schema}}].[User] AS [u] ON [o].[UserId] = [u].[UserId]
INNER JOIN [{{schema}}].[Group] AS [g] ON [u].[GroupId] = [g].[GroupId]
WHERE [g].[Name] = :groupName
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
                "SELECT [s].[Key] AS [Key], [s].[Value] AS [Value] FROM [{{schema}}].[Setting] AS [s] WHERE [s].[Key] = :key")
            .SetParameter("key", key);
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

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT [o].[OrderId] AS [OrderId], [o].[Unit Price] * [o].[Quantity] AS [Amount] FROM [{{schema}}].[Order] AS [o]");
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

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT [p].[ProductId] AS [ProductId], [p].[Version] AS [Version] FROM [{{schema}}].[Products] AS [p]");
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries were translated as native SQL through ISession.CreateSQLQuery so that reserved T-SQL identifiers and the exact projection order are preserved; each C# query embeds the same statement placed in its SqlQuery file.",
    "No ORDER BY was added because none of the source queries specifies one.",
    "The primary-key generators are mapped as assigned because the tables already exist and no write operations are translated.",
    "The SQL Server ROWVERSION column is mapped as an ordinary Binary property because it is only read and returned as a projection.",
    "Both scalar foreign-key properties and many-to-one associations are mapped to the same columns; the many-to-one associations are read-only to avoid duplicate writes.",
    "The schema mapping attribute is left unquoted while table and column identifiers use NHibernate backtick quoting, relying on {{schema}} being replaced by a valid schema identifier before compilation."
  ]
}
```