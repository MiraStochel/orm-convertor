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
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" insert="false" update="false" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="`Version`" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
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
            "select o.OrderId, u.Login from Order o inner join o.User u inner join u.Group g where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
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
            "select s.Key, s.Value from Setting s where s.Key = :key";

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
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
            "select o.OrderId, o.UnitPrice * o.Quantity from Order o";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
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
            "select p.ProductId, p.Version from Product p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Product p
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): instructions on time estimates and file handling, working directory, platform, shell, model name and current date; not used for the translation",
    "Automatically attached reminder containing the user's account e-mail address; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate and EF Core only.",
    "The real schema name that replaces {{schema}} is a regular identifier that needs no quoting, so the schema attribute is written without backticks.",
    "All table and column names are quoted with backticks, because Group, User, Order and Key are reserved words, 'Unit Price' contains a space, and hbm2ddl.keywords is none.",
    "The key columns are not IDENTITY columns in the given tables, so every id uses the assigned generator, although EF Core would by convention treat the int keys as generated on insert.",
    "The foreign key columns are mapped twice: the scalar properties GroupId and UserId are writable, and the many-to-one associations Group and User on the same columns are read-only (insert=false, update=false).",
    "The ROWVERSION column is mapped as the NHibernate version property with type BinaryBlob and generated=always, matching [Timestamp].",
    "The implicit navigation joins of FindOrdersOfGroup are written as explicit inner joins, since both foreign keys are NOT NULL; this also avoids the HQL keyword 'group' in a where-clause path.",
    "Amount is computed in SQL as DECIMAL(10,2) * INT; its scale may differ from that of the EF Core result, but the numeric value is the same.",
    "The source queries have no ordering, so the order of the rows is unspecified in the translation too.",
    "ShopContext has no counterpart in the answer, because the caller builds the session factory.",
    "The static query classes carry the suffix Query, because a C# class cannot contain a method with its own name."
  ]
}
```