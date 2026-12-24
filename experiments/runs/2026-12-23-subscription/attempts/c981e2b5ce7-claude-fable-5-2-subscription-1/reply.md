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
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="`{{schema}}`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" not-null="true" />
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
      <column name="`Version`" sql-type="timestamp" />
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
    private const string Hql =
        "select o.OrderId, u.Login from Order o inner join o.User u inner join u.Group g where g.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupName", groupName, NHibernateUtil.String);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```text
select o.OrderId, u.Login from Order o inner join o.User u inner join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string Hql =
        "select s.Key, s.Value from Setting s where s.Key = :key";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(Hql)
            .SetParameter("key", key, NHibernateUtil.String);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```text
select s.Key, s.Value from Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Hql =
        "select o.OrderId, o.UnitPrice * o.Quantity from Order o";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```text
select o.OrderId, o.UnitPrice * o.Quantity from Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string Hql =
        "select p.ProductId, p.Version from Product p";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```text
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity, model name and an environment description (working directory, platform, shell, OS version, current date). Used only to fill in the 'model' field of this report; otherwise ignored.",
    "Context attached automatically by the interface with the user's account email address. Ignored and not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and EF Core 10 only.",
    "ShopContext.cs has no counterpart class in NHibernate: its DbSet declarations are replaced by the mapping document Shop.hbm.xml, and the session is supplied by the caller.",
    "The placeholder {{schema}} is replaced by the bare schema name without brackets. The schema and every table and column name are written in backticks so that NHibernate emits them in square brackets, which covers the reserved words Group, User, Order and Key, the column 'Unit Price' and a schema name that is not a regular identifier.",
    "The integer primary keys are mapped with the generator 'assigned', because the existing tables declare them as INT NOT NULL without IDENTITY, although the EF Core convention would treat them as identity columns. The four read-only queries are not affected.",
    "The foreign-key scalar properties User.GroupId and Order.UserId are mapped read-only (insert='false' update='false') beside the many-to-one associations on the same columns; the associations are the writable side.",
    "Product.Version ([Timestamp] on a ROWVERSION column) is mapped as a database-generated <version> of type BinaryBlob (generated='always', unsaved-value='null'), so it remains the optimistic concurrency token and is read as the 8-byte array.",
    "Order.UnitPrice is mapped as plain Decimal without precision and scale, on purpose: this keeps the property on NHibernate's built-in Decimal type, so the HQL product UnitPrice * Quantity is typed as Decimal and not as Int32. The precision 10,2 is fixed by the existing table, and no schema is generated.",
    "FindLineAmounts: EF Core emits [Unit Price] * CAST([Quantity] AS decimal(10,2)), which gives scale 4; the HQL emits [Unit Price] * [Quantity], which gives scale 2. The values are numerically identical and may differ only in trailing zeros (37.50 against 37.5000). The EF cast would also overflow for a Quantity of 100000000 or more, where the HQL does not. HQL cast cannot express decimal(10,2), so the cast was not reproduced.",
    "The string parameters groupName and key are bound as NHibernateUtil.String (nvarchar(4000)), so values are not truncated to the column length. A null argument returns no rows, as in the source, because the compared columns are NOT NULL.",
    "The static class of each query is named <MethodName>Query (for example FindOrdersOfGroupQuery), because C# does not allow a method with the name of its enclosing type; the method itself carries the name of the query.",
    "The queries have no ORDER BY, as in the source; the order of the rows is undefined in both.",
    "The HQL uses the unqualified entity names Order, User, Group, Setting and Product through the default auto-import of the mapping document, and relies on the NHibernate HQL parser accepting Order and Group as identifiers when no 'by' follows."
  ]
}
```