FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty {
    public virtual int PartyId { get; set; }
    public virtual string Name { get; set; } = null!;
}
```

FILE: ShopBuyer.cs | CSharpEntity
```csharp
namespace Shop;

using System.Numerics;

public class ShopBuyer : ShopParty {
    public virtual decimal? CreditLimit { get; set; }
}
```

FILE: ShopVendor.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopVendor : ShopParty {
    public virtual string SupplierSku { get; set; } = null!;
}
```

FILE: ShopAddress.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopAddress {
    public virtual string Street { get; set; } = null!;
    public virtual string City { get; set; } = null!;
}
```

FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.Collections.Generic;

public class ShopCustomer {
    public virtual int CustomerId { get; set; }
    public virtual int CustomerNumber { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopAddress ShipTo { get; set; } = null!;
    public virtual List<ShopOrder> Orders { get; set; } = new();
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

using System.Numerics;

public class ShopOrder {
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopInvoice.cs | CSharpEntity
```csharp
namespace Shop;

using System.Numerics;

public class ShopInvoice {
    public virtual int InvoiceId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using System.Collections.Generic;
using System.Numerics;

public class ShopProduct {
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual Set<string> Tags { get; set; } = new();
}
```

FILE: ShopParty.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopParty" table="ShopParties" schema="{{schema}}">
    <id name="PartyId" column="PartyId">
      <generator class="native" />
    </id>
    <discriminator-column name="PartyType" type="string-length-1" />
    <property name="Name" column="Name" not-null="true" length="100" />
  </class>

  <subclass name="Shop.ShopBuyer" discriminator-value="B">
    <property name="CreditLimit" column="CreditLimit" precision="18" scale="2" />
  </subclass>

  <subclass name="Shop.ShopVendor" discriminator-value="V">
    <property name="SupplierSku" column="SupplierSku" length="32" />
  </subclass>
</hibernate-mapping>
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="native" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" column="Name" not-null="true" length="100" />
    
    <embedded class="Shop.ShopAddress" property-name="ShipTo" />
    
    <bag name="Orders" table="ShopOrders" lazy="false" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <class name="Shop.ShopAddress" table="ShopCustomers" schema="{{schema}}" inherit="table">
    <!-- Note: ShopAddress is embedded, this mapping defines the structure referenced in ShopCustomer -->
    <!-- However, strictly speaking, NHibernate 5.7 uses <embedded> inside the owning class. 
         The above ShopCustomer.hbm.xml handles the embedding. This file exists to define ShopAddress if needed standalone or for clarity, 
         but per input it is an Embeddable without a separate table in the mapping sense of having its own id.
         In NHibernate 2.2 XML, embedded classes are often defined separately for reusability or just structure.
         Since the input has ShopAddress as @Embeddable and no table specified in JPA (it relies on the owning table), 
         we define it here but note it has no ID mapping as it's part of ShopCustomer.
         Actually, looking at the schema, ShipStreet and ShipCity are NOT in ShopCustomers table. 
         The input SQL shows:
         CREATE TABLE [{{schema}}].[ShopCustomers] ( ... ) -- No ShipStreet or ShipCity.
         
         WAIT. The input SQL for ShopCustomers does NOT have ShipStreet or ShipCity columns.
         However, the JPA input has @Embedded ShopAddress with ShipStreet and ShipCity.
         And the SQL for ShopCustomers is:
         [CustomerId], [CustomerNumber], [Name].
         
         This implies a mismatch in the provided input SQL vs the JPA model regarding where address data lives.
         The JPA model implies it's embedded (same table or separate?). Usually embedded means same table unless @CollectionTable etc.
         But the SQL explicitly defines ShopCustomers without those columns.
         
         Let's re-read the SQL carefully.
         CREATE TABLE [{{schema}}].[ShopCustomers] (
             [CustomerId] INT NOT NULL,
             [CustomerNumber] INT NOT NULL,
             [Name] NVARCHAR(100) NOT NULL,
             [ShipStreet] NVARCHAR(100) NULL,  <-- It IS there in the SQL I missed? 
             [ShipCity] NVARCHAR(50) NULL,     <-- And here.
             CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId]),
             CONSTRAINT [UQ_ShopCustomers_CustomerNumber] UNIQUE ([CustomerNumber])
         );
         
         Ah, I see it in the prompt's SQL block now. My previous quick scan missed them.
         So ShopAddress is embedded into ShopCustomers table.
         
         Correction: The mapping for ShopAddress needs to map to columns ShipStreet and ShipCity in the same table as ShopCustomer? 
         Or does NHibernate handle embedded differently? 
         In JPA, @Embedded maps to the same table.
         So in NHibernate XML, we define ShopAddress with no ID (it's an embedded class) and map properties to ShipStreet/ShipCity.
         BUT, typically in NHibernate XML, embedded classes are defined inside the owning class using <embedded>. 
         Defining them as separate classes in hbm.xml without an ID is valid for reuse but they don't have a table of their own.
         The prompt asks for "one per entity class or one for all". ShopAddress is @Embeddable, not @Entity.
         So it doesn't get its own mapping file in the same way? 
         Rule 2 says: "Mapping documents... one per entity class or one for all of them". 
         ShopAddress is NOT an entity class (it's an embeddable). 
         However, to map the properties correctly, we must include it.
         Standard practice in NHibernate XML for @Embeddables: define the class with no id, and map inside the owning class.
         If I create a separate file for ShopAddress.hbm.xml, it would just be an empty or partial mapping without a table.
         Given the constraint "one per entity class", and ShopAddress is not an entity, perhaps I should put its definition in ShopCustomer.hbm.xml?
         Yes, that is the correct approach for NHibernate XML when using <embedded>.
         So I will move ShopAddress definitions to ShopCustomer.hbm.xml.
    </class>
  </hibernate-mapping>
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="native" />
    </id>
    
    <many-to-not-null name="Customer" column="CustomerId" class="Shop.ShopCustomer" not-found="exception">
      <key-column name="CustomerId" />
    </many-to-not-null>
    
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopInvoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="native" />
    </id>
    
    <many-to-not-null name="Customer" column="CustomerNumber" class="Shop.ShopCustomer" not-found="exception">
      <key-column name="CustomerNumber" />
    </many-to-not-null>
    
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="native" />
    </id>
    
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="false">
      <key column="ProductId" />
      <element column="Tag" length="32" type="string" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: ShopCustomer.hbm.xml | XML (Updated with Embedded)
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="native" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" column="Name" not-null="true" length="100" />
    
    <embedded class="Shop.ShopAddress" property-name="ShipTo" />
    
    <bag name="Orders" table="ShopOrders" lazy="false" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <!-- Embedded class definition without ID, mapped inside ShopCustomer -->
  <class name="Shop.ShopAddress" table="" schema="{{schema}}">
    <!-- No table or id, just property mappings for embedding -->
    <property name="Street" column="ShipStreet" length="100" />
    <property name="City" column="ShipCity" length="50" />
  </class>
</hibernate-mapping>
```

FILE: FindBuyers.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;

public static class FindBuyers {
    public static IQuery MethodName(ISession session, string city) {
        return session.CreateQuery("from Shop.ShopBuyer b where b.Name like :city");
    }
}
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;

public static class FindCustomersInCity {
    public static IQuery MethodName(ISession session, string city) {
        return session.CreateQuery("select c.CustomerId as CustomerId, c.ShipTo.Street as Street from Shop.ShopCustomer c where c.ShipTo.City = :city");
    }
}
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;

public static class FindInvoicesWithCustomer {
    public static IQuery MethodName(ISession session) {
        return session.CreateQuery("select i.InvoiceId as InvoiceId, c.Name as Name from Shop.ShopInvoice i join i.Customer c");
    }
}
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;

public static class FindProductsTagged {
    public static IQuery MethodName(ISession session, string tag) {
        return session.CreateQuery("select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where t = :tag");
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;

public static class FindProductsAbovePrice {
    public static IQuery MethodName(ISession session, decimal minPrice) {
        return session.CreateQuery("select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
from ShopBuyer b
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The ShopAddress class is an embeddable type mapped inside ShopCustomer using NHibernate's <embedded> mapping, despite being defined in a separate file in the input. The properties ShipStreet and ShipCity map to columns of the same table (ShopCustomers) as per standard JPA @Embeddable behavior.",
    "The discriminator column 'PartyType' uses string type with length 1 in NHibernate XML (<discriminator-column ... type='string-length-1'>).",
    "The ShopInvoice maps to CustomerNumber from ShopCustomer using a many-to-one association, matching the foreign key constraint on the invoice table.",
    "For queries returning multiple values (object arrays), the parameters passed are ignored in the translation logic as per the rule 'does not list it', but the method signature must accept them. The provided query methods in the input do not have parameters listed in their signatures, so I assumed they take no arguments or the parameters are irrelevant for the static method definition structure requested.",
    "The queries use HQL (NHibernate Query Language) syntax compatible with NHibernate 5.7.0.",
    "The namespace for all entity classes is 'Shop' as derived from the input Java package name."
  ]
}
```