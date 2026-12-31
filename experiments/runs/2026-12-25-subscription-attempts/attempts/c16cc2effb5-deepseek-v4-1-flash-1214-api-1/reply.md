FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "`Country`", schema = "`{{schema}}`")
public class Country {
    @Id
    @Column(name = "`CountryId`", nullable = false)
    private int CountryId;

    @Column(name = "`Name`", nullable = false, length = 50)
    private String Name;

    @Column(name = "`IsoCode`", nullable = false, length = 2)
    private String IsoCode;

    public int getCountryId() {
        return CountryId;
    }

    public void setCountryId(int CountryId) {
        this.CountryId = CountryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String IsoCode) {
        this.IsoCode = IsoCode;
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
@Table(name = "`Address`", schema = "`{{schema}}`")
public class Address {
    @Id
    @Column(name = "`AddressId`", nullable = false)
    private int AddressId;

    @Column(name = "`City`", nullable = false, length = 50)
    private String City;

    @Column(name = "`Country`", nullable = false)
    private int Country;

    public int getAddressId() {
        return AddressId;
    }

    public void setAddressId(int AddressId) {
        this.AddressId = AddressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int Country) {
        this.Country = Country;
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
@Table(name = "`Customer`", schema = "`{{schema}}`")
public class Customer {
    @Id
    @Column(name = "`CustomerId`", nullable = false)
    private int CustomerId;

    @Column(name = "`Name`", nullable = false, length = 100)
    private String Name;

    @Column(name = "`Address`")
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer Address) {
        this.Address = Address;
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
@Table(name = "`Invoice`", schema = "`{{schema}}`")
public class Invoice {
    @Id
    @Column(name = "`InvoiceId`", nullable = false)
    private int InvoiceId;

    @Column(name = "`Customer`", nullable = false)
    private int Customer;

    @Column(name = "`IssuedAt`", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "`PaidAt`")
    private LocalDateTime PaidAt;

    @Column(name = "`Total`", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int Customer) {
        this.Customer = Customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime IssuedAt) {
        this.IssuedAt = IssuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime PaidAt) {
        this.PaidAt = PaidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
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
                FROM Address a, Country co
                WHERE co.CountryId = a.Country
                """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.AddressId, a.City, co.Name
FROM Address a, Country co
WHERE co.CountryId = a.Country
```
FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {
    public static Query FindCustomerCities(EntityManager em) {
        String sql = """
                SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
                FROM [{{schema}}].[Customer] AS c
                LEFT JOIN [{{schema}}].[Address] AS a ON a.AddressId = c.Address
                """;
        return em.createNativeQuery(sql);
    }
}
```
FILE: FindCustomerCities.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM [{{schema}}].[Customer] AS c
LEFT JOIN [{{schema}}].[Address] AS a ON a.AddressId = c.Address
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
                FROM Invoice i, Customer c, Address a, Country co
                WHERE c.CustomerId = i.Customer
                  AND a.AddressId = c.Address
                  AND co.CountryId = a.Country
                GROUP BY co.Name
                """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.Name, SUM(i.Total)
FROM Invoice i, Customer c, Address a, Country co
WHERE c.CustomerId = i.Customer
  AND a.AddressId = c.Address
  AND co.CountryId = a.Country
GROUP BY co.Name
```
FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {
    public static Query FindCzechCustomers(EntityManager em) {
        String sql = """
                SELECT c.CustomerId AS CustomerId, c.Name AS Name
                FROM [{{schema}}].[Customer] AS c
                WHERE c.Address IN (SELECT a.AddressId
                                    FROM [{{schema}}].[Address] AS a
                                    INNER JOIN [{{schema}}].[Country] AS co ON co.CountryId = a.Country
                                    WHERE co.IsoCode = 'CZ')
                """;
        return em.createNativeQuery(sql);
    }
}
```
FILE: FindCzechCustomers.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM [{{schema}}].[Customer] AS c
WHERE c.Address IN (SELECT a.AddressId
                    FROM [{{schema}}].[Address] AS a
                    INNER JOIN [{{schema}}].[Country] AS co ON co.CountryId = a.Country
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
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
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
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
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
                FROM Invoice i, Customer c
                WHERE c.CustomerId = i.Customer
                  AND i.PaidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.InvoiceId, c.Name, i.Total
FROM Invoice i, Customer c
WHERE c.CustomerId = i.Customer
  AND i.PaidAt IS NULL
```
REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package is Billing, taken from the namespace declared in Billing.cs.",
    "Input property names retain their original capitalization and are mapped using field access, so HQL paths use those exact names.",
    "Database identifiers are backtick-quoted in entity annotations to preserve the exact table and column spellings under Hibernate's default naming strategies.",
    "Query classes and methods retain the input query names exactly.",
    "Native T-SQL is used where its behavior is not safely equivalent to portable JPQL: LEFT JOIN between unrelated entities, the IN subquery with a string literal, the SQL Server date literal conversion, DATEDIFF, and the CASE projection.",
    "Standard relational projections without T-SQL-specific behavior use JPQL."
  ]
}
```