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
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="String" length="200" />
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="identity" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="Version" sql-type="rowversion" not-null="true" />
    </version>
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
    private const string Hql =
        "select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(Hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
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
    private const string Hql =
        "select o.OrderId, o.UnitPrice * o.Quantity from Order o";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql =
        "select p.ProductId, p.Version from Product p";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(Hql);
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt of the interface (Claude Agent SDK / Claude Code), including a note on output speed; not used for the translation",
    "The user's email address, supplied automatically by the interface; ignored",
    "Environment details supplied by the interface (working directory, operating system, shell, current date, handling rules for downloaded files); ignored except for the model name given in this report"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The integer keys GroupId, UserId, OrderId and ProductId are IDENTITY columns, as is the EF Core convention for SQL Server; Setting.Key is assigned by the application.",
    "Columns without a [Column] attribute carry the name of their property.",
    "The reserved words Group, User, Order and Key and the column name 'Unit Price', which contains a space, are quoted with backticks in the mapping, because hbm2ddl.keywords is none.",
    "The foreign key columns UserId and GroupId are mapped twice, as a scalar property and as a many-to-one. The association writes the column and the scalar property is read-only (insert=false, update=false), so on a write the association has to be set.",
    "UnitPrice is mapped with the plain type Decimal, and its precision stands only in sql-type. A precision and scale on the column would give the property a parameterised decimal type, which I expect HQL not to recognise as Decimal when it determines the type of UnitPrice * Quantity, so the product could be read as Int32.",
    "The scale of the decimal Amount may differ from the one EF Core returns (trailing zeros); the numeric value is the same.",
    "Product.Version is a rowversion column, mapped as a database-generated version of type BinaryBlob, which corresponds to the [Timestamp] concurrency token.",
    "FindOrdersOfGroup uses explicit inner joins in place of the path o.User.Group.Name, because group is an HQL keyword; both foreign keys are required, so the rows are the same.",
    "groupName and key are non-null strings; a null value returns no rows, as in the source, because both columns are not nullable.",
    "The source queries have no ordering, so the order of the rows is not defined and none was added.",
    "The query classes carry the suffix Query, because a C# method cannot have the name of its enclosing class.",
    "ShopContext has no counterpart in the answer: its role is taken by the mapping document and the session of the caller."
  ]
}
```