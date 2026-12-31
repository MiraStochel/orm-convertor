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
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="`UserId`" not-null="true" />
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="Binary" not-null="true" insert="false" update="false" />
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
        return session.CreateSQLQuery(
                "SELECT o.[OrderId], u.[Login] FROM [{{schema}}].[Order] o INNER JOIN [{{schema}}].[User] u ON u.[UserId] = o.[UserId] INNER JOIN [{{schema}}].[Group] g ON g.[GroupId] = u.[GroupId] WHERE g.[Name] = :groupName")
            .SetParameter("groupName", groupName, NHibernateUtil.String);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] o
INNER JOIN [{{schema}}].[User] u ON u.[UserId] = o.[UserId]
INNER JOIN [{{schema}}].[Group] g ON g.[GroupId] = u.[GroupId]
WHERE g.[Name] = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateSQLQuery(
                "SELECT s.[Key], s.[Value] FROM [{{schema}}].[Setting] s WHERE s.[Key] = :key")
            .SetParameter("key", key, NHibernateUtil.String);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] s
WHERE s.[Key] = :key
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
            "SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS [Amount] FROM [{{schema}}].[Order] o");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS [Amount]
FROM [{{schema}}].[Order] o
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
            "SELECT p.[ProductId], p.[Version] FROM [{{schema}}].[Products] p");
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[Version]
FROM [{{schema}}].[Products] p
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact API snapshot/version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal token {{schema}} is preserved so that the caller can replace it with the real schema.",
    "ShopContext has no separate NHibernate counterpart; the supplied ISession replaces the EF Core context.",
    "Because the existing tables have no IDENTITY or sequence, NHibernate identifiers use the assigned generator.",
    "The SQL Server ROWVERSION column is mapped as a read-only Binary property, and foreign-key scalar properties are read-only alongside writable many-to-one associations to avoid duplicate column writes.",
    "Native SQL is used for all four queries so that T-SQL join, arithmetic, null, and rowversion projection behavior is preserved; no ORDER BY is added because the source queries have none."
  ]
}
```