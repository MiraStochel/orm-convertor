FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId")
    private int CountryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsoCode")
    private String IsoCode;

    public Country() {
    }

    public int getCountryId() {
        return this.CountryId;
    }

    public void setCountryId(int value) {
        this.CountryId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getIsoCode() {
        return this.IsoCode;
    }

    public void setIsoCode(String value) {
        this.IsoCode = value;
    }
}
```

FILE: Address.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId")
    private int AddressId;

    @Column(name = "City")
    private String City;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "Country")
    private Country Country;

    public Address() {
    }

    public int getAddressId() {
        return this.AddressId;
    }

    public void setAddressId(int value) {
        this.AddressId = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public Country getCountry() {
        return this.Country;
    }

    public void setCountry(Country value) {
        this.Country = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "Address")
    private Address Address;

    public Customer() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Address getAddress() {
        return this.Address;
    }

    public void setAddress(Address value) {
        this.Address = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId")
    private int InvoiceId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "Customer")
    private Customer Customer;

    @Column(name = "IssuedAt")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total")
    private BigDecimal Total;

    public Invoice() {
    }

    public int getInvoiceId() {
        return this.InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public LocalDateTime getIssuedAt() {
        return this.IssuedAt;
    }

    public void setIssuedAt(LocalDateTime value) {
        this.IssuedAt = value;
    }

    public LocalDateTime getPaidAt() {
        return this.PaidAt;
    }

    public void setPaidAt(LocalDateTime value) {
        this.PaidAt = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query findAddressCountries(EntityManager em) {
        String jpql = "select a.AddressId, a.City, co.Name from Address a join a.Country co";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
select a.AddressId, a.City, co.Name from Address a join a.Country co
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = "select c.CustomerId, c.Name, a.City from Customer c left join c.Address a";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
select c.CustomerId, c.Name, a.City from Customer c left join c.Address a
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = "select co.Name, sum(i.Total) from Invoice i join i.Customer c join c.Address a join a.Country co group by co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
select co.Name, sum(i.Total) from Invoice i join i.Customer c join c.Address a join a.Country co group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = "select c.CustomerId, c.Name from Customer c where c.Address.AddressId in (select a.AddressId from Address a join a.Country co where co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.CustomerId, c.Name from Customer c where c.Address.AddressId in (select a.AddressId from Address a join a.Country co where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = "select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = "select i.InvoiceId, cast((i.PaidAt - i.IssuedAt) by day as Integer), case when i.PaidAt is null then 'no' else 'yes' end from Invoice i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
select i.InvoiceId, cast((i.PaidAt - i.IssuedAt) by day as Integer), case when i.PaidAt is null then 'no' else 'yes' end from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = "select i.InvoiceId, c.Name, i.Total from Invoice i join i.Customer c where i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
select i.InvoiceId, c.Name, i.Total from Invoice i join i.Customer c where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface carrying the user's email address (ignored, not used in the answer)",
    "An environment description from the interface: working directory, platform, shell, OS version, current date and model identity (ignored, except for the model name reported here)",
    "A system note that the agent is built on Anthropic's Claude Agent SDK (ignored)"
  ],
  "assumptions": [
    "The package is `Billing`, the namespace of the input.",
    "Each table's primary key is its `<Class>Id` column (CountryId, AddressId, CustomerId, InvoiceId); the input does not declare keys. No key generation is mapped because the queries only read.",
    "The foreign-key properties Address.Country, Customer.Address and Invoice.Customer keep their names and columns but are mapped as lazy @ManyToOne associations instead of int values. With an int attribute named like the target entity, HQL would read `join Country co on ...` as a join over the attribute `Country` of the root rather than over the entity. The association joins (`join a.Country co`, `left join c.Address a`, ...) produce the same ON conditions on the same columns as the source SQL.",
    "Entities use field access (annotations on fields) so the attribute names keep the C# spelling (CountryId, Name, IsoCode, ...); the JPQL uses these names. Every column name is given explicitly in @Column/@JoinColumn.",
    "Type mapping: C# int -> int, string -> String, DateTime/DateTime? -> java.time.LocalDateTime, decimal -> java.math.BigDecimal. The actual SQL Server column types are not given and are assumed compatible (int, (n)varchar, date/datetime/datetime2, decimal/numeric/money).",
    "FindOpenInvoicesOf2025: the string literal '2025-01-01' is written as the JDBC timestamp literal {ts '2025-01-01 00:00:00'}, because HQL does not compare a temporal attribute with a string. Both denote midnight of 2025-01-01, so the predicate selects the same rows for date, datetime, smalldatetime and datetime2 columns (session and JVM in UTC).",
    "FindInvoiceAges: DATEDIFF(day, IssuedAt, PaidAt) is written as `(i.PaidAt - i.IssuedAt) by day`, which the SQL Server dialect renders as datediff(day, IssuedAt, PaidAt). It is cast to Integer so the value arrives as a Java Integer, matching the int of T-SQL DATEDIFF; it is NULL when PaidAt is NULL, as in the source.",
    "FindCzechCustomers: `c.Address IN (subquery)` is written as `c.Address.AddressId in (subquery)`, comparing the foreign-key value; customers without an address are excluded in both forms.",
    "Select-list aliases of the source (including [Invoice], [Days to pay], [Paid?]) are dropped, because rows are positional Object[] in the order of the source select list.",
    "The source queries have no ORDER BY and none was added; row order is unspecified in both source and translation.",
    "Each query class is named after the query and its single public static method carries the same name with a lower-case first letter (e.g. FindOpenInvoices.findOpenInvoices), returning jakarta.persistence.Query without running it.",
    "No native SQL was needed, so there are no SqlQuery files.",
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 HQL semantics and SQL Server dialect behaviour."
  ]
}
```