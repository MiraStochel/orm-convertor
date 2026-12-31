FILE: Country.java | JavaEntity

```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"{{schema}}\".\"Country\"")
public class Country {

    @Id
    @Column(name = "\"CountryId\"")
    private int CountryId;

    @Column(name = "\"Name\"", nullable = false, length = 50)
    private String Name;

    @Column(name = "\"IsoCode\"", nullable = false, length = 2)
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
@Table(name = "\"{{schema}}\".\"Address\"")
public class Address {

    @Id
    @Column(name = "\"AddressId\"")
    private int AddressId;

    @Column(name = "\"City\"", nullable = false, length = 50)
    private String City;

    @Column(name = "\"Country\"", nullable = false)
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
@Table(name = "\"{{schema}}\".\"Customer\"")
public class Customer {

    @Id
    @Column(name = "\"CustomerId\"")
    private int CustomerId;

    @Column(name = "\"Name\"", nullable = false, length = 100)
    private String Name;

    @Column(name = "\"Address\"")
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
@Table(name = "\"{{schema}}\".\"Invoice\"")
public class Invoice {

    @Id
    @Column(name = "\"InvoiceId\"")
    private int InvoiceId;

    @Column(name = "\"Customer\"", nullable = false)
    private int Customer;

    @Column(name = "\"IssuedAt\"", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "\"PaidAt\"")
    private LocalDateTime PaidAt;

    @Column(name = "\"Total\"", nullable = false, precision = 18, scale = 2)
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
        String sql = "SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?] FROM {{schema}}.Invoice AS i";
        return em.createNativeQuery(sql);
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
  "model": "Qwen, a large language model developed by Alibaba Group (no more precise version was disclosed to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace Billing became the Java package Billing; the entity classes are Country, Address, Customer and Invoice in that package, and the query classes sit in the same package.",
    "Property names were kept verbatim as in the input (PascalCase field names such as CountryId, IssuedAt, PaidAt); the getters and setters use JavaBean spelling (getCountryId, setIsoCode, getPaidAt, ...). Because @Id and @Column sit on the fields, JPA uses field access, so the JPA attribute names - and therefore the JPQL paths (a.AddressId, co.IsoCode, i.IssuedAt, ...) - are exactly the input property names.",
    "Each query class is named after its input file and holds a single public static method whose name is the query name verbatim (for example FindAddressCountries.FindAddressCountries(EntityManager em)), because the rule is to keep the names of the queries; the form of the answer did not fix a method-name convention, so the file/query base name was reused.",
    "Every query is a multi-column projection, so every method returns the raw jakarta.persistence.Query produced by em.createQuery(jpql) or em.createNativeQuery(sql) without a result type; Hibernate then yields one Object[] per row with the elements in the order of the source select list.",
    "Table and column names are written quoted in the annotations (@Table(name = \"\\\"{{schema}}\\\".\\\"Country\\\"\", @Column(name = \"\\\"CountryId\\\"\"), ...) so that the Hibernate 7 default physical naming strategy (camelCase to snake_case) cannot rewrite the given names; the {{schema}} placeholder is written inside the quotes and is assumed to be replaced, before compilation, by a plain identifier that needs no escaping. QUOTED_IDENTIFIER is on in the session, so the quoted forms are legal T-SQL.",
    "Column type mapping: INT NOT NULL -> int; nullable INT (Customer.Address) -> java.lang.Integer; NVARCHAR/VARCHAR -> String; DATETIME2(0) -> java.time.LocalDateTime; DECIMAL(18,2) -> java.math.BigDecimal. No DDL is generated, so length/precision/scale/nullable attributes are documentation only.",
    "The foreign keys of the input are plain scalar columns with no associations, so the JPQL uses ad hoc joins (INNER JOIN / LEFT JOIN <entity> <alias> ON ...) between unassociated entities, which keeps the join conditions of the source queries unchanged.",
    "FindInvoiceAges is native SQL: T-SQL DATEDIFF(day, ...) counts crossed calendar days and its datepart cannot be passed as a bound string literal, so there is no faithful JPQL form; the original statement is embedded and also given as a SqlQuery file.",
    "FindOpenInvoicesOf2025 is native SQL as well, so that the source's string literal '2025-01-01' is compared against the DATETIME2(0) column exactly as the source does (same implicit conversion, same midnight boundary); it is also given as a SqlQuery file.",
    "SUM(i.Total) over the mapped DECIMAL(18,2) column returns a BigDecimal in the JPQL query, matching the decimal value the source query returns; a null PaidAt yields a null element in the Object[] of FindInvoiceAges, as in the source.",
    "No ORDER BY was added, since none of the source queries has one; rows come back in whatever order the server produces them.",
    "The 'CZ' literal of FindCzechCustomers stays inline as in the source; because the driver sends strings as Unicode, the VARCHAR(2) column is implicitly converted, which does not change the resulting rows under the given collation.",
    "Nothing was executed, compiled, searched or read; the translation rests solely on this message and on my own knowledge of Hibernate ORM 7 and Jakarta Persistence. I did not use any tool, consulted no external source, and received no context (memory, saved fact, custom instruction, project or file) beyond this message."
  ]
}
```