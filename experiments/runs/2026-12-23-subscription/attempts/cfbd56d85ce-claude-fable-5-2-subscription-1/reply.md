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
                + "inner join Billing.Country co on co.CountryId = a.Country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Address a
inner join Billing.Country co on co.CountryId = a.Country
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
                + "left join Billing.Address a on a.AddressId = c.Address");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
from Customer c
left join Billing.Address a on a.AddressId = c.Address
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
                + "inner join Billing.Customer c on c.CustomerId = i.Customer "
                + "inner join Billing.Address a on a.AddressId = c.Address "
                + "inner join Billing.Country co on co.CountryId = a.Country "
                + "group by co.Name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue
from Invoice i
inner join Billing.Customer c on c.CustomerId = i.Customer
inner join Billing.Address a on a.AddressId = c.Address
inner join Billing.Country co on co.CountryId = a.Country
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
                + "where c.Address in ("
                + "select a.AddressId "
                + "from Billing.Address a "
                + "inner join Billing.Country co on co.CountryId = a.Country "
                + "where co.IsoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (select a.AddressId
                    from Billing.Address a
                    inner join Billing.Country co on co.CountryId = a.Country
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
                + "where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total
from Invoice i
where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null
```

FILE: FindInvoiceAgesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindInvoiceAgesQuery {

    public static Query findInvoiceAges(EntityManager em) {
        return em.createQuery(
                "select i.InvoiceId as InvoiceId, "
                + "cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer) as DaysToPay, "
                + "case when i.PaidAt is null then 'no' else 'yes' end as Paid "
                + "from Invoice i");
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId,
       cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer) as DaysToPay,
       case when i.PaidAt is null then 'no' else 'yes' end as Paid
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
                + "inner join Billing.Customer c on c.CustomerId = i.Customer "
                + "where i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
inner join Billing.Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and not used.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on what I know of Hibernate ORM 7.x and SQL Server.",
    "The package is `Billing`, the namespace of the input.",
    "The input gives the queries as .sql files without a C# class. Following the example, the query FindX becomes the class `FindXQuery` in `FindXQuery.java`, with the static method `findX(EntityManager em)` and the JPQL file `FindX.jpql`.",
    "Entity joins and the subquery root name the joined entity by its fully qualified class name (`Billing.Country`, `Billing.Address`, `Billing.Customer`). The properties Address.Country, Customer.Address and Invoice.Customer carry the names of entities, and Hibernate resolves an unqualified join target first as an attribute of an entity already in the FROM clause. `join Country co` would therefore be read as a join over the basic attribute `a.Country`, not as a join to the entity. The property names are kept as the input has them.",
    "The foreign key columns stay plain Integer attributes, as in the Dapper classes; no association is mapped.",
    "FindOpenInvoicesOf2025: the T-SQL string '2025-01-01' compared with a DATETIME2 column converts to 2025-01-01 00:00:00. It is written as the HQL literal `datetime 2025-01-01 00:00:00`, because Hibernate rejects a comparison of a LocalDateTime attribute with a string literal.",
    "FindInvoiceAges: DATEDIFF(day, ...) is written as `timestampdiff(day, ...)`, which SQLServerDialect renders as `datediff(day, ...)`. Hibernate types that function as Long, so it is wrapped in `cast(... as Integer)` to return an Integer, as the INT of the source does; NULL stays NULL for unpaid invoices.",
    "FindInvoiceAges: the T-SQL aliases [Invoice], [Days to pay] and [Paid?] are not usable as plain HQL identifiers and are written as InvoiceId, DaysToPay and Paid. The rows are Object[] read by position, so the aliases do not change the result.",
    "Type mapping: INT to Integer, NVARCHAR and VARCHAR to String, DATETIME2(0) to java.time.LocalDateTime, DECIMAL(18,2) to java.math.BigDecimal. SUM(i.Total) returns a BigDecimal.",
    "No source query has an ORDER BY, so the row order is unspecified in both the source and the translation; the caller is assumed to compare rows regardless of order.",
    "String literals ('CZ', 'no', 'yes') are kept as literals in the JPQL; the comparison with IsoCode follows the collation of the database, as in the source."
  ]
}
```