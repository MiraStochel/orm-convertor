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

    @Column(name = "Address", nullable = true)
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

    public static Query FindAddressCountries(EntityManager em) {
        String jpql = "SELECT a.AddressId, a.City, co.Name FROM Address a JOIN Country co ON co.CountryId = a.Country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
SELECT a.AddressId, a.City, co.Name FROM Address a JOIN Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Name, a.City FROM Customer c LEFT JOIN Address a ON a.AddressId = c.Address";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
SELECT c.CustomerId, c.Name, a.City FROM Customer c LEFT JOIN Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = "SELECT co.Name, SUM(i.Total) FROM Invoice i JOIN Customer c ON c.CustomerId = i.Customer JOIN Address a ON a.AddressId = c.Address JOIN Country co ON co.CountryId = a.Country GROUP BY co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
SELECT co.Name, SUM(i.Total) FROM Invoice i JOIN Customer c ON c.CustomerId = i.Customer JOIN Address a ON a.AddressId = c.Address JOIN Country co ON co.CountryId = a.Country GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a JOIN Country co ON co.CountryId = a.Country WHERE co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a JOIN Country co ON co.CountryId = a.Country WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import java.time.LocalDateTime;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String jpql = "SELECT i.InvoiceId, i.Total FROM Invoice i WHERE i.IssuedAt >= :issuedFrom AND i.PaidAt IS NULL";
        Query query = em.createQuery(jpql);
        query.setParameter("issuedFrom", LocalDateTime.of(2025, 1, 1, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId, i.Total FROM Invoice i WHERE i.IssuedAt >= :issuedFrom AND i.PaidAt IS NULL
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
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS "Paid?"
                FROM [{{schema}}].[Invoice] AS i
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS "Paid?"
FROM [{{schema}}].[Invoice] AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        String jpql = "SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i JOIN Customer c ON c.CustomerId = i.Customer WHERE i.PaidAt IS NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i JOIN Customer c ON c.CustomerId = i.Customer WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input, not Shop.",
    "The {{schema}} placeholder is written inside the @Table annotations and in the native SQL as [{{schema}}].[Invoice].",
    "Foreign-key columns are mapped as plain scalar columns (Address.Country int, Customer.Address Integer, Invoice.Customer int), not as associations, so that the rows match the source queries exactly.",
    "Java field and property names keep the input spelling (for example CountryId, Name); the entity names are the class names.",
    "Each JPQL text is inlined as a string constant in its JavaQuery file and is also written alone in its JpqlQuery file, with identical text.",
    "The methods are named after their queries and return Query, because each query returns a projection; the methods take no parameter other than the entity manager.",
    "FindOpenInvoicesOf2025 keeps the literal '2025-01-01' as the named parameter issuedFrom, bound in the method to LocalDateTime.of(2025, 1, 1, 0, 0), which matches SQL Server's implicit conversion of that string to DATETIME2.",
    "FindInvoiceAges is written as native SQL because DATEDIFF with a day unit is not safely expressible in HQL; it has a JavaQuery file and a SqlQuery file but no JpqlQuery file. Its alias Paid? is double-quoted so that Hibernate's parameter parser does not read the question mark as a positional parameter; the column alias is the only thing that changes in the text and the column order is unchanged.",
    "The join forms JOIN EntityName alias ON condition for unrelated entities (Hibernate 6 and later features) are assumed to be supported by Hibernate ORM 7.4.5.",
    "SUM(i.Total) is assumed to return BigDecimal with scale 2, matching SQL Server's DECIMAL(38,2) result of SUM over DECIMAL(18,2).",
    "DATETIME2(0) columns map to java.time.LocalDateTime and the DECIMAL(18,2) column maps to BigDecimal with precision 18 and scale 2.",
    "The entities use field access (annotations on fields) and assigned identifiers, since the input has no generated keys.",
    "The model name is given as Claude by Anthropic; the exact version is not known to me."
  ]
}
```