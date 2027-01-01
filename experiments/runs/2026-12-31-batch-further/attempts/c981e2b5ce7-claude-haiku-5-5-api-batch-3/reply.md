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
    <id name="GroupId" column="`GroupId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="string" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="string" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="int" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" />
    </property>
    <property name="Quantity" column="`Quantity`" type="int" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="int">
      <generator class="assigned" />
    </id>
    <version name="Version" column="`Version`" type="binary" generated="always" unsaved-value="undefined" />
    <property name="Name" column="`Name`" type="string" length="100" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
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
        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login
from Shop.Order o
join o.User u
join u.Group g
where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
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
        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```sql
select s.Key, s.Value
from Shop.Setting s
where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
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
```sql
select o.OrderId, o.UnitPrice * o.Quantity
from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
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
```sql
select p.ProductId, p.Version
from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no NHibernate counterpart in the answer: the ISession passed to each query method replaces the context, and the rule against session factories and configuration excludes it. No file is emitted for it.",
    "The entity classes are in one file, Shop.cs, which keeps the input's file name; the EF-only attributes (Table, Column, MaxLength, Key, Timestamp, Precision) are dropped because the mapping is in XML.",
    "All queries are HQL with object[] rows, because the projections are anonymous types that the IQueryable<TEntity> form cannot name.",
    "The C# class holding each query method is named <MethodName>Query, because C# does not allow a member to have the name of its enclosing type; the method name equals the file name without '.query.cs'.",
    "The HQL text is embedded in each C# file as a constant and is also written to the matching .hql file; the two texts are identical.",
    "No ORDER BY is added, since the source queries have none; the row order is therefore unspecified, and the comparison is assumed to be order-insensitive or to rely on the same SQL Server plan.",
    "Entity names in HQL are qualified as Shop.Order, Shop.Setting, Shop.Product and Shop.Group, because ORDER is an HQL keyword. Keywords after a dot are accepted as identifiers, so the qualified form is assumed to parse.",
    "The joins in FindOrdersOfGroup are explicit inner joins. They match EF Core's translation, since the foreign keys are NOT NULL.",
    "All table and column names are quoted with backticks in the mapping, because hbm2ddl.keywords is none and names such as Group, User, Order, Key and Unit Price must be quoted; NHibernate's dialect turns them into bracketed identifiers.",
    "All ids are mapped as 'assigned', since none of the tables has an identity column.",
    "The foreign-key columns UserId and GroupId are mapped twice: once as read-only properties (insert and update false) and once as many-to-one associations.",
    "Unit Price is mapped with column precision 10 and scale 2. The product Unit Price * Quantity is assumed to be typed decimal by NHarnessing's arithmetic typing and to return the same value as in EF Core.",
    "The rowversion column Products.Version is mapped with <version>, type 'binary' and generated 'always'. The assumption is that BinaryType supports versioning and that the value is read back as byte[].",
    "Parameters are set with SetString, since they are string-typed; the parameter names are groupName and key as in the source.",
    "The mapping file has no assembly attribute, as required, and uses namespace 'Shop' so that the class names resolve to Shop.* types.",
    "The translation was not compiled, run or checked against a database. No tools, web sources or outside context were used."
  ]
}
```