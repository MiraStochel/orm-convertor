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
    private int countryId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String isoCode;

    public Country() {
    }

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int addressId;

    @Nationalized
    @Column(name = "City", nullable = false, length = 50)
    private String city;

    @Column(name = "Country", nullable = false)
    private int country;

    public Address() {
    }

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Address")
    private Integer address;

    public Customer() {
    }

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

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public Invoice() {
    }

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
```sql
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
```sql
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
```sql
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
```sql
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
```sql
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
                SELECT i.invoiceId AS InvoiceNumber,
                       CAST(timestampdiff(day, i.issuedAt, i.paidAt) AS Integer) AS DaysToPay,
                       CASE WHEN i.paidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
                FROM Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```sql
SELECT i.invoiceId AS InvoiceNumber,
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
```sql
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
    "The interface supplied the user's email address in a system reminder; it was not used.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); only the model name was used, for this report.",
    "The interface supplied system instructions about the agent's identity, time estimates and the handling of downloaded files; they did not affect the translation."
  ],
  "assumptions": [
    "The package is Billing, after the namespace of the input.",
    "Property names follow the Java convention: the C# property CustomerId becomes the field customerId with getCustomerId/setCustomerId; the column names are kept exactly in @Column.",
    "The foreign keys Address.Country, Customer.Address and Invoice.Customer stay scalar integer attributes, as in the input classes, and the queries join the entities explicitly with ON.",
    "Non-nullable integers are mapped as int, the nullable Customer.Address as Integer, DATETIME2 as LocalDateTime and DECIMAL as BigDecimal.",
    "NVARCHAR columns carry the Hibernate annotation @Nationalized; the VARCHAR column IsoCode does not.",
    "The queries use Hibernate's query language, including its extensions beyond standard JPQL: the datetime literal and timestampdiff.",
    "The name FindOpenInvoicesOf2025 suggests one year only, but the source query has no upper bound on IssuedAt; the translation keeps the source behaviour and adds none.",
    "timestampdiff(day, ...) is expected to be rendered by the SQL Server dialect as DATEDIFF_BIG, which counts day boundaries as DATEDIFF does; the result is cast to Integer to match the INT of the source.",
    "The source aliases [Invoice], [Days to pay] and [Paid?] are written as InvoiceNumber, DaysToPay and Paid, to avoid quoted identifiers and an alias equal to an entity name; the rows are read by position, so the aliases do not affect the result.",
    "The source queries have no ORDER BY, so none was added and the row order is unspecified.",
    "The code was neither compiled nor run."
  ]
}
```