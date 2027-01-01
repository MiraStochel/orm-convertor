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
                "select a.AddressId as AddressId, a.City as City, co.Name as CountryName "
                + "from Address a join Country co on co.CountryId = a.Country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName from Address a join Country co on co.CountryId = a.Country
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
                + "from Customer c left join Address a on a.AddressId = c.Address");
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
        return em.createNativeQuery(
                "SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue "
                + "FROM {{schema}}.Invoice AS i "
                + "INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer "
                + "INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address "
                + "INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country "
                + "GROUP BY co.Name");
    }
}
```

FILE: FindRevenueByCountry.sql | SqlQuery
```sql
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
GROUP BY co.Name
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
                + "where c.Address in (select a.AddressId from Address a "
                + "join Country co on co.CountryId = a.Country "
                + "where co.IsoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name from Customer c where c.Address in (select a.AddressId from Address a join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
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
                + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid] "
                + "FROM {{schema}}.Invoice AS i");
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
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
                + "from Invoice i join Customer c on c.CustomerId = i.Customer "
                + "where i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total from Invoice i join Customer c on c.CustomerId = i.Customer where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude, a model developed by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names equal the class names (Country, Address, Customer, Invoice); the package is Billing, the namespace of the input.",
    "Property names are kept in PascalCase as in the input (CountryId, IsoCode, Address, Customer, ...), so JPQL paths use them as written.",
    "Foreign-key columns are mapped as scalar columns (Address.Country int, Customer.Address Integer, Invoice.Customer int), not as associations; the joins are written as entity joins with an ON condition, which reproduces the SQL join conditions exactly.",
    "Nullable int in the input maps to Integer, non-null int maps to primitive int; datetime2 maps to LocalDateTime, decimal maps to BigDecimal with precision 18 and scale 2 (informational only, since no schema validation runs).",
    "FindCustomerCities, FindCzechCustomers, FindAddressCountries and FindOpenInvoices are written in JPQL; the left join keeps the NULL City for customers without an address, and the IN subquery excludes NULL addresses as the SQL does.",
    "FindRevenueByCountry is written as native SQL so that SUM(decimal(18,2)) keeps SQL Server's own result type and scale (decimal(38,2)) exactly as Dapper receives it.",
    "FindOpenInvoicesOf2025 is written as native SQL so that the string literal '2025-01-01' is compared with datetime2(0) by SQL Server exactly as in the source; JPQL has no portable date literal here.",
    "FindInvoiceAges is written as native SQL because DATEDIFF(day, ...) and CASE are not portable JPQL. Its column alias 'Paid?' is written as [Paid] because Hibernate's native-query parser would read '?' as a positional parameter marker. Only the column label differs; the values are the same. The row values and their order by select list are unchanged.",
    "The source queries have no ORDER BY, so the row order is not guaranteed by either version; the native queries keep the source text, and the JPQL queries may produce a different join order in SQL.",
    "Every query returns Query (projection rows as Object[]), with no TypedQuery, since every source query is a projection.",
    "No new tables, indexes or constraints are created; the schema placeholder {{schema}} is written in every table annotation and SQL text."
  ]
}
```