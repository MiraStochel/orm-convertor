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

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsoCode")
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
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City")
    private String City;

    @Column(name = "Country", nullable = false)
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
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Address")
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

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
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
        String jpql = """
            SELECT a.AddressId, a.City, co.Name
            FROM Address a
            JOIN Country co ON co.CountryId = a.Country
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
SELECT a.AddressId, a.City, co.Name
FROM Address a
JOIN Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = """
            SELECT c.CustomerId, c.Name, a.City
            FROM Customer c
            LEFT JOIN Address a ON a.AddressId = c.Address
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name, a.City
FROM Customer c
LEFT JOIN Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = """
            SELECT co.Name, SUM(i.Total)
            FROM Invoice i
            JOIN Customer c ON c.CustomerId = i.Customer
            JOIN Address a ON a.AddressId = c.Address
            JOIN Country co ON co.CountryId = a.Country
            GROUP BY co.Name
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
SELECT co.Name, SUM(i.Total)
FROM Invoice i
JOIN Customer c ON c.CustomerId = i.Customer
JOIN Address a ON a.AddressId = c.Address
JOIN Country co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = """
            SELECT c.CustomerId, c.Name
            FROM Customer c
            WHERE c.Address IN (SELECT a.AddressId
                                FROM Address a
                                JOIN Country co ON co.CountryId = a.Country
                                WHERE co.IsoCode = 'CZ')
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name
FROM Customer c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address a
                    JOIN Country co ON co.CountryId = a.Country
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
        String jpql = """
            SELECT i.InvoiceId, c.Name, i.Total
            FROM Invoice i
            JOIN Customer c ON c.CustomerId = i.Customer
            WHERE i.PaidAt IS NULL
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
SELECT i.InvoiceId, c.Name, i.Total
FROM Invoice i
JOIN Customer c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input.",
    "Table columns have the same names as the C# properties: Country(CountryId, Name, IsoCode), Address(AddressId, City, Country), Customer(CustomerId, Name, Address), Invoice(InvoiceId, Customer, IssuedAt, PaidAt, Total).",
    "Column types are assumed: the int ids and int foreign keys are int; names and IsoCode are nvarchar; Address and PaidAt are nullable; IssuedAt is datetime2 mapped to LocalDateTime; Total is decimal(18,2) mapped to BigDecimal.",
    "The id columns are primary keys. No @GeneratedValue is added, since the code only reads and creates nothing.",
    "Property names keep the input spelling (PascalCase fields, getters and setters such as getCountryId), as rule 5 asks.",
    "The Country, Customer and Invoice foreign-key ints stay scalar columns, not associations. Joins are written as entity joins with an ON clause, so the generated SQL joins the same columns as the source SQL.",
    "Every query returns a projection, so each file exposes a static method returning jakarta.persistence.Query, and the rows are Object[] in select-list order.",
    "FindOpenInvoicesOf2025 is native SQL. A JPQL date literal would need a typed temporal literal, and the source compares against a string literal, so the native form keeps the source semantics. The string '2025-01-01' is in ISO form, so its conversion does not depend on DATEFORMAT.",
    "FindInvoiceAges is native SQL, because DATEDIFF has no portable HQL form.",
    "In FindInvoiceAges the column alias [Paid?] is written as [Paid]. Hibernate's native-query parser would take the ? as a JDBC positional parameter. Only the values are compared, in select-list order, so the changed alias does not change the result rows.",
    "The remaining queries are JPQL with the same joins, filters and GROUP BY as the source. The WHERE on 'CZ' and 'IsoCode' is a string comparison under the database collation, as in the source.",
    "Each JPQL text is held in a local variable as a Java text block, and the same text is in the .jpql file. The .sql files hold the native SQL and the Java files hold the same text.",
    "The {{schema}} placeholder is written in the @Table annotations and in the native SQL text, as rule 4 requires.",
    "The source queries have no ORDER BY, so row order is not guaranteed. The translation adds none."
  ]
}
```