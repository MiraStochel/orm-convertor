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

FILE: ShopContext.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Group" schema="{{schema}}" table="`Group`">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="User" schema="{{schema}}" table="`User`">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="GroupId"
                 not-null="true" insert="false" update="false" />
  </class>

  <class name="Order" schema="{{schema}}" table="`Order`">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="UserId"
                 not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal"
              precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" schema="{{schema}}" table="`Setting`">
    <id name="Key" type="String">
      <column name="`Key`" length="50" />
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" schema="{{schema}}" table="`Products`">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="Binary" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="rowversion" length="8" not-null="true" />
    </version>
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
        const string hql = """
            select o.OrderId, u.Login
            from Shop.Order o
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
from Shop.Order o
join o.User u
join u.Group g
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
        const string hql = """
            select s.Key, s.Value
            from Shop.Setting s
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
from Shop.Setting s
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
        const string hql = """
            select o.OrderId, o.UnitPrice * o.Quantity
            from Shop.Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity
from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = """
            select p.ProductId, p.Version
            from Shop.Product p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version
from Shop.Product p
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, tool and skill descriptions, a Windows workspace path, sandbox permissions, previously approved command prefixes, the date and time zone, and agent settings. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The caller supplies the mapping's default assembly when resolving entity class names, as described in the request.",
    "ShopContext.hbm.xml replaces the entity registrations in ShopContext.cs. The caller supplies the ISession.",
    "The scalar GroupId and UserId properties own writes to their foreign-key columns. The corresponding navigation properties read those same columns.",
    "The translation was not compiled or executed, as requested."
  ]
}
```