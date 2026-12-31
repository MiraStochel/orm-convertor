FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @JdbcTypeCode(SqlTypes.VARCHAR)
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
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
        return em.createNativeQuery("""
                SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
                FROM {{schema}}.Address AS a
                INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                """);
    }
}
```
FILE: FindAddressCountries.sql | SqlQuery
```sql
SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
FROM {{schema}}.Address AS a
INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
```
FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
                FROM {{schema}}.Customer AS c
                LEFT JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
                """);
    }
}
```
FILE: FindCustomerCities.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM {{schema}}.Customer AS c
LEFT JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
```
FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createNativeQuery("""
                SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
                FROM {{schema}}.Invoice AS i
                INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
                INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
                INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                GROUP BY co.Name
                """);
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
FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId, c.Name AS Name
                FROM {{schema}}.Customer AS c
                WHERE c.Address IN (SELECT a.AddressId
                                    FROM {{schema}}.Address AS a
                                    INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                                    WHERE co.IsoCode = 'CZ')
                """);
    }
}
```
FILE: FindCzechCustomers.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customer AS c
WHERE c.Address IN (SELECT a.AddressId
                    FROM {{schema}}.Address AS a
                    INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
```
FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
                FROM {{schema}}.Invoice AS i
                WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
                """);
    }
}
```
FILE: FindOpenInvoicesOf2025.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM {{schema}}.Invoice AS i
WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
```
FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS [Invoice],
                       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
                FROM {{schema}}.Invoice AS i
                """);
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
FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
                FROM {{schema}}.Invoice AS i
                INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
                WHERE i.PaidAt IS NULL
                """);
    }
}
```
FILE: FindOpenInvoices.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```
REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not supplied by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package is Billing, taken from the input namespace; the literal package Shop in the instructions was treated as a template example.",
    "Query class names and public static method names preserve the input query file names, including their initial capital letter.",
    "Every query is implemented as native SQL through EntityManager.createNativeQuery, with the SQL statement also supplied as a SqlQuery file, preserving the source T-SQL semantics exactly.",
    "No JpqlQuery files are supplied because no query uses createQuery.",
    "Entity identifiers are mapped without generation because the tables already exist and no inserts are part of the translated code.",
    "NVARCHAR columns use SqlTypes.NVARCHAR and VARCHAR columns use SqlTypes.VARCHAR; DATETIME2 columns use LocalDateTime and DECIMAL columns use BigDecimal."
  ]
}
```