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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="`GroupId`">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="`Quantity`" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" length="200" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="rowversion" not-null="true" />
    </version>
    <property name="Name" column="`Name`" length="100" not-null="true" />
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
        const string hql =
            "select o.OrderId, u.Login " +
            "from Order o " +
            "inner join o.User u " +
            "inner join u.Group g " +
            "where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login from Order o inner join o.User u inner join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql =
            "select s.Key, s.Value " +
            "from Setting s " +
            "where s.Key = :key";

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```sql
select s.Key, s.Value from Setting s where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql =
            "select o.OrderId, o.UnitPrice * o.Quantity " +
            "from Order o";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```sql
select o.OrderId, o.UnitPrice * o.Quantity from Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql =
            "select p.ProductId, p.Version " +
            "from Product p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```sql
select p.ProductId, p.Version from Product p
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied beyond this message, about how to state time estimates; it has no bearing on the translation and was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The key columns have no IDENTITY in the given tables, so every id uses the generator 'assigned', although EF Core would by convention treat the int keys as generated on add.",
    "The foreign key columns GroupId and UserId are each mapped twice, as in the source: the many-to-one association writes the column, and the scalar property is read-only (insert=false, update=false).",
    "All table and column names are quoted with backticks, because hbm2ddl.keywords is 'none' and Group, User, Order and Key are reserved words and 'Unit Price' contains a space.",
    "The schema name that replaces the placeholder is assumed to be a regular identifier that needs no quoting.",
    "The precision of UnitPrice is stated as sql-type decimal(10,2) rather than with the precision and scale attributes, so that the property keeps NHibernate's plain Decimal type and the HQL product UnitPrice * Quantity is typed as decimal and not as an integer.",
    "The amounts are numerically equal to those of EF Core; the number of trailing zeros of the decimal may differ, because EF Core casts Quantity to a decimal with a scale and the HQL does not.",
    "Product.Version is mapped as a database-generated version of type BinaryBlob, which corresponds to [Timestamp] and is read as byte[].",
    "FindOrdersOfGroup uses explicit inner joins in place of the path o.User.Group.Name, because 'group' is an HQL keyword; both foreign keys are NOT NULL, so the rows are the same.",
    "The static classes carry the suffix Query, because a C# class cannot contain a method with its own name.",
    "No query has an ordering in the source, so none was added and the order of the rows is not defined.",
    "ShopContext has no counterpart file; the mapping document and the session replace it."
  ]
}
```