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
    private Integer CountryId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "IsoCode", nullable = false)
    private String IsoCode;

    public Integer getCountryId() {
        return CountryId;
    }

    public void setCountryId(Integer value) {
        CountryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String value) {
        IsoCode = value;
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
    @Column(name = "AddressId")
    private Integer AddressId;

    @Column(name = "City", nullable = false)
    private String City;

    @Column(name = "Country", nullable = false)
    private Integer Country;

    public Integer getAddressId() {
        return AddressId;
    }

    public void setAddressId(Integer value) {
        AddressId = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public Integer getCountry() {
        return Country;
    }

    public void setCountry(Integer value) {
        Country = value;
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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Address")
    private Integer Address;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer value) {
        Address = value;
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
    @Column(name = "InvoiceId")
    private Integer InvoiceId;

    @Column(name = "Customer", nullable = false)
    private Integer Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer value) {
        InvoiceId = value;
    }

    public Integer getCustomer() {
        return Customer;
    }

    public void setCustomer(Integer value) {
        Customer = value;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime value) {
        IssuedAt = value;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime value) {
        PaidAt = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        Total = value;
    }
}
```

FILE: FindAddressCountriesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindAddressCountriesQuery {

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(
                "select a.AddressId as AddressId, a.City as City, co.Name as CountryName "
                + "from Address a "
                + "inner join Country co on co.CountryId = a.Country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Address a
inner join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCitiesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerCitiesQuery {

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, c.Name as Name, a.City as City "
                + "from Customer c "
                + "left join Address a on a.AddressId = c.Address");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
from Customer c
left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountryQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindRevenueByCountryQuery {

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(
                "select co.Name as CountryName, sum(i.Total) as Revenue "
                + "from Invoice i "
                + "inner join Customer c on c.CustomerId = i.Customer "
                + "inner join Address a on a.AddressId = c.Address "
                + "inner join Country co on co.CountryId = a.Country "
                + "group by co.Name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue
from Invoice i
inner join Customer c on c.CustomerId = i.Customer
inner join Address a on a.AddressId = c.Address
inner join Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomersQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCzechCustomersQuery {

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, c.Name as Name "
                + "from Customer c "
                + "where c.Address in (select a.AddressId "
                + "from Address a "
                + "inner join Country co on co.CountryId = a.Country "
                + "where co.IsoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (select a.AddressId
from Address a
inner join Country co on co.CountryId = a.Country
where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025Query.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindOpenInvoicesOf2025Query {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(
                "select i.InvoiceId as InvoiceId, i.Total as Total "
                + "from Invoice i "
                + "where i.IssuedAt >= local datetime 2025-01-01 00:00:00 and i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total
from Invoice i
where i.IssuedAt >= local datetime 2025-01-01 00:00:00 and i.PaidAt is null
```

FILE: FindInvoiceAgesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindInvoiceAgesQuery {

    public static Query findInvoiceAges(EntityManager em) {
        return em.createQuery(
                "select i.InvoiceId as `Invoice`, "
                + "cast(datediff(day, i.IssuedAt, i.PaidAt) as Integer) as `Days to pay`, "
                + "case when i.PaidAt is null then 'no' else 'yes' end as `Paid?` "
                + "from Invoice i");
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
select i.InvoiceId as `Invoice`,
cast(datediff(day, i.IssuedAt, i.PaidAt) as Integer) as `Days to pay`,
case when i.PaidAt is null then 'no' else 'yes' end as `Paid?`
from Invoice i
```

FILE: FindOpenInvoicesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindOpenInvoicesQuery {

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(
                "select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total "
                + "from Invoice i "
                + "inner join Customer c on c.CustomerId = i.Customer "
                + "where i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
inner join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (an agent built on the Claude Agent SDK / Claude Code) supplied a system prompt with general instructions, including one on how to state time estimates; not used for the translation.",
    "The interface supplied the user's account e-mail address; ignored and not reproduced here.",
    "The interface supplied environment details (working directory, operating system, shell, current date, model name); ignored, except that the model name was used for the 'model' field."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of Hibernate ORM 7 and its query language.",
    "The input gives the queries as plain .sql files without a class name, so each query class is named after its file with the suffix 'Query', as in the example, and its method is the file name in lower camel case.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay scalar Integer properties, as in the input classes, and the queries join the entities with explicit ON conditions.",
    "No primary key column is an IDENTITY column, so the identifiers are mapped as assigned, without @GeneratedValue.",
    "FindOpenInvoicesOf2025: the string '2025-01-01', which SQL Server converts implicitly to datetime2, is written as the HQL literal 'local datetime 2025-01-01 00:00:00', because Hibernate checks the types of a comparison. The source has no upper bound on IssuedAt despite the query's name, and none was added.",
    "FindInvoiceAges: HQL datediff(day, ...) is assumed to be rendered as the datediff or datediff_big function of SQL Server, which counts day boundaries like the source. The result is cast to Integer because Hibernate types it as Long while the source returns an int.",
    "FindInvoiceAges: the column aliases [Invoice], [Days to pay] and [Paid?] are kept as HQL identifiers quoted with backticks.",
    "The queries use Hibernate's extensions to JPQL (datediff, the unquoted datetime literal, backtick-quoted aliases), and no query needed native SQL.",
    "No source query has an ORDER BY, so none was added and the order of the rows is undefined, as in the source."
  ]
}
```