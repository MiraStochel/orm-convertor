FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @Transient
    private Artist Artist;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int value) { this.ArtistId = value; }

    public Artist getArtist() { return Artist; }
    public void setArtist(Artist value) { this.Artist = value; }

    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> value) { this.Tracks = value; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<Album> getAlbums() { return Albums; }
    public void setAlbums(Collection<Album> value) { this.Albums = value; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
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

    @Transient
    private Employee SupportRep;

    @Transient
    private Collection<Invoice> Invoices = new HashSet<>();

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

    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee value) { this.SupportRep = value; }

    public Collection<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Collection<Invoice> value) { this.Invoices = value; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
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

    @Transient
    private Employee ReportsToNavigation;

    @Transient
    private Collection<Customer> Customers = new HashSet<>();

    @Transient
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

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

    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee value) { this.ReportsToNavigation = value; }

    public Collection<Customer> getCustomers() { return Customers; }
    public void setCustomers(Collection<Customer> value) { this.Customers = value; }

    public Collection<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Collection<Employee> value) { this.InverseReportsToNavigation = value; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> value) { this.Tracks = value; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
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

    @Transient
    private Customer Customer;

    @Transient
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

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

    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer value) { this.Customer = value; }

    public Collection<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> value) { this.InvoiceLines = value; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;

@Entity
@Cacheable(false)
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

    @Transient
    private Invoice Invoice;

    @Transient
    private Track Track;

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

    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice value) { this.Invoice = value; }

    public Track getTrack() { return Track; }
    public void setTrack(Track value) { this.Track = value; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> value) { this.Tracks = value; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> value) { this.PlaylistTracks = value; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Cacheable(false)
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Transient
    private Playlist Playlist;

    @Transient
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int value) { this.PlaylistId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }

    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist value) { this.Playlist = value; }

    public Track getTrack() { return Track; }
    public void setTrack(Track value) { this.Track = value; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PlaylistId;

    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.PlaylistId = playlistId;
        this.TrackId = trackId;
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int value) { this.PlaylistId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PlaylistTrackId)) {
            return false;
        }
        PlaylistTrackId that = (PlaylistTrackId) other;
        return PlaylistId == that.PlaylistId && TrackId == that.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PlaylistId, TrackId);
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Cacheable;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Cacheable(false)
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

    @Transient
    private Album Album;

    @Transient
    private Genre Genre;

    @Transient
    private MediaType MediaType;

    @Transient
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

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

    public Album getAlbum() { return Album; }
    public void setAlbum(Album value) { this.Album = value; }

    public Genre getGenre() { return Genre; }
    public void setGenre(Genre value) { this.Genre = value; }

    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType value) { this.MediaType = value; }

    public Collection<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> value) { this.InvoiceLines = value; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> value) { this.PlaylistTracks = value; }
}
```

FILE: AlbumRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: AlbumRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```

FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: AlbumRepository_GetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: AlbumRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT ar FROM Artist ar";
        return em.createQuery(jpql, Artist.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: ArtistRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT ar FROM Artist ar
```

FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT ar FROM Artist ar WHERE ar.Id = :id";
        return em.createQuery(jpql, Artist.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: ArtistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT ar FROM Artist ar WHERE ar.Id = :id
```

FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: CustomerRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```

FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: CustomerRepository_GetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: EmployeeRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```

FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: EmployeeRepository_GetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: EmployeeRepository_GetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: GenreRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```

FILE: GenreRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        return em.createQuery(jpql, Genre.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: GenreRepository_GetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT il FROM InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceLineRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceLineRepository_GetById.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```

FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        return em.createQuery(jpql, MediaType.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: MediaTypeRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m
```

FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.Id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: MediaTypeRepository_GetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT pl FROM Playlist pl";
        return em.createQuery(jpql, Playlist.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT pl FROM Playlist pl
```

FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT pl FROM Playlist pl WHERE pl.Id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT pl FROM Playlist pl WHERE pl.Id = :id
```

FILE: PlaylistRepository_GetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack plt, Playlist pl WHERE pl.Id = plt.PlaylistId AND plt.TrackId = t.Id AND pl.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack plt, Playlist pl WHERE pl.Id = plt.PlaylistId AND plt.TrackId = t.Id AND pl.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pl FROM Playlist pl, PlaylistTrack plt WHERE pl.Id = plt.PlaylistId AND plt.TrackId = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT pl FROM Playlist pl, PlaylistTrack plt WHERE pl.Id = plt.PlaylistId AND plt.TrackId = :id
```

FILE: PlaylistTrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetAll {

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "SELECT plt FROM PlaylistTrack plt";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistTrackRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetByPlaylistId {

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id
```

FILE: PlaylistTrackRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id
```

FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```

FILE: TrackRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id
```

FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id
```

FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id
```

FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.AlbumId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.GenreId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setHint("eclipselink.refresh", "true");
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface, holding the email address of the user's account (a saved fact about the user). It was ignored, not used for the translation, and its value is not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID). Only the model name and ID were used, to fill the model field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from memory of EclipseLink 5.0 and Jakarta Persistence 3.2.",
    "Package: the entity classes of the input live in the namespace Chinook.Domain.Entities, so every Java file (entities, the id class and the query classes) is in package Chinook.Domain.Entities, as the instruction 'the namespace of the input where it has one' is read.",
    "Query names: GetAll, GetById, GetByTrackId and others occur in several repositories, and one package cannot hold two public classes of the same name. Each query file and its class are therefore named <Repository>_<Method> (for example AlbumRepository_GetAll.java with AlbumRepository_GetAll.jpql); the static method inside keeps the source name and spelling (GetAll, GetById, ...).",
    "Parameters: every source method has one parameter named id, so each Java method takes (EntityManager em, int id); AlbumRepository.GetById takes Integer id because the source declares int? id. The JPQL parameter is written :id everywhere, because JPQL parameter names are case-sensitive while the source mixes @id and @Id, which Dapper and T-SQL treat as the same. A null id returns no rows, as Id = NULL does in T-SQL.",
    "Entities use field access and keep the PascalCase property names of the input (Id, Title, ArtistId, ...), so JPQL paths are written a.Id, t.AlbumId and so on. Getters and setters are getId/setId and so on.",
    "Types: int NOT NULL is int, nullable int is Integer, NVARCHAR is String, NUMERIC(10,2) / decimal is java.math.BigDecimal, DATETIME / DateTime is java.time.LocalDateTime. The nullable, length, precision and scale attributes of @Column only document the given schema; nothing generates DDL.",
    "Navigation properties (Artist, Tracks, SupportRep, Invoices, ReportsToNavigation, Customers, InverseReportsToNavigation, Customer, InvoiceLines, Invoice, Track, Playlist, PlaylistTracks, Album, Genre, MediaType, Albums) are kept under their names but marked @Transient: Dapper never fills them and they have no column. Collections are java.util.Collection initialised with HashSet as in the source constructors. The IConvertModel interface and the Convert/ConvertAsync methods are left out because the ApiModel types are not part of the input.",
    "PlaylistTrack has the composite key (PlaylistId, TrackId) and is mapped with @IdClass(PlaylistTrackId.class). PlaylistTrackId is an extra file not present in the input; it is given the role JavaEntity because no other role fits, although it is not an entity and carries no @Entity.",
    "Ids have no @GeneratedValue because the tables declare plain INT NOT NULL keys without IDENTITY.",
    "The schema is written literally as schema = \"{{schema}}\" in every @Table and identifiers are not delimited; it is assumed the real schema name is a regular T-SQL identifier.",
    "Select * and the explicit column lists of the source cover all columns of the mapped table, so each query selects the whole entity (SELECT a FROM Album a). PlaylistRepository.GetByTrackId selects PL.Id and PL.Name, which are all columns of Playlist, so it returns Playlist entities.",
    "Joins: the INNER JOINs of the source are written as range-variable joins with the join conditions in the WHERE clause (FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND ...). This returns the same rows as the INNER JOIN, duplicates included; no DISTINCT is added. This form was chosen over JOIN ... ON between unrelated entities as the most reliable JPQL form for EclipseLink without mapped relationships.",
    "TrackRepository.GetByArtistId is translated as written: the source joins Album and filters on A.Id (the album key), not on Album.ArtistId, in spite of the method name. The filter is kept so that the same rows are returned.",
    "QueryFirstOrDefault methods (GetById in every repository, EmployeeRepository.GetReportsTo): the source SQL has no TOP and no ORDER BY, so the translated query returns every row the SQL statement returns and sets no maxResults; taking the first row (or null) is left to the caller. For GetReportsTo the row Dapper would pick is whichever the server returns first, which is unspecified. GetReportsTo and GetDirectReports therefore have the same JPQL.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and has no query, so no file is produced for it. InvoiceRepository.GetAll opens a second connection in the source; this has no effect on the rows and is not reproduced.",
    "No query has an ORDER BY, so row order is unspecified in the source and in the translation.",
    "To match Dapper, which reads the database on every call, every entity is marked @Cacheable(false) and every query sets the hint eclipselink.refresh=true, so results reflect the current rows and not a cached or already-managed state. This is an addition to the bare em.createQuery call asked for; neither changes which rows a query returns.",
    "All queries return entities, so every method returns TypedQuery<TEntity>; no projection (Query) and no native SQL is used, hence there is no SqlQuery file.",
    "No persistence.xml is produced; it is assumed the caller registers the eleven entity classes in its persistence unit and targets SQL Server."
  ]
}
```