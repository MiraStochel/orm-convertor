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

    public static Query findAddressCountries(EntityManager em) {
        String jpql = """
                select a.addressId as AddressId, a.city as City, co.name as CountryName
                from Address a
                join Country co on co.countryId = a.country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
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

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
                select c.customerId as CustomerId, c.name as Name, a.city as City
                from Customer c
                left join Address a on a.addressId = c.address
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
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

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
                select co.name as CountryName, sum(i.total) as Revenue
                from Invoice i
                join Customer c on c.customerId = i.customer
                join Address a on a.addressId = c.address
                join Country co on co.countryId = a.country
                group by co.name
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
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

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
                select c.customerId as CustomerId, c.name as Name
                from Customer c
                where c.address in (select a.addressId
                                    from Address a
                                    join Country co on co.countryId = a.country
                                    where co.isoCode = 'CZ')
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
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

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
                select i.invoiceId as InvoiceId, i.total as Total
                from Invoice i
                where i.issuedAt >= datetime 2025-01-01 00:00:00 and i.paidAt is null
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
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

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = """
                select i.invoiceId as Invoice,
                       cast(timestampdiff(day, i.issuedAt, i.paidAt) as Integer) as DaysToPay,
                       case when i.paidAt is null then 'no' else 'yes' end as Paid
                from Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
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

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = """
                select i.invoiceId as InvoiceId, c.name as CustomerName, i.total as Total
                from Invoice i
                join Customer c on c.customerId = i.customer
                where i.paidAt is null
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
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
    "System prompt of the interface (Claude Agent SDK): general instructions for the agent and a description of the environment (working directory, operating system, shell, date, model name). Only the model name was used, for this report.",
    "Account information the interface attached to the message: the user's e-mail address. Ignored, and not repeated here."
  ],
  "assumptions": [
    "The types map as follows: int to int, int? to Integer, string to String, decimal to BigDecimal, DateTime to LocalDateTime.",
    "The entity attributes are spelled in lower camelCase (countryId for CountryId): this is the property name behind getCountryId/setCountryId, and with attributes spelled Country, Address or Customer HQL could take 'join Country' for the attribute instead of the entity of the same name. Every column name is written in @Column as the table has it.",
    "The query classes and files keep the names of the queries; the methods in them are spelled in lower camelCase, as the form in the task shows (methodName).",
    "Address.Country, Customer.Address and Invoice.Customer stay plain integer attributes, as in the input, and are not turned into associations; the queries join the entities with an explicit ON condition.",
    "FindOpenInvoicesOf2025 keeps the condition of the source, which has no upper bound, so open invoices issued after 2025 are returned as well. The string '2025-01-01' is written as the HQL literal datetime 2025-01-01 00:00:00, the value SQL Server converts it to, because HQL does not compare a LocalDateTime with a string.",
    "In FindInvoiceAges, timestampdiff(day, ...) is expected to be rendered by SQLServerDialect as datediff_big(day, ...), which counts crossed midnights exactly as DATEDIFF does; the cast to Integer restores the INT type of the source. timestampdiff and the datetime literal are HQL, not standard JPQL.",
    "The aliases [Days to pay] and [Paid?] are not plain HQL identifiers and are spelled DaysToPay and Paid; the rows are read by position.",
    "The NVARCHAR columns are mapped as String without Hibernate's own @Nationalized, because the task asks for jakarta.persistence annotations; the queries only select or group by these columns and never compare them with a value.",
    "Nothing was compiled or run; the behaviour of Hibernate ORM described here comes from knowledge of its 6.x and 7.x versions and was not checked against 7.4.5.Final."
  ]
}
```