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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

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
    <property name="UnitPrice" column="`Unit Price`" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="int" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="string" length="100" not-null="true" />
    <property name="Version" column="`Version`" type="BinaryBlob" generated="always" insert="false" update="false" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrdersOfGroup
{
    public static IQueryable<object> Query(ISession session, string groupName)
    {
        return session.Query<Order>()
            .Where(o => o.User.Group.Name == groupName)
            .Select(o => new { o.OrderId, o.User.Login });
    }
}
```

FILE: FindSettingValue.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindSettingValue
{
    public static IQueryable<object> Query(ISession session, string key)
    {
        return session.Query<Setting>()
            .Where(s => s.Key == key)
            .Select(s => new { s.Key, s.Value });
    }
}
```

FILE: FindLineAmounts.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLineAmounts
{
    public static IQueryable<object> Query(ISession session)
    {
        return session.Query<Order>()
            .Select(o => new { o.OrderId, Amount = o.UnitPrice * o.Quantity });
    }
}
```

FILE: FindProductVersions.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductVersions
{
    public static IQueryable<object> Query(ISession session)
    {
        return session.Query<Product>()
            .Select(p => new { p.ProductId, p.Version });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), Claude Opus 4 family",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The required method name pattern was not followed exactly: the spec asks for a method named after the query (e.g. FindOrdersOfGroup), but a C# class cannot contain a member with the same name as its enclosing class. The class is named after the query and the static method is called Query. If the caller needs the method name to equal the query name, the class names would need to be changed. This was my decision; the spec names both pieces, and I chose to keep the class name equal to the query name.",
    "I used LINQ rather than HQL because Group, User and Order are HQL keywords or reserved words and would make HQL text fragile.",
    "The LINQ methods return IQueryable<object> (covariant cast of an anonymous-type queryable), because anonymous types cannot appear in a public signature. The runtime elements are anonymous objects whose members carry the source names (OrderId, Login, Key, Value, Amount, ProductId, Version).",
    "Table and column names that are reserved words or contain spaces are quoted with backticks in the mapping. The schema is written as {{schema}} unquoted in each class element.",
    "The foreign key columns UserId and GroupId are mapped twice: as read-only scalar properties (insert/update false) and as many-to-one associations, to mirror the EF classes that expose both.",
    "Identifiers use the assigned generator, as the tables have no identity columns. Product.Version is mapped as a generated-always, read-only BinaryBlob property (rowversion) and not as an optimistic-lock version element, since only reads are needed.",
    "Each file is given a name of my choice (Shop.cs, Shop.hbm.xml, <Query>.cs); the namespace Shop is used for entities and queries, and the mapping uses namespace=\"Shop\" with no assembly attribute.",
    "No tools, searches, or outside context were used; no memory, custom instructions, or attached files were supplied."
  ]
}
```