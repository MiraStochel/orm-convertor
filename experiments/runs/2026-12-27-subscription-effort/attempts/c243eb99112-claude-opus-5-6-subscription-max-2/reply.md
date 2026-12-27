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
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" type="String">
      <column name="`Key`" length="50" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="String" length="200" />
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        const string hql = """
            select o.OrderId, u.Login
            from Order o
            join o.User u
            join u.Group g
            where g.Name = :groupName
            """;

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login
from Order o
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
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = """
            select s.Key, s.Value
            from Setting s
            where s.Key = :key
            """;

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value
from Setting s
where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = """
            select o.OrderId, o.UnitPrice * o.Quantity as Amount
            from Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity as Amount
from Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = """
            select p.ProductId, p.Version
            from Product p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version
from Product p
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general working instructions, environment details (working directory, platform, shell, operating system, date) and the model name. Ignored, except for the model name given in this report.",
    "A system reminder that the interface placed before the message, containing the user's e-mail address. Ignored; the address itself is left out here."
  ],
  "assumptions": [
    "ShopContext has no counterpart file: the ISession the caller opens and the mapping document take its place, and the queries name the entity classes instead of the DbSets.",
    "The tables have no IDENTITY columns, so all identifiers use the generator 'assigned', although EF Core by convention treats int keys as generated on insert.",
    "User.GroupId and User.Group share the column GroupId, and Order.UserId and Order.User share the column UserId. Only one mapping of a column may write it: the references write it, and the int properties are read-only (insert and update are false).",
    "[Timestamp] on Product.Version becomes a <version> mapping of type BinaryBlob with generated='always'.",
    "Group, User, Order and Key are reserved words in T-SQL and Unit Price contains a space, so these names stand in backticks in the mapping. The other names need no quoting, and the real schema name is assumed to be a regular identifier that needs none either.",
    "FindOrdersOfGroup joins User and Group explicitly instead of using the path o.User.Group.Name, because Group is also an HQL keyword. Both foreign keys are NOT NULL, so the inner joins return the rows of the source query.",
    "EF Core casts Quantity to a decimal with two decimal places, so its Amount comes back with scale 4, while the HQL product has scale 2. The numbers are equal, and the comparison is assumed to treat 59.97 and 59.9700 as the same value.",
    "The column type decimal(10,2) of UnitPrice is given as sql-type, which only matters for schema generation, and not as precision and scale, so that the property keeps the plain Decimal type of NHibernate and the product is read as a decimal.",
    "The classes that hold the query methods carry the name of the method with the suffix Query, because a C# method cannot have the name of its class.",
    "For a null groupName or key the translated queries return no rows, as the source queries do on these NOT NULL columns.",
    "The translation was written from knowledge of NHibernate 5.x and was neither compiled nor run. Version 5.7.0 is assumed to behave like the earlier 5.x versions in the features used here."
  ]
}
```