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
        JOIN Country co ON co.CountryId = a.Country
        """;

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
SELECT a.AddressId, a.City, co.Name
FROM Address a
JOIN Country co ON co.CountryId = a.Country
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

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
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
        JOIN Customer c ON c.CustomerId = i.Customer
        JOIN Address a ON a.AddressId = c.Address
        JOIN Country co ON co.CountryId = a.Country
        GROUP BY co.Name
        """;

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
SELECT co.Name, SUM(i.Total)
FROM Invoice i
JOIN Customer c ON c.CustomerId = i.Customer
JOIN Address a ON a.AddressId = c.Address
JOIN Country co ON co.CountryId = a.Country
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
                            JOIN Country co ON co.CountryId = a.Country
                            WHERE co.IsoCode = 'CZ')
        """;

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
SELECT c.CustomerId, c.Name
FROM Customer c
WHERE c.Address IN (SELECT a.AddressId
                    FROM Address a
                    JOIN Country co ON co.CountryId = a.Country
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

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        Query query = em.createQuery(JPQL);
        query.setParameter("issuedFrom", LocalDateTime.of(2025, 1, 1, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```text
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

    public static Query FindInvoiceAges(EntityManager em) {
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
        JOIN Customer c ON c.CustomerId = i.Customer
        WHERE i.PaidAt IS NULL
        """;

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
SELECT i.InvoiceId, c.Name, i.Total
FROM Invoice i
JOIN Customer c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names equal the class names (Country, Address, Customer, Invoice) and column names equal the property names; the input has no explicit mapping, so none is inferred beyond this.",
    "Every table annotation carries schema = \"{{schema}}\"; the SQL text uses {{schema}} as the schema prefix.",
    "Scalar foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain columns, not as associations, so the joins stay the same as in the source SQL.",
    "Types: int -> int, int? -> Integer, string -> String, DateTime -> LocalDateTime, DateTime? -> LocalDateTime, decimal -> BigDecimal. Assumed SQL Server types are int, nvarchar, datetime/datetime2 and decimal.",
    "Entities use field access with a getter and setter per field; no generation strategy is declared because the code only reads data.",
    "Package is Billing, the namespace of the input.",
    "Queries are declared to return jakarta.persistence.Query and each method is named after its query file, so the method name equals the file name without extension.",
    "Each JPQL text is held as a text-block constant in the Java file and mirrored verbatim in the .jpql file.",
    "Projections are written as ad hoc entity joins (JOIN EntityName alias ON condition), which Hibernate 6 and later accept without associations.",
    "The date literal '2025-01-01' in FindOpenInvoicesOf2025 is replaced by a parameter bound to LocalDateTime.of(2025, 1, 1, 0, 0), which is the value the SQL Server comparison uses for that literal.",
    "FindInvoiceAges is written as native SQL because DATEDIFF is not a portable HQL function. It therefore has a .sql file (SqlQuery) and no .jpql file.",
    "In FindInvoiceAges the alias [Paid?] is written as [Paid], because Hibernate's native SQL parser may read the question mark as a positional parameter. Column aliases do not change the returned values or their order.",
    "The source queries have no ORDER BY, so no ordering is added; the caller is expected to compare the rows as a set or per the source result order it obtains.",
    "SUM over decimal values is returned by Hibernate as BigDecimal, matching the decimal result of the source SQL."
  ]
}
```