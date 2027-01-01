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
    <id name="GroupId" column="GroupId" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="native" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="native" />
    </id>
    <property name="UserId" column="UserId" type="int" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryBlob" generated="always" insert="false" update="false" />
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
        const string hql = "select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :key";

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Shop.Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = "select p.ProductId, p.Version from Shop.Product p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no NHibernate counterpart in the answer: its DbSets are replaced by session-based queries, and no session factory or configuration is emitted, as the rules require. Its file is therefore not translated into a file of the answer.",
    "Entity classes are kept in one file, Shop.cs, and mapped in one mapping document, Shop.hbm.xml, without an assembly attribute. Entity names are the full class names (Shop.Group, Shop.User, Shop.Order, Shop.Setting, Shop.Product).",
    "Table and column names that are reserved words or contain a space or are risky (Group, User, Order, Key, Value, 'Unit Price') are quoted with backticks, which NHibernate turns into bracket quoting for SQL Server. Other names are left plain. The schema is written as {{schema}} and not quoted.",
    "Every query class is named with a Query suffix (for example FindOrdersOfGroupQuery) because a class and a method of the same name are not legal in C#.",
    "HQL uses fully qualified entity names (Shop.Order, Shop.Group is not used in queries) so that the keyword-like names Order and Group do not clash with HQL keywords; the dotted property names Key and Value are assumed to be accepted after a dot.",
    "Navigations are joined with explicit inner joins in FindOrdersOfGroup. This matches EF Core, which uses inner joins for required relationships; the foreign-key columns GroupId and UserId are non-nullable in the entities.",
    "The scalar foreign-key properties UserId (Order) and GroupId (User) are mapped read-only (insert and update false) beside the many-to-one navigation on the same column.",
    "UnitPrice is mapped as Decimal with precision 10 and scale 2, matching the [Precision(10, 2)] attribute. The product UnitPrice * Quantity is assumed to be typed as decimal by NHibernate's arithmetic type promotion, so no cast is added; the result is assumed to have the same numeric value as EF's decimal(21,2) result.",
    "Product.Version, a [Timestamp] rowversion, is mapped as BinaryBlob with generated always and insert and update false. It is read as a byte array, and rows are compared by byte content.",
    "Identifier generators are native for identity columns and assigned for Setting.Key, since the queries never insert. They have no effect on reads.",
    "Non-nullable C# string properties are mapped with not-null true; Setting.Value is nullable and is not marked not-null.",
    "Query methods take ISession first and return IQuery. Parameters are set with SetString under the source names groupName and key. No ORDER BY is added, since the source has none; rows are assumed to be compared as multisets or in the order returned.",
    "The HQL text appears both in each .hql file and as a const string in the C# query file, so that the method returns session.CreateQuery(hql) as the rules require.",
    "Nullable reference types are used in the entity file: Setting.Value is string?, and the other reference properties are initialised with null!.",
    "No SQL queries (SqlQuery) and no LINQ queries are written, because all queries are expressible in HQL with the required projection shapes."
  ]
}
```