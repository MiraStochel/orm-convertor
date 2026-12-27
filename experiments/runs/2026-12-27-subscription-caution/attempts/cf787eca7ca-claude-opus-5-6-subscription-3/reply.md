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

  <!-- Backticks make NHibernate quote reserved words and names with a space. -->

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" not-null="true" />
    <!-- The column is written through the association; the plain property only reads it. -->
    <property name="GroupId" column="GroupId" type="Int32" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <!-- The column is written through the association; the plain property only reads it. -->
    <property name="UserId" column="UserId" type="Int32" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <!-- The column is DECIMAL(10,2). Precision and scale are left out on purpose, so that the
         property has the plain Decimal type when HQL derives the type of an arithmetic expression. -->
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <!-- ROWVERSION: the database generates the value on every insert and update. -->
    <version name="Version" column="`Version`" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" not-null="true" />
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
    "System prompt of the interface (Claude Agent SDK): general instructions, model name, current date, and a description of the environment (working directory, operating system, shell). Supplied automatically; not used for the translation.",
    "A context note of the interface containing the user's e-mail address. Supplied automatically; not used for the translation."
  ],
  "assumptions": [
    "FindLineAmounts: I assume that NHibernate gives the HQL product of a Decimal and an Int32 property the type Decimal. To support this, the mapping of UnitPrice declares no precision and scale, because a Decimal type with its own precision might not be recognised as Decimal when the type is derived. If the assumption does not hold, Amount would come back as another numeric type, possibly without its fractional part.",
    "FindLineAmounts: I assume that Amount is compared by numeric value, not by the scale of the decimal. Entity Framework Core presumably casts Quantity to a decimal with two decimal places before multiplying, while the HQL multiplies by the INT column directly. The source value may then carry four decimal places (25.0000) where the translation carries two (25.00). For a very large Quantity, that cast could also overflow and make the source query fail where the translation returns a row.",
    "Mapping of User.GroupId/User.Group and Order.UserId/Order.User: both members map the same column, and NHibernate allows only one of them to write it. I chose the association as the writable one; the plain foreign key property is read-only (insert=\"false\" update=\"false\"). This does not affect the rows of the four queries, but code that saves entities must set the association.",
    "Mapping of all primary keys: the tables have no IDENTITY columns, so the identifiers are mapped as assigned by the application. This does not affect the rows of the four queries.",
    "Mapping of the string columns: the maximum lengths of the input are not repeated in the mapping, because no schema is generated from it and the parameters should not depend on a declared length. The limits remain enforced by the database. This does not affect the rows of the four queries."
  ]
}
```