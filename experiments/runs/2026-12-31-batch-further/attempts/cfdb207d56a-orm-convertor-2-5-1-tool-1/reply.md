FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; }

}
```

FILE: ShopParty.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopParty" table="ShopParties" schema="{{schema}}">
        <id name="PartyId" column="PartyId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Name" column="Name" not-null="true" type="String" length="100" />
    </class>
</hibernate-mapping>
```

FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual int CustomerNumber { get; set; }

    public virtual string Name { get; set; }

    public virtual IList<ShopOrder>? Orders { get; set; }

}
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="CustomerNumber" column="CustomerNumber" not-null="true" type="Int32" unique="true" />
        <property name="Name" column="Name" not-null="true" type="String" length="100" />
        <bag name="Orders" inverse="true">
            <key column="CustomerId" />
            <one-to-many class="ShopOrder" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int OrderId { get; set; }

    public virtual decimal Amount { get; set; }

    public virtual bool IsCancelled { get; set; }

    public virtual ShopCustomer Customer { get; set; }

}
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
        <id name="OrderId" column="OrderId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Amount" column="Amount" not-null="true" type="Decimal" precision="18" scale="2" />
        <property name="IsCancelled" column="IsCancelled" not-null="true" type="Boolean" />
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" />
    </class>
</hibernate-mapping>
```

FILE: ShopInvoice.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }

    public virtual decimal Amount { get; set; }

    public virtual ShopCustomer Customer { get; set; }

}
```

FILE: ShopInvoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
        <id name="InvoiceId" column="InvoiceId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Amount" column="Amount" not-null="true" type="Decimal" precision="18" scale="2" />
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" />
    </class>
</hibernate-mapping>
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

}
```

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ProductName" column="ProductName" not-null="true" type="String" length="100" />
        <property name="UnitPrice" column="UnitPrice" not-null="true" type="Decimal" precision="18" scale="2" />
        <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" type="Boolean" />
    </class>
</hibernate-mapping>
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
    "Loss (ShopParty, unit ShopParty.java, artifact JavaEntity): The class annotation @Inheritance has no counterpart in the intermediate representation and was dropped.",
    "Loss (ShopParty, unit ShopParty.java, artifact JavaEntity): The class annotation @DiscriminatorColumn has no counterpart in the intermediate representation and was dropped.",
    "Loss (ShopBuyer, unit ShopBuyer.java, artifact JavaEntity): The class annotation @DiscriminatorValue has no counterpart in the intermediate representation and was dropped.",
    "Loss (ShopVendor, unit ShopVendor.java, artifact JavaEntity): The class annotation @DiscriminatorValue has no counterpart in the intermediate representation and was dropped.",
    "Loss (ShopCustomer.ShipTo, unit ShopCustomer.java, artifact JavaEntity): The property is mapped by @Embedded, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ShopProduct.Tags, unit ShopProduct.java, artifact JavaEntity): The initializer 'new HashSet<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopProduct.Tags, unit ShopProduct.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ShopProduct, unit ShopProduct.java, artifact JavaEntity): The class annotation @SQLRestriction has no counterpart in the intermediate representation and was dropped.",
    "Loss (ShopAddress): @Embeddable makes ShopAddress a value type of the entities holding it, not an entity; the intermediate representation carries only flat classes (excluded area 2), so the class is not translated and the properties typed by it leave with it (decision 177).",
    "Supplied (ShopParty.PartyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopParties'.",
    "Supplied (ShopParty.PartyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopParties'.",
    "Supplied (ShopParty.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopParties'.",
    "Supplied (ShopParty.PartyId): Assigned generation supplied by the database catalog: 'PartyId' of '{{schema}}.ShopParties' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Incompleteness (ShopBuyer): No table matching the entity was found in the catalog; its mapping facts cannot be completed.",
    "Incompleteness (ShopVendor): No table matching the entity was found in the catalog; its mapping facts cannot be completed.",
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Assigned generation supplied by the database catalog: 'CustomerId' of '{{schema}}.ShopCustomers' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrder.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.Amount): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Assigned generation supplied by the database catalog: 'OrderId' of '{{schema}}.ShopOrders' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopInvoice.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.ShopInvoices'.",
    "Supplied (ShopInvoice.InvoiceId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopInvoices'.",
    "Supplied (ShopInvoice.Amount): Database type Decimal supplied by the database catalog from '{{schema}}.ShopInvoices'.",
    "Supplied (ShopInvoice.InvoiceId): Assigned generation supplied by the database catalog: 'InvoiceId' of '{{schema}}.ShopInvoices' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Assigned generation supplied by the database catalog: 'ProductId' of '{{schema}}.ShopProducts' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Incompleteness (ShopInvoice): The catalog states the foreign key FK_ShopInvoices_ShopCustomers towards 'ShopCustomer', but its columns do not pair with that entity's primary key; the relation is not supplied.",
    "Supplied (ShopCustomer.CustomerNumber): Name 'UQ_ShopCustomers_CustomerNumber' of the unique constraint over (CustomerNumber) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Loss (ShopBuyer): The class ShopBuyer derives from ShopParty, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (ShopVendor): The class ShopVendor derives from ShopParty, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (ShopInvoice.Customer): The relation 'Customer' states that its foreign key references 'CustomerNumber' of ShopCustomer, whose primary key is 'CustomerId'. The intermediate representation pairs a foreign key with the referenced entity's primary key (decision 012) and has no place for a reference to another column, so the referenced columns are dropped and the relation is translated as one onto the key; a query that navigates the relation would reach other rows and is refused (decision 226).",
    "Failure (ShopBuyer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopVendor): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (query FindBuyers, unit FindBuyers.jpql, artifact CSharpQuery): The query reads the entity 'ShopBuyer', whose rows the source reads through the hierarchy the source maps over it and its base class 'ShopParty', which the query representation does not carry; the table the entity would be read from as a flat class holds other rows, or does not exist; no artifact was generated.",
    "Failure (query FindCustomersInCity, unit FindCustomersInCity.jpql, artifact JpqlQuery): A projected path cannot be read - 'c.ShipTo' in the path 'c.ShipTo.Street', which names no association the mapping of 'ShopCustomer' declares, so no relation was there to derive the implicit join from -, and it cannot be dropped either: a path through an association has the semantics of an inner join, so the query without it would return other rows; no artifact was generated.",
    "Failure (query FindCustomersInCity, unit FindCustomersInCity.jpql, artifact JpqlQuery): The where clause uses 'c.ShipTo' in the path 'c.ShipTo.City', which names no association the mapping of 'ShopCustomer' declares, so no relation was there to derive the implicit join from, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Failure (query FindInvoicesWithCustomer, unit FindInvoicesWithCustomer.jpql, artifact JpqlQuery): The join along the association path 'i.Customer' crosses a relation whose foreign key references the column 'CustomerNumber' of ShopCustomer rather than the primary key the mapping pairs it with (decision 012), so the join would reach other rows than the source's; a query emitted without its join would return different rows; no artifact was generated.",
    "Failure (query FindProductsTagged, unit FindProductsTagged.jpql, artifact JpqlQuery): The join along the association path 'p.Tags' names no association the mapping of 'ShopProduct' declares, so no relation was there to derive the join condition from; a query emitted without its join would return different rows; no artifact was generated.",
    "Failure (query FindProductsTagged, unit FindProductsTagged.jpql, artifact JpqlQuery): The where clause uses a comparison of 't' with 'tag' that names a whole entity rather than a value, which the query representation carries only as a single-valued association compared with the row it points at, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Failure (query FindProductsAbovePrice, unit FindProductsAbovePrice.jpql, artifact CSharpQuery): The query reads the entity 'ShopProduct', whose rows the source filters by the annotation @SQLRestriction of its class, which the query representation does not carry; a query emitted without it would return rows the source leaves out; no artifact was generated."
  ]
}
```
