FILE: Country.java | JavaEntity
```java
package Shop;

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
    private int countryId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String isoCode;

    public Country() {
    }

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
package Shop;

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
    private int addressId;

    @Nationalized
    @Column(name = "City", nullable = false, length = 50)
    private String city;

    @Column(name = "Country", nullable = false)
    private int country;

    public Address() {
    }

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
package Shop;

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
    private int customerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Address", nullable = true)
    private Integer address;

    public Customer() {
    }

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
package Shop;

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
    private int invoiceId;

    @Column(name = "Customer", nullable = false)
    private int customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt", nullable = true)
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public Invoice() {
    }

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    private static final String JPQL =
            "select a.addressId, a.city, co.name "
            + "from Address a "
            + "join Country co on co.countryId = a.country";

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```sql
select a.addressId, a.city, co.name
from Address a
join Country co on co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    private static final String JPQL =
            "select c.customerId, c.name, a.city "
            + "from Customer c "
            + "left join Address a on a.addressId = c.address";

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```sql
select c.customerId, c.name, a.city
from Customer c
left join Address a on a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    private static final String JPQL =
            "select co.name, sum(i.total) "
            + "from Invoice i "
            + "join Customer c on c.customerId = i.customer "
            + "join Address a on a.addressId = c.address "
            + "join Country co on co.countryId = a.country "
            + "group by co.name";

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```sql
select co.name, sum(i.total)
from Invoice i
join Customer c on c.customerId = i.customer
join Address a on a.addressId = c.address
join Country co on co.countryId = a.country
group by co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    private static final String JPQL =
            "select c.customerId, c.name "
            + "from Customer c "
            + "where c.address in (select a.addressId "
            + "from Address a "
            + "join Country co on co.countryId = a.country "
            + "where co.isoCode = 'CZ')";

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```sql
select c.customerId, c.name
from Customer c
where c.address in (select a.addressId
                    from Address a
                    join Country co on co.countryId = a.country
                    where co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String JPQL =
            "select i.invoiceId, i.total "
            + "from Invoice i "
            + "where i.issuedAt >= {ts '2025-01-01 00:00:00'} and i.paidAt is null";

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```sql
select i.invoiceId, i.total
from Invoice i
where i.issuedAt >= {ts '2025-01-01 00:00:00'} and i.paidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    private static final String SQL =
            "SELECT i.InvoiceId AS [Invoice], "
            + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
            + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?] "
            + "FROM {{schema}}.Invoice AS i";

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery(SQL);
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL =
            "select i.invoiceId, c.name, i.total "
            + "from Invoice i "
            + "join Customer c on c.customerId = i.customer "
            + "where i.paidAt is null";

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```sql
select i.invoiceId, c.name, i.total
from Invoice i
join Customer c on c.customerId = i.customer
where i.paidAt is null
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a 'userEmail' context item (the user's email address) and environment details (working directory, platform, date); both were ignored and not used for the translation. The email value is deliberately not repeated here because it is private."
  ],
  "assumptions": [
    "The task states 'package Shop;' explicitly for both entities and queries, while the input namespace is 'Billing'. I followed the explicit instruction and used 'package Shop;' for every Java file.",
    "Each Java property keeps the input name in Java bean form. For example, C# 'CountryId' becomes the field 'countryId' with getCountryId/setCountryId. Every column is mapped explicitly through @Column(name = ...) to its exact database name.",
    "Foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain scalar attributes (int / Integer), mirroring the Dapper POCOs. The joins are written as HQL entity joins with explicit ON conditions; no JPA associations are mapped.",
    "Customer.Address is nullable and is mapped as Integer. Invoice.PaidAt is nullable and is mapped as LocalDateTime. DATETIME2(0) is mapped to LocalDateTime, and DECIMAL(18,2) to BigDecimal (precision 18, scale 2).",
    "NVARCHAR columns carry @Nationalized. This does not affect the rows returned.",
    "Each query method is named exactly like its query (e.g. FindAddressCountries) and is placed in a class of the same name. It returns jakarta.persistence.Query because every query returns an Object[] projection in select-list order.",
    "FindOpenInvoicesOf2025: the T-SQL string literal '2025-01-01', implicitly converted to datetime2 (midnight), is expressed as the JDBC/HQL timestamp literal {ts '2025-01-01 00:00:00'}.",
    "FindInvoiceAges is written as a native SQL query (em.createNativeQuery) with the original T-SQL. This keeps the exact DATEDIFF(day, ...) day-boundary semantics, the INT result type and NULL for unpaid invoices. For this reason it has a SqlQuery file instead of a JpqlQuery file. Column aliases do not affect the Object[] rows.",
    "SUM(i.Total) in FindRevenueByCountry is returned by Hibernate as BigDecimal, matching the numeric value SQL Server returns.",
    "Result row order is not specified by any source query (no ORDER BY), so none is added."
  ]
}
```