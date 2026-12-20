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
    private Integer CountryId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public Integer getCountryId() {
        return CountryId;
    }

    public void setCountryId(Integer countryId) {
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
    private Integer AddressId;

    @Nationalized
    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public Integer getAddressId() {
        return AddressId;
    }

    public void setAddressId(Integer addressId) {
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
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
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
    private Integer InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true)
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer invoiceId) {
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query findAddressCountries(EntityManager em) {
        String jpql = "select a.AddressId, a.City, co.Name "
                + "from Address a "
                + "join Country co on co.CountryId = a.Country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```sql
select a.AddressId, a.City, co.Name from Address a join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = "select c.CustomerId, c.Name, a.City "
                + "from Customer c "
                + "left join Address a on a.AddressId = c.Address";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```sql
select c.CustomerId, c.Name, a.City from Customer c left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = "select co.Name, sum(i.Total) "
                + "from Invoice i "
                + "join Customer c on c.CustomerId = i.Customer "
                + "join Address a on a.AddressId = c.Address "
                + "join Country co on co.CountryId = a.Country "
                + "group by co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```sql
select co.Name, sum(i.Total) from Invoice i join Customer c on c.CustomerId = i.Customer join Address a on a.AddressId = c.Address join Country co on co.CountryId = a.Country group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = "select c.CustomerId, c.Name "
                + "from Customer c "
                + "where c.Address in ("
                + "select a.AddressId "
                + "from Address a "
                + "join Country co on co.CountryId = a.Country "
                + "where co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```sql
select c.CustomerId, c.Name from Customer c where c.Address in (select a.AddressId from Address a join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = "select i.InvoiceId, i.Total "
                + "from Invoice i "
                + "where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```sql
select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String sql = "SELECT i.InvoiceId AS [Invoice], "
                + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
                + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid] "
                + "FROM [{{schema}}].[Invoice] AS i";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid] FROM [{{schema}}].[Invoice] AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = "select i.InvoiceId, c.Name, i.Total "
                + "from Invoice i "
                + "join Customer c on c.CustomerId = i.Customer "
                + "where i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```sql
select i.InvoiceId, c.Name, i.Total from Invoice i join Customer c on c.CustomerId = i.Customer where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached the user's account email address as context; it was ignored, not used in the translation, and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "The instructions name the package literally as 'package Shop;' (twice) but also say it is the namespace of the input, which is 'Billing'. I followed the explicit literal and used 'Shop' for all files.",
    "Each query class is named after the query, for example FindAddressCountries. Its single public static method uses the lowerCamel form of the query name, for example findAddressCountries, following the 'methodName' / 'MethodName.jpql' pattern in the instructions.",
    "Every query returns a projection, so every method returns jakarta.persistence.Query. JPQL queries are created with em.createQuery(jpql) and yield Object[] rows in the order of the source select list.",
    "Entity field names keep the PascalCase property names of the input (CountryId, Name, Address, and so on). Field access is used through @Id on fields, so the JPQL attribute names equal those names. Getters and setters follow Java bean naming.",
    "The FK columns Address.Country, Customer.Address and Invoice.Customer are mapped as plain scalar columns (int / Integer), matching the input classes. The queries join them with explicit entity joins (join Entity x on ...), so no associations are mapped.",
    "C# int maps to Integer for the ids and to int for the non-null FK columns. int? maps to Integer, DateTime / DateTime? to java.time.LocalDateTime, decimal to java.math.BigDecimal (precision 18, scale 2), and string to String. NVARCHAR columns are marked @Nationalized.",
    "FindOpenInvoicesOf2025: the implicit T-SQL conversion of the string '2025-01-01' to datetime2 is expressed as the JPQL timestamp literal {ts '2025-01-01 00:00:00'}, which gives the same midnight boundary.",
    "FindInvoiceAges is written as native SQL. This keeps the exact T-SQL DATEDIFF(day, ...) semantics (day boundaries crossed, int result, NULL when PaidAt is NULL), which a JPQL temporal-difference function might not reproduce exactly. For that reason it has a SqlQuery file instead of a JpqlQuery file.",
    "In FindInvoiceAges the column alias [Paid?] became [Paid], because Hibernate's native-query parameter parser could treat the '?' as a positional JDBC parameter. Rows are compared by position, so column labels do not affect the values.",
    "Like the source, no query has an ORDER BY clause, so row order is whatever the database returns. The schema placeholder {{schema}} is written in every @Table annotation and in the native SQL, where it is bracket-quoted."
  ]
}
```