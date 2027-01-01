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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="int" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" />
    </property>
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" not-null="false" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryTimestamp" generated="always" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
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
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```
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
            .SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```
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
        const string hql = "select o.OrderId, cast(o.UnitPrice * o.Quantity as decimal) from Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```
select o.OrderId, cast(o.UnitPrice * o.Quantity as decimal) from Order o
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
```
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are written as HQL with inline const strings in the C# query files; each .hql file carries the same single-line text. Each C# query class is named with a Query suffix (e.g. FindOrdersOfGroupQuery) because a class cannot share its name with a member method.",
    "The schema placeholder {{schema}} is written unchanged in every table mapping attribute.",
    "Table and column names that are reserved words or contain spaces (Group, User, Order, Key, Value, Unit Price) are quoted in the mapping with NHibernate backtick quoting, which the MsSql dialect renders as bracket quoting. Other names are unquoted.",
    "Entities are used by their short names in HQL (auto-import at its default of true). The names Order, User and Group are used unquoted in identifier positions, which NHibernate's parser accepts as identifiers. Aliases are o, u, g, s and p. Key and Value are used after a dot, where NHibernate reads keywords as identifiers.",
    "Implicit many-to-one joins are written as explicit inner joins. Every foreign key column is NOT NULL and constrained, so inner joins return the same rows as the source LINQ query.",
    "The scalar GroupId on User and UserId on Order are mapped as read-only properties (insert=false, update=false) sharing their column with the many-to-one associations Group and User, which own the writes.",
    "Identifiers use the assigned generator, since the tables have no identity columns and the caller inserts nothing.",
    "Products.Version (ROWVERSION) is mapped as a version property of type BinaryTimestamp with generated=always, placed directly after the id element as the class content model of the mapping schema requires, and is read back as byte[].",
    "Setting.Value is nullable and mapped with not-null=false, so NULL values come back as null, as in the source.",
    "UnitPrice is mapped as decimal with column precision 10 and scale 2. In FindLineAmounts the product UnitPrice * Quantity is wrapped in cast(... as decimal), so that NHibernate reads a decimal value whatever result type it infers for a decimal-by-int product; the cast keeps the fractional part. Values beyond the range of the default decimal(19,5) cast would overflow; the test data is assumed to stay within that range.",
    "String properties carry the lengths of their columns (50, 100, 200) so that bound parameters and mapped types match the schema.",
    "No ORDER BY is added, since the source queries have none. The row order is therefore not guaranteed, and the caller is assumed to compare the rows as a multiset or to tolerate any order.",
    "Query parameters are set with SetParameter(name, value), letting NHibernate infer the string type from the value.",
    "The mapping has no assembly attribute on the root element, as the rules require. Class names in the mapping are fully qualified with the Shop namespace.",
    "All five entity classes are in one entity file (Shop.cs) and all mappings are in one document (Shop.hbm.xml). The lazy and proxy defaults are kept. The mapped properties are virtual, so proxies remain possible.",
    "ShopContext.cs has no counterpart in the translation: its DbSet properties correspond to the mapped entity classes, and the session factory that would use them is built by the caller from the mapping document.",
    "The Key property of Setting is used as the identifier, as in the source EF model, which marks it as the key."
  ]
}
```