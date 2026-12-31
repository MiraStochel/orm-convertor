FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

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

    @ManyToOne(optional = false)
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int value) { ArtistId = value; }

    public Artist getArtist() { return Artist; }
    public void setArtist(Artist value) { Artist = value; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> value) { Tracks = value; }
}
```
FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {
    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist")
    private Set<Album> Albums = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Set<Album> getAlbums() { return Albums; }
    public void setAlbums(Set<Album> value) { Albums = value; }
}
```
FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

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

    @ManyToOne
    @JoinColumn(name = "SupportRepId", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer")
    private Set<Invoice> Invoices = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getCompany() { return Company; }
    public void setCompany(String value) { Company = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { City = value; }

    public String getState() { return State; }
    public void setState(String value) { State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer value) { SupportRepId = value; }

    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee value) { SupportRep = value; }

    public Set<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Set<Invoice> value) { Invoices = value; }
}
```
FILE: Employee.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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

    @ManyToOne
    @JoinColumn(name = "ReportsTo", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep")
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation")
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer value) { ReportsTo = value; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime value) { BirthDate = value; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime value) { HireDate = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { City = value; }

    public String getState() { return State; }
    public void setState(String value) { State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee value) { ReportsToNavigation = value; }

    public Set<Customer> getCustomers() { return Customers; }
    public void setCustomers(Set<Customer> value) { Customers = value; }

    public Set<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> value) {
        InverseReportsToNavigation = value;
    }
}
```
FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {
    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> value) { Tracks = value; }
}
```
FILE: Invoice.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int value) { CustomerId = value; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime value) { InvoiceDate = value; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String value) { BillingAddress = value; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String value) { BillingCity = value; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String value) { BillingState = value; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String value) { BillingCountry = value; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String value) { BillingPostalCode = value; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal value) { Total = value; }

    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer value) { Customer = value; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> value) { InvoiceLines = value; }
}
```
FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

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

    @ManyToOne(optional = false)
    @JoinColumn(name = "InvoiceId", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track Track;

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int value) { InvoiceId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { TrackId = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { UnitPrice = value; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int value) { Quantity = value; }

    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice value) { Invoice = value; }

    public Track getTrack() { return Track; }
    public void setTrack(Track value) { Track = value; }
}
```
FILE: MediaType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {
    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> value) { Tracks = value; }
}
```
FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {
    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist")
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> value) { PlaylistTracks = value; }
}
```
FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.Key.class)
public class PlaylistTrack {
    public static class Key implements Serializable {
        private static final long serialVersionUID = 1L;

        public int PlaylistId;
        public int TrackId;

        public Key() {}

        public Key(int PlaylistId, int TrackId) {
            this.PlaylistId = PlaylistId;
            this.TrackId = TrackId;
        }

        public int getPlaylistId() { return PlaylistId; }
        public void setPlaylistId(int value) { PlaylistId = value; }

        public int getTrackId() { return TrackId; }
        public void setTrackId(int value) { TrackId = value; }

        @Override
        public boolean equals(Object other) {
            return other instanceof Key key
                && PlaylistId == key.PlaylistId
                && TrackId == key.TrackId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
    }

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int value) { PlaylistId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { TrackId = value; }

    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist value) { Playlist = value; }

    public Track getTrack() { return Track; }
    public void setTrack(Track value) { Track = value; }
}
```
FILE: Track.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;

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

    @ManyToOne
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(optional = false)
    @JoinColumn(name = "MediaTypeId", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track")
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer value) { AlbumId = value; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int value) { MediaTypeId = value; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer value) { GenreId = value; }

    public String getComposer() { return Composer; }
    public void setComposer(String value) { Composer = value; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int value) { Milliseconds = value; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer value) { Bytes = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { UnitPrice = value; }

    public Album getAlbum() { return Album; }
    public void setAlbum(Album value) { Album = value; }

    public Genre getGenre() { return Genre; }
    public void setGenre(Genre value) { Genre = value; }

    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType value) { MediaType = value; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> value) { InvoiceLines = value; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> value) { PlaylistTracks = value; }
}
```
FILE: AlbumRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetAll {
    public static TypedQuery<Album> GetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Album a", Album.class);
    }
}
```
FILE: AlbumRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```
FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        return em.createQuery("SELECT a FROM Album a WHERE a.Id = :id", Album.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: AlbumRepository_GetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```
FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        return em.createQuery("SELECT a FROM Album a WHERE a.ArtistId = :id", Album.class)
            .setParameter("id", id);
    }
}
```
FILE: AlbumRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```
FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Artist a", Artist.class);
    }
}
```
FILE: ArtistRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a
```
FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT a FROM Artist a WHERE a.Id = :id", Artist.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: ArtistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a WHERE a.Id = :id
```
FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        return em.createQuery("SELECT c FROM Customer c", Customer.class);
    }
}
```
FILE: CustomerRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```
FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT c FROM Customer c WHERE c.Id = :id", Customer.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: CustomerRepository_GetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```
FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        return em.createQuery("SELECT c FROM Customer c WHERE c.SupportRepId = :id", Customer.class)
            .setParameter("id", id);
    }
}
```
FILE: CustomerRepository_GetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```
FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        return em.createQuery("SELECT e FROM Employee e", Employee.class);
    }
}
```
FILE: EmployeeRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```
FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: EmployeeRepository_GetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```
FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```
FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class)
            .setParameter("id", id);
    }
}
```
FILE: EmployeeRepository_GetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```
FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        return em.createQuery("SELECT g FROM Genre g", Genre.class);
    }
}
```
FILE: GenreRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```
FILE: GenreRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT g FROM Genre g WHERE g.Id = :id", Genre.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: GenreRepository_GetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```
FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        return em.createQuery("SELECT il FROM InvoiceLine il", InvoiceLine.class);
    }
}
```
FILE: InvoiceLineRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il
```
FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.Id = :id", InvoiceLine.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: InvoiceLineRepository_GetById.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```
FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id", InvoiceLine.class)
            .setParameter("id", id);
    }
}
```
FILE: InvoiceLineRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```
FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.TrackId = :id", InvoiceLine.class)
            .setParameter("id", id);
    }
}
```
FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```
FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        return em.createQuery("SELECT i FROM Invoice i", Invoice.class);
    }
}
```
FILE: InvoiceRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```
FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE i.Id = :id", Invoice.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```
FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE i.CustomerId = :id", Invoice.class)
            .setParameter("id", id);
    }
}
```
FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```
FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery("SELECT m FROM MediaType m", MediaType.class);
    }
}
```
FILE: MediaTypeRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m
```
FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT m FROM MediaType m WHERE m.Id = :id", MediaType.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: MediaTypeRepository_GetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.Id = :id
```
FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        return em.createQuery("SELECT p FROM Playlist p", Playlist.class);
    }
}
```
FILE: PlaylistRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p
```
FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT p FROM Playlist p WHERE p.Id = :id", Playlist.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.Id = :id
```
FILE: PlaylistRepository_GetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetTrackByPlaylistId {
    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
            "SELECT t FROM Playlist p JOIN p.PlaylistTracks pt JOIN pt.Track t WHERE p.Id = :id",
            Track.class)
            .setParameter("id", id);
    }
}
```
FILE: PlaylistRepository_GetTrackByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Playlist p JOIN p.PlaylistTracks pt JOIN pt.Track t WHERE p.Id = :id
```
FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(
            "SELECT p FROM Playlist p JOIN p.PlaylistTracks pt WHERE pt.TrackId = :id",
            Playlist.class)
            .setParameter("id", id);
    }
}
```
FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p JOIN p.PlaylistTracks pt WHERE pt.TrackId = :id
```
FILE: PlaylistTrackRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetAll {
    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        return em.createQuery("SELECT pt FROM PlaylistTrack pt", PlaylistTrack.class);
    }
}
```
FILE: PlaylistTrackRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT pt FROM PlaylistTrack pt
```
FILE: PlaylistTrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetByPlaylistId {
    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
            "SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id",
            PlaylistTrack.class)
            .setParameter("id", id);
    }
}
```
FILE: PlaylistTrackRepository_GetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id
```
FILE: PlaylistTrackRepository_GetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetByTrackId {
    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(
            "SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id",
            PlaylistTrack.class)
            .setParameter("id", id);
    }
}
```
FILE: PlaylistTrackRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id
```
FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        return em.createQuery("SELECT t FROM Track t", Track.class);
    }
}
```
FILE: TrackRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```
FILE: TrackRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.Id = :id", Track.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```
FILE: TrackRepository_GetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```
FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
            "SELECT t FROM Track t JOIN t.InvoiceLines il WHERE il.InvoiceId = :id",
            Track.class)
            .setParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t JOIN t.InvoiceLines il WHERE il.InvoiceId = :id
```
FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
            "SELECT t FROM Track t JOIN t.PlaylistTracks pt WHERE pt.PlaylistId = :id",
            Track.class)
            .setParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t JOIN t.PlaylistTracks pt WHERE pt.PlaylistId = :id
```
FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id", Track.class)
            .setParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id
```
FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.AlbumId = :id", Track.class)
            .setParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.AlbumId = :id
```
FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.GenreId = :id", Track.class)
            .setParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.GenreId = :id
```
FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.MediaTypeId = :id", Track.class)
            .setParameter("id", id);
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
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, tool and skill descriptions, sandbox permissions, approved command prefixes, and workspace metadata for [redacted], including the shell, date and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "I used Shop as explicitly requested. I prefixed each query class and file with its repository name to make repeated method names unique in one package. The static methods retain the source names.",
    "I used the C# method and anonymous-object parameter name id for both @Id and @id. AlbumRepository.GetById accepts Integer so a null argument retains SQL equality semantics.",
    "The 11 entity files and 38 Java/JPQL query pairs cover the supplied mappings and executable queries. InvoiceRepository.GetByEmployeeId only throws NotImplementedException, so there is no query to translate. The commented SQL in PlaylistRepository is inactive.",
    "I treated the API model conversions, repository interfaces, connection management and asynchronous execution as outside the requested entity and query files. The caller supplies the EntityManager and executes each returned query.",
    "The scalar foreign-key fields own their columns. Navigation properties use read-only join columns to avoid duplicate writable mappings. EclipseLink may populate relationships that Dapper left unloaded.",
    "I used LocalDateTime for SQL Server DATETIME and BigDecimal for NUMERIC(10,2). PlaylistTrack.Key is a nested public ID class for the composite primary key.",
    "For QueryFirstOrDefault I applied setMaxResults(1). The caller can use getSingleResultOrNull() for the source's null-on-empty behavior. No source query specifies an order, so GetReportsTo may return any matching employee when several report to the same person.",
    "I preserved the SQL predicates as written. EmployeeRepository.GetReportsTo filters on ReportsTo, and TrackRepository.GetByArtistId filters on Album.Id. TrackRepository.GetByInvoiceId omits DISTINCT to preserve repeated tracks from separate invoice lines.",
    "All queries use JPQL, with the physical schema supplied by each entity's @Table annotation. I did not compile or execute the translation or verify it against EclipseLink or SQL Server."
  ]
}
```