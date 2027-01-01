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
    private int CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public int getCountryId() {
        return CountryId;
    }

    public void setCountryId(int countryId) {
        this.CountryId = countryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String isoCode) {
        this.IsoCode = isoCode;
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
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public int getAddressId() {
        return AddressId;
    }

    public void setAddressId(int addressId) {
        this.AddressId = addressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int country) {
        this.Country = country;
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
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer address) {
        this.Address = address;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Billing;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true)
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.InvoiceId = invoiceId;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int customer) {
        this.Customer = customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime issuedAt) {
        this.IssuedAt = issuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime paidAt) {
        this.PaidAt = paidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query FindAddressCountries(EntityManager em) {
        String jpql = """
            SELECT a.AddressId, a.City, co.Name
            FROM Address a
            JOIN Country co ON co.CountryId = a.Country
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.AddressId, a.City, co.Name
FROM Address a
JOIN Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = """
            SELECT c.CustomerId, c.Name, a.City
            FROM Customer c
            LEFT JOIN Address a ON a.AddressId = c.Address
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
SELECT c.CustomerId, c.Name, a.City
FROM Customer c
LEFT JOIN Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = """
            SELECT co.Name, SUM(i.Total)
            FROM Invoice i
            JOIN Customer c ON c.CustomerId = i.Customer
            JOIN Address a ON a.AddressId = c.Address
            JOIN Country co ON co.CountryId = a.Country
            GROUP BY co.Name
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.Name, SUM(i.Total)
FROM Invoice i
JOIN Customer c ON c.CustomerId = i.Customer
JOIN Address a ON a.AddressId = c.Address
JOIN Country co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = """
            SELECT c.CustomerId, c.Name
            FROM Customer c
            WHERE c.Address IN (SELECT a.AddressId
                                FROM Address a
                                JOIN Country co ON co.CountryId = a.Country
                                WHERE co.IsoCode = 'CZ')
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
SELECT c.CustomerId, c.Name
FROM Customer c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address a
                    JOIN Country co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String sql = """
            SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
            FROM [{{schema}}].[Invoice] AS i
            WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindOpenInvoicesOf2025.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM [{{schema}}].[Invoice] AS i
WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        String sql = """
            SELECT i.InvoiceId AS [Invoice],
                   DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                   CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
            FROM [{{schema}}].[Invoice] AS i
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
FROM [{{schema}}].[Invoice] AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        String jpql = """
            SELECT i.InvoiceId, c.Name, i.Total
            FROM Invoice i
            JOIN Customer c ON c.CustomerId = i.Customer
            WHERE i.PaidAt IS NULL
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.InvoiceId, c.Name, i.Total
FROM Invoice i
JOIN Customer c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input.",
    "Foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain scalar columns, not as associations, so the mapping keeps the input's shape and the queries use explicit ON joins.",
    "Dates map to java.time.LocalDateTime and DECIMAL(18,2) maps to java.math.BigDecimal; the entities are read-only in this translation.",
    "FindOpenInvoicesOf2025 is native SQL: the comparison of IssuedAt with the string literal '2025-01-01' relies on SQL Server's implicit conversion, which a typed JPQL comparison would reject.",
    "FindInvoiceAges is native SQL because JPQL has no DATEDIFF equivalent.",
    "In FindInvoiceAges the output alias [Paid?] is written as [Paid], because a question mark inside the SQL text could be read by Hibernate as a positional parameter. Column aliases do not change the returned values, so the rows compare equal.",
    "The other queries are JPQL, using explicit JOIN ... ON with entity names (supported by Hibernate 6 and later). Their results are the same inner or left joins as the source SQL.",
    "Each JavaQuery embeds its JPQL or SQL text in a text block; the matching JpqlQuery or SqlQuery file holds the same text.",
    "{{schema}} is written in the @Table schema attributes and in the SQL text, inside brackets, so the replaced schema name is always a valid identifier.",
    "The query methods carry the same name as their class and file, as the source query names do; this is legal Java.",
    "The entity classes use field access, with @Id on the fields, so the getters and setters do not affect the mapping."
  ]
}
```