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
    private int Country;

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

    public int getCountry() {
        return Country;
    }

    public void setCountry(int value) {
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
    private int Customer;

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

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int value) {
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
                "select a.AddressId as AddressId, a.City as City, co.Name as CountryName from Address a inner join Country co on co.CountryId = a.Country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName from Address a inner join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCitiesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerCitiesQuery {

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, c.Name as Name, a.City as City from Customer c left join Address a on a.AddressId = c.Address");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City from Customer c left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountryQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindRevenueByCountryQuery {

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(
                "select co.Name as CountryName, sum(i.Total) as Revenue from Invoice i inner join Customer c on c.CustomerId = i.Customer inner join Address a on a.AddressId = c.Address inner join Country co on co.CountryId = a.Country group by co.Name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue from Invoice i inner join Customer c on c.CustomerId = i.Customer inner join Address a on a.AddressId = c.Address inner join Country co on co.CountryId = a.Country group by co.Name
```

FILE: FindCzechCustomersQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCzechCustomersQuery {

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, c.Name as Name from Customer c where c.Address in (select a.AddressId from Address a inner join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name from Customer c where c.Address in (select a.AddressId from Address a inner join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025Query.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindOpenInvoicesOf2025Query {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(
                        "select i.InvoiceId as InvoiceId, i.Total as Total from Invoice i where i.IssuedAt >= :issuedFrom and i.PaidAt is null")
                .setParameter("issuedFrom", LocalDateTime.of(2025, 1, 1, 0, 0));
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total from Invoice i where i.IssuedAt >= :issuedFrom and i.PaidAt is null
```

FILE: FindInvoiceAgesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindInvoiceAgesQuery {

    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS [Invoice],
                       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS "Paid?"
                FROM [{{schema}}].[Invoice] AS i
                """);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS "Paid?"
FROM [{{schema}}].[Invoice] AS i
```

FILE: FindOpenInvoicesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindOpenInvoicesQuery {

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(
                "select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total from Invoice i inner join Customer c on c.CustomerId = i.Customer where i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total from Invoice i inner join Customer c on c.CustomerId = i.Customer where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not reliably known to the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, taken from the namespace of Billing.cs.",
    "The entity names are the unqualified class names (Country, Address, Customer, Invoice), which the JPQL uses.",
    "The foreign-key columns Address.Country, Customer.Address and Invoice.Customer are mapped as scalar columns, not as associations, as the Dapper source treats them; no relationships are added, so the queries keep their joins as written.",
    "The entity keys are not generated (no IDENTITY), because the source tables are read only and their keys are supplied by the data.",
    "Non-nullable int columns are mapped as primitive int and nullable ones (Customer.Address) as Integer; PaidAt is nullable, Total carries precision 18 and scale 2 as in the table.",
    "The joins use Hibernate 6/7 entity joins with an ON clause, which need no association mapping.",
    "FindOpenInvoicesOf2025 compares IssuedAt with a LocalDateTime parameter of 2025-01-01T00:00:00, set inside the method, instead of the string literal '2025-01-01'. SQL Server converts that ISO literal to datetime2 at midnight, so both compare the same instant. The parameter keeps the Java method at a single em argument.",
    "FindInvoiceAges is written as native SQL, because DATEDIFF with a date-part argument has no JPQL equivalent. Its result is Object[] per row in the select order.",
    "The alias Paid? is written as the double-quoted identifier \"Paid?\" rather than [Paid?], because a bare question mark outside quotes would be read by Hibernate as a positional parameter; QUOTED_IDENTIFIER is on in the environment. The column alias is the only change, and it does not change the values returned.",
    "The native SQL writes the table as [{{schema}}].[Invoice], with brackets around the schema and the table name. The JPQL and the entity annotations use the schema only where the mapping requires it.",
    "The projection queries return Query with Object[] rows, whose elements follow the select-list order; the aliases in the select lists are kept.",
    "SUM over a DECIMAL(18,2) column yields a BigDecimal in Hibernate and DECIMAL(38,2) in SQL Server, so the values compare equal as numbers.",
    "None of the source queries has an ORDER BY, so the row order is not defined by either side; the caller should compare the rows as multisets.",
    "No tool, search, file or saved context was used; the translation was produced from the message alone."
  ]
}
```