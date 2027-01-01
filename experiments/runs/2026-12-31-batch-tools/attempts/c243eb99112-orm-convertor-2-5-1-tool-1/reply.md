FILE: Group.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }

    public virtual string Name { get; set; } = null!;

}
```

FILE: Group.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Group" table="`Group`" schema="{{schema}}">
        <id name="GroupId" column="GroupId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" type="String" length="50" />
    </class>
</hibernate-mapping>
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

FILE: User.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="User" table="`User`" schema="{{schema}}">
        <id name="UserId" column="UserId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Login" not-null="true" type="String" length="50" />
        <property name="GroupId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Group" class="Group" column="GroupId" />
    </class>
</hibernate-mapping>
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual int UserId { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public virtual int Quantity { get; set; }

    public virtual User User { get; set; } = null!;

}
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Order" table="`Order`" schema="{{schema}}">
        <id name="OrderId" column="OrderId" type="Int32">
            <generator class="native" />
        </id>
        <property name="UserId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="UnitPrice" column="`Unit Price`" not-null="true" type="Decimal" precision="10" scale="2" />
        <property name="Quantity" not-null="true" type="Int32" />
        <many-to-one name="User" class="User" column="UserId" />
    </class>
</hibernate-mapping>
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

FILE: Setting.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Setting" table="Setting" schema="{{schema}}">
        <id name="Key" type="String">
            <column name="`Key`" length="50" />
            <generator class="assigned" />
        </id>
        <property name="Value" not-null="false" type="String" length="200" />
    </class>
</hibernate-mapping>
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int ProductId { get; set; }

    public virtual byte[] Version { get; set; } = null!;

    public virtual string Name { get; set; } = null!;

}
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Product" table="Products" schema="{{schema}}">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="native" />
        </id>
        <version name="Version" generated="always" type="binary">
            <column name="Version" not-null="true" length="8" sql-type="timestamp" />
        </version>
        <property name="Name" not-null="true" type="String" length="100" />
    </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroupQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
public static IQuery FindOrdersOfGroup(ISession session, string groupName)
{
    return session.CreateQuery(
        """
        select o.OrderId as OrderId, o_User.Login as Login
        from Order o
            inner join User o_User with o.UserId = o_User.UserId
            inner join Shop.Group o_User_Group with o_User.GroupId = o_User_Group.GroupId
        where o_User_Group.Name = :groupName
        """)
        .SetParameter("groupName", groupName);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select o.OrderId as OrderId, o_User.Login as Login
from Order o
    inner join User o_User with o.UserId = o_User.UserId
    inner join Shop.Group o_User_Group with o_User.GroupId = o_User_Group.GroupId
where o_User_Group.Name = :groupName
```

FILE: FindOrdersOfGroupLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrdersOfGroupLinqQuery
{
public static IQueryable FindOrdersOfGroup(ISession session, string groupName)
{
    return session.Query<Order>()
        .Join(session.Query<User>(), o => o.UserId, o_User => o_User.UserId, (o, o_User) => new { o, o_User })
        .Join(session.Query<Group>(), t => t.o_User.GroupId, o_User_Group => o_User_Group.GroupId, (t, o_User_Group) => new { t.o, t.o_User, o_User_Group })
        .Where(t => t.o_User_Group.Name == groupName)
        .Select(t => new { OrderId = t.o.OrderId, Login = t.o_User.Login });
}
}
```

FILE: FindSettingValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindSettingValueQuery
{
public static IQuery FindSettingValue(ISession session, string key)
{
    return session.CreateQuery(
        """
        select s.Key as Key, s.Value as Value
        from Setting s
        where s.Key = :key
        """)
        .SetParameter("key", key);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select s.Key as Key, s.Value as Value
from Setting s
where s.Key = :key
```

FILE: FindSettingValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindSettingValueLinqQuery
{
public static IQueryable FindSettingValue(ISession session, string key)
{
    return session.Query<Setting>()
        .Where(s => s.Key == key)
        .Select(s => new { Key = s.Key, Value = s.Value });
}
}
```

FILE: FindLineAmountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLineAmountsQuery
{
public static IQuery FindLineAmounts(ISession session)
{
    return session.CreateQuery(
        """
        select o.OrderId as OrderId, cast(o.UnitPrice * o.Quantity as decimal) as Amount
        from Order o
        """);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select o.OrderId as OrderId, cast(o.UnitPrice * o.Quantity as decimal) as Amount
from Order o
```

FILE: FindLineAmountsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLineAmountsLinqQuery
{
public static IQueryable FindLineAmounts(ISession session)
{
    return session.Query<Order>()
        .Select(o => new { OrderId = o.OrderId, Amount = o.UnitPrice * o.Quantity });
}
}
```

FILE: FindProductVersionsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductVersionsQuery
{
public static IQuery FindProductVersions(ISession session)
{
    return session.CreateQuery(
        """
        select p.ProductId as ProductId, p.Version as Version
        from Product p
        """);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.Version as Version
from Product p
```

FILE: FindProductVersionsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductVersionsLinqQuery
{
public static IQueryable FindProductVersions(ISession session)
{
    return session.Query<Product>()
        .Select(p => new { ProductId = p.ProductId, Version = p.Version });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ShopContext.cs, artifact CSharp): The class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Supplied (Group.GroupId): Database type Integer supplied by the database catalog from '{{schema}}.Group'.",
    "Supplied (Group.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Group'.",
    "Conflict (Group.GroupId): The source states the strategy Auto, the catalog column 'GroupId' is not an IDENTITY column of '{{schema}}.Group'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (User.UserId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Login): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.GroupId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Conflict (User.UserId): The source states the strategy Auto, the catalog column 'UserId' is not an IDENTITY column of '{{schema}}.User'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Order.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.Order'.",
    "Supplied (Order.UserId): Database type Integer supplied by the database catalog from '{{schema}}.Order'.",
    "Supplied (Order.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.Order'.",
    "Supplied (Order.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.Order'.",
    "Conflict (Order.OrderId): The source states the strategy Auto, the catalog column 'OrderId' is not an IDENTITY column of '{{schema}}.Order'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Setting.Key): Database type VarChar supplied by the database catalog from '{{schema}}.Setting'.",
    "Supplied (Setting.Value): Database type VarChar supplied by the database catalog from '{{schema}}.Setting'.",
    "Supplied (Product.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.Version): Database type VarBinary supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.Version): Length 8 supplied by the database catalog from '{{schema}}.Products'.",
    "Conflict (Product.ProductId): The source states the strategy Auto, the catalog column 'ProductId' is not an IDENTITY column of '{{schema}}.Products'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Convention (query FindLineAmounts, unit FindLineAmounts.query.cs, artifact CSharpQuery): HQL in NHibernate 5.7.0 hands '(o.Unit Price Multiply o.Quantity)' over as another scalar than the decimal SQL Server computes - a whole number or a Double -, so the value was cast to decimal, which NHibernate writes as DECIMAL(29,10) and which keeps its fraction to ten decimal places."
  ]
}
```
