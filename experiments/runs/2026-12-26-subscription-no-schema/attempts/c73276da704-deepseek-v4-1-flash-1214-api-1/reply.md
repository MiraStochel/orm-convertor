FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "`Country`", schema = "`{{schema}}`")
public class Country {

    @Id
    @Column(name = "`CountryId`")
    private int countryId;

    @Column(name = "`Name`")
    private String name;

    @Column(name = "`IsoCode`")
    private String isoCode;

    public int getCountryId() {
        return countryId;
    }

    public void setCountryId(int countryId) {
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
@Table(name = "`Address`", schema = "`{{schema}}`")
public class Address {

    @Id
    @Column(name = "`AddressId`")
    private int addressId;

    @Column(name = "`City`")
    private String city;

    @Column(name = "`Country`")
    private int country;

    public int getAddressId() {
        return addressId;
    }

    public void setAddressId(int addressId) {
        this.addressId = addressId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public int getCountry() {
        return country;
    }

    public void setCountry(int country) {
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
@Table(name = "`Customer`", schema = "`{{schema}}`")
public class Customer {

    @Id
    @Column(name = "`CustomerId`")
    private int customerId;

    @Column(name = "`Name`")
    private String name;

    @Column(name = "`Address`")
    private Integer address;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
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
@Table(name = "`Invoice`", schema = "`{{schema}}`")
public class Invoice {

    @Id
    @Column(name = "`InvoiceId`")
    private int invoiceId;

    @Column(name = "`Customer`")
    private int customer;

    @Column(name = "`IssuedAt`")
    private LocalDateTime issuedAt;

    @Column(name = "`PaidAt`")
    private LocalDateTime paidAt;

    @Column(name = "`Total`")
    private BigDecimal total;

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getCustomer() {
        return customer;
    }

    public void setCustomer(int customer) {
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
        return em.createQuery(
                "SELECT a.addressId, a.city, co.name " +
                "FROM Address a, Country co " +
                "WHERE co.countryId = a.country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.addressId, a.city, co.name FROM Address a, Country co WHERE co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(
                "SELECT c.customerId, c.name, a.city " +
                "FROM Customer c " +
                "LEFT JOIN Address a ON a.addressId = c.address");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
SELECT c.customerId, c.name, a.city FROM Customer c LEFT JOIN Address a ON a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(
                "SELECT co.name, SUM(i.total) " +
                "FROM Invoice i, Customer c, Address a, Country co " +
                "WHERE c.customerId = i.customer " +
                "AND a.addressId = c.address " +
                "AND co.countryId = a.country " +
                "GROUP BY co.name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.name, SUM(i.total) FROM Invoice i, Customer c, Address a, Country co WHERE c.customerId = i.customer AND a.addressId = c.address AND co.countryId = a.country GROUP BY co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(
                "SELECT c.customerId, c.name " +
                "FROM Customer c " +
                "WHERE c.address IN (" +
                "SELECT a.addressId FROM Address a, Country co " +
                "WHERE co.countryId = a.country AND co.isoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
SELECT c.customerId, c.name FROM Customer c WHERE c.address IN (SELECT a.addressId FROM Address a, Country co WHERE co.countryId = a.country AND co.isoCode = 'CZ')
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
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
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
        return em.createQuery(
                "SELECT i.invoiceId, c.name, i.total " +
                "FROM Invoice i, Customer c " +
                "WHERE c.customerId = i.customer " +
                "AND i.paidAt IS NULL");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.invoiceId, c.name, i.total FROM Invoice i, Customer c WHERE c.customerId = i.customer AND i.paidAt IS NULL
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact API model version not provided by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Billing is used as the Java package name.",
    "The C# properties map to Java int/Integer, String, BigDecimal, and LocalDateTime, with exact database identifiers preserved by quoting annotation names.",
    "Table names and column names are matched exactly using Hibernate backtick-quoted identifiers and the schema placeholder is placed in @Table schema.",
    "Query method names retain the input query names, including PascalCase.",
    "T-SQL-specific behavior in FindOpenInvoicesOf2025 and FindInvoiceAges is preserved with native SQL, so those JavaQuery files are accompanied by SqlQuery files rather than unused JpqlQuery files.",
    "The LEFT JOIN between Customer and Address uses Hibernate 7 HQL entity-join syntax because the foreign key is mapped as a scalar property."
  ]
}
```