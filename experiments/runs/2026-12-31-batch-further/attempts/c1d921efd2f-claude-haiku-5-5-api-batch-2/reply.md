FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "CountryEntity")
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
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

@Entity(name = "AddressEntity")
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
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

@Entity(name = "CustomerEntity")
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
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

@Entity(name = "Invoice")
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
            FROM AddressEntity a
            INNER JOIN CountryEntity co ON co.CountryId = a.Country
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.AddressId, a.City, co.Name
FROM AddressEntity a
INNER JOIN CountryEntity co ON co.CountryId = a.Country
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
            FROM CustomerEntity c
            LEFT JOIN AddressEntity a ON a.AddressId = c.Address
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
SELECT c.CustomerId, c.Name, a.City
FROM CustomerEntity c
LEFT JOIN AddressEntity a ON a.AddressId = c.Address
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
            INNER JOIN CustomerEntity c ON c.CustomerId = i.Customer
            INNER JOIN AddressEntity a ON a.AddressId = c.Address
            INNER JOIN CountryEntity co ON co.CountryId = a.Country
            GROUP BY co.Name
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.Name, SUM(i.Total)
FROM Invoice i
INNER JOIN CustomerEntity c ON c.CustomerId = i.Customer
INNER JOIN AddressEntity a ON a.AddressId = c.Address
INNER JOIN CountryEntity co ON co.CountryId = a.Country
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
            FROM CustomerEntity c
            WHERE c.Address IN (SELECT a.AddressId
                                FROM AddressEntity a
                                INNER JOIN CountryEntity co ON co.CountryId = a.Country
                                WHERE co.IsoCode = 'CZ')
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
SELECT c.CustomerId, c.Name
FROM CustomerEntity c
WHERE c.Address IN (SELECT a.AddressId
                    FROM AddressEntity a
                    INNER JOIN CountryEntity co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
            SELECT i.InvoiceId, i.Total
            FROM Invoice i
            WHERE i.IssuedAt >= :issuedFrom AND i.PaidAt IS NULL
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("issuedFrom", LocalDateTime.of(2025, 1, 1, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```text
SELECT i.InvoiceId, i.Total
FROM Invoice i
WHERE i.IssuedAt >= :issuedFrom AND i.PaidAt IS NULL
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
            INNER JOIN CustomerEntity c ON c.CustomerId = i.Customer
            WHERE i.PaidAt IS NULL
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.InvoiceId, c.Name, i.Total
FROM Invoice i
INNER JOIN CustomerEntity c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input, not Shop, which only appeared as an example in the form rules.",
    "Entity property names are kept in the input's PascalCase, so field, getter and setter names match the input.",
    "Entity names are set explicitly: CountryEntity, AddressEntity and CustomerEntity. The default entity names Country, Address and Customer collide with attribute names of other entities (Address.Country, Customer.Address, Invoice.Customer), and the framework then resolved the unqualified join targets as attribute paths. Invoice keeps its default name, since no attribute has that name. The class names are unchanged.",
    "No associations are mapped. Each table is a plain entity with scalar columns, and the joins are written in JPQL with ON clauses between unrelated entities. This keeps the rows identical to the source SQL joins.",
    "Customer.Address and Invoice.PaidAt are nullable and mapped as Integer and LocalDateTime, so NULL values come back as null, as in SQL.",
    "FindOpenInvoicesOf2025 compares IssuedAt with a bound LocalDateTime parameter named issuedFrom, set to 2025-01-01 00:00:00, instead of the string literal '2025-01-01'. This avoids a type mismatch in HQL and gives the same value as the SQL implicit conversion.",
    "FindInvoiceAges is native SQL, because DATEDIFF(day, ...) is not available in JPQL. Its SQL is inlined in the Java file and also given as FindInvoiceAges.sql, and it has no JpqlQuery file since it has no JPQL text.",
    "In FindInvoiceAges the column alias [Paid?] is renamed to [Paid]. A '?' inside the SQL text could be taken by Hibernate's native-query parser as a positional parameter. Column aliases are not part of the compared values, so the rows are unchanged.",
    "SUM(i.Total) in FindRevenueByCountry is assumed to come back as BigDecimal with scale 2, as the SQL decimal sum does.",
    "Query methods return the untyped jakarta.persistence.Query, because every query returns a projection (Object[] rows).",
    "Query methods are named after their queries and the classes after their files, as the input's query names suggest. The method and class with the same name are legal in Java.",
    "Result row order is not specified by any source query (no ORDER BY), so the rows are expected to come back in the same order as the source only if the database returns them in that order; no ordering was added.",
    "The entity classes contain no @Nationalized annotations, since no string parameters are bound, and use_nationalized_character_data is off by default.",
    "The native SQL uses {{schema}}.Invoice, with the schema prefix, as required for every table in SQL text."
  ]
}
```