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
    <id name="GroupId" type="Int32">
      <column name="`GroupId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="`Name`" not-null="true" sql-type="nvarchar(50)" />
    </property>
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" type="Int32">
      <column name="`UserId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Login" type="String">
      <column name="`Login`" not-null="true" sql-type="nvarchar(50)" />
    </property>
    <property name="GroupId" type="Int32">
      <column name="`GroupId`" not-null="true" />
    </property>
    <many-to-one name="Group" class="Group" insert="false" update="false">
      <column name="`GroupId`" not-null="true" />
    </many-to-one>
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" type="Int32">
      <column name="`OrderId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="UserId" type="Int32">
      <column name="`UserId`" not-null="true" />
    </property>
    <many-to-one name="User" class="User" insert="false" update="false">
      <column name="`UserId`" not-null="true" />
    </many-to-one>
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" not-null="true" sql-type="decimal(10,2)" />
    </property>
    <property name="Quantity" type="Int32">
      <column name="`Quantity`" not-null="true" />
    </property>
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" type="String">
      <column name="`Key`" not-null="true" sql-type="nvarchar(50)" />
      <generator class="assigned" />
    </id>
    <property name="Value" type="String">
      <column name="`Value`" not-null="false" sql-type="nvarchar(200)" />
    </property>
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" type="Int32">
      <column name="`ProductId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="true" sql-type="rowversion" />
    </version>
    <property name="Name" type="String">
      <column name="`Name`" not-null="true" sql-type="nvarchar(100)" />
    </property>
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account email address; it was ignored.",
    "The interface supplied a system prompt with environment details (agent SDK, working directory, operating system, shell, current date, model name) and general instructions, including a note on writing speed; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate only.",
    "The placeholder {{schema}} is replaced with a name that is a regular T-SQL identifier, so the schema attribute is not quoted. Table and column names are quoted with backticks, because Group, User, Order and Key are reserved words and 'Unit Price' contains a space.",
    "The tables have no IDENTITY columns, so every identifier uses the generator 'assigned', although EF Core would by convention treat the int keys as generated on add.",
    "The foreign key columns are mapped twice, as in the source: the scalar properties User.GroupId and Order.UserId are writable, and the associations User.Group and Order.User are mapped with insert=false and update=false. Code that saves entities must therefore set the scalar property; NHibernate does not copy the key from the association as EF Core does.",
    "Lengths, precision and scale are given only as sql-type, which NHibernate uses for schema generation alone. The length, precision and scale attributes are left out so that they cannot affect parameter sizes or the result type NHibernate infers for UnitPrice * Quantity.",
    "Product.Version is mapped as a database-generated version of type BinaryBlob, corresponding to [Timestamp]; it is read as the 8-byte rowversion value.",
    "The navigation o.User.Group.Name is written as explicit inner joins, which return the same rows because both foreign keys are NOT NULL, and which avoid a path with the HQL keyword 'Group' in the where clause.",
    "The amount is computed by SQL Server as decimal multiplied by int. Its numeric value equals that of the source query, but the scale (number of trailing zeros) may differ, because EF Core converts the quantity to a decimal first; the comparison is assumed to be numeric.",
    "The source queries have no ordering, so the order of the rows is not defined and none was added.",
    "Each static class is named after its query with the suffix 'Query', because a C# method cannot have the name of its enclosing class.",
    "ShopContext has no counterpart file: the mapping document and the caller's session factory replace it."
  ]
}
```