FILE: Entities.cs | CSharpEntity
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
    <id name="GroupId" column="`GroupId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="string" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Group" class="Shop.Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="User" class="Shop.User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="`Quantity`" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" />
  </class>

  <class name="Shop.Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="string" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="BinaryType" generated="always" insert="false" update="false" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    private const string hql = """
        select o.OrderId, u.Login
        from Shop.Order o
        join o.User u
        join u.Group g
        where g.Name = :groupName
        """;

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(hql).SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login
from Shop.Order o
join o.User u
join u.Group g
where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string hql = """
        select s.Key, s.Value
        from Shop.Setting s
        where s.Key = :key
        """;

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(hql).SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value
from Shop.Setting s
where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string hql = """
        select o.OrderId, o.UnitPrice * o.Quantity
        from Shop.Order o
        """;

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity
from Shop.Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string hql = """
        select p.ProductId, p.Version
        from Shop.Product p
        """;

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version
from Shop.Product p
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no NHibernate counterpart in the answer: the ISession parameter replaces ctx, and the rules forbid a session factory or configuration. No file was produced for it.",
    "Each query class is named <MethodName>Query, because a static class cannot share its name with its method; the method names follow the query file names as required.",
    "Each query file is named <MethodName>.cs and its HQL file <MethodName>.hql. The HQL text is held in a private constant of the C# file, with the same text as the .hql file.",
    "Queries are written in HQL, not with the LINQ provider, because the LINQ signature of the answer returns IQueryable<TEntity> and the projections return other types.",
    "Every table, column and alias that is a T-SQL or HQL keyword or contains a space is quoted with backticks in the mapping (Group, User, Order, Key, Value, Products, Unit Price). Entity names in HQL are the full class names (Shop.Order and so on), so that the keyword-like entity names resolve.",
    "All keys are assigned, because the DDL defines no identity or sequence on the keys.",
    "User.GroupId and Order.UserId are mapped as scalar properties with insert=false and update=false, sharing their column with the many-to-one navigation properties Group and User.",
    "The inner joins of the HQL FindOrdersOfGroup query match the EF translation, because the foreign keys are NOT NULL and the navigation is required.",
    "Order.UnitPrice is decimal(10,2) in the database; the product UnitPrice * Quantity is decimal(21,2) in SQL Server and is returned by NHibernate as decimal, with the same value as EF returns.",
    "Product.Version (ROWVERSION) is mapped as a read-only binary property with generated=always, insert=false, update=false, instead of a <version> element, to avoid depending on NHibernate treating binary as a version type. Its type is BinaryType. The value is read as byte[] and is the same bytes as EF returns.",
    "Parameters are set with SetString, which yields an nvarchar comparison. Under the CI collation the comparison matches the EF comparison.",
    "The entity classes have no attributes and no constructors beyond the default one, and their mapped properties are virtual; the nullable Setting.Value is string?, and the other strings are non-nullable with null! initializers, as the input has them.",
    "The query methods take the session and the free variables only; the projections are object arrays in the order of the projection."
  ]
}
```