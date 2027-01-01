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
    <property name="UnitPrice" column="`Unit Price`" type="decimal" precision="10" scale="2" not-null="true" />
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Version" column="Version" type="binary" generated="always" insert="false" update="false" not-null="true" />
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
        "select o.OrderId, u.Login " +
        "from Shop.Order o join o.User u join u.Group g " +
        "where g.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```text
select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string Hql =
        "select s.Key, s.Value " +
        "from Shop.Setting s " +
        "where s.Key = :settingKey";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(Hql)
            .SetParameter("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```text
select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Hql =
        "select o.OrderId, o.UnitPrice * o.Quantity " +
        "from Shop.Order o";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```text
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string Hql =
        "select p.ProductId, p.Version " +
        "from Shop.Product p";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```text
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext has no counterpart in the output: it only declares DbSets, and the session factory, configuration and sessions are supplied by the caller. No file was produced for it.",
    "All four queries are written as HQL, so each returns object[] rows in the order of its select list, as the caller expects. The queries that the source runs as LINQ are not translated to the LINQ provider, because an anonymous projection cannot be named in a method signature.",
    "C# forbids a member with the same name as its enclosing type, so each query class is named MethodName plus 'Query' (for example FindOrdersOfGroupQuery), and the method keeps the source name.",
    "Entities are mapped with full class names (Shop.Order, Shop.User, Shop.Group, Shop.Setting, Shop.Product). This avoids HQL keyword clashes with the names Group, User and Order, and HQL uses the same names.",
    "Names that collide with SQL Server reserved words or with spaces are quoted with backticks, which NHibernate turns into the dialect's brackets: the tables Group, User and Order, the column Key, the column Value, and the column 'Unit Price'. Other names are written plainly.",
    "The HQL named parameter for the method parameter 'key' is :settingKey, to avoid a possible clash with HQL keywords. The method parameter keeps the name 'key'.",
    "The foreign-key columns GroupId and UserId are mapped twice: once as read-only scalar properties (insert and update false) and once as many-to-one associations, so the column is not written twice.",
    "Order.UnitPrice is mapped to the column 'Unit Price' with precision 10 and scale 2, which is the EF Precision attribute in the source.",
    "Product.Version (rowversion) is mapped as a binary property with generated='always' and insert/update false, so it is read as byte[] and never written. The caller compares byte arrays element by element.",
    "UnitPrice * Quantity is assumed to be evaluated as decimal by NHibernate's HQL arithmetic, so the result is returned as a decimal value and not truncated to an integer.",
    "The joins are written as inner joins. The source navigations are inner joins too, and the NOT NULL foreign keys make the results the same.",
    "The queries have no ORDER BY, as in the source, so the row order is not defined. The caller must compare the rows as a set or sort them first.",
    "The output of FindLineAmounts has no alias 'Amount', because object[] rows are positional.",
    "The mapping file contains no assembly attribute and no namespace attribute. Class names are full names, so the caller's assembly name is not needed.",
    "Default lazy loading is kept, so the entity classes and their mapped properties are virtual to allow proxies.",
    "The HQL text appears both inside each query C# file as a constant and in the separate .hql file, with the same content."
  ]
}
```