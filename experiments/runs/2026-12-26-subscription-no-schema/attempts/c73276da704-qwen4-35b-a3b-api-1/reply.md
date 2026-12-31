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
    private Integer countryId;

    @Column(name = "Name")
    private String name;

    @Column(name = "IsoCode")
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

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId")
    private Integer addressId;

    @Column(name = "City")
    private String city;

    @Column(name = "Country")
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

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Name")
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
    @Column(name = "InvoiceId")
    private Integer invoiceId;

    @Column(name = "Customer")
    private Integer customer;

    @Column(name = "IssuedAt")
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total")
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
  "model": "claude-opus-4-6bit",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the task template shows 'package Shop;' but adds 'the namespace of the input where it has one'; Billing.cs declares 'namespace Billing;', so every file uses 'package Billing;'. All files use the same package, so the caller compiles them together either way.",
    "Every query is translated as a native SQL query (em.createNativeQuery) returning jakarta.persistence.Query, so each query file is paired with a .sql file (role SqlQuery) and no .jpql file is produced. Reasons: DATEDIFF and the bracketed aliases '[Invoice]', '[Days to pay]', '[Paid?]' are T-SQL only; the joins run over plain foreign-key columns with no associations mapped; and SUM(i.Total), the date literals and the NULL semantics must yield byte-identical values and JDBC element types (BigDecimal, Integer, String) as the source query.",
    "The SQL text of each query is the input statement with only whitespace normalised (the multi-line statements are kept in text blocks, the relative indentation preserved); '{{schema}}' is written in front of every table in every SQL text and in every query.",
    "Every query returns a projection of two or three columns, so the returned rows are Object[] in the order of the select list; no result transformer, tuple transformation, alias-to-bean mapping or result class is set, and no query is run by the translated method.",
    "Type mapping of the entity fields: int and int? -> Integer, string -> String, decimal -> java.math.BigDecimal, DateTime and DateTime? -> java.time.LocalDateTime (assumed to be SQL Server datetime/datetime2 columns holding no time-zone offset).",
    "Java field names follow the JavaBean convention (lowerCamelCase: countryId, addressId, customerId, invoiceId, issuedAt, paidAt, isoCode, ...) because a field literally named 'Country' or 'Address' would shadow a class of the same name in the package; the exact spelling of every input property is nevertheless preserved in the explicit @Column(name = ...) of each mapped field, so the default implicit and physical naming strategies cannot alter the column names. Getters and setters are named after the Java fields (getCountryId/setCountryId, ...).",
    "The schema is expressed through @Table(name = \"<table>\", schema = \"{{schema}}\") rather than by writing a dotted name into the table attribute, so Hibernate resolves the same schema-qualified tables.",
    "No @GeneratedValue is declared (the input does not state whether the keys are IDENTITY columns) and no nullable, length or precision/scale facets are declared, because the DDL is unknown and the caller creates, alters, drops and validates nothing; field access is used since @Id sits on the field.",
    "Class names (Country, Address, Customer, Invoice) and query names (FindAddressCountries, FindCustomerCities, FindRevenueByCountry, FindCzechCustomers, FindOpenInvoicesOf2025, FindInvoiceAges, FindOpenInvoices) are kept exactly as in the input, including the PascalCase spelling of the query class and method names; the query methods take only the EntityManager, as none of the source queries has a parameter.",
    "No I/O, search, compilation or other tool was used, and nothing beyond this message was consulted; the model identifier above is given as best known to me and may be imprecise."
  ]
}
```