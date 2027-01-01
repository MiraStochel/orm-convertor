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
    private Integer Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false)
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

public final class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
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

public final class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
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

public final class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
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

public final class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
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

public final class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS [Invoice],
                       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
                FROM {{schema}}.Invoice AS i
                """);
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

public final class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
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
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are written as native SQL (em.createNativeQuery) with the SQL text unchanged, so that SQL Server runs the same statement and returns the same rows; therefore each query has a SqlQuery file and no JpqlQuery file. The query methods return Query and each row is an Object[].",
    "The SQL text is inlined in each Java query file as a text block, because the caller compiles the Java file as it is.",
    "The entities map plain columns, not relationships: the foreign-key columns Address.Country, Customer.Address and Invoice.Customer are Integer basic attributes, since the queries are native and no association is needed.",
    "No id generation is mapped: the input defines no identity column for Country, Address, Customer or Invoice, so the ids are assigned by the application.",
    "Type mapping: int and int? become Integer, NVARCHAR and VARCHAR become String, DECIMAL(18,2) becomes BigDecimal, DATETIME2(0) becomes LocalDateTime.",
    "The column alias [Paid?] of FindInvoiceAges is renamed to [Paid]. The '?' would be read by Hibernate's native-SQL parser as a positional parameter marker. Only the column label changes; the values and their order stay the same.",
    "Table names, column names and the 'CZ', 'no', 'yes' and '2025-01-01' literals are kept as in the input; the {{schema}} placeholder is written in every table annotation and every SQL table reference.",
    "Java method names are the lower-camel-case form of the query names (for example findOpenInvoicesOf2025), and the class and file names keep the input query names with the Query suffix dropped, as in the worked example's naming of the input classes.",
    "The input namespace Billing is used as the Java package Billing for all files.",
    "Entity field, getter and setter names keep the C# property names, so every field is used with the same name as in the input."
  ]
}
```