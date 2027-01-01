FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }

    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }

    public String getCompany() { return Company; }
    public void setCompany(String Company) { this.Company = Company; }

    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }

    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }

    public String getState() { return State; }
    public void setState(String State) { this.State = State; }

    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }

    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }

    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer SupportRepId) { this.SupportRepId = SupportRepId; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer ReportsTo) { this.ReportsTo = ReportsTo; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime BirthDate) { this.BirthDate = BirthDate; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime HireDate) { this.HireDate = HireDate; }

    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }

    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }

    public String getState() { return State; }
    public void setState(String State) { this.State = State; }

    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }

    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }

    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime InvoiceDate) { this.InvoiceDate = InvoiceDate; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String BillingAddress) { this.BillingAddress = BillingAddress; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String BillingCity) { this.BillingCity = BillingCity; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String BillingState) { this.BillingState = BillingState; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String BillingCountry) { this.BillingCountry = BillingCountry; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String BillingPostalCode) { this.BillingPostalCode = BillingPostalCode; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal Total) { this.Total = Total; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int InvoiceId) { this.InvoiceId = InvoiceId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }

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
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer AlbumId) { this.AlbumId = AlbumId; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int MediaTypeId) { this.MediaTypeId = MediaTypeId; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer GenreId) { this.GenreId = GenreId; }

    public String getComposer() { return Composer; }
    public void setComposer(String Composer) { this.Composer = Composer; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int Milliseconds) { this.Milliseconds = Milliseconds; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer Bytes) { this.Bytes = Bytes; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        return em.createQuery("select a from Album a where a.Id = :id", Album.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```text
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery("select a from Artist a", Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```text
select a from Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        return em.createQuery("select a from Artist a where a.Id = :id", Artist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```text
select a from Artist a where a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.Id = :id", Customer.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```text
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.Id = :id", Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        return em.createQuery("select g from Genre g where g.Id = :id", Genre.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```text
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.Id = :id", InvoiceLine.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.Id = :id", Invoice.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```text
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery("select m from MediaType m", MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```text
select m from MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        return em.createQuery("select m from MediaType m where m.Id = :id", MediaType.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```text
select m from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        return em.createQuery("select p from Playlist p where p.Id = :id", Playlist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {
    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Playlist p, PlaylistTrack plt, Track t where p.Id = plt.PlaylistId and plt.TrackId = t.Id and p.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```text
select t from Playlist p, PlaylistTrack plt, Track t where p.Id = plt.PlaylistId and plt.TrackId = t.Id and p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select p from Playlist p, PlaylistTrack plt where p.Id = plt.PlaylistId and plt.TrackId = :id",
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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {
    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        return em.createQuery("select plt from PlaylistTrack plt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```text
select plt from PlaylistTrack plt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery("select plt from PlaylistTrack plt where plt.PlaylistId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```text
select plt from PlaylistTrack plt where plt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {
    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        return em.createQuery("select plt from PlaylistTrack plt where plt.TrackId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```text
select plt from PlaylistTrack plt where plt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.Id = :id", Track.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id",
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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t, PlaylistTrack plt where t.Id = plt.TrackId and plt.PlaylistId = :id",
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
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id",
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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
  "model": "Claude (Anthropic); the exact model version is not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Chinook.Domain.Entities, the namespace of the input entities, used for entities and queries; the placeholder Shop was not used because the input has a namespace.",
    "Only scalar columns are mapped. Navigation properties and collections (Album.Artist, Album.Tracks, Track.Album, PlaylistTrack.Playlist and so on) are not mapped, because the Dapper queries never fill them and the task needs the same rows, not the same object graph. Foreign-key columns are mapped as plain columns.",
    "The Convert and ConvertAsync methods, the IConvertModel interface and the ApiModel types are not data access and refer to types outside the input; they are not translated.",
    "Field names keep the input's PascalCase property names; annotations sit on fields (field access), and every field has a getter and a setter.",
    "Types: int for NOT NULL int columns, Integer for nullable int columns and for the int? parameter of AlbumGetById, String for NVARCHAR, BigDecimal with precision 10 and scale 2 for NUMERIC(10,2), LocalDateTime for DATETIME.",
    "The composite key of PlaylistTrack is mapped with @IdClass(PlaylistTrackId.class); PlaylistTrackId.java is an additional class of the same package that the entity needs.",
    "File and class names are the entity name followed by the query name (for example AlbumGetAll), to keep them unique across the repositories. The public static method keeps the source method name (GetAll, GetById and so on), and the JPQL file is named after the query file (AlbumGetAll.jpql) rather than after the bare method name, because bare method names would collide across repositories.",
    "Each query returns TypedQuery and is not run. The QueryFirstOrDefault queries (all GetById methods and EmployeeGetReportsTo) set maxResults to 1; the caller reads the first element of the result to match Dapper's QueryFirstOrDefault.",
    "The SQL inner joins are translated as theta-style joins in JPQL with the same join conditions. Row multiplicity is the same, so duplicates produced by the input joins (for example TrackGetByInvoiceId) are produced as well.",
    "The Track queries that name their columns explicitly are translated to entity queries; the Track table has exactly those nine columns, so the rows and values are the same.",
    "PlaylistGetByTrackId selects the Playlist columns Id and Name, which are all columns of the Playlist table, so the entity query returns the same values.",
    "TrackGetByArtistId filters on A.Id (the album id) as the input does; the behaviour is kept although the method name suggests an artist filter.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and runs no query; it has no translation.",
    "The Dapper connection handling (new SqlConnection per call, Open, Dispose) is replaced by the EntityManager that the caller supplies; the translation begins no transaction and closes nothing.",
    "No native SQL is used, so there are no SqlQuery files.",
    "Entity names are the default class simple names, and the JPQL uses them. Identifiers of the table, column and schema are not reserved words, so no quoting is needed; the schema is written as {{schema}} in every @Table annotation.",
    "The JPQL text in each Java query file is identical to the text in the matching JpqlQuery file.",
    "Hibernate binds String parameters through the driver, which sends them as Unicode by default, so comparisons with NVARCHAR columns behave as in Dapper; no DDL is generated, so the nationalized-character setting does not affect the mapping.",
    "Hibernate's default fetch and lazy loading are irrelevant because no associations are mapped; no caching is used."
  ]
}
```