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
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">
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
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" />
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
    <property name="Version" column="Version" not-null="true" />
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
        var q = session.CreateSQLQuery(@"SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] o
JOIN [{{schema}}].[User] u ON o.[UserId] = u.[UserId]
JOIN [{{schema}}].[Group] g ON u.[GroupId] = g.[GroupId]
WHERE g.[Name] = :groupName");
        q.SetParameter("groupName", groupName);
        return q;
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] o
JOIN [{{schema}}].[User] u ON o.[UserId] = u.[UserId]
JOIN [{{schema}}].[Group] g ON u.[GroupId] = g.[GroupId]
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
        var q = session.CreateSQLQuery(@"SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] s
WHERE s.[Key] = :key");
        q.SetParameter("key", key);
        return q;
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] s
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
        return session.CreateSQLQuery(@"SELECT o.[OrderId], o.[Unit Price] * o.[Quantity]
FROM [{{schema}}].[Order] o");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity]
FROM [{{schema}}].[Order] o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT p.[ProductId], p.[Version]
FROM [{{schema}}].[Products] p");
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
  "model": "OpenAI ChatGPT",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Navigation properties Group and User are retained on the entity classes but are not mapped, and the queries join through the scalar foreign-key columns.",
    "Reserved table and column names are explicitly quoted with backticks in the mapping and with SQL Server brackets in the native SQL queries.",
    "Product.Version is mapped without an explicit NHibernate type so that NHibernate infers the byte[] type for the rowversion column.",
    "The schema placeholder {{schema}} is used in the mapping schema attribute and in every native SQL table reference."
  ]
}
```