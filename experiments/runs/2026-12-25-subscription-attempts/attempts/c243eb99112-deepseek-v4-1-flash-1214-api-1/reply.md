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
  <class name="Shop.Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Shop.Group" column="`GroupId`" not-null="true" insert="false" update="false" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" />
    <many-to-one name="User" class="Shop.User" column="`UserId`" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Shop.Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>

  <class name="Shop.Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="Binary" length="8" not-null="true" generated="always" />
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
        const string sql = "SELECT o.[OrderId], u.[Login] FROM [{{schema}}].[Order] AS o INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = o.[UserId] INNER JOIN [{{schema}}].[Group] AS g ON g.[GroupId] = u.[GroupId] WHERE g.[Name] = :groupName";
        return session.CreateSQLQuery(sql).SetParameter("groupName", groupName);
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
        const string sql = "SELECT s.[Key], s.[Value] FROM [{{schema}}].[Setting] AS s WHERE s.[Key] = :key";
        return session.CreateSQLQuery(sql).SetParameter("key", key);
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
        const string sql = "SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS [Amount] FROM [{{schema}}].[Order] AS o";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS [Amount]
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
        const string sql = "SELECT p.[ProductId], p.[Version] FROM [{{schema}}].[Products] AS p";
        return session.CreateSQLQuery(sql);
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext is not emitted because the answer format has no DbContext role; the caller-provided ISession replaces it.",
    "All four queries are translated to native SQL, with parameter names preserved and projections returned in the source member order.",
    "Primary-key generators are mapped as assigned because the existing tables have no IDENTITY columns and the translated queries only read data.",
    "Foreign-key scalar properties are mapped together with their navigation properties; the many-to-one mappings are read-only to avoid duplicate writable mappings of the same column.",
    "Product.Version is mapped as a database-generated binary rowversion property.",
    "No ORDER BY is added because the source queries specify none; the native SQL preserves the source join order.",
    "The schema is written as {{schema}} in mapping schema attributes and as [{{schema}}] in native SQL."
  ]
}
```