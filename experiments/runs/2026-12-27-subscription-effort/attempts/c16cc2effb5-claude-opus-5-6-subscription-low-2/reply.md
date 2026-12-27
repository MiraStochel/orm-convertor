FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private Integer countryId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String isoCode;

    public Integer getCountryId() {
        return countryId;
    }

    public void setCountryId(Integer countryId) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private Integer addressId;

    @Nationalized
    @Column(name = "City", nullable = false, length = 50)
    private String city;

    @Column(name = "Country", nullable = false)
    private Integer country;

    public Integer getAddressId() {
        return addressId;
    }

    public void setAddressId(Integer addressId) {
        this.addressId = addressId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public Integer getCountry() {
        return country;
    }

    public void setCountry(Integer country) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Address")
    private Integer address;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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
    private Integer invoiceId;

    @Column(name = "Customer", nullable = false)
    private Integer customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public Integer getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(Integer invoiceId) {
        this.invoiceId = invoiceId;
    }

    public Integer getCustomer() {
        return customer;
    }

    public void setCustomer(Integer customer) {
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

    public static Query findAddressCountries(EntityManager em) {
        String jpql = """
                SELECT a.addressId AS AddressId, a.city AS City, co.name AS CountryName
                FROM Address a
                INNER JOIN Country co ON co.countryId = a.country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
SELECT a.addressId AS AddressId, a.city AS City, co.name AS CountryName
FROM Address a
INNER JOIN Country co ON co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
                SELECT c.customerId AS CustomerId, c.name AS Name, a.city AS City
                FROM Customer c
                LEFT JOIN Address a ON a.addressId = c.address
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
SELECT c.customerId AS CustomerId, c.name AS Name, a.city AS City
FROM Customer c
LEFT JOIN Address a ON a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
                SELECT co.name AS CountryName, SUM(i.total) AS Revenue
                FROM Invoice i
                INNER JOIN Customer c ON c.customerId = i.customer
                INNER JOIN Address a ON a.addressId = c.address
                INNER JOIN Country co ON co.countryId = a.country
                GROUP BY co.name
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
SELECT co.name AS CountryName, SUM(i.total) AS Revenue
FROM Invoice i
INNER JOIN Customer c ON c.customerId = i.customer
INNER JOIN Address a ON a.addressId = c.address
INNER JOIN Country co ON co.countryId = a.country
GROUP BY co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
                SELECT c.customerId AS CustomerId, c.name AS Name
                FROM Customer c
                WHERE c.address IN (SELECT a.addressId
                                    FROM Address a
                                    INNER JOIN Country co ON co.countryId = a.country
                                    WHERE co.isoCode = 'CZ')
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
SELECT c.customerId AS CustomerId, c.name AS Name
FROM Customer c
WHERE c.address IN (SELECT a.addressId
                    FROM Address a
                    INNER JOIN Country co ON co.countryId = a.country
                    WHERE co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
                SELECT i.invoiceId AS InvoiceId, i.total AS Total
                FROM Invoice i
                WHERE i.issuedAt >= datetime 2025-01-01 00:00:00 AND i.paidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
SELECT i.invoiceId AS InvoiceId, i.total AS Total
FROM Invoice i
WHERE i.issuedAt >= datetime 2025-01-01 00:00:00 AND i.paidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = """
                SELECT i.invoiceId AS Invoice,
                       CAST(timestampdiff(day, i.issuedAt, i.paidAt) AS Integer) AS DaysToPay,
                       CASE WHEN i.paidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
                FROM Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
SELECT i.invoiceId AS Invoice,
       CAST(timestampdiff(day, i.issuedAt, i.paidAt) AS Integer) AS DaysToPay,
       CASE WHEN i.paidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
FROM Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = """
                SELECT i.invoiceId AS InvoiceId, c.name AS CustomerName, i.total AS Total
                FROM Invoice i
                INNER JOIN Customer c ON c.customerId = i.customer
                WHERE i.paidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
SELECT i.invoiceId AS InvoiceId, c.name AS CustomerName, i.total AS Total
FROM Invoice i
INNER JOIN Customer c ON c.customerId = i.customer
WHERE i.paidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied environment details (Claude Agent SDK / Claude Code setup, working directory, platform, shell, OS version, current date, general handling instructions, a note on generation speed); they were not used for the translation."
  ],
  "assumptions": [
    "The package is Billing, the namespace of the input, with its capital letter kept.",
    "Property names follow the Java convention with a lower-case first letter (CustomerId becomes customerId, with getCustomerId/setCustomerId); column names are written explicitly as in the database.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay scalar Integer properties, as in the input classes; the queries join entities with explicit ON conditions, which is Hibernate's HQL extension to JPQL.",
    "Integer is used for all INT columns, LocalDateTime for DATETIME2 and BigDecimal for DECIMAL; NVARCHAR columns are marked @Nationalized.",
    "The string '2025-01-01' compared with IssuedAt is written as the HQL literal datetime 2025-01-01 00:00:00, because Hibernate type-checks comparisons; the value is the same.",
    "DATEDIFF(day, ...) is written as HQL timestampdiff(day, ...), which the SQL Server dialect is expected to render as DATEDIFF_BIG or DATEDIFF with the same day-boundary counting; the cast to Integer keeps the INT type of the source, and NULL stays NULL.",
    "The aliases [Days to pay] and [Paid?] are not plain HQL identifiers and became DaysToPay and Paid; rows are read by position, so the values are unaffected.",
    "Query classes and .jpql files keep the names of the input files; the methods have the same names with a lower-case first letter.",
    "No query has an ORDER BY in the source, so none was added and the row order is unspecified.",
    "The code was not compiled or run."
  ]
}
```