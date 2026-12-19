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
    private int countryId;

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

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int addressId;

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

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Address", nullable = true)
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

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt", nullable = true)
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

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery("SELECT a.addressId, a.city, co.name FROM Address a JOIN Country co ON co.countryId = a.country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.addressId, a.city, co.name FROM Address a JOIN Country co ON co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery("SELECT c.customerId, c.name, a.city FROM Customer c LEFT JOIN Address a ON a.addressId = c.address");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
SELECT c.customerId, c.name, a.city FROM Customer c LEFT JOIN Address a ON a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery("SELECT co.name, SUM(i.total) FROM Invoice i JOIN Customer c ON c.customerId = i.customer JOIN Address a ON a.addressId = c.address JOIN Country co ON co.countryId = a.country GROUP BY co.name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.name, SUM(i.total) FROM Invoice i JOIN Customer c ON c.customerId = i.customer JOIN Address a ON a.addressId = c.address JOIN Country co ON co.countryId = a.country GROUP BY co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery("SELECT c.customerId, c.name FROM Customer c WHERE c.address IN (SELECT a.addressId FROM Address a JOIN Country co ON co.countryId = a.country WHERE co.isoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
SELECT c.customerId, c.name FROM Customer c WHERE c.address IN (SELECT a.addressId FROM Address a JOIN Country co ON co.countryId = a.country WHERE co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        return em.createNativeQuery("SELECT i.InvoiceId AS InvoiceId, i.Total AS Total FROM {{schema}}.Invoice AS i WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL");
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
        return em.createNativeQuery("SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid] FROM {{schema}}.Invoice AS i");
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

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery("SELECT i.invoiceId, c.name, i.total FROM Invoice i JOIN Customer c ON c.customerId = i.customer WHERE i.paidAt IS NULL");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.invoiceId, c.name, i.total FROM Invoice i JOIN Customer c ON c.customerId = i.customer WHERE i.paidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input, not the example name Shop.",
    "Entity names equal the C# class names; every @Table and every SQL table reference uses the placeholder {{schema}}.",
    "The foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain scalar columns, not as associations; all joins are explicit JPQL 'JOIN ... ON' conditions, as in the source SQL.",
    "Customer.Address is Integer (nullable), matching int? in the input; Invoice.Total is BigDecimal with precision 18 and scale 2; the DATETIME2(0) columns are LocalDateTime.",
    "Each query method is named exactly as its query file (PascalCase, e.g. FindOpenInvoices), and its class has the same name; the methods return jakarta.persistence.Query, because every query returns a projection (Object[] rows).",
    "Five queries are JPQL, with the same text in the .jpql file and inline in the Java file. FindOpenInvoicesOf2025 and FindInvoiceAges are native SQL, because the date literal and DATEDIFF are not expressed safely in JPQL; they are written in .sql files and inline in the Java files.",
    "In FindInvoiceAges the column alias [Paid?] is renamed to [Paid]: a question mark in the SQL text could be taken by Hibernate or the JDBC driver as a parameter marker. Only the column alias changes; the values are the same.",
    "The source queries have no ORDER BY, so the row order is not defined; the caller should compare the rows as a multiset, or sort them the same way on both sides.",
    "SUM(i.total) yields the same value as the SQL Server SUM over DECIMAL(18,2), with a scale that the JDBC driver reports; the caller should compare numerically if the scale differs.",
    "String columns are mapped with the Hibernate default string type; no nationalized-character annotation was added, because the queries use no parameters that depend on it.",
    "No entity has a generated identifier: the ids are assigned values, as the input and the schema imply.",
    "No persistence.xml, configuration or connection string was written, as the rules require."
  ]
}
```