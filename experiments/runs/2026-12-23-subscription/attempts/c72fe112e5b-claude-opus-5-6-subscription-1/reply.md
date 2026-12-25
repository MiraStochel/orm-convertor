FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>
  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="Binary" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroupQuery.cs | CSharpQuery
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

FILE: FindSettingValueQuery.cs | CSharpQuery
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

FILE: FindLineAmountsQuery.cs | CSharpQuery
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

FILE: FindProductVersionsQuery.cs | CSharpQuery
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, a note on time estimates, model name, current date); it was not used for the translation.",
    "The interface supplied environment information (working directory, operating system, shell); it was not used for the translation.",
    "The interface supplied the user's account e-mail address as automatic context; it was ignored."
  ],
  "assumptions": [
    "The table names Group, User and Order and the column names Key, Value and Unit Price are quoted with backticks in the mapping, because they are reserved words, contain a space or are quoted as a precaution, and the caller sets hbm2ddl.keywords to none.",
    "The integer keys use the generator 'assigned', because the existing tables have no IDENTITY columns, although Entity Framework Core would treat them as generated by convention.",
    "The foreign key columns are mapped twice, as in the source: the many-to-one associations User and Group write the column, and the scalar properties UserId and GroupId are read-only (insert=false, update=false). Code that saves entities must therefore set the association.",
    "The ROWVERSION column is mapped as a version element of type Binary with generated=always, which corresponds to the [Timestamp] concurrency token of the source.",
    "ShopContext has no counterpart file: its DbSets are replaced by the mapping document and the ISession passed to each query.",
    "The free variables groupName and key are non-null strings.",
    "Amount is calculated by the server as decimal times int; its scale may differ from the one Entity Framework Core returns, but the numeric value is the same.",
    "The source queries define no order, so the row order is not specified in the translation either.",
    "The code was neither compiled nor run."
  ]
}
```