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

FILE: Group.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Group" schema="{{schema}}" table="`Group`">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: User.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="User" schema="{{schema}}" table="`User`">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Order" schema="{{schema}}" table="`Order`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Setting.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Setting" schema="{{schema}}" table="`Setting`">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Product" schema="{{schema}}" table="`Products`">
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
    "The user's e-mail address, attached automatically by the interface (Claude Code); ignored, and not repeated here.",
    "Environment data from the interface's system prompt (working directory, git status, platform, shell, operating system, date, model name, knowledge cutoff); only the model name was used, for this report.",
    "General agent instructions from the interface's system prompt; they do not concern the translation and did not shape it."
  ],
  "assumptions": [
    "ShopContext.cs has no counterpart file: the ISession takes the place of the DbContext and the mapped classes take the place of its DbSets; the task excludes a session factory and a configuration.",
    "All keys use the generator 'assigned', because the key columns have no IDENTITY in the given DDL, although EF Core treats the integer keys as store-generated by convention.",
    "User.GroupId and Order.UserId share their columns with the associations Group and User. The association writes the column and the scalar property is read-only (insert=false, update=false), whereas EF Core lets either one be set.",
    "UnitPrice is mapped with the plain type Decimal, and its precision (10,2) stands only in sql-type. As I remember the NHibernate source, a Decimal type that carries its own precision can make HQL type the product UnitPrice * Quantity as Int32 and round the amount.",
    "EF Core casts Quantity to decimal(10,2), so its Amount has four decimal places, while the HQL product has two. The values are numerically equal, and I assume the comparison is numeric.",
    "Product.Version is mapped as a <version> element with generated=always and type BinaryBlob, the counterpart of [Timestamp], so updates and deletes check it as they do in EF Core.",
    "All table and column names are quoted with backticks: Group, User, Order and Key are reserved words in T-SQL, and Unit Price contains a space.",
    "The schema name is written unquoted and is assumed to be a regular identifier.",
    "The navigations in FindOrdersOfGroup are written as explicit inner joins, which is equivalent because both foreign key columns are NOT NULL.",
    "The string parameters are bound with SetString, so an argument longer than the mapped column finds no row instead of failing NHibernate's length check. A null argument finds no row, as in EF Core, because the compared columns are NOT NULL.",
    "The queries have no ORDER BY because the source queries have none; the row order is assumed not to matter.",
    "The code was neither compiled nor run. It rests on my knowledge of the NHibernate 5.x line, and I assume that 5.7.0 behaves the same in everything used here."
  ]
}
```