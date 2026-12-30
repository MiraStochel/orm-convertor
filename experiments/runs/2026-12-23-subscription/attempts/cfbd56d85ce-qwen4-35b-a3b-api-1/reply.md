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

    @Column(name = "Total", nullable = false)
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
                + "                    from Address a "
                + "                    inner join Country co on co.CountryId = a.Country "
                + "                    where co.IsoCode = 'CZ')");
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
        return em.createNativeQuery(
                "SELECT i.InvoiceId AS InvoiceId, i.Total AS Total "
                + "FROM {{schema}}.Invoice AS i "
                + "WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL");
    }
}
```

FILE: FindOpenInvoicesOf2025.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM {{schema}}.Invoice AS i
WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
```

FILE: FindInvoiceAgesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindInvoiceAgesQuery {

    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery(
                "SELECT i.InvoiceId AS [Invoice], "
                + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
                + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?] "
                + "FROM {{schema}}.Invoice AS i");
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
FROM {{schema}}.Invoice AS i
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
  "model": "Claude (Anthropic); the exact model version is not reported to me by this interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, taken from the namespace of the input file Billing.cs; the entity and query classes all live in it.",
    "The input .sql files are bare statements with no wrapper class, so each became a query class named after it with a Query suffix (FindAddressCountriesQuery, method findAddressCountries) and, for JPQL, a companion FindAddressCountries.jpql named after the query as in the worked example.",
    "Every query returns a projection, so every method returns the untyped jakarta.persistence.Query built with em.createQuery(jpql) (or em.createNativeQuery(sql)) and is returned without being executed.",
    "No JPA associations are mapped: the foreign keys (Address.Country, Customer.Address, Invoice.Customer) stay plain Integer columns exactly as the source POCOs had them, so the joins are written as ad-hoc (theta) joins with an ON clause, as in the worked example.",
    "FindOpenInvoicesOf2025 is issued as native SQL because the query takes no parameter and its filter compares a date column with the string literal '2025-01-01'; passing the T-SQL text through unchanged keeps the semantics identical. The same statement is given as FindOpenInvoicesOf2025.sql.",
    "FindInvoiceAges is issued as native SQL because T-SQL DATEDIFF(day, ...) has no JPQL equivalent and the column aliases ([Invoice], [Days to pay], [Paid?]) contain spaces and a question mark; the statement is kept verbatim so DATEDIFF's day-boundary counting and the NULL result for unpaid invoices are reproduced exactly. The same statement is given as FindInvoiceAges.sql.",
    "FindAddressCountries, FindCustomerCities, FindRevenueByCountry, FindCzechCustomers and FindOpenInvoices are plain JPQL over the mapped entities; the schema comes from @Table(schema = \"{{schema}}\") and appears nowhere in the JPQL text.",
    "Column types were mapped from the given DDL: INT to Integer, NVARCHAR/VARCHAR to String, DECIMAL(18,2) to BigDecimal, DATETIME2(0) to LocalDateTime. No length or precision is declared, since the caller performs no schema generation.",
    "The nullable attributes of @Column mirror the DDL: Address.City, Address.Country, Customer.Name, Invoice.Customer, Invoice.IssuedAt and Invoice.Total are not nullable, while Customer.Address, Invoice.PaidAt are; the primary keys are plain assigned ids (no @GeneratedValue), because no column in the input is an IDENTITY.",
    "JPQL sum(i.Total) yields a BigDecimal read from SQL Server's SUM over DECIMAL(18,2), i.e. the same value the source query returns; a null PaidAt makes the native DATEDIFF element null in both translations.",
    "Getters and setters follow the style of the worked example: annotations on the fields (field access), fields named as in the input, accessor methods in camelCase.",
    "No query cache, no transactions and no schema generation are configured or assumed; each query is expected to be run on the caller's own entity manager."
  ]
}
```