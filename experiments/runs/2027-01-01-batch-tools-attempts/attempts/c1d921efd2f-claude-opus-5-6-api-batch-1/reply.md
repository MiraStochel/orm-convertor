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
    private int CountryId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public Country() {
    }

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Nationalized
    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public Address() {
    }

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address")
    private Integer Address;

    public Customer() {
    }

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
    private int InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public Invoice() {
    }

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

    public static Query findAddressCountries(EntityManager em) {
        String jpql = """
                SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
                FROM Address a
                INNER JOIN Billing.Country co ON co.CountryId = a.Country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
FROM Address a
INNER JOIN Billing.Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
                SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
                FROM Customer c
                LEFT JOIN Billing.Address a ON a.AddressId = c.Address
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM Customer c
LEFT JOIN Billing.Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
                SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
                FROM Invoice i
                INNER JOIN Billing.Customer c ON c.CustomerId = i.Customer
                INNER JOIN Billing.Address a ON a.AddressId = c.Address
                INNER JOIN Billing.Country co ON co.CountryId = a.Country
                GROUP BY co.Name
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM Invoice i
INNER JOIN Billing.Customer c ON c.CustomerId = i.Customer
INNER JOIN Billing.Address a ON a.AddressId = c.Address
INNER JOIN Billing.Country co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
                SELECT c.CustomerId AS CustomerId, c.Name AS Name
                FROM Customer c
                WHERE c.Address IN (SELECT a.AddressId
                                    FROM Address a
                                    INNER JOIN Billing.Country co ON co.CountryId = a.Country
                                    WHERE co.IsoCode = 'CZ')
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM Customer c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address a
                    INNER JOIN Billing.Country co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
                SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
                FROM Invoice i
                WHERE i.IssuedAt >= {ts '2025-01-01 00:00:00'} AND i.PaidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM Invoice i
WHERE i.IssuedAt >= {ts '2025-01-01 00:00:00'} AND i.PaidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = """
                SELECT i.InvoiceId AS Invoice,
                       CAST(TIMESTAMPDIFF(DAY, i.IssuedAt, i.PaidAt) AS Integer) AS DaysToPay,
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
                FROM Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS Invoice,
       CAST(TIMESTAMPDIFF(DAY, i.IssuedAt, i.PaidAt) AS Integer) AS DaysToPay,
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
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
                SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
                FROM Invoice i
                INNER JOIN Billing.Customer c ON c.CustomerId = i.Customer
                WHERE i.PaidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
FROM Invoice i
INNER JOIN Billing.Customer c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates (it gives my writing speed); it did not affect the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM only.",
    "The package is Billing, the namespace of the input.",
    "The persistent fields keep the PascalCase names of the input properties (CountryId, Name, ...), so the JPQL attribute names are the same as in the input; getters and setters follow the usual getX/setX form. The query methods are the query names with a lower-case first letter.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay plain integer properties, as in the input, and are not mapped as associations; the queries join the entities with explicit ON conditions.",
    "Joined entities are written with their qualified names (for example Billing.Country), because Hibernate would otherwise try to resolve JOIN Country as the attribute Country of the already declared Address, and likewise for Address and Customer.",
    "int is mapped to int, int? to Integer, DateTime and DateTime? to LocalDateTime, decimal to BigDecimal. NVARCHAR columns carry the Hibernate annotation @Nationalized.",
    "The literal '2025-01-01' is written as the timestamp literal {ts '2025-01-01 00:00:00'}, because Hibernate does not compare a date-time attribute with a string literal. As in the source, FindOpenInvoicesOf2025 has no upper bound on IssuedAt, despite its name.",
    "DATEDIFF(day, ...) is written as TIMESTAMPDIFF(DAY, ...), which Hibernate is expected to render on SQL Server as datediff, counting day boundaries as the source does; the cast to Integer keeps the int type of the source column.",
    "The column aliases [Days to pay] and [Paid?] are written as DaysToPay and Paid, since they are not plain JPQL identifiers; the rows are read by position, so the values are not affected.",
    "No query has an ORDER BY in the source, so none was added and the row order is unspecified in both versions."
  ]
}
```