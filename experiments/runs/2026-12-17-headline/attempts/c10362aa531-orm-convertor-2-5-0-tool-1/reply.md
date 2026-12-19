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
        <property name="Name" column="Name" not-null="true" length="100" />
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
        <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
        <property name="Name" column="Name" not-null="true" length="100" />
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
        <property name="Amount" column="Amount" not-null="true" precision="18" scale="2" />
        <property name="IsCancelled" column="IsCancelled" not-null="true" />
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
        <property name="Amount" column="Amount" not-null="true" precision="18" scale="2" />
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
        <property name="ProductName" column="ProductName" not-null="true" length="100" />
        <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
        <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    </class>
</hibernate-mapping>
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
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
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Loss (ShopBuyer): The class ShopBuyer derives from ShopParty, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (ShopVendor): The class ShopVendor derives from ShopParty, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (ShopInvoice.Customer): The relation 'Customer' states that its foreign key references 'CustomerNumber' of ShopCustomer, whose primary key is 'CustomerId'. The intermediate representation pairs a foreign key with the referenced entity's primary key (decision 012) and has no place for a reference to another column, so the referenced columns are dropped and the relation is translated as one onto the key; a query that navigates the relation would reach other rows and is refused (decision 226).",
    "Convention (ShopParty.PartyId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Failure (ShopBuyer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopVendor): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Convention (ShopCustomer.CustomerId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ShopOrder.OrderId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ShopInvoice.InvoiceId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ShopProduct.ProductId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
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
