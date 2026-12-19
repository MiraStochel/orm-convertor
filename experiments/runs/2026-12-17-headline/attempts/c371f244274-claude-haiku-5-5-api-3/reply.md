FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    public Album() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int value) { this.ArtistId = value; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public Artist() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "FirstName", nullable = false, length = 40)
    private String FirstName;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "Company", length = 80)
    private String Company;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", nullable = false, length = 60)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    public Customer() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getCompany() { return Company; }
    public void setCompany(String value) { this.Company = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { this.Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { this.City = value; }

    public String getState() { return State; }
    public void setState(String value) { this.State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { this.Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { this.PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { this.Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { this.Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer value) { this.SupportRepId = value; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "FirstName", nullable = false, length = 20)
    private String FirstName;

    @Column(name = "Title", length = 30)
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", length = 60)
    private String Email;

    public Employee() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer value) { this.ReportsTo = value; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime value) { this.BirthDate = value; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime value) { this.HireDate = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { this.Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { this.City = value; }

    public String getState() { return State; }
    public void setState(String value) { this.State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { this.Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { this.PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { this.Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { this.Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public Genre() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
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

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress", length = 70)
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40)
    private String BillingCity;

    @Column(name = "BillingState", length = 40)
    private String BillingState;

    @Column(name = "BillingCountry", length = 40)
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10)
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Invoice() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int value) { this.CustomerId = value; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime value) { this.InvoiceDate = value; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String value) { this.BillingAddress = value; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String value) { this.BillingCity = value; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String value) { this.BillingState = value; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String value) { this.BillingCountry = value; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String value) { this.BillingPostalCode = value; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal value) { this.Total = value; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    public InvoiceLine() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int value) { this.InvoiceId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int value) { this.Quantity = value; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public MediaType() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public Playlist() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int PlaylistId;
    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int PlaylistId, int TrackId) {
        this.PlaylistId = PlaylistId;
        this.TrackId = TrackId;
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int value) { this.PlaylistId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PlaylistTrackId)) return false;
        PlaylistTrackId other = (PlaylistTrackId) o;
        return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PlaylistId, TrackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    public PlaylistTrack() {
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int value) { this.PlaylistId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = false, length = 200)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer", length = 220)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    public Track() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer value) { this.AlbumId = value; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int value) { this.MediaTypeId = value; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer value) { this.GenreId = value; }

    public String getComposer() { return Composer; }
    public void setComposer(String value) { this.Composer = value; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int value) { this.Milliseconds = value; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer value) { this.Bytes = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {
    public static TypedQuery<Album> GetAll(EntityManager em) {
        return em.createQuery("select a from Album a", Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```text
select a from Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        return em.createQuery("select a from Album a where a.Id = :id", Album.class)
                 .setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```text
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        return em.createQuery("select a from Album a where a.ArtistId = :id", Album.class)
                 .setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```text
select a from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery("select ar from Artist ar", Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```text
select ar from Artist ar
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        return em.createQuery("select ar from Artist ar where ar.Id = :id", Artist.class)
                 .setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```text
select ar from Artist ar where ar.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        return em.createQuery("select c from Customer c", Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```text
select c from Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.Id = :id", Customer.class)
                 .setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```text
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.SupportRepId = :id", Customer.class)
                 .setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```text
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        return em.createQuery("select e from Employee e", Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```text
select e from Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.Id = :id", Employee.class)
                 .setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class)
                 .setParameter("id", id)
                 .setMaxResults(1);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class)
                 .setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        return em.createQuery("select g from Genre g", Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```text
select g from Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        return em.createQuery("select g from Genre g where g.Id = :id", Genre.class)
                 .setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```text
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        return em.createQuery("select il from InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.Id = :id", InvoiceLine.class)
                 .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.InvoiceId = :id", InvoiceLine.class)
                 .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.TrackId = :id", InvoiceLine.class)
                 .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        return em.createQuery("select i from Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```text
select i from Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.Id = :id", Invoice.class)
                 .setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```text
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.CustomerId = :id", Invoice.class)
                 .setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```text
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery("select mt from MediaType mt", MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```text
select mt from MediaType mt
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        return em.createQuery("select mt from MediaType mt where mt.Id = :id", MediaType.class)
                 .setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```text
select mt from MediaType mt where mt.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        return em.createQuery("select p from Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```text
select p from Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        return em.createQuery("select p from Playlist p where p.Id = :id", Playlist.class)
                 .setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {
    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Playlist p, PlaylistTrack pt, Track t "
                      + "where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id",
                        Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```text
select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(
                        "select p from Playlist p, PlaylistTrack plt "
                      + "where p.Id = plt.PlaylistId and plt.TrackId = :id",
                        Playlist.class)
                 .setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```text
select p from Playlist p, PlaylistTrack plt where p.Id = plt.PlaylistId and plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {
    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        return em.createQuery("select pt from PlaylistTrack pt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery("select pt from PlaylistTrack pt where pt.PlaylistId = :id", PlaylistTrack.class)
                 .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {
    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        return em.createQuery("select pt from PlaylistTrack pt where pt.TrackId = :id", PlaylistTrack.class)
                 .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        return em.createQuery("select t from Track t", Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```text
select t from Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.Id = :id", Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Track t, InvoiceLine il "
                      + "where t.Id = il.TrackId and il.InvoiceId = :id",
                        Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```text
select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Track t, PlaylistTrack plt "
                      + "where t.Id = plt.TrackId and plt.PlaylistId = :id",
                        Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```text
select t from Track t, PlaylistTrack plt where t.Id = plt.TrackId and plt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Track t, Album a "
                      + "where t.AlbumId = a.Id and a.Id = :id",
                        Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```text
select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.AlbumId = :id", Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```text
select t from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.GenreId = :id", Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```text
select t from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.MediaTypeId = :id", Track.class)
                 .setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```text
select t from Track t where t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes map only the columns of their tables. Navigation properties and collections (Album.Artist, Album.Tracks, Artist.Albums, Customer.SupportRep, Customer.Invoices, Employee.ReportsToNavigation, Employee.Customers, Employee.InverseReportsToNavigation, Genre.Tracks, Invoice.Customer, Invoice.InvoiceLines, InvoiceLine.Invoice, InvoiceLine.Track, MediaType.Tracks, Playlist.PlaylistTracks, PlaylistTrack.Playlist, PlaylistTrack.Track, Track.Album, Track.Genre, Track.MediaType, Track.InvoiceLines, Track.PlaylistTracks) are not mapped: they are not columns, Dapper never filled them, and every query here joins the tables explicitly in JPQL.",
    "The IConvertModel Convert and ConvertAsync methods, the Dapper repository Connection and Dispose members, and the Add, Update, Delete and Exists methods are not translated; they are not data-access reads.",
    "Java field names keep the C# property spelling (Id, Title, ArtistId and so on) with bean-style getters and setters, so that JPQL attribute names equal the source property names.",
    "Method names keep the repository method names. All classes share the package Shop, so each query class is named after its entity and method (for example AlbumGetById), and each JPQL file has the same base name.",
    "Every query method returns TypedQuery of the entity and does not run it, as the form requires. The Dapper first-or-default calls are not turned into a single-result call; the caller decides how to read the result. Employee.GetReportsTo sets setMaxResults(1) because Dapper's QueryFirstOrDefault returns only the first row of several.",
    "Nullable Dapper parameter Album.GetById(int? id) is typed Integer in Java; the other parameters are primitive int.",
    "Track.GetByArtistId keeps the source filter A.Id = @Id, which compares the album id with the value passed in, not the artist id. The translation returns the same rows as the source; the name suggests a different intent and this is flagged for the owner to decide.",
    "Track.GetByPlaylistId: the source spells the column PlayListId. SQL Server column names are case-insensitive, so it is the column PlaylistId of PlaylistTrack; the translation uses PlaylistId.",
    "Customer.GetBySupportRepId, Playlist.GetTrackByPlaylistId and Playlist.GetByTrackId are translated in the corrected form given in the input excerpt (SupportRepId, Playlist.Id, PlaylistTrack.PlaylistId).",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException in the source and has no query; no query file is produced for it.",
    "Joins are written as theta joins in the FROM clause with conditions in WHERE, which is the same inner-join semantics as the source. No DISTINCT is added, so duplicate rows from the joins appear as they do in the source SQL.",
    "PlaylistTrack has a composite key (PlaylistId, TrackId); it is mapped with @IdClass(PlaylistTrackId.class), and PlaylistTrackId.java is an additional JavaEntity file holding the id class with equals and hashCode.",
    "No @GeneratedValue is used, because the DDL declares the keys as plain INT NOT NULL without identity.",
    "DATETIME columns are mapped to java.time.LocalDateTime and NUMERIC(10,2) columns to java.math.BigDecimal with precision 10 and scale 2. Nullable columns are mapped with Integer, String and LocalDateTime without nullable = false.",
    "No native SQL is used, so there are no SqlQuery files.",
    "Hibernate ORM 7 with the Jakarta Persistence 3.2 API is assumed, as the jakarta.persistence package is used throughout.",
    "The code was not compiled or run; correctness rests on reading the source and the DDL."
  ]
}
```