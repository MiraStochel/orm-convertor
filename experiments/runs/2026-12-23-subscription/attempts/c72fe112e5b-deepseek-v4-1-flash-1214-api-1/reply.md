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
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="`GroupId`" insert="false" update="false" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="`UserId`" insert="false" update="false" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="Binary" length="8" not-null="true" />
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
            "select o.[OrderId], u.[Login] "
            + "from [{{schema}}].[Order] o "
            + "inner join [{{schema}}].[User] u on u.[UserId] = o.[UserId] "
            + "inner join [{{schema}}].[Group] g on g.[GroupId] = u.[GroupId] "
            + "where g.[Name] = :groupName")
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
select o.[OrderId], u.[Login]
from [{{schema}}].[Order] o
inner join [{{schema}}].[User] u on u.[UserId] = o.[UserId]
inner join [{{schema}}].[Group] g on g.[GroupId] = u.[GroupId]
where g.[Name] = :groupName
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
            "select s.[Key], s.[Value] "
            + "from [{{schema}}].[Setting] s "
            + "where s.[Key] = :key")
            .SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
select s.[Key], s.[Value]
from [{{schema}}].[Setting] s
where s.[Key] = :key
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
            "select o.[OrderId], o.[Unit Price] * o.[Quantity] as [Amount] "
            + "from [{{schema}}].[Order] o");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
select o.[OrderId], o.[Unit Price] * o.[Quantity] as [Amount]
from [{{schema}}].[Order] o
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
            "select p.[ProductId], p.[Version] "
            + "from [{{schema}}].[Products] p");
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
select p.[ProductId], p.[Version]
from [{{schema}}].[Products] p
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core DbContext is represented by the NHibernate mappings; no separate context class is emitted because the answer format defines no role for it.",
    "Because the supplied primary-key columns have no IDENTITY property, all integer primary keys and the string primary key use the assigned generator.",
    "Product.Version is the SQL Server rowversion column and is mapped as an 8-byte binary property rather than as an NHibernate version property.",
    "The foreign-key scalar properties are mapped alongside read-only many-to-one associations using the same columns, preserving both the scalar and navigation properties of the input entities.",
    "All four queries are translated to native T-SQL so reserved identifiers and the rowversion projection are handled explicitly; each has a companion SqlQuery file.",
    "Query classes use the Query suffix while query methods keep the exact names from the input, and the C# query files retain the input file names."
  ]
}
```