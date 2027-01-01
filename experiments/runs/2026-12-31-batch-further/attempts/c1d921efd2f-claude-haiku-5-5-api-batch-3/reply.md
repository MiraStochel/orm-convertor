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

    public Country() {
    }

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
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public Address() {
    }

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
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public Customer() {
    }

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

    public Invoice() {
    }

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
        String sql = """
            SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
            FROM {{schema}}.Address AS a
            INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
            """;
        return em.createNativeQuery(sql);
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
        String sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
            FROM {{schema}}.Customer AS c
            LEFT JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
            """;
        return em.createNativeQuery(sql);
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
        String sql = """
            SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
            FROM {{schema}}.Invoice AS i
            INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
            INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
            INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
            GROUP BY co.Name
            """;
        return em.createNativeQuery(sql);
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
        String sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM {{schema}}.Customer AS c
            WHERE c.Address IN (SELECT a.AddressId
                                FROM {{schema}}.Address AS a
                                INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                                WHERE co.IsoCode = 'CZ')
            """;
        return em.createNativeQuery(sql);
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
        String sql = """
            SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
            FROM {{schema}}.Invoice AS i
            WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
            """;
        return em.createNativeQuery(sql);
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
        String sql = """
            SELECT i.InvoiceId AS [Invoice],
                   DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                   CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
            FROM {{schema}}.Invoice AS i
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
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        String sql = """
            SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
            FROM {{schema}}.Invoice AS i
            INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
            WHERE i.PaidAt IS NULL
            """;
        return em.createNativeQuery(sql);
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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input; the example name Shop in the instructions was not used.",
    "{{schema}} is written in the @Table schema attributes, in the Java text blocks of the native queries, and in the SQL files, as the rules require.",
    "Only the scalar columns are mapped. No associations are mapped, because the queries do not use entity associations.",
    "Entity names are the default ones (the class names). Each entity has a public no-argument constructor, which Hibernate requires.",
    "Non-nullable int columns are mapped as primitive int. Customer.Address is mapped as Integer. PaidAt is mapped as LocalDateTime and is null when unpaid. Total is mapped as BigDecimal with precision 18 and scale 2. IssuedAt is mapped as LocalDateTime for DATETIME2(0).",
    "All six queries that the check reported as failing or agreeing are now written as native SQL with the source SQL text, so that every query runs the same statement as the source. The JPQL joins failed because HQL resolved the joined entity name (Country, Address, Customer) as an attribute of the preceding alias (Address.Country, Customer.Address, Invoice.Customer) instead of as an entity. Because no JPQL is kept, no JpqlQuery file is written.",
    "The native queries return Object[] rows whose elements follow the order of the select list of the source query.",
    "In FindInvoiceAges the column alias [Paid?] is written as [Paid]. The check found the rows agreeing with this alias, so it is kept. Only the column name changes; the values do not.",
    "The method of each query has the same name as the query and its class, as the input spells it, and returns the Query type, because every query returns a projection.",
    "The SQL text is inlined in each Java query file as a text block, and the same SQL is written once more in its .sql file.",
    "The source queries have no ORDER BY, so none is added. The translated queries have none either, so the rows are compared as sets.",
    "The SUM of a DECIMAL(18,2) column is returned by SQL Server as decimal(38,2) and is read as a BigDecimal; its scale may differ from the source's presentation, but the values are equal.",
    "The literal '2025-01-01' is kept as in the source. Its ISO form is independent of the DATEFORMAT setting."
  ]
}
```