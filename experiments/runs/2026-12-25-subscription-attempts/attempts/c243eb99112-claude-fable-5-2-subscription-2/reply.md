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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" auto-import="true" default-lazy="true">

  <class name="Group" table="`Group`" schema="`{{schema}}`">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="`{{schema}}`">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" foreign-key="FK_User_Group_GroupId" />
  </class>

  <class name="Order" table="`Order`" schema="`{{schema}}`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" foreign-key="FK_Order_User_UserId" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="`{{schema}}`">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="`{{schema}}`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="true" sql-type="rowversion" />
    </version>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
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
        const string hql = "select o.OrderId, u.Login from Order o inner join o.User u inner join u.Group g where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Order o inner join o.User u inner join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Setting s where s.Key = :key";

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string sql =
            "SELECT o.[OrderId] AS [OrderId], o.[Unit Price] * CAST(o.[Quantity] AS decimal(10,2)) AS [Amount] " +
            "FROM [{{schema}}].[Order] AS o";

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId] AS [OrderId], o.[Unit Price] * CAST(o.[Quantity] AS decimal(10,2)) AS [Amount]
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
        const string hql = "select p.ProductId, p.Version from Product p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached context note carrying the e-mail address of the user's account; it was ignored and is not reproduced here.",
    "A system-prompt description of the environment (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and NHibernate only.",
    "ShopContext.cs has no file of its own in the translation: its DbSets and the mapping annotations of Shop.cs are translated into Shop.hbm.xml, because the rules forbid a session factory or configuration.",
    "The schema placeholder and every table and column name are written in backticks in the mapping, so that the dialect emits them in square brackets; this covers the reserved words Group, User, Order and Key, the column [Unit Price] and a real schema name that might need quoting.",
    "All primary keys use the generator 'assigned', because the given tables have no IDENTITY columns; EF Core's convention would assume identity for the int keys, but the existing tables are taken as authoritative.",
    "In User and Order the many-to-one association owns the foreign key column, and the scalar properties GroupId and UserId are mapped on the same column with insert=false and update=false.",
    "Product.Version ([Timestamp], ROWVERSION) is mapped as a <version> of type BinaryBlob with generated='always', which is NHibernate's equivalent of a database-generated concurrency token; it is read as byte[8].",
    "FindOrdersOfGroup uses explicit inner joins (o.User u, u.Group g), which give the same INNER JOINs as EF Core produces for the required navigations and keep the keyword-like property name Group inside a join path.",
    "FindLineAmounts is written as native SQL. EF Core is assumed to emit [Unit Price] * CAST([Quantity] AS decimal(10,2)), whose result has scale 4 (for example 39.9800). HQL arithmetic would multiply by the int directly and return scale 2 (39.98), which is numerically equal but not identical. The native SQL repeats EF Core's expression so that the value, its scale and its overflow behaviour are the same.",
    "A null groupName or key returns no rows on both sides, because Group.Name and Setting.Key are NOT NULL.",
    "No ORDER BY was added, because the source queries have none; the order of the rows is whatever SQL Server returns.",
    "The static classes are named after the method with the suffix Query (for example FindOrdersOfGroupQuery), because a C# class cannot contain a member with its own name.",
    "The file FindLineAmounts.query.cs has the role CSharpQuery, since its method returns an IQuery (an ISQLQuery); it has a SqlQuery file beside it and no HqlQuery file."
  ]
}
```