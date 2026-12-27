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

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" type="int">
      <column name="`GroupId`" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string">
      <column name="`Name`" length="50" not-null="true" />
    </property>
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" type="int">
      <column name="`UserId`" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Login" type="string">
      <column name="`Login`" length="50" not-null="true" />
    </property>
    <property name="GroupId" type="int" insert="false" update="false">
      <column name="`GroupId`" not-null="true" />
    </property>
    <many-to-one name="Group" class="Group" not-null="true">
      <column name="`GroupId`" not-null="true" />
    </many-to-one>
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" type="int">
      <column name="`OrderId`" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="UserId" type="int" insert="false" update="false">
      <column name="`UserId`" not-null="true" />
    </property>
    <many-to-one name="User" class="User" not-null="true">
      <column name="`UserId`" not-null="true" />
    </many-to-one>
    <property name="UnitPrice" type="decimal">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" type="int">
      <column name="`Quantity`" not-null="true" />
    </property>
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" type="string">
      <column name="`Key`" length="50" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Value" type="string">
      <column name="`Value`" length="200" not-null="false" />
    </property>
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="`ProductId`" not-null="true" />
      <generator class="identity" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="false" sql-type="timestamp" />
    </version>
    <property name="Name" type="string">
      <column name="`Name`" length="100" not-null="true" />
    </property>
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
        const string hql =
            "select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName, NHibernateUtil.String);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql =
            "select s.Key, s.Value from Setting s where s.Key = :key";

        return session.CreateQuery(hql)
            .SetParameter("key", key, NHibernateUtil.String);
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
            "FROM {{schema}}.[Order] AS o";

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId] AS [OrderId], o.[Unit Price] * CAST(o.[Quantity] AS decimal(10,2)) AS [Amount] FROM {{schema}}.[Order] AS o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql =
            "select p.ProductId, p.Version from Product p";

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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached account context containing the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and NHibernate only.",
    "ShopContext.cs has no NHibernate counterpart as a class: its DbSets are replaced by the mapping document Shop.hbm.xml, because the task forbids a session factory or configuration.",
    "All five entity classes stay in one file, Shop.cs, as in the input; the query files keep their input names (*.query.cs).",
    "Each query method sits in a static class named <MethodName>Query, because a C# class cannot have a member with its own name.",
    "The schema is written unquoted (schema=\"{{schema}}\" and {{schema}}.[Order]), assuming the real schema name is a regular T-SQL identifier that needs no quoting.",
    "All table and column names are quoted with backticks in the mapping, so NHibernate emits them in brackets; this is needed for the reserved words Group, User, Order and Key and for the column 'Unit Price'.",
    "The int keys (GroupId, UserId, OrderId, ProductId) are assumed to be IDENTITY columns, as EF Core convention makes them; Setting.Key is an assigned string key.",
    "The foreign key columns are User.GroupId and Order.UserId (EF Core convention), both NOT NULL; each is mapped twice, as a read-only scalar property and as a writable many-to-one, so the entity keeps both properties.",
    "Product.Version ([Timestamp]) is a rowversion column, mapped as <version type=\"BinaryBlob\" generated=\"always\">; the query returns it as byte[] of 8 bytes.",
    "FindLineAmounts is written as native SQL. EF Core is assumed to emit [Unit Price] * CAST([Quantity] AS decimal(10,2)), which gives a decimal of scale 4; plain HQL (UnitPrice * Quantity) would give scale 2, and an HQL cast cannot carry precision and scale. The native statement reproduces the EF SQL so the values match including scale.",
    "The source queries have no ORDER BY, so none was added; row order is assumed not to matter to the comparison.",
    "String parameters are bound as NHibernateUtil.String (nvarchar), matching the nvarchar columns EF Core assumes for string properties; a null argument returns no rows in both versions because the compared columns are NOT NULL."
  ]
}
```