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

    public static Query findAddressCountries(EntityManager em) {
        String jpql = """
            select a.AddressId, a.City, co.Name
            from Address a
                join Country co on co.CountryId = a.Country
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId, a.City, co.Name
from Address a
    join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
            select c.CustomerId, c.Name, a.City
            from Customer c
                left join Address a on a.AddressId = c.Address
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId, c.Name, a.City
from Customer c
    left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
            select co.Name, sum(i.Total)
            from Invoice i
                join Customer c on c.CustomerId = i.Customer
                join Address a on a.AddressId = c.Address
                join Country co on co.CountryId = a.Country
            group by co.Name
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
select co.Name, sum(i.Total)
from Invoice i
    join Customer c on c.CustomerId = i.Customer
    join Address a on a.AddressId = c.Address
    join Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
            select c.CustomerId, c.Name
            from Customer c
            where c.Address in (
                select a.AddressId
                from Address a
                    join Country co on co.CountryId = a.Country
                where co.IsoCode = 'CZ'
            )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId, c.Name
from Customer c
where c.Address in (
    select a.AddressId
    from Address a
        join Country co on co.CountryId = a.Country
    where co.IsoCode = 'CZ'
)
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import java.time.LocalDateTime;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
            select i.InvoiceId, i.Total
            from Invoice i
            where i.IssuedAt >= :issuedFrom and i.PaidAt is null
            """;
        return em.createQuery(jpql)
                .setParameter("issuedFrom", LocalDateTime.of(2025, 1, 1, 0, 0));
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId, i.Total
from Invoice i
where i.IssuedAt >= :issuedFrom and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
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

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = """
            select i.InvoiceId, c.Name, i.Total
            from Invoice i
                join Customer c on c.CustomerId = i.Customer
            where i.PaidAt is null
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId, c.Name, i.Total
from Invoice i
    join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace Billing is used as the Java package Billing.",
    "Entity field and accessor names keep the C# property names (for example field CountryId, getter getCountryId()); no Java camelCase renaming was applied.",
    "Foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain scalar columns, not as associations, so that the joins written in the source SQL are reproduced exactly and no extra SQL is introduced.",
    "Nullable columns map to Integer (Customer.Address) and LocalDateTime (Invoice.PaidAt); NOT NULL columns map to int or String. Invoice.Total maps to BigDecimal with precision 18 and scale 2.",
    "No @GeneratedValue, @Version or other generator is used, since the tables have no such columns and the caller does no inserts in this translation.",
    "Entity joins with an ON clause (join Country co on co.CountryId = a.Country) are used for the joins that have no mapped association.",
    "The query methods return Query (projection), each row being an Object[] in select-list order. Method names are the query names in camelCase; JPQL and Java class names match the input file names.",
    "The JPQL file for each query is named after the query (for example FindAddressCountries.jpql) and carries the same text as the text block in the Java file.",
    "FindOpenInvoicesOf2025 binds the literal '2025-01-01' as a LocalDateTime parameter fixed at 2025-01-01T00:00:00, which is what SQL Server produces when converting that string to datetime2.",
    "FindInvoiceAges is written as native SQL (FindInvoiceAges.sql), because JPQL has no DATEDIFF(day, ...) with SQL Server's day-boundary semantics; the duration-based alternative would count elapsed 24-hour periods and give different values.",
    "FindRevenueByCountry returns sum(i.Total) as BigDecimal, whose scale of 2 matches the decimal sum in SQL Server.",
    "Strings are mapped without @Nationalized because hibernate.use_nationalized_character_data is off; the driver's sendStringParametersAsUnicode setting still binds string parameters as Unicode, and reads are unaffected.",
    "The source queries have no ORDER BY, so the rows are compared as multisets; the translated JPQL and SQL also have no ORDER BY.",
    "The {{schema}} placeholder is written in every table annotation and in the native SQL text, as the rules require.",
    "The input contains no methods or behavior in the C# files, so the translation consists only of entities and queries."
  ]
}
```