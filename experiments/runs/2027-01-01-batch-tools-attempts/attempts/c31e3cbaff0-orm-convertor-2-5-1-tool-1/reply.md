FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }

    public virtual string name { get; set; }

    public virtual IList<Invoice> invoices { get; set; }

}
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Customer" table="Customers" schema="{{schema}}">
        <id name="customerId" column="CustomerId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="name" column="Name" not-null="true" type="String" length="100" />
        <bag name="invoices" inverse="true">
            <key column="CustomerId" />
            <one-to-many class="Invoice" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }

    public virtual string name { get; set; }

    public virtual decimal unitPrice { get; set; }

}
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Product" table="Products" schema="{{schema}}">
        <id name="productId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="name" column="Name" not-null="true" type="String" length="100" />
        <property name="unitPrice" column="UnitPrice" not-null="true" type="Decimal" precision="18" scale="2" />
    </class>
</hibernate-mapping>
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Shop;

public class Invoice
{
    public virtual int invoiceId { get; set; }

    public virtual DateTime issuedAt { get; set; }

    public virtual DateTime? paidAt { get; set; }

    public virtual decimal total { get; set; }

    public virtual Customer customer { get; set; }

    public virtual IList<InvoiceLine> lines { get; set; }

}
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Invoice" table="Invoices" schema="{{schema}}">
        <id name="invoiceId" column="InvoiceId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="issuedAt" column="IssuedAt" not-null="true" type="DateTime" />
        <property name="paidAt" column="PaidAt" not-null="false" type="DateTime" />
        <property name="total" column="Total" not-null="true" type="Decimal" precision="18" scale="2" />
        <many-to-one name="customer" class="Customer" column="CustomerId" />
        <bag name="lines" inverse="true">
            <key column="InvoiceId" />
            <one-to-many class="InvoiceLine" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Shop;

public class InvoiceLine
{
    public virtual int lineId { get; set; }

    public virtual int quantity { get; set; }

    public virtual Invoice invoice { get; set; }

    public virtual Product product { get; set; }

}
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
        <id name="lineId" column="LineId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="quantity" column="Quantity" not-null="true" type="Int32" />
        <many-to-one name="invoice" class="Invoice" column="InvoiceId" />
        <many-to-one name="product" class="Product" column="ProductId" />
    </class>
</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoicesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
public static IQuery FindCustomersWithLargeInvoices(ISession session)
{
    return session.CreateQuery(
        """
        select distinct c
        from Customer c
            inner join Invoice i with i.customer = c
        where i.total >= 1000
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select distinct c
from Customer c
    inner join Invoice i with i.customer = c
where i.total >= 1000
```

FILE: FindCustomersWithLargeInvoicesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersWithLargeInvoicesLinqQuery
{
public static IQueryable<Customer> FindCustomersWithLargeInvoices(ISession session)
{
    return session.Query<Customer>()
        .Join(session.Query<Invoice>(), c => c.customerId, i => i.customer.customerId, (c, i) => new { c, i })
        .Where(t => t.i.total >= 1000)
        .Select(t => t.c)
        .Distinct();
}
}
```

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
public static IQuery FindProductsInBulkLines(ISession session)
{
    return session.CreateQuery(
        """
        select distinct p
        from InvoiceLine l
            inner join Product p with l.product = p
        where l.quantity >= 5
        """);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select distinct p
from InvoiceLine l
    inner join Product p with l.product = p
where l.quantity >= 5
```

FILE: FindProductsInBulkLinesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductsInBulkLinesLinqQuery
{
public static IQueryable<Product> FindProductsInBulkLines(ISession session)
{
    return session.Query<InvoiceLine>()
        .Join(session.Query<Product>(), l => l.product.productId, p => p.productId, (l, p) => new { l, p })
        .Where(t => t.l.quantity >= 5)
        .Select(t => t.p)
        .Distinct();
}
}
```

FILE: FindCustomersWithSmallInvoicesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
public static IQuery FindCustomersWithSmallInvoices(ISession session)
{
    return session.CreateQuery(
        """
        select distinct c
        from Customer c
            inner join Invoice i with i.customer = c
        where i.total < 500
        """);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select distinct c
from Customer c
    inner join Invoice i with i.customer = c
where i.total < 500
```

FILE: FindCustomersWithSmallInvoicesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersWithSmallInvoicesLinqQuery
{
public static IQueryable<Customer> FindCustomersWithSmallInvoices(ISession session)
{
    return session.Query<Customer>()
        .Join(session.Query<Invoice>(), c => c.customerId, i => i.customer.customerId, (c, i) => new { c, i })
        .Where(t => t.i.total < 500)
        .Select(t => t.c)
        .Distinct();
}
}
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
public static IQuery FindCustomersBuyingChisels(ISession session)
{
    return session.CreateQuery(
        """
        select distinct c
        from Customer c
            cross join InvoiceLine l
            inner join Invoice l_invoice with l.invoice = l_invoice
            inner join Product l_product with l.product = l_product
        where l_invoice.customer.customerId = c.customerId and l_product.name = 'Chisel'
        """);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
select distinct c
from Customer c
    cross join InvoiceLine l
    inner join Invoice l_invoice with l.invoice = l_invoice
    inner join Product l_product with l.product = l_product
where l_invoice.customer.customerId = c.customerId and l_product.name = 'Chisel'
```

FILE: FindCustomersBuyingChiselsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersBuyingChiselsLinqQuery
{
public static IQueryable<Customer> FindCustomersBuyingChisels(ISession session)
{
    return session.Query<Customer>()
        .SelectMany(c => session.Query<InvoiceLine>(), (c, l) => new { c, l })
        .Join(session.Query<Invoice>(), t => t.l.invoice.invoiceId, l_invoice => l_invoice.invoiceId, (t, l_invoice) => new { t.c, t.l, l_invoice })
        .Join(session.Query<Product>(), t => t.l.product.productId, l_product => l_product.productId, (t, l_product) => new { t.c, t.l, t.l_invoice, l_product })
        .Where(t => t.l_invoice.customer.customerId == t.c.customerId && t.l_product.name == "Chisel")
        .Select(t => t.c)
        .Distinct();
}
}
```

FILE: FindLargestInvoicesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLargestInvoicesQuery
{
public static IQuery FindLargestInvoices(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
        FROM {{schema}}.Invoices AS i
        ORDER BY i.Total DESC
        """)
        .AddScalar("invoiceId", NHibernateUtil.Int32)
        .AddScalar("total", NHibernateUtil.Decimal);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC
```

FILE: FindWeeksToPaymentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
public static IQuery FindWeeksToPayment(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
        FROM {{schema}}.Invoices AS i
        WHERE i.PaidAt IS NOT NULL
        """)
        .AddScalar("invoiceId", NHibernateUtil.Int32)
        .AddScalar("weeksToPay", NHibernateUtil.Int32);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices AS i
WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
public static IQuery FindInvoiceCountsPerCustomer(ISession session)
{
    return session.CreateQuery(
        """
        select c.customerId as customerId, count(i.invoiceId) as invoiceCount
        from Customer c
            left join Invoice i with i.customer = c
        group by c.customerId
        """);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount
from Customer c
    left join Invoice i with i.customer = c
group by c.customerId
```

FILE: FindInvoiceCountsPerCustomerLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindInvoiceCountsPerCustomerLinqQuery
{
public static IQueryable FindInvoiceCountsPerCustomer(ISession session)
{
    return session.Query<Customer>()
        .GroupJoin(session.Query<Invoice>(), c => c.customerId, i => i.customer.customerId, (c, iGroup) => new { c, iGroup })
        .SelectMany(pair => pair.iGroup.DefaultIfEmpty(), (pair, i) => new { pair.c, i })
        .GroupBy(t => t.c.customerId)
        .Select(g => new { customerId = g.Key, invoiceCount = g.Sum(t => t.i != null ? 1 : 0) });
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
    "Loss (Customer.invoices, unit Customer.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (Invoice.lines, unit Invoice.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Supplied (Customer.customerId): Database type Integer supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.customerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.name): Database type VarChar supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.customerId): Assigned generation supplied by the database catalog: 'CustomerId' of '{{schema}}.Customers' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (Product.productId): Database type Integer supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.productId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.name): Database type VarChar supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.unitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.Products'.",
    "Supplied (Product.productId): Assigned generation supplied by the database catalog: 'ProductId' of '{{schema}}.Products' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (Invoice.invoiceId): Database type Integer supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.invoiceId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.issuedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.issuedAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.paidAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.paidAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.paidAt): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.total): Database type Decimal supplied by the database catalog from '{{schema}}.Invoices'.",
    "Supplied (Invoice.invoiceId): Assigned generation supplied by the database catalog: 'InvoiceId' of '{{schema}}.Invoices' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (InvoiceLine.lineId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLines'.",
    "Supplied (InvoiceLine.lineId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLines'.",
    "Supplied (InvoiceLine.quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLines'.",
    "Supplied (InvoiceLine.lineId): Assigned generation supplied by the database catalog: 'LineId' of '{{schema}}.InvoiceLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Loss (Invoice.issuedAt, artifact XML): NHibernate's mapping schema admits only a positive precision, so precision 0 cannot be expressed and is dropped (decision 004).",
    "Loss (Invoice.paidAt, artifact XML): NHibernate's mapping schema admits only a positive precision, so precision 0 cannot be expressed and is dropped (decision 004).",
    "Convention (query FindCustomersWithLargeInvoices, unit FindCustomersWithLargeInvoices.jpql, artifact JpqlQuery): The query selects the entity 'c' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query FindProductsInBulkLines, unit FindProductsInBulkLines.jpql, artifact JpqlQuery): The query selects the entity 'p' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query FindCustomersWithSmallInvoices, unit FindCustomersWithSmallInvoices.jpql, artifact JpqlQuery): The query selects the entity 'c' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query FindCustomersBuyingChisels, unit FindCustomersBuyingChisels.jpql, artifact JpqlQuery): The query selects the entity 'c' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Fallback (query FindLargestInvoices, unit FindLargestInvoices.jpql, artifact CSharpQuery): The query takes with its slice the rows that tie with the last one (WITH TIES), which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindWeeksToPayment, unit FindWeeksToPayment.jpql, artifact CSharpQuery): The function DateDiff is not one the query language of NHibernate speaks, and the tool does not invent a spelling for it, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
