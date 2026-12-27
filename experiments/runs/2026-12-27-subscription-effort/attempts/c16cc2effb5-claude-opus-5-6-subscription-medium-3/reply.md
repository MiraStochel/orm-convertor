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

    public void setCountryId(int value) {
        this.CountryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String value) {
        this.IsoCode = value;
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

    public void setAddressId(int value) {
        this.AddressId = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int value) {
        this.Country = value;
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

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer value) {
        this.Address = value;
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

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int value) {
        this.Customer = value;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime value) {
        this.IssuedAt = value;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime value) {
        this.PaidAt = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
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
                INNER JOIN Country AS co ON co.CountryId = a.Country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
FROM Address AS a
INNER JOIN Country AS co ON co.CountryId = a.Country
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
                LEFT JOIN Address AS a ON a.AddressId = c.Address
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM Customer AS c
LEFT JOIN Address AS a ON a.AddressId = c.Address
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
                INNER JOIN Customer AS c ON c.CustomerId = i.Customer
                INNER JOIN Address AS a ON a.AddressId = c.Address
                INNER JOIN Country AS co ON co.CountryId = a.Country
                GROUP BY co.Name
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM Invoice AS i
INNER JOIN Customer AS c ON c.CustomerId = i.Customer
INNER JOIN Address AS a ON a.AddressId = c.Address
INNER JOIN Country AS co ON co.CountryId = a.Country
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
                                    INNER JOIN Country AS co ON co.CountryId = a.Country
                                    WHERE co.IsoCode = 'CZ')
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM Customer AS c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address AS a
                    INNER JOIN Country AS co ON co.CountryId = a.Country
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
                WHERE i.IssuedAt >= datetime 2025-01-01 00:00:00 AND i.PaidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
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
                FROM Invoice AS i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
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
                INNER JOIN Customer AS c ON c.CustomerId = i.Customer
                WHERE i.PaidAt IS NULL
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
FROM Invoice AS i
INNER JOIN Customer AS c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied a system prompt with general instructions; it was not used for the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied the e-mail address of the user; it was ignored."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it rests on knowledge of Hibernate ORM alone.",
    "The package is Billing, the namespace of the input.",
    "Property names keep the PascalCase spelling of the input as Java field names. The mapping uses field access, so the attributes in the JPQL are spelled the same way, for example a.AddressId.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay scalar integer attributes as in the input classes, not associations; the queries therefore use entity joins with an ON condition.",
    "DateTime is mapped to LocalDateTime, decimal to BigDecimal, int to int and int? to Integer. NVARCHAR columns are marked @Nationalized.",
    "Each query method has the name of the query with a lower-case first letter; the class and the files keep the name of the query as given.",
    "The queries use HQL extensions of Hibernate to JPQL where needed: the datetime literal and the function timestampdiff.",
    "In FindOpenInvoicesOf2025 the string '2025-01-01' is written as a datetime literal at midnight, which is the value SQL Server converts it to. The source query has no upper bound for the year, so invoices issued after 2025 are returned too; this was kept.",
    "In FindInvoiceAges, timestampdiff with the unit day is expected to render as datediff_big on SQL Server, which counts day boundaries as DATEDIFF does; the result is cast to Integer to keep the int type of the source.",
    "In FindInvoiceAges the column aliases [Days to pay] and [Paid?] became DaysToPay and Paid, because they are not plain JPQL identifiers; the rows are read by position, so the values are not affected.",
    "No source query has an ORDER BY, so none was added and the order of the rows is undefined, as in the source."
  ]
}
```