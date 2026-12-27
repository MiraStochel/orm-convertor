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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" insert="false" update="false" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="true" sql-type="rowversion" />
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
```sql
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
```sql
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
            select o.OrderId, o.UnitPrice * o.Quantity
            from Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```sql
select o.OrderId, o.UnitPrice * o.Quantity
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
```sql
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
    "System prompt of the interface (Claude Agent SDK): general instructions, working directory, platform, shell, operating system, current date and model name; not used for the translation",
    "System reminder added by Claude Code containing the user's email address; not used for the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "ShopContext has no counterpart file: the mapping document and the ISession supplied by the caller replace it.",
    "The keys use the generator 'assigned', because the existing tables have no IDENTITY columns, although EF Core would by convention treat the int keys as generated on add.",
    "Reserved words and the column name with a space are quoted with backticks in the mapping, because hbm2ddl.keywords is 'none'.",
    "User.GroupId and Order.UserId are the writable foreign key properties; the associations User.Group and Order.User map the same columns with insert=\"false\" and update=\"false\".",
    "UnitPrice is mapped as Decimal without precision and scale (the column is DECIMAL(10,2)), so that NHibernate reliably infers a decimal result type for UnitPrice * Quantity instead of possibly inferring an integer.",
    "Amount is compared as a decimal number: the number of trailing zeros may differ from that of the EF Core result, while the numeric value is the same.",
    "Product.Version is mapped as a database-generated version of type BinaryBlob, the counterpart of [Timestamp].",
    "The source queries have no OrderBy, so the order of the rows is unspecified and the translation adds none.",
    "The parameters groupName and key are non-null strings.",
    "The class holding each query method is named after the method with the suffix 'Query', because a C# class cannot contain a method of its own name."
  ]
}
```