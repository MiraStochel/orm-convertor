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
    private int countryId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int addressId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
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
        return em.createQuery("""
                SELECT a.addressId, a.city, co.name
                FROM Address a, Country co
                WHERE co.countryId = a.country
                """);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.addressId, a.city, co.name
FROM Address a, Country co
WHERE co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery("""
                SELECT c.customerId, c.name, a.city
                FROM Customer c
                LEFT JOIN Address a ON a.addressId = c.address
                """);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
SELECT c.customerId, c.name, a.city
FROM Customer c
LEFT JOIN Address a ON a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery("""
                SELECT co.name, SUM(i.total)
                FROM Invoice i, Customer c, Address a, Country co
                WHERE c.customerId = i.customer
                  AND a.addressId = c.address
                  AND co.countryId = a.country
                GROUP BY co.name
                """);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.name, SUM(i.total)
FROM Invoice i, Customer c, Address a, Country co
WHERE c.customerId = i.customer
  AND a.addressId = c.address
  AND co.countryId = a.country
GROUP BY co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery("""
                SELECT c.customerId, c.name
                FROM Customer c
                WHERE c.address IN (SELECT a.addressId
                                    FROM Address a, Country co
                                    WHERE co.countryId = a.country AND co.isoCode = 'CZ')
                """);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
SELECT c.customerId, c.name
FROM Customer c
WHERE c.address IN (SELECT a.addressId
                    FROM Address a, Country co
                    WHERE co.countryId = a.country AND co.isoCode = 'CZ')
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
                FROM [{{schema}}].[Invoice] AS i
                WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
                """);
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
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS [Invoice],
                       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?'
                FROM [{{schema}}].[Invoice] AS i
                """);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?'
FROM [{{schema}}].[Invoice] AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery("""
                SELECT i.invoiceId, c.name, i.total
                FROM Invoice i, Customer c
                WHERE c.customerId = i.customer AND i.paidAt IS NULL
                """);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.invoiceId, c.name, i.total
FROM Invoice i, Customer c
WHERE c.customerId = i.customer AND i.paidAt IS NULL
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity package is Billing, taken from the C# namespace; all entity and query files use package Billing.",
    "Entities map the four tables as they are: the foreign-key columns Address.Country, Customer.Address and Invoice.Customer stay plain scalar attributes, with no associations, because the input has none and the tables are not to be changed.",
    "Table names are given with schema = \"{{schema}}\" in @Table and as {{schema}} inside SQL text; brackets are used around the schema and table names in native SQL.",
    "String columns are mapped as String; NVARCHAR columns carry @JdbcTypeCode(SqlTypes.NVARCHAR), the VARCHAR(2) column IsoCode does not. DATETIME2(0) maps to LocalDateTime, DECIMAL(18,2) to BigDecimal with precision 18 and scale 2, and the nullable INT to Integer.",
    "Every query returns a projection and is written as a method returning Query; the method has the same name as its class and the query, as in the input, and takes only EntityManager em.",
    "Inner joins are written as theta-style joins in the FROM list with the join condition in WHERE; the LEFT JOIN of FindCustomerCities is an entity join with an ON clause, which Hibernate 6 and later support.",
    "FindOpenInvoicesOf2025 is written as native SQL because JPQL has no datetime literal that can be written without a parameter, and the queries take no parameter. Its SqlQuery file replaces the JPQL file, as there is no JPQL text for it.",
    "FindInvoiceAges is written as native SQL because JPQL has no DATEDIFF function. Its SqlQuery file replaces the JPQL file.",
    "The column alias [Paid?] of FindInvoiceAges is written as the string-literal alias 'Paid?', because Hibernate's native-query parser would read a ? outside quotes as a positional parameter. The alias is only a column label, so the row values are unchanged.",
    "SUM(Total) in FindRevenueByCountry is expected to return BigDecimal with scale 2, as the SQL Server result does; this was not run.",
    "Java text blocks hold the JPQL and SQL text in each query file, identical to the separate JpqlQuery and SqlQuery files.",
    "No code was compiled or run; the JPQL and native SQL are checked only by reading."
  ]
}
```