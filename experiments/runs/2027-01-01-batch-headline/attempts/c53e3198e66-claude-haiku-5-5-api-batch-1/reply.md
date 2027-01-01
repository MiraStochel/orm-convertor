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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="UserId" column="UserId" type="int" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" />
    </property>
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="string" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Version" column="Version" type="binary" generated="always" not-null="true" />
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
        return session.CreateQuery("select o.OrderId, o.User.Login from Shop.Order o where o.User.Group.Name = :groupName")
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, o.User.Login from Shop.Order o where o.User.Group.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery("select s.Key, s.Value from Shop.Setting s where s.Key = :key")
            .SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Shop.Setting s where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery("select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o");
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery("select p.ProductId, p.Version from Shop.Product p");
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four queries are written in HQL, not with the LINQ provider: the required LINQ signature returns IQueryable<TEntity>, which cannot express the anonymous projections of the source.",
    "The HQL text is stated once as a string literal in each C# query file and once in the matching .hql file; the two are identical.",
    "Entity names in HQL are fully qualified (Shop.Order, Shop.User, Shop.Group, Shop.Setting, Shop.Product) to avoid clashes with HQL keywords such as order.",
    "Table names that are T-SQL reserved words or contain spaces are quoted with backticks in the mapping: Group, User, Order (tables), Key (column), Unit Price (column). Value and Version are not reserved in T-SQL and are left unquoted.",
    "Schema is written as {{schema}} in the schema attribute of every class mapping; no assembly attribute is written on the root element.",
    "Scalar foreign-key properties (GroupId on User, UserId on Order) are mapped with insert=false and update=false, next to the many-to-one properties over the same columns.",
    "Integer keys use the identity generator (EF Core default for int keys); Setting.Key uses the assigned generator, as it has no database generation.",
    "Order.UnitPrice is decimal(10,2) via the column precision and scale of the mapping; Unit Price is the column name.",
    "Product.Version (rowversion) is mapped as a plain binary property with generated=always rather than as a <version> element, so that NHibernate applies no version semantics; only reads are translated.",
    "Implicit joins through User and Group are inner joins, as in EF Core; the foreign keys are non-nullable, so the results match.",
    "FindLineAmounts returns the product of decimal(10,2) and int as computed by SQL Server; the values compare equal to the EF Core results as decimals.",
    "ShopContext.cs is not translated: its DbSets correspond to the mapped classes, and the answer contains no session factory or configuration.",
    "Entity classes keep the null-forgiving initializers of the input for non-nullable reference properties; Setting.Value is string?.",
    "The translation was not compiled or run; the HQL handling of the property name Key and the parameter name key is assumed to parse correctly."
  ]
}
```