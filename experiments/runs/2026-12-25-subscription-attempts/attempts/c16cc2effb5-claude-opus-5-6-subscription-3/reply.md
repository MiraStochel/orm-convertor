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
    @Column(name = "CountryId", nullable = false)
    private int countryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String isoCode;

    public Country() {
    }

    public int getCountryId() {
        return countryId;
    }

    public void setCountryId(int countryId) {
        this.countryId = countryId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getIsoCode() {
        return isoCode;
    }

    public void setIsoCode(String isoCode) {
        this.isoCode = isoCode;
    }
}
```

FILE: Address.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int addressId;

    @Column(name = "City", nullable = false, length = 50)
    private String city;

    @Column(name = "Country", nullable = false)
    private int country;

    public Address() {
    }

    public int getAddressId() {
        return addressId;
    }

    public void setAddressId(int addressId) {
        this.addressId = addressId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public int getCountry() {
        return country;
    }

    public void setCountry(int country) {
        this.country = country;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Address")
    private Integer address;

    public Customer() {
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getAddress() {
        return address;
    }

    public void setAddress(Integer address) {
        this.address = address;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId", nullable = false)
    private int invoiceId;

    @Column(name = "Customer", nullable = false)
    private int customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public Invoice() {
    }

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getCustomer() {
        return customer;
    }

    public void setCustomer(int customer) {
        this.customer = customer;
    }

    public LocalDateTime getIssuedAt() {
        return issuedAt;
    }

    public void setIssuedAt(LocalDateTime issuedAt) {
        this.issuedAt = issuedAt;
    }

    public LocalDateTime getPaidAt() {
        return paidAt;
    }

    public void setPaidAt(LocalDateTime paidAt) {
        this.paidAt = paidAt;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    private static final String JPQL = """
            select a.addressId as AddressId, a.city as City, co.name as CountryName
            from Address a
            join Country co on co.countryId = a.country
            """;

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```sql
select a.addressId as AddressId, a.city as City, co.name as CountryName
from Address a
join Country co on co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    private static final String JPQL = """
            select c.customerId as CustomerId, c.name as Name, a.city as City
            from Customer c
            left join Address a on a.addressId = c.address
            """;

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```sql
select c.customerId as CustomerId, c.name as Name, a.city as City
from Customer c
left join Address a on a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    private static final String JPQL = """
            select co.name as CountryName, sum(i.total) as Revenue
            from Invoice i
            join Customer c on c.customerId = i.customer
            join Address a on a.addressId = c.address
            join Country co on co.countryId = a.country
            group by co.name
            """;

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```sql
select co.name as CountryName, sum(i.total) as Revenue
from Invoice i
join Customer c on c.customerId = i.customer
join Address a on a.addressId = c.address
join Country co on co.countryId = a.country
group by co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    private static final String JPQL = """
            select c.customerId as CustomerId, c.name as Name
            from Customer c
            where c.address in (select a.addressId
                                from Address a
                                join Country co on co.countryId = a.country
                                where co.isoCode = 'CZ')
            """;

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```sql
select c.customerId as CustomerId, c.name as Name
from Customer c
where c.address in (select a.addressId
                    from Address a
                    join Country co on co.countryId = a.country
                    where co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String JPQL = """
            select i.invoiceId as InvoiceId, i.total as Total
            from Invoice i
            where i.issuedAt >= datetime 2025-01-01 00:00:00 and i.paidAt is null
            """;

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```sql
select i.invoiceId as InvoiceId, i.total as Total
from Invoice i
where i.issuedAt >= datetime 2025-01-01 00:00:00 and i.paidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    private static final String JPQL = """
            select i.invoiceId as Invoice,
                   cast(timestampdiff(day, i.issuedAt, i.paidAt) as Integer) as DaysToPay,
                   case when i.paidAt is null then 'no' else 'yes' end as Paid
            from Invoice i
            """;

    public static Query findInvoiceAges(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```sql
select i.invoiceId as Invoice,
       cast(timestampdiff(day, i.issuedAt, i.paidAt) as Integer) as DaysToPay,
       case when i.paidAt is null then 'no' else 'yes' end as Paid
from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL = """
            select i.invoiceId as InvoiceId, c.name as CustomerName, i.total as Total
            from Invoice i
            join Customer c on c.customerId = i.customer
            where i.paidAt is null
            """;

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```sql
select i.invoiceId as InvoiceId, c.name as CustomerName, i.total as Total
from Invoice i
join Customer c on c.customerId = i.customer
where i.paidAt is null
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used for the translation and is not repeated here.",
    "The interface supplied system instructions (role as a Claude agent, guidance on time estimates, notes on handling downloaded files and shell commands); they were not used for the translation.",
    "The interface supplied environment details (working directory, operating system, shell, model name, knowledge cutoff, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of Hibernate ORM 7 and its query language.",
    "The C# namespace Billing becomes the Java package Billing, with the same capitalisation.",
    "Property names follow the JavaBeans spelling (CountryId becomes the field countryId with getCountryId/setCountryId); the column names are given explicitly in @Column.",
    "The foreign-key properties Address.Country, Customer.Address and Invoice.Customer stay scalar integers as in the input and are not turned into associations; the queries therefore use Hibernate's entity joins with an ON condition.",
    "DateTime is mapped to LocalDateTime, decimal to BigDecimal, int to int and int? to Integer.",
    "Primary keys are assigned by the application, because the tables have no IDENTITY column; no @GeneratedValue is used.",
    "The query names are kept as class and file names; the static method has the same name with a lower-case first letter.",
    "The queries are HQL, a superset of JPQL: the datetime literal and timestampdiff are Hibernate extensions. No query is native SQL, so there is no SqlQuery file.",
    "In FindOpenInvoicesOf2025 the string '2025-01-01' is written as the datetime literal 2025-01-01 00:00:00, the value SQL Server converts it to. The source query has no upper bound on IssuedAt despite its name, and the translation keeps it so.",
    "In FindInvoiceAges, DATEDIFF(day, ...) is written as timestampdiff(day, ...), which Hibernate is expected to render on SQL Server as datediff or datediff_big with the same counting of day boundaries; the cast to Integer keeps the int type of the source column. The result is null where PaidAt is null.",
    "The column aliases [Days to pay] and [Paid?] are not plain HQL identifiers and became DaysToPay and Paid; the rows are read by position, so the values are unaffected.",
    "No source query has an ORDER BY, so none was added and the order of the rows is unspecified, as in the source.",
    "The .jpql files use a fenced block tagged sql only for highlighting; their content is the HQL text."
  ]
}
```