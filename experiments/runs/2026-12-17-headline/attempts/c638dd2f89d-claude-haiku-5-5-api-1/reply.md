FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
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

    @ManyToOne
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }

    public Artist getArtist() { return Artist; }
    public void setArtist(Artist Artist) { this.Artist = Artist; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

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
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<Album> getAlbums() { return Albums; }
    public void setAlbums(Set<Album> Albums) { this.Albums = Albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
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

    @ManyToOne
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer")
    private Set<Invoice> Invoices = new HashSet<>();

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

    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee SupportRep) { this.SupportRep = SupportRep; }

    public Set<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Set<Invoice> Invoices) { this.Invoices = Invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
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

    @ManyToOne
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep")
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation")
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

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

    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee ReportsToNavigation) { this.ReportsToNavigation = ReportsToNavigation; }

    public Set<Customer> getCustomers() { return Customers; }
    public void setCustomers(Set<Customer> Customers) { this.Customers = Customers; }

    public Set<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> InverseReportsToNavigation) { this.InverseReportsToNavigation = InverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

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
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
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

    @ManyToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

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

    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer Customer) { this.Customer = Customer; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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

    @ManyToOne
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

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

    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice Invoice) { this.Invoice = Invoice; }

    public Track getTrack() { return Track; }
    public void setTrack(Track Track) { this.Track = Track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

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
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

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
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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

    @ManyToOne
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }

    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist Playlist) { this.Playlist = Playlist; }

    public Track getTrack() { return Track; }
    public void setTrack(Track Track) { this.Track = Track; }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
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

    @ManyToOne
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track")
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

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

    public Album getAlbum() { return Album; }
    public void setAlbum(Album Album) { this.Album = Album; }

    public Genre getGenre() { return Genre; }
    public void setGenre(Genre Genre) { this.Genre = Genre; }

    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType MediaType) { this.MediaType = MediaType; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    private static final String JPQL = "SELECT a FROM Album a";

    public static TypedQuery<Album> AlbumGetAll(EntityManager em) {
        return em.createQuery(JPQL, Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```
SELECT a FROM Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    private static final String JPQL = "SELECT a FROM Album a WHERE a.Id = :id";

    public static TypedQuery<Album> AlbumGetById(EntityManager em, Integer id) {
        return em.createQuery(JPQL, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    private static final String JPQL = "SELECT a FROM Album a WHERE a.ArtistId = :id";

    public static TypedQuery<Album> AlbumGetByArtistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    private static final String JPQL = "SELECT a FROM Artist a";

    public static TypedQuery<Artist> ArtistGetAll(EntityManager em) {
        return em.createQuery(JPQL, Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```
SELECT a FROM Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    private static final String JPQL = "SELECT a FROM Artist a WHERE a.Id = :id";

    public static TypedQuery<Artist> ArtistGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Artist.class).setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    private static final String JPQL = "SELECT c FROM Customer c";

    public static TypedQuery<Customer> CustomerGetAll(EntityManager em) {
        return em.createQuery(JPQL, Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```
SELECT c FROM Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    private static final String JPQL = "SELECT c FROM Customer c WHERE c.Id = :id";

    public static TypedQuery<Customer> CustomerGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    private static final String JPQL = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";

    public static TypedQuery<Customer> CustomerGetBySupportRepId(EntityManager em, int id) {
        return em.createQuery(JPQL, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    private static final String JPQL = "SELECT e FROM Employee e";

    public static TypedQuery<Employee> EmployeeGetAll(EntityManager em) {
        return em.createQuery(JPQL, Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    private static final String JPQL = "SELECT e FROM Employee e WHERE e.Id = :id";

    public static TypedQuery<Employee> EmployeeGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    private static final String JPQL = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";

    public static TypedQuery<Employee> EmployeeGetReportsTo(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    private static final String JPQL = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";

    public static TypedQuery<Employee> EmployeeGetDirectReports(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    private static final String JPQL = "SELECT g FROM Genre g";

    public static TypedQuery<Genre> GenreGetAll(EntityManager em) {
        return em.createQuery(JPQL, Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```
SELECT g FROM Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    private static final String JPQL = "SELECT g FROM Genre g WHERE g.Id = :id";

    public static TypedQuery<Genre> GenreGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Genre.class).setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    private static final String JPQL = "SELECT il FROM InvoiceLine il";

    public static TypedQuery<InvoiceLine> InvoiceLineGetAll(EntityManager em) {
        return em.createQuery(JPQL, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    private static final String JPQL = "SELECT il FROM InvoiceLine il WHERE il.Id = :id";

    public static TypedQuery<InvoiceLine> InvoiceLineGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    private static final String JPQL = "SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id";

    public static TypedQuery<InvoiceLine> InvoiceLineGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    private static final String JPQL = "SELECT il FROM InvoiceLine il WHERE il.TrackId = :id";

    public static TypedQuery<InvoiceLine> InvoiceLineGetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    private static final String JPQL = "SELECT i FROM Invoice i";

    public static TypedQuery<Invoice> InvoiceGetAll(EntityManager em) {
        return em.createQuery(JPQL, Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```
SELECT i FROM Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    private static final String JPQL = "SELECT i FROM Invoice i WHERE i.Id = :id";

    public static TypedQuery<Invoice> InvoiceGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    private static final String JPQL = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";

    public static TypedQuery<Invoice> InvoiceGetByCustomerId(EntityManager em, int id) {
        return em.createQuery(JPQL, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    private static final String JPQL = "SELECT m FROM MediaType m";

    public static TypedQuery<MediaType> MediaTypeGetAll(EntityManager em) {
        return em.createQuery(JPQL, MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```
SELECT m FROM MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    private static final String JPQL = "SELECT m FROM MediaType m WHERE m.Id = :id";

    public static TypedQuery<MediaType> MediaTypeGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, MediaType.class).setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    private static final String JPQL = "SELECT p FROM Playlist p";

    public static TypedQuery<Playlist> PlaylistGetAll(EntityManager em) {
        return em.createQuery(JPQL, Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```
SELECT p FROM Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    private static final String JPQL = "SELECT p FROM Playlist p WHERE p.Id = :id";

    public static TypedQuery<Playlist> PlaylistGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    private static final String JPQL = "SELECT t FROM Playlist p JOIN p.PlaylistTracks plt JOIN plt.Track t WHERE p.Id = :id";

    public static TypedQuery<Track> PlaylistGetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Playlist p JOIN p.PlaylistTracks plt JOIN plt.Track t WHERE p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    private static final String JPQL = "SELECT p FROM PlaylistTrack plt JOIN plt.Playlist p WHERE plt.TrackId = :id";

    public static TypedQuery<Playlist> PlaylistGetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```
SELECT p FROM PlaylistTrack plt JOIN plt.Playlist p WHERE plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {

    private static final String JPQL = "SELECT plt FROM PlaylistTrack plt";

    public static TypedQuery<PlaylistTrack> PlaylistTrackGetAll(EntityManager em) {
        return em.createQuery(JPQL, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {

    private static final String JPQL = "SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id";

    public static TypedQuery<PlaylistTrack> PlaylistTrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    private static final String JPQL = "SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id";

    public static TypedQuery<PlaylistTrack> PlaylistTrackGetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    private static final String JPQL = "SELECT t FROM Track t";

    public static TypedQuery<Track> TrackGetAll(EntityManager em) {
        return em.createQuery(JPQL, Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```
SELECT t FROM Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    private static final String JPQL = "SELECT t FROM Track t WHERE t.Id = :id";

    public static TypedQuery<Track> TrackGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    private static final String JPQL = "SELECT t FROM Track t JOIN t.InvoiceLines il WHERE il.InvoiceId = :id";

    public static TypedQuery<Track> TrackGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.InvoiceLines il WHERE il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    private static final String JPQL = "SELECT t FROM Track t JOIN t.PlaylistTracks plt WHERE plt.PlaylistId = :id";

    public static TypedQuery<Track> TrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.PlaylistTracks plt WHERE plt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    private static final String JPQL = "SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id";

    public static TypedQuery<Track> TrackGetByArtistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    private static final String JPQL = "SELECT t FROM Track t WHERE t.AlbumId = :id";

    public static TypedQuery<Track> TrackGetByAlbumId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    private static final String JPQL = "SELECT t FROM Track t WHERE t.GenreId = :id";

    public static TypedQuery<Track> TrackGetByGenreId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    private static final String JPQL = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";

    public static TypedQuery<Track> TrackGetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: all entity, IdClass and query files use package Chinook.Domain.Entities, the namespace of the input entities; the example name Shop was not used, and the repository namespace Chinook.DataDapper.Repositories was not kept as a package.",
    "Query naming: each Dapper method became one query class, file and method named <repository without 'Repository'><source method> (e.g. AlbumGetAll, TrackGetByAlbumId), because the source names GetAll, GetById and so on repeat across repositories and the JPQL file must be named after the method. This departs from keeping the source method names.",
    "Each query method is a static method returning TypedQuery<Entity>, built with em.createQuery(JPQL, Entity.class) and the parameter set by name 'id'; the JPQL text is also kept inline in the Java file and in the matching .jpql file. No query is native SQL, so no SqlQuery file exists.",
    "Dapper QueryFirstOrDefault has no direct TypedQuery equivalent: the translated query returns all matching rows, and the caller takes the first one (or uses setMaxResults(1)). The lookups are by primary key or by a non-unique key, so at most one row is expected for the primary key lookups.",
    "AlbumGetById takes Integer id, mirroring the nullable int? of the source; a null binds NULL and matches no row, as in the source SQL.",
    "TrackGetByArtistId keeps the source behaviour: it joins Album and filters on A.Id = @Id, so the argument is compared with the album Id, not with an artist Id. This is preserved as written in the source and is likely a defect in the source.",
    "Two source queries are translated in the corrected form given in their excerpt notes: CustomerGetBySupportRepId filters on SupportRepId, and PlaylistGetTrackByPlaylistId uses Playlist.Id. The commented-out SQL in PlaylistRepository.GetByTrackId is not translated.",
    "Column name spelling in the source (PLT.PlayListId in TrackRepository.GetByPlaylistId, IL.InvoiceID in TrackRepository.GetByInvoiceId, PLT.TrackID in PlaylistRepository.GetByTrackId) is mapped to the declared attribute names; this relies on the case-insensitive default collation of SQL Server, which the source relies on too.",
    "Joins are re-expressed as JPQL relationship joins (for example Track.InvoiceLines, Track.PlaylistTracks, Track.Album, Playlist.PlaylistTracks). They return the same rows; duplicates appear as in the Dapper join queries, since no DISTINCT is used in either.",
    "The source queries have no ORDER BY, and none is added, so row order is unspecified in both versions.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException in the source and has no SQL; no query was translated for it.",
    "Composite primary key of PlaylistTrack (PlaylistId, TrackId) is mapped with @IdClass(PlaylistTrackId.class); PlaylistTrackId is an additional helper class file (role JavaEntity) that the entity needs.",
    "Read-only relationship attributes (Album.Artist, Customer.SupportRep, Employee.ReportsToNavigation, Invoice.Customer, InvoiceLine.Invoice and .Track, Track.Album, .Genre, .MediaType, PlaylistTrack.Playlist and .Track) share their foreign key columns with the basic attributes and use insertable = false, updatable = false, so each column is written only through its basic attribute. No write operations are translated, as the source excludes them.",
    "Type mapping: NVARCHAR to String; INT NOT NULL to int; nullable INT to Integer; DATETIME to java.time.LocalDateTime; NUMERIC(10,2) to java.math.BigDecimal with precision 10 and scale 2. Nullability and lengths follow the script.",
    "Entity primary keys have no @GeneratedValue, since the tables are read-only in this translation and their keys come from the database.",
    "The IConvertModel implementations (Convert and ConvertAsync methods and their ApiModels usings) are not translated: they are DTO conversions that refer to types outside the input and are not data access.",
    "Dispose methods, connection creation and opening, and the transaction handling of the Dapper repositories are not translated; the EntityManager is supplied by the caller.",
    "Entity Java field names keep the C# property names (Id, Title, ArtistId, Album, and so on) with getters and setters named getX and setX, as the names of the input properties are to be kept.",
    "Relationship fetch types are the JPA defaults (ManyToOne eager, OneToMany lazy); the source's virtual navigation properties are mapped as relationships but no query in the source uses them, so no fetch joins are used.",
    "All tables are qualified with the schema placeholder {{schema}} in the @Table annotations; no SQL text is written in the translation except the JPQL."
  ]
}
```