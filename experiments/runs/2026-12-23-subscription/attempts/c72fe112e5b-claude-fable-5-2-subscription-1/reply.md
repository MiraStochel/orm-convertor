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
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" not-null="true" />
  </class>
  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" insert="false" update="false" />
  </class>
  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>
  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" />
  </class>
  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="timestamp" not-null="true" />
    </version>
    <property name="Name" column="`Name`" type="String" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(
                "select o.OrderId as OrderId, u.Login as Login "
                + "from Order o "
                + "inner join o.User u "
                + "inner join u.Group g "
                + "where g.Name = :groupName")
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId as OrderId, u.Login as Login
from Order o
inner join o.User u
inner join u.Group g
where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(
                "select s.Key as Key, s.Value as Value "
                + "from Setting s "
                + "where s.Key = :key")
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key as Key, s.Value as Value
from Setting s
where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(
            "select o.OrderId as OrderId, o.UnitPrice * o.Quantity as Amount "
            + "from Order o");
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId as OrderId, o.UnitPrice * o.Quantity as Amount
from Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.Version as Version "
            + "from Product p");
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.Version as Version
from Product p
```

REPORT:

```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's e-mail address: ignored, not used anywhere in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date): ignored, not used in the translation."
  ],
  "assumptions": [
    "ShopContext.cs has no NHibernate counterpart: the DbContext only registers the five entity sets, and that role is taken by the mapping document Shop.hbm.xml. No session factory and no configuration is written, as the task demands.",
    "All primary keys are mapped with the generator 'assigned', because none of the tables declares an IDENTITY column.",
    "Since hbm2ddl.keywords is 'none', the table names and the column names are quoted with backticks in the mapping, so NHibernate emits them in brackets. This covers the reserved words (Group, User, Order, Key) and the column with a space (Unit Price). The schema is written as the unquoted placeholder {{schema}}, as in the example.",
    "User.Group and Order.User are mapped as many-to-one associations on the same columns as the scalar properties GroupId and UserId. The associations are insert=\"false\" update=\"false\", so each column is written once, through the scalar property.",
    "The navigations are required (foreign keys NOT NULL), so FindOrdersOfGroup uses inner joins, as Entity Framework Core does for them.",
    "The HQL keywords Order and Group are used as entity and property names (from Order o, u.Group); NHibernate's HQL parser treats them as identifiers when no 'by' follows.",
    "Product.Version ([Timestamp], ROWVERSION) is mapped as <version type=\"BinaryBlob\" generated=\"always\" unsaved-value=\"null\">. The query returns it as an 8-byte byte[], as the source does.",
    "Order.UnitPrice is mapped with type Decimal without precision and scale, and string properties without length. The tables exist and no schema is generated, and the plain Decimal type keeps the HQL arithmetic result typed as decimal.",
    "FindLineAmounts: Amount is numerically equal to the source's value, but its scale can differ. Entity Framework Core casts Quantity to decimal before multiplying, which gives scale 4, while the HQL product of decimal(10,2) and int has scale 2. The comparison is assumed to be numeric.",
    "FindLineAmounts: Entity Framework Core's cast of Quantity to decimal would overflow for quantities of 100000000 and more; such values are assumed not to occur in the data.",
    "The query parameters are bound with SetString as Unicode strings. A null argument yields no rows in both the source and the translation, because Group.Name and Setting.Key are NOT NULL.",
    "The source queries have no ordering, so none is added; the order of the rows is unspecified in both.",
    "The query files keep the names of the input files (X.query.cs). The static classes are named XQuery, because C# does not allow a method named like its enclosing type; the methods carry the query names (FindOrdersOfGroup, FindSettingValue, FindLineAmounts, FindProductVersions).",
    "The HQL select aliases repeat the member names of the source projections; the rows are object arrays in the order of those members."
  ]
}
```