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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Group" table="`{{schema}}`.`Group`">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`{{schema}}`.`User`">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Shop.Order" table="`{{schema}}`.`Order`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Shop.Setting" table="`{{schema}}`.`Setting`">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>

  <class name="Shop.Product" table="`{{schema}}`.`Products`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="BinaryBlob" not-null="true" insert="false" update="false" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        IQuery query = session.CreateSQLQuery(
            "SELECT [o].[OrderId], [u].[Login] FROM [{{schema}}].[Order] AS [o] INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [o].[UserId] INNER JOIN [{{schema}}].[Group] AS [g] ON [g].[GroupId] = [u].[GroupId] WHERE [g].[Name] = :groupName");
        query.SetParameter("groupName", groupName);
        return query;
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT [o].[OrderId], [u].[Login] FROM [{{schema}}].[Order] AS [o] INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [o].[UserId] INNER JOIN [{{schema}}].[Group] AS [g] ON [g].[GroupId] = [u].[GroupId] WHERE [g].[Name] = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        IQuery query = session.CreateSQLQuery(
            "SELECT [s].[Key], [s].[Value] FROM [{{schema}}].[Setting] AS [s] WHERE [s].[Key] = :key");
        query.SetParameter("key", key);
        return query;
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT [s].[Key], [s].[Value] FROM [{{schema}}].[Setting] AS [s] WHERE [s].[Key] = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT [o].[OrderId], [o].[Unit Price] * [o].[Quantity] FROM [{{schema}}].[Order] AS [o]");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT [o].[OrderId], [o].[Unit Price] * [o].[Quantity] FROM [{{schema}}].[Order] AS [o]
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT [p].[ProductId], [p].[Version] FROM [{{schema}}].[Products] AS [p]");
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT [p].[ProductId], [p].[Version] FROM [{{schema}}].[Products] AS [p]
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four queries are translated as NHibernate native SQL queries so that SQL Server reserved table and column names and decimal multiplication semantics are preserved.",
    "The FK scalar properties User.GroupId and Order.UserId are mapped read-only alongside their many-to-one associations to avoid duplicate writable mappings of the same column.",
    "Product.Version is a read-only byte[] rowversion mapped using NHibernate's BinaryBlob type, which is a registered NHibernate type name for byte[] columns.",
    "The source queries have no explicit ordering, so no ORDER BY clause was added.",
    "The free-variable parameters groupName and key are treated as non-null strings."
  ]
}
```