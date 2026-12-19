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
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" auto-import="false">

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" not-null="true" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" insert="false" update="false" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="int" not-null="true" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" not-null="false" />
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryType" length="8" generated="always" insert="false" update="false" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQueries
{
    private const string hql = "select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName order by o.OrderId";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(hql).SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName order by o.OrderId
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQueries
{
    private const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(hql).SetParameter("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQueries
{
    private const string hql = "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o order by o.OrderId";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o order by o.OrderId
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQueries
{
    private const string hql = "select p.ProductId, p.Version from Shop.Product p order by p.ProductId";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Shop.Product p order by p.ProductId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities are mapped with assigned identifiers, since the tables have no identity or sequence defaults and the input declares none.",
    "Table names Group, User and Order, and the columns Key, Value and Unit Price, are quoted with backticks in the mapping so that NHibernate emits bracketed identifiers in T-SQL.",
    "The input declares no navigation collections, so none are mapped. User.Group and Order.User are many-to-one associations; the foreign key columns GroupId and UserId are also mapped as plain properties, with insert and update disabled on the association, so each column is written once.",
    "Order.UnitPrice is mapped as decimal with precision 10 and scale 2, taken from the Precision attribute and the decimal(10,2) column.",
    "Product.Version (ROWVERSION) is mapped as a BinaryType property with generated=always and insert and update disabled; it is not mapped as a NHibernate version property because the input uses it only as a timestamp token that is projected.",
    "The mapping root uses namespace=Shop and auto-import=false, so entity names are the full names Shop.Group, Shop.User, Shop.Order, Shop.Setting and Shop.Product, used in the HQL. The Group and Order names are HQL keywords and are therefore never used unqualified.",
    "The root element carries no assembly attribute, as the form requires.",
    "All four queries are written in HQL, not as LINQ, because the LINQ anonymous projections cannot be returned under a named generic type; the HQL rows are object arrays in the projection order.",
    "The FindOrdersOfGroup query is written with explicit inner joins (o.User, u.Group), which match the EF translation since every foreign key is NOT NULL.",
    "ORDER BY clauses were added (o.OrderId for FindOrdersOfGroup, FindLineAmounts and FindProductVersions) to make row order deterministic; the source queries have no ordering, so the compared order is an assumption.",
    "The HQL named parameter in FindSettingValue is settingKey rather than key, to avoid a clash with the HQL keyword handling of the word key; the method parameter keeps the name key and is bound under the HQL name.",
    "The HQL text is also repeated as a private const string in each C# query file, so that the method returns session.CreateQuery(hql) as required; the .hql file holds the same text.",
    "The result type of the multiplication o.UnitPrice * o.Quantity in HQL is assumed to be decimal, as it is in SQL Server (decimal(21,2)), so the value keeps its cents.",
    "Setting.Value is nullable (string?) and mapped with not-null false; the entity properties use the null-forgiving initializer as in the input.",
    "The schema placeholder {{schema}} is written in every table mapping attribute; no SQL text is written, so no SqlQuery file is included.",
    "No session factory, configuration or connection string is included, as the form requires."
  ]
}
```