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
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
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
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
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
                FROM Address AS a
                INNER JOIN Billing.Country AS co ON co.CountryId = a.Country""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
FROM Address AS a
INNER JOIN Billing.Country AS co ON co.CountryId = a.Country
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
                FROM Customer AS c
                LEFT JOIN Billing.Address AS a ON a.AddressId = c.Address""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM Customer AS c
LEFT JOIN Billing.Address AS a ON a.AddressId = c.Address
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
                FROM Invoice AS i
                INNER JOIN Billing.Customer AS c ON c.CustomerId = i.Customer
                INNER JOIN Billing.Address AS a ON a.AddressId = c.Address
                INNER JOIN Billing.Country AS co ON co.CountryId = a.Country
                GROUP BY co.Name""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM Invoice AS i
INNER JOIN Billing.Customer AS c ON c.CustomerId = i.Customer
INNER JOIN Billing.Address AS a ON a.AddressId = c.Address
INNER JOIN Billing.Country AS co ON co.CountryId = a.Country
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
                FROM Customer AS c
                WHERE c.Address IN (SELECT a.AddressId
                                    FROM Address AS a
                                    INNER JOIN Billing.Country AS co ON co.CountryId = a.Country
                                    WHERE co.IsoCode = 'CZ')""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM Customer AS c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address AS a
                    INNER JOIN Billing.Country AS co ON co.CountryId = a.Country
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
                FROM Invoice AS i
                WHERE i.IssuedAt >= datetime 2025-01-01 00:00:00 AND i.PaidAt IS NULL""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM Invoice AS i
WHERE i.IssuedAt >= datetime 2025-01-01 00:00:00 AND i.PaidAt IS NULL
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
                       CAST(timestampdiff(day, i.IssuedAt, i.PaidAt) AS Integer) AS DaysToPay,
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
                FROM Invoice AS i""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS Invoice,
       CAST(timestampdiff(day, i.IssuedAt, i.PaidAt) AS Integer) AS DaysToPay,
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
FROM Invoice AS i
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
                FROM Invoice AS i
                INNER JOIN Billing.Customer AS c ON c.CustomerId = i.Customer
                WHERE i.PaidAt IS NULL""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
FROM Invoice AS i
INNER JOIN Billing.Customer AS c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity, a note on time estimates and an environment description (working directory, platform, shell, OS version, date, model name). Ignored for the translation; only the model name in this report is taken from it.",
    "System reminder of the interface holding the e-mail address of the user's account. Ignored."
  ],
  "assumptions": [
    "All classes are in the package Billing, the namespace of the input. Each query class has the name of its input file, and its method has the same name with a lower-case first letter.",
    "The attribute names keep the spelling of the input (CountryId, Name, IssuedAt and so on). The annotations are on the fields, so Hibernate uses field access and takes the attribute name from the field.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay plain int or Integer attributes as in the input, not @ManyToOne associations. The queries therefore join entities with an ON condition.",
    "Joined entities are written with their qualified names (Billing.Country, Billing.Address, Billing.Customer). Each short name is also the name of an attribute of an entity already in the FROM clause, and HQL resolves an unqualified join target as such an attribute first.",
    "FindOpenInvoicesOf2025 has only a lower bound in the input although its name mentions 2025, so the translation has no upper bound either.",
    "The string '2025-01-01' is written as the HQL literal datetime 2025-01-01 00:00:00, the value SQL Server converts the string to, because HQL rejects a comparison of a LocalDateTime with a string.",
    "DATEDIFF(day, ...) is written as timestampdiff(day, ...), which the SQL Server dialect is expected to render as datediff_big(day, ...). It counts the same day boundaries but returns a bigint, so the cast to Integer restores the INT type of the source.",
    "The column names [Days to pay] and [Paid?] became the aliases DaysToPay and Paid, because they are not plain HQL identifiers and the rows are read by position.",
    "NVARCHAR columns are mapped as plain String attributes without Hibernate's @Nationalized, because jakarta.persistence annotations were asked for and no query compares such a column with a literal or a parameter.",
    "DATETIME2(0) is mapped as java.time.LocalDateTime and DECIMAL(18,2) as java.math.BigDecimal.",
    "Identifiers are assigned by the application: there is no @GeneratedValue, because the DDL defines no IDENTITY column.",
    "No input query has an ORDER BY and none was added, so the row order is undefined, as in the source.",
    "The query texts use HQL features beyond standard JPQL: entity joins by qualified name, the datetime literal and timestampdiff.",
    "Nothing was compiled or run, so the behaviour under Hibernate ORM 7.4.5.Final is not verified."
  ]
}
```