FILE: Country.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Country")
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public Country() {
    }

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Address")
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public Address() {
    }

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Customer")
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public Customer() {
    }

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
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Invoice")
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

    public Invoice() {
    }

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    private static final String JPQL =
            "select a.AddressId, a.City, co.Name "
            + "from Address a "
            + "join Country co on co.CountryId = a.Country";

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
            "select c.CustomerId, c.Name, a.City "
            + "from Customer c "
            + "left join Address a on a.AddressId = c.Address";

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
            "select co.Name, sum(i.Total) "
            + "from Invoice i "
            + "join Customer c on c.CustomerId = i.Customer "
            + "join Address a on a.AddressId = c.Address "
            + "join Country co on co.CountryId = a.Country "
            + "group by co.Name";

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
            "select c.CustomerId, c.Name "
            + "from Customer c "
            + "where c.Address in ("
            + "select a.AddressId "
            + "from Address a "
            + "join Country co on co.CountryId = a.Country "
            + "where co.IsoCode = 'CZ')";

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
            "select i.InvoiceId, i.Total "
            + "from Invoice i "
            + "where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null";

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
            "select i.InvoiceId, "
            + "cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer), "
            + "case when i.PaidAt is null then 'no' else 'yes' end "
            + "from Invoice i";

    public static Query findInvoiceAges(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```sql
select i.InvoiceId, cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer), case when i.PaidAt is null then 'no' else 'yes' end from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL =
            "select i.InvoiceId, c.Name, i.Total "
            + "from Invoice i "
            + "join Customer c on c.CustomerId = i.Customer "
            + "where i.PaidAt is null";

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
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
    "The interface automatically attached a 'userEmail' context item (the user's account email address); it was ignored and not used in the translation, and the address itself is not repeated here because it is private.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model name); it was not used for the translation except for naming the model in this report."
  ],
  "assumptions": [
    "Package: the instructions literally prescribe 'package Shop;' while the input's namespace is 'Billing'; I followed the literal 'package Shop;' for all entity and query files, since that is the package the caller names explicitly.",
    "Entities map the foreign-key columns as plain scalar attributes (int Country, Integer Address, int Customer), exactly as the Dapper POCOs do; no JPA associations were introduced, and the joins are written as HQL entity joins with explicit ON conditions.",
    "Field access is used (@Id on fields); field and attribute names keep the input's PascalCase property names (e.g. CountryId, Name, IsoCode), so JPQL paths use those names; getters/setters follow JavaBean naming (getCountryId, ...).",
    "Entity names equal the class names (Country, Address, Customer, Invoice); every @Table carries schema = \"{{schema}}\".",
    "Type mapping: INT -> int (Integer for the nullable Customer.Address), NVARCHAR/VARCHAR -> String, DATETIME2(0) -> java.time.LocalDateTime, DECIMAL(18,2) -> java.math.BigDecimal.",
    "Query classes are named after the source query files; each holds one public static method whose name is the query name in lowerCamelCase (e.g. findAddressCountries) and returns jakarta.persistence.Query (rows are Object[] in the order of the source select list) without executing it.",
    "Column aliases of the source queries (including [Invoice], [Days to pay], [Paid?]) are dropped, since rows are compared positionally as Object[].",
    "FindOpenInvoicesOf2025: the string literal '2025-01-01' compared with a DATETIME2 column is translated to the HQL timestamp literal {ts '2025-01-01 00:00:00'}, which is the value SQL Server converts the string to.",
    "FindInvoiceAges: DATEDIFF(day, IssuedAt, PaidAt) is translated to HQL timestampdiff(day, ...), which Hibernate's SQL Server dialect renders as datediff(day, ...) (same boundary-counting semantics, NULL when PaidAt is NULL); it is cast to Integer so the value type matches T-SQL DATEDIFF's int result rather than HQL's Long.",
    "FindRevenueByCountry: sum over the BigDecimal Total returns BigDecimal, matching the decimal result of SUM in T-SQL; inner joins drop customers without address, as in the source.",
    "No native SQL was needed, so no SqlQuery files are produced."
  ]
}
```