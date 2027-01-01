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

    @Column(name = "IssuedAt", nullable = false, secondPrecision = 0)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", secondPrecision = 0)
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
                SELECT i.InvoiceId AS `Invoice`,
                       CAST(TIMESTAMPDIFF(DAY, i.IssuedAt, i.PaidAt) AS Integer) AS `Days to pay`,
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS `Paid?`
                FROM Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId AS `Invoice`,
       CAST(TIMESTAMPDIFF(DAY, i.IssuedAt, i.PaidAt) AS Integer) AS `Days to pay`,
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS `Paid?`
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
  "model": "Claude by Anthropic (the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction of the interface about how to give time estimates (writing speed); it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "The property names of the input are kept with their exact spelling as field names (field access), so the attributes are CountryId, Name, IsoCode and so on; getters and setters follow the JavaBean form.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay scalar integer attributes as in the input classes, not associations; the queries use entity joins with ON conditions.",
    "Joined entities are written with their fully qualified names (Billing.Country, Billing.Address, Billing.Customer), because Hibernate otherwise resolves the unqualified name in a JOIN to the scalar attribute of the same name.",
    "DateTime is mapped to java.time.LocalDateTime, decimal to java.math.BigDecimal, and the nullable int to Integer.",
    "NVARCHAR columns are marked @Nationalized; the VARCHAR column IsoCode is not.",
    "The string literal '2025-01-01' compared with a DATETIME2 column is written as the timestamp literal 2025-01-01 00:00:00. As in the source, the query has no upper bound on the date despite its name.",
    "DATEDIFF(day, ...) is written as TIMESTAMPDIFF(DAY, ...), taken to count day boundaries on SQL Server as the source does, and cast to Integer because the source returns INT.",
    "The query methods are the query names in lower camel case, in classes named after the queries; the column aliases with spaces or special characters are kept as backtick-quoted aliases."
  ]
}
```