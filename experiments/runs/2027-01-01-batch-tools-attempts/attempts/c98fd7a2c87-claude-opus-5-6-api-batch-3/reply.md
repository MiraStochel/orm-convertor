FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private int countryId;

    @Nationalized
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int addressId;

    @Nationalized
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Nationalized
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

    @Column(name = "IssuedAt", nullable = false, secondPrecision = 0)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt", secondPrecision = 0)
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
                where i.issuedAt >= {ts '2025-01-01 00:00:00'} and i.paidAt is null
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.invoiceId as InvoiceId, i.total as Total
from Invoice i
where i.issuedAt >= {ts '2025-01-01 00:00:00'} and i.paidAt is null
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
                       cast(timestampdiff(day, i.issuedAt, i.paidAt) as Integer) as `Days to pay`,
                       case when i.paidAt is null then 'no' else 'yes' end as `Paid?`
                from Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
select i.invoiceId as Invoice,
       cast(timestampdiff(day, i.issuedAt, i.paidAt) as Integer) as `Days to pay`,
       case when i.paidAt is null then 'no' else 'yes' end as `Paid?`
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
  "model": "Claude (made by Anthropic; the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input.",
    "Property names follow the Java convention of a lower-case first letter (CountryId becomes countryId); query classes keep the names of the input files and their methods start with a lower-case letter.",
    "The foreign keys Address.Country, Customer.Address and Invoice.Customer stay plain integer attributes, as in the input classes, so the queries use explicit entity joins with ON conditions instead of associations.",
    "The entity joins, the {ts ...} literal, timestampdiff, cast and the back-quoted aliases are written in the query language of Hibernate (HQL), partly beyond standard JPQL.",
    "The string literal '2025-01-01' is compared with a DATETIME2 column, so it is written as the timestamp literal 2025-01-01 00:00:00. As in the source, FindOpenInvoicesOf2025 has no upper bound on the date despite its name.",
    "DATEDIFF(day, ...) is translated to timestampdiff(day, ...), assumed to count day boundaries on SQL Server as the source does, and is cast to Integer because the source returns INT.",
    "NVARCHAR columns are marked @Nationalized; the VARCHAR column IsoCode is not.",
    "DATETIME2(0) is mapped to LocalDateTime and DECIMAL(18,2) to BigDecimal."
  ]
}
```