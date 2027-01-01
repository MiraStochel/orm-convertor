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

    private static final String JPQL = """
            SELECT a.AddressId, a.City, co.Name
            FROM Address a
            INNER JOIN Country co ON co.CountryId = a.Country
            """;

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
SELECT a.AddressId, a.City, co.Name
FROM Address a
INNER JOIN Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    private static final String JPQL = """
            SELECT c.CustomerId, c.Name, a.City
            FROM Customer c
            LEFT JOIN Address a ON a.AddressId = c.Address
            """;

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL = """
            SELECT co.Name, SUM(i.Total)
            FROM Invoice i
            INNER JOIN Customer c ON c.CustomerId = i.Customer
            INNER JOIN Address a ON a.AddressId = c.Address
            INNER JOIN Country co ON co.CountryId = a.Country
            GROUP BY co.Name
            """;

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
SELECT co.Name, SUM(i.Total)
FROM Invoice i
INNER JOIN Customer c ON c.CustomerId = i.Customer
INNER JOIN Address a ON a.AddressId = c.Address
INNER JOIN Country co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    private static final String JPQL = """
            SELECT c.CustomerId, c.Name
            FROM Customer c
            WHERE c.Address IN (SELECT a.AddressId
                                FROM Address a
                                INNER JOIN Country co ON co.CountryId = a.Country
                                WHERE co.IsoCode = 'CZ')
            """;

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name
FROM Customer c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address a
                    INNER JOIN Country co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import java.time.LocalDateTime;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String JPQL = """
            SELECT i.InvoiceId, i.Total
            FROM Invoice i
            WHERE i.IssuedAt >= :issuedFrom AND i.PaidAt IS NULL
            """;

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        Query query = em.createQuery(JPQL);
        query.setParameter("issuedFrom", LocalDateTime.of(2025, 1, 1, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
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

    private static final String SQL = """
            SELECT i.InvoiceId AS [Invoice],
                   DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                   CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
            FROM {{schema}}.Invoice AS i
            """;

    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    private static final String JPQL = """
            SELECT i.InvoiceId, c.Name, i.Total
            FROM Invoice i
            INNER JOIN Customer c ON c.CustomerId = i.Customer
            WHERE i.PaidAt IS NULL
            """;

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
SELECT i.InvoiceId, c.Name, i.Total
FROM Invoice i
INNER JOIN Customer c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input.",
    "Property names are kept in PascalCase as Java field names and in getter/setter names (getCountryId, setCountryId, ...); JPQL paths use the same names.",
    "Foreign-key-like integer properties (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain columns, not as associations, so the queries keep the input's explicit join conditions.",
    "Entity names equal class names; every table is {{schema}}.<ClassName>, as the SQL names them.",
    "Column types are not given in the input: Total is mapped as BigDecimal, IssuedAt and PaidAt as LocalDateTime, with no precision or scale set; no DDL is generated, so none is needed.",
    "Customer.Address is nullable (int?) and mapped as Integer; Invoice.PaidAt is nullable and mapped as LocalDateTime.",
    "Method names are the query names in camelCase (findCustomerCities, ...); the JPQL files are named in PascalCase (MethodName.jpql), as the role rule states. Each JPQL text is also held inline in its Java file as a text block.",
    "FindOpenInvoicesOf2025: the string literal '2025-01-01' is replaced by the bound parameter :issuedFrom set to LocalDateTime 2025-01-01T00:00, because JPQL has no portable date literal. Under the implicit string-to-datetime conversion of SQL Server this is the same instant.",
    "FindInvoiceAges uses native SQL because JPQL has no portable DATEDIFF. Its SQL is in FindInvoiceAges.sql. Its third column alias is [Paid] instead of [Paid?], because Hibernate's native-SQL parser could read the question mark as a positional parameter marker; the alias name changes, the values and their position do not.",
    "Queries return Query, and rows are Object[] in select-list order; no ORDER BY exists in the input, so row order is not guaranteed by either side.",
    "SUM(i.Total) returns BigDecimal in Hibernate, and the aggregate values are compared as the database returns them.",
    "The input's C# 'int?' and 'DateTime?' map to Integer and LocalDateTime with null allowed; the getter/setter pairs cover every mapped field."
  ]
}
```