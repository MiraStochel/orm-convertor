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
    private int CountryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsoCode")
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
    @Column(name = "AddressId")
    private int AddressId;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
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
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Address")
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
    @Column(name = "InvoiceId")
    private int InvoiceId;

    @Column(name = "Customer")
    private int Customer;

    @Column(name = "IssuedAt")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total")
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
        String jpql = "SELECT a.AddressId, a.City, co.Name FROM Address a INNER JOIN Country co ON co.CountryId = a.Country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
SELECT a.AddressId, a.City, co.Name FROM Address a INNER JOIN Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Name, a.City FROM Customer c LEFT JOIN Address a ON a.AddressId = c.Address";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name, a.City FROM Customer c LEFT JOIN Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = "SELECT co.Name, SUM(i.Total) FROM Invoice i INNER JOIN Customer c ON c.CustomerId = i.Customer INNER JOIN Address a ON a.AddressId = c.Address INNER JOIN Country co ON co.CountryId = a.Country GROUP BY co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
SELECT co.Name, SUM(i.Total) FROM Invoice i INNER JOIN Customer c ON c.CustomerId = i.Customer INNER JOIN Address a ON a.AddressId = c.Address INNER JOIN Country co ON co.CountryId = a.Country GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a INNER JOIN Country co ON co.CountryId = a.Country WHERE co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a INNER JOIN Country co ON co.CountryId = a.Country WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String sql = "SELECT i.InvoiceId AS InvoiceId, i.Total AS Total FROM {{schema}}.Invoice AS i WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL";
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
        String sql = "SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?' FROM {{schema}}.Invoice AS i";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?'
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        String jpql = "SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i INNER JOIN Customer c ON c.CustomerId = i.Customer WHERE i.PaidAt IS NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i INNER JOIN Customer c ON c.CustomerId = i.Customer WHERE i.PaidAt IS NULL
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input, used in all entity and query files.",
    "Property and field names are kept as in the C# input (for example CountryId, getCountryId()); no camelCase conversion was applied.",
    "Each query method is named after its file and class (for example FindAddressCountries), matching the MethodName.jpql convention; each returns jakarta.persistence.Query because every query returns a projection.",
    "The JPQL text is embedded as a string literal in each JavaQuery file and also written alone in the matching JpqlQuery file; the two texts are identical.",
    "Entities map the four input classes to tables Country, Address, Customer and Invoice in {{schema}}; column names equal property names. The ids are plain @Id fields with no generation strategy, since the input shows no generation and the caller runs no DDL.",
    "Customer.Address (int?) maps to Integer; Invoice.PaidAt (DateTime?) maps to LocalDateTime; IssuedAt maps to LocalDateTime; Total (decimal) maps to BigDecimal. The SQL Server column types are assumed to be datetime2 and decimal, and no precision or scale is declared because no DDL is generated.",
    "The Address.Country and Invoice.Customer foreign keys are plain int columns without associations; the JPQL queries join the entities explicitly with ON clauses.",
    "FindOpenInvoicesOf2025 and FindInvoiceAges are written as native SQL. The first avoids JPQL's typed comparison of a datetime attribute with a string literal, and the second uses DATEDIFF, which JPQL does not provide. Both native queries are also provided as SqlQuery files.",
    "In FindInvoiceAges, the alias 'Paid?' is written as a single-quoted string literal instead of [Paid?] so that the question mark is not read as a positional parameter by Hibernate's native query parser; the result column label is the same.",
    "The source queries have no ORDER BY, so row order is not guaranteed and is not reproduced beyond what the database returns.",
    "Result elements follow the select list order; SUM(Total) yields BigDecimal and DATEDIFF yields Integer, as the JDBC driver reports them.",
    "No query parameters are used, as the form requires; the date literal of FindOpenInvoicesOf2025 stays in the native SQL."
  ]
}
```