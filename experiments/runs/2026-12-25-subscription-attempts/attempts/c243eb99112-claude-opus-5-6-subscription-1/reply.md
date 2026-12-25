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
      <column name="`GroupId`" sql-type="int" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="`Name`" sql-type="nvarchar(50)" not-null="true" />
    </property>
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" type="Int32">
      <column name="`UserId`" sql-type="int" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Login" type="String">
      <column name="`Login`" sql-type="nvarchar(50)" not-null="true" />
    </property>
    <property name="GroupId" type="Int32" insert="false" update="false">
      <column name="`GroupId`" sql-type="int" not-null="true" />
    </property>
    <many-to-one name="Group" class="Group">
      <column name="`GroupId`" sql-type="int" not-null="true" />
    </many-to-one>
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" type="Int32">
      <column name="`OrderId`" sql-type="int" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="UserId" type="Int32" insert="false" update="false">
      <column name="`UserId`" sql-type="int" not-null="true" />
    </property>
    <many-to-one name="User" class="User">
      <column name="`UserId`" sql-type="int" not-null="true" />
    </many-to-one>
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" type="Int32">
      <column name="`Quantity`" sql-type="int" not-null="true" />
    </property>
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" type="String">
      <column name="`Key`" sql-type="nvarchar(50)" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Value" type="String">
      <column name="`Value`" sql-type="nvarchar(200)" not-null="false" />
    </property>
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" type="Int32">
      <column name="`ProductId`" sql-type="int" not-null="true" />
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="rowversion" not-null="true" />
    </version>
    <property name="Name" type="String">
      <column name="`Name`" sql-type="nvarchar(100)" not-null="true" />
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
            select o.OrderId, o.UnitPrice * o.Quantity as Amount
            from Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```sql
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
    "The interface supplied the user's e-mail address as automatic context; it was not used in the translation.",
    "The interface supplied a system prompt with agent identity, response-time instructions, environment details (working directory, platform, shell, OS version, file-handling advice), the model name and the current date; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate and EF Core alone.",
    "Table and column names are quoted with backticks in the mapping, because Group, User, Order and Key are reserved words, 'Unit Price' contains a space, and hbm2ddl.keywords = none turns off automatic quoting. The schema name is written unquoted, so it is assumed to be a regular identifier.",
    "All integer keys and the string key of Setting use the generator 'assigned', because the tables have no IDENTITY columns, although EF Core would by convention treat the integer keys as generated on insert.",
    "User.GroupId and Order.UserId share their column with the associations User.Group and Order.User. The association is the writable side; the scalar foreign key properties are mapped with insert=false and update=false, so setting only the scalar property does not change the row.",
    "The lengths, precision and scale of the source are kept as sql-type of the columns, not as length, precision or scale attributes. This keeps the plain String and Decimal types, so that long parameter values are not limited by the mapping and the product of UnitPrice and Quantity is typed as decimal.",
    "Product.Version is mapped as a version of type BinaryBlob with generated=always, the counterpart of [Timestamp] on a ROWVERSION column.",
    "FindOrdersOfGroup uses explicit inner joins instead of the path o.User.Group.Name, because Group is an HQL keyword and could be misread deep in a path. Both foreign keys are NOT NULL, so the rows are the same.",
    "In FindLineAmounts, EF Core is expected to cast Quantity to a decimal with scale, while the HQL leaves the conversion to SQL Server. The amounts are numerically equal, but the scale (number of trailing zeros) of the returned decimal may differ.",
    "The parameters groupName and key are non-null strings.",
    "The source queries have no ordering, so none is added and the row order is undefined.",
    "ShopContext has no counterpart file, since the session factory and configuration belong to the caller."
  ]
}
```