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
    private int countryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsoCode", nullable = false, length = 2)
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId")
    private int addressId;

    @Column(name = "City", nullable = false, length = 50)
    private String city;

    @ManyToOne
    @JoinColumn(name = "Country", nullable = false)
    private Country country;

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

    public Country getCountry() {
        return country;
    }

    public void setCountry(Country country) {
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @ManyToOne
    @JoinColumn(name = "Address")
    private Address address;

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

    public Address getAddress() {
        return address;
    }

    public void setAddress(Address address) {
        this.address = address;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId")
    private int invoiceId;

    @ManyToOne
    @JoinColumn(name = "Customer", nullable = false)
    private Customer customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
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
                "SELECT a.addressId, a.city, co.name FROM Address a JOIN a.country co");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
SELECT a.addressId, a.city, co.name FROM Address a JOIN a.country co
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(
                "SELECT c.customerId, c.name, a.city FROM Customer c LEFT JOIN c.address a");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
SELECT c.customerId, c.name, a.city FROM Customer c LEFT JOIN c.address a
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(
                "SELECT co.name, SUM(i.total) FROM Invoice i JOIN i.customer c JOIN c.address a JOIN a.country co GROUP BY co.name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
SELECT co.name, SUM(i.total) FROM Invoice i JOIN i.customer c JOIN c.address a JOIN a.country co GROUP BY co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(
                "SELECT c.customerId, c.name FROM Customer c WHERE c.address.addressId IN (SELECT a.addressId FROM Address a JOIN a.country co WHERE co.isoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
SELECT c.customerId, c.name FROM Customer c WHERE c.address.addressId IN (SELECT a.addressId FROM Address a JOIN a.country co WHERE co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import java.time.LocalDateTime;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        Query query = em.createQuery(
                "SELECT i.invoiceId, i.total FROM Invoice i WHERE i.issuedAt >= :issuedAtFrom AND i.paidAt IS NULL");
        query.setParameter("issuedAtFrom", LocalDateTime.of(2025, 1, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
SELECT i.invoiceId, i.total FROM Invoice i WHERE i.issuedAt >= :issuedAtFrom AND i.paidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery(
                "SELECT i.InvoiceId AS [Invoice], "
                + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
                + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?] "
                + "FROM {{schema}}.Invoice AS i");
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
                "SELECT i.invoiceId, c.name, i.total FROM Invoice i JOIN i.customer c WHERE i.paidAt IS NULL");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
SELECT i.invoiceId, c.name, i.total FROM Invoice i JOIN i.customer c WHERE i.paidAt IS NULL
```

REPORT:

```json
{
  "model": "Qwen3.7-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace 'Billing' became the Java package 'Billing'; the entity classes and the query classes share that package.",
    ".NET PascalCase properties were rendered as Java fields in the conventional camelCase spelling (CountryId -> countryId, IsoCode -> isoCode, IssuedAt -> issuedAt, PaidAt -> paidAt, AddressId -> addressId, CustomerId -> customerId) with matching getters and setters; the physical column names are kept exactly as in the database through @Column(name = ...) / @JoinColumn(name = ...).",
    "The three foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as unidirectional @ManyToOne associations keeping the input property names (country, address, customer), so that the T-SQL joins translate into ordinary JPQL association joins; the scalar keys stay reachable as address.country.countryId, customer.address.addressId, etc. This is the only place where the input's field type (int / int?) differs from the Java type; the mapped column is the same.",
    "Customer.Address is nullable, so it is mapped as an optional association; that is what makes 'LEFT JOIN c.address a' reproduce the source LEFT JOIN. No @GeneratedValue is declared, because the input declares none and no query writes.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime and DECIMAL(18,2) to java.math.BigDecimal; NOT NULL integer columns use the primitive int.",
    "The schema is written as @Table(name = \"...\", schema = \"{{schema}}\") on every entity and as '{{schema}}.' inside the one native statement, so Hibernate qualifies every table it touches.",
    "It is assumed that the default physical naming strategy leaves explicitly given identifiers unchanged, so @Table/@Column/@JoinColumn names reach SQL Server verbatim.",
    "FindInvoiceAges is written as native SQL: T-SQL DATEDIFF(day, ...) counts crossed date boundaries and has no JPQL expression with the same semantics, so the statement is copied verbatim (with {{schema}} and the original aliases [Invoice], [Days to pay], [Paid?], including the literal 'no'/'yes').",
    "FindOpenInvoicesOf2025 binds the source literal '2025-01-01' through the JPQL named parameter issuedAtFrom, set inside the method to LocalDateTime.of(2025,1,1,0,0), because JPQL has no portable date literal; the method itself still takes only the entity manager. The source predicate has no upper bound (>= '2025-01-01' only) and was kept as it is, despite the query name mentioning 2025.",
    "Every query method is named after its input query file (FindAddressCountries, FindCustomerCities, FindRevenueByCountry, FindCzechCustomers, FindOpenInvoicesOf2025, FindInvoiceAges, FindOpenInvoices), keeping the input's PascalCase spelling, and returns jakarta.persistence.Query, untyped, because each query is a projection whose rows are Object[] in the order of the source select list; the JPQL/native statement is embedded in the Java file and repeated as the matching .jpql / .sql file.",
    "Select-list aliases of the source queries (AddressId, City, CountryName, Revenue, ...) do not change any row value and were not carried into the JPQL.",
    "No tool, no repository, no file and no external context was used; everything above comes from this message alone."
  ]
}
```