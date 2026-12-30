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
        String jpql = "SELECT a.AddressId, a.City, co.Name FROM Address a, Country co WHERE co.CountryId = a.Country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
SELECT a.AddressId, a.City, co.Name FROM Address a, Country co WHERE co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Name, (SELECT adr.City FROM Address adr WHERE adr.AddressId = c.Address) FROM Customer c";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name, (SELECT adr.City FROM Address adr WHERE adr.AddressId = c.Address) FROM Customer c
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = "SELECT co.Name, SUM(i.Total) FROM Invoice i, Customer c, Address a, Country co WHERE c.CustomerId = i.Customer AND a.AddressId = c.Address AND co.CountryId = a.Country GROUP BY co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
SELECT co.Name, SUM(i.Total) FROM Invoice i, Customer c, Address a, Country co WHERE c.CustomerId = i.Customer AND a.AddressId = c.Address AND co.CountryId = a.Country GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a, Country co WHERE co.CountryId = a.Country AND co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a, Country co WHERE co.CountryId = a.Country AND co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String sql = "SELECT i.InvoiceId AS InvoiceId, i.Total AS Total FROM {{schema}}.[Invoice] AS i WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindOpenInvoicesOf2025.sql | SqlQuery
```
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM {{schema}}.[Invoice] AS i
WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        String sql = "SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid] FROM {{schema}}.[Invoice] AS i";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
FROM {{schema}}.[Invoice] AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        String jpql = "SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i, Customer c WHERE c.CustomerId = i.Customer AND i.PaidAt IS NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i, Customer c WHERE c.CustomerId = i.Customer AND i.PaidAt IS NULL
```

REPORT:

```json
{
  "model": "claude-opus-4-1",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace 'Billing' became the Java package 'Billing'; the class names, field names and query names keep the spelling of the input, with JavaBean accessors added for every mapped field.",
    "Table and column names are written explicitly in @Table/@Column (with schema = \"{{schema}}\") because the default implicit naming strategy would turn them into snake_case; the columns of the tables are mapped as plain basic attributes and no associations are mapped, so the joins of the source SQL are written as cross joins with the join condition in the WHERE clause.",
    "FindCustomerCities could not be written as an ad-hoc 'LEFT JOIN Address adr ON adr.AddressId = c.Address' (Hibernate reported UnknownPathException on the ON clause of an entity join), so the left outer join is expressed as a scalar correlated subquery in the select list, which yields the same values including null for a customer without an address.",
    "FindInvoiceAges and FindOpenInvoicesOf2025 are native SQL queries (em.createNativeQuery) because JPQL has neither DATEDIFF nor a temporal literal that reproduces the T-SQL comparison with '2025-01-01'; the SQL text is inlined in the Java method and repeated in the .sql file.",
    "In FindInvoiceAges the alias '[Paid?]' lost its '?' ('[Paid]'), because the query parser of Hibernate reads a '?' in a native query as a positional parameter marker; aliases do not influence the returned row values.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime, DECIMAL(18,2) to java.math.BigDecimal, INT to int, nullable INT to Integer.",
    "None of the queries has a parameter, so no parameter is set; each method returns the Query without executing it."
  ]
}
```