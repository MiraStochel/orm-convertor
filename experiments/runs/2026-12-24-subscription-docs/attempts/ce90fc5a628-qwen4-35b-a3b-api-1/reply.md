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
    public int CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    public String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    public String IsoCode;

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    public int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    public String City;

    @ManyToOne
    @JoinColumn(name = "Country", referencedColumnName = "CountryId", nullable = false, updatable = true)
    public Country Country;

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

    public Country getCountry() {
        return Country;
    }

    public void setCountry(Country country) {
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    public int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    public String Name;

    @ManyToOne
    @JoinColumn(name = "Address", referencedColumnName = "AddressId", nullable = true)
    public Address Address;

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

    public Address getAddress() {
        return Address;
    }

    public void setAddress(Address address) {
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId", nullable = false)
    public int InvoiceId;

    @ManyToOne
    @JoinColumn(name = "Customer", referencedColumnName = "CustomerId", nullable = false)
    public Customer Customer;

    @Column(name = "IssuedAt", nullable = false)
    public LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true)
    public LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    public BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.InvoiceId = invoiceId;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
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
        String jpql = "select a.AddressId, a.City, co.Name "
                + "from Address as a "
                + "join a.Country as co";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery

```
select a.AddressId, a.City, co.Name
from Address as a
join a.Country as co
```

FILE: FindCustomerCities.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = "select c.CustomerId, c.Name, a.City "
                + "from Customer as c "
                + "left join c.Address as a";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery

```
select c.CustomerId, c.Name, a.City
from Customer as c
left join c.Address as a
```

FILE: FindRevenueByCountry.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = "select co.Name, sum(i.Total) "
                + "from Invoice as i "
                + "join i.Customer as c "
                + "join c.Address as a "
                + "join a.Country as co "
                + "group by co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery

```
select co.Name, sum(i.Total)
from Invoice as i
join i.Customer as c
join c.Address as a
join a.Country as co
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = "select c.CustomerId, c.Name "
                + "from Customer as c "
                + "where c.Address in (select a "
                + "                    from Address as a "
                + "                    join a.Country as co "
                + "                    where co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery

```
select c.CustomerId, c.Name
from Customer as c
where c.Address in (select a
                    from Address as a
                    join a.Country as co
                    where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String sql = "SELECT i.InvoiceId AS InvoiceId, i.Total AS Total "
                + "FROM {{schema}}.Invoice AS i "
                + "WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL";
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
        String sql = "SELECT i.InvoiceId AS [Invoice], "
                + "       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
                + "       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?] "
                + "FROM {{schema}}.Invoice AS i";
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
        String jpql = "select i.InvoiceId, c.Name, i.Total "
                + "from Invoice as i "
                + "join i.Customer as c "
                + "where i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery

```
select i.InvoiceId, c.Name, i.Total
from Invoice as i
join i.Customer as c
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude Opus 5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the form text shows 'package Shop;' as a placeholder and says to use the namespace of the input where it has one; the input declares 'namespace Billing;', so every file uses 'package Billing;'.",
    "One file per class: the four classes of Billing.cs were split into Country.java, Address.java, Customer.java and Invoice.java.",
    "Attribute names are kept exactly as in the input (CountryId, Name, IsoCode, AddressId, City, Country, CustomerId, Address, InvoiceId, Customer, IssuedAt, PaidAt, Total), including their PascalCase spelling; because the default implicit naming strategy of Hibernate would turn such names into snake_case, every column is bound explicitly with @Column(name = ...) and every association with @JoinColumn(name = ...).",
    "The foreign-key columns Country (Address), Address (Customer) and Customer (Invoice) are mapped as @ManyToOne associations under the very names the input gives them; the inner joins of the source SQL are therefore expressed as implicit (inner) joins over those associations and the left join of FindCustomerCities as an implicit left join, which yields the same rows (a null Customer.Address yields a null City).",
    "FindCzechCustomers compares the association with an entity-valued subquery ('c.Address in (select a ...)'), which Hibernate renders as an IN over the foreign key column, exactly as the source query does.",
    "Type mapping: INT to int, NVARCHAR/VARCHAR to String, DATETIME2(0) to LocalDateTime, DECIMAL(18,2) to BigDecimal; sum(i.Total) is therefore a BigDecimal, matching the decimal the source query returns.",
    "FindOpenInvoicesOf2025 is written as native SQL: the fixed date boundary '2025-01-01' cannot be passed as a query parameter (the methods take no parameters) and JPQL datetime-literal syntax is version-sensitive, so the source T-SQL statement is reproduced unchanged (including the schema-qualified table name and the comparison against the literal, which SQL Server coerces to 2025-01-01 00:00:00).",
    "FindInvoiceAges is written as native SQL: DATEDIFF(day, ...) counts calendar-day boundaries crossed, which JPQL duration arithmetic does not reproduce; the source statement is reproduced verbatim, column aliases (including their brackets and spaces) included.",
    "Column aliases are irrelevant to the row comparison, so only the order of the select list is preserved, as the source does.",
    "The JPQL text is duplicated inside the Java methods (as a string) so that each Java file compiles on its own; the .jpql files carry the same text as plain query text.",
    "Query method names are the names of the input query files with their original spelling (FindAddressCountries, ...); a method may carry the same name as its class in Java, so no renaming was needed.",
    "No transaction is begun by the code and nothing is enhanced, generated or validated; every query is read-only and only selects.",
    "Nothing in this task was searched, opened or executed; no file, memory, project or custom instruction beyond this message was used."
  ]
}
```