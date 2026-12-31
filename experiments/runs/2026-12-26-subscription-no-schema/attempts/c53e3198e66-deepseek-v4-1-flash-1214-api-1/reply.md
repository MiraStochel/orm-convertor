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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">
  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="identity" />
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
                "SELECT o.[OrderId], u.[Login] " +
                "FROM [{{schema}}].[Order] o " +
                "INNER JOIN [{{schema}}].[User] u ON u.[UserId] = o.[UserId] " +
                "INNER JOIN [{{schema}}].[Group] g ON g.[GroupId] = u.[GroupId] " +
                "WHERE g.[Name] = :groupName")
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login] FROM [{{schema}}].[Order] o INNER JOIN [{{schema}}].[User] u ON u.[UserId] = o.[UserId] INNER JOIN [{{schema}}].[Group] g ON g.[GroupId] = u.[GroupId] WHERE g.[Name] = :groupName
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
                "SELECT s.[Key], s.[Value] FROM [{{schema}}].[Setting] s WHERE s.[Key] = :key")
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value] FROM [{{schema}}].[Setting] s WHERE s.[Key] = :key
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
            "SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] FROM [{{schema}}].[Order] o");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] FROM [{{schema}}].[Order] o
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
            "SELECT p.[ProductId], p.[Version] FROM [{{schema}}].[Products] p");
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[Version] FROM [{{schema}}].[Products] p
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext is represented by the NHibernate mappings and the caller-supplied ISession, since the answer format has no DbContext role.",
    "Native SQL queries are used so that SQL Server semantics, column types and projection order match the EF Core queries directly; the SQL text is duplicated in the C# query and the SqlQuery file.",
    "Reserved-word and space-containing table and column names are quoted; the schema placeholder is used for every table reference.",
    "Integer primary keys use identity generation, the string Setting.Key uses assigned generation, and Product.Version is mapped as a binary byte[] property for reads.",
    "The source queries have no ordering, so no ORDER BY is added."
  ]
}
```