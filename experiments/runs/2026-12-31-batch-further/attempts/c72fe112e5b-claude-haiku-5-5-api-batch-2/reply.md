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
    <many-to-one name="Group" class="Group" column="GroupId" insert="false" update="false" not-null="true" />
  </class>
  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="UserId" insert="false" update="false" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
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
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="Binary" generated="always" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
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
                "select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName")
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName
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
                "select s.Key, s.Value from Shop.Setting s where s.Key = :key")
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Shop.Setting s where s.Key = :key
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
                "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o");
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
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
                "select p.ProductId, p.Version from Shop.Product p");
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
  "model": "Claude, a model made by Anthropic; the exact version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All five tables are mapped to entities in namespace Shop; the mapping file is Shop.hbm.xml and the entity file is Shop.cs.",
    "ShopContext has no NHibernate counterpart and produces no file: the ISession parameter of each query method takes its role. The spec forbids session factories and configuration, so nothing replaces it.",
    "The four queries are written in HQL, each with a C# query file (named after the source file, class named after the query plus Query) and a matching .hql file. No native SQL and no LINQ query is needed.",
    "Group, Order and Product, Setting and User are referred to in HQL by their fully qualified names Shop.Order, Shop.Setting and Shop.Product, because order is an HQL keyword; group is only used as a property name after a dot, which NHibernate accepts.",
    "The HQL parameter names match the method parameter names (groupName, key). The parameter key is used as :key in HQL; I judged that NHibernate accepts it as an identifier.",
    "Reserved or special names are quoted with backticks in the mapping: the tables Group, User and Order, the column Key and the column Unit Price (with a space). NHibernate renders them with the dialect's quoting, so the SQL matches the real names.",
    "Ids are mapped with the assigned generator because the DDL declares no IDENTITY column.",
    "User.GroupId and Order.UserId are kept as writable scalar properties; the many-to-one navigations Group and User are mapped on the same columns with insert and update set to false, which avoids a repeated-column mapping error.",
    "Order.UnitPrice is mapped as Decimal with precision 10 and scale 2, matching DECIMAL(10,2). The product UnitPrice * Quantity is assumed to come back as a decimal value with its numeric value unchanged.",
    "Product.Version is a SQL Server rowversion, mapped as a NHibernate version property of type Binary with generated set to always. The [Timestamp] attribute of the source has the same meaning. Mapping it as a timestamp type would not read a byte array, so I did not use that type. This is the least certain part of the mapping.",
    "The entity classes have no Equals or GetHashCode overrides, because none of the tables has a composite key.",
    "Non-nullable reference properties keep the null-forgiving initializer = null! of the source, so the build raises no nullable warnings from them. Nullable columns use string? as in the source.",
    "Implicit joins in the source (o.User.Group.Name and o.User.Login) are written as explicit inner joins in HQL. The foreign keys are NOT NULL, so the rows match the source's inner joins.",
    "The source queries have no ORDER BY, so their row order is unspecified. I assumed the caller compares the rows without regard to order, or that both sides return them in the same order.",
    "Query parameters are set with SetString, because the free variables groupName and key are string values.",
    "No native SQL and no LINQ query was written, so no SqlQuery or CSharpLinqQuery file is in the answer."
  ]
}
```