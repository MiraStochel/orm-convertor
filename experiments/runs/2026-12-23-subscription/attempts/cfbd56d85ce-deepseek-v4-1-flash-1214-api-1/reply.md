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

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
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

    @Column(name = "City", nullable = false, length = 50)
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

    @Column(name = "Name", nullable = false, length = 100)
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

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindAddressCountries {

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(
                "select a.AddressId as AddressId, a.City as City, co.Name as CountryName "
                + "from Address a inner join Country co on co.CountryId = a.Country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName from Address a inner join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerCities {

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

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindRevenueByCountry {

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
select co.Name as CountryName, sum(i.Total) as Revenue from Invoice i inner join Customer c on c.CustomerId = i.Customer inner join Address a on a.AddressId = c.Address inner join Country co on co.CountryId = a.Country group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, c.Name as Name "
                + "from Customer c "
                + "where c.Address in ("
                + "select a.AddressId from Address a "
                + "inner join Country co on co.CountryId = a.Country "
                + "where co.IsoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name from Customer c where c.Address in (select a.AddressId from Address a inner join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        Query query = em.createQuery(
                "select i.InvoiceId as InvoiceId, i.Total as Total "
                + "from Invoice i "
                + "where i.IssuedAt >= :start and i.PaidAt is null");
        query.setParameter("start", LocalDateTime.of(2025, 1, 1, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total from Invoice i where i.IssuedAt >= :start and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery(
                "SELECT i.InvoiceId AS InvoiceId, "
                + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS DaysToPay, "
                + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid "
                + "FROM {{schema}}.Invoice AS i");
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId,
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS DaysToPay,
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindOpenInvoices {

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
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total from Invoice i inner join Customer c on c.CustomerId = i.Customer where i.PaidAt is null
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query wrapper classes are named after the input SQL query names, and their public static methods use the lower-camel-case form of those names.",
    "SQL integer columns are mapped to Integer, DATETIME2 columns to LocalDateTime, and DECIMAL columns to BigDecimal.",
    "The 2025-01-01 cutoff in FindOpenInvoicesOf2025 is bound internally as LocalDateTime.of(2025, 1, 1, 0, 0).",
    "FindInvoiceAges uses native T-SQL so that SQL Server DATEDIFF(day, ...) semantics and NULL handling are preserved; projection aliases were made simple identifiers without changing column order or values."
  ]
}
```