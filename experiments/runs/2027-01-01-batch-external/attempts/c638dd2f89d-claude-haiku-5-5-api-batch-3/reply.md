FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }
    public Artist getArtist() { return Artist; }
    public void setArtist(Artist Artist) { this.Artist = Artist; }
    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Collection<Album> Albums = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Collection<Album> getAlbums() { return Albums; }
    public void setAlbums(Collection<Album> Albums) { this.Albums = Albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "Company")
    private String Company;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email", nullable = false)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Collection<Invoice> Invoices = new HashSet<>();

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
    public Collection<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Collection<Invoice> Invoices) { this.Invoices = Invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "Title")
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email")
    private String Email;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Collection<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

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
    public Collection<Customer> getCustomers() { return Customers; }
    public void setCustomers(Collection<Customer> Customers) { this.Customers = Customers; }
    public Collection<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Collection<Employee> InverseReportsToNavigation) { this.InverseReportsToNavigation = InverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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

    @Column(name = "BillingAddress")
    private String BillingAddress;

    @Column(name = "BillingCity")
    private String BillingCity;

    @Column(name = "BillingState")
    private String BillingState;

    @Column(name = "BillingCountry")
    private String BillingCountry;

    @Column(name = "BillingPostalCode")
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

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
    public Collection<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Collection<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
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

FILE: Track.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer")
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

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
    public Collection<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
    public Collection<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {
    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Album e";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```
SELECT e FROM Album e
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT e FROM Album e WHERE e.Id = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```
SELECT e FROM Album e WHERE e.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT e FROM Album e WHERE e.ArtistId = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```
SELECT e FROM Album e WHERE e.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Artist e";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```
SELECT e FROM Artist e
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Artist e WHERE e.Id = :id";
        return em.createQuery(jpql, Artist.class).setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```
SELECT e FROM Artist e WHERE e.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Customer e";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```
SELECT e FROM Customer e
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Customer e WHERE e.Id = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```
SELECT e FROM Customer e WHERE e.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT e FROM Customer e WHERE e.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```
SELECT e FROM Customer e WHERE e.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id).setMaxResults(1);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Genre e";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```
SELECT e FROM Genre e
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Genre e WHERE e.Id = :id";
        return em.createQuery(jpql, Genre.class).setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```
SELECT e FROM Genre e WHERE e.Id = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM InvoiceLine e";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```
SELECT e FROM InvoiceLine e
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM InvoiceLine e WHERE e.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```
SELECT e FROM InvoiceLine e WHERE e.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT e FROM InvoiceLine e WHERE e.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```
SELECT e FROM InvoiceLine e WHERE e.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT e FROM InvoiceLine e WHERE e.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```
SELECT e FROM InvoiceLine e WHERE e.TrackId = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Invoice e";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```
SELECT e FROM Invoice e
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Invoice e WHERE e.Id = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```
SELECT e FROM Invoice e WHERE e.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT e FROM Invoice e WHERE e.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```
SELECT e FROM Invoice e WHERE e.CustomerId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM MediaType e";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```
SELECT e FROM MediaType e
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM MediaType e WHERE e.Id = :id";
        return em.createQuery(jpql, MediaType.class).setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```
SELECT e FROM MediaType e WHERE e.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Playlist e";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```
SELECT e FROM Playlist e
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Playlist e WHERE e.Id = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```
SELECT e FROM Playlist e WHERE e.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {
    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT p FROM PlaylistTrack pt JOIN pt.Playlist p WHERE pt.TrackId = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```
SELECT p FROM PlaylistTrack pt JOIN pt.Playlist p WHERE pt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {
    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM PlaylistTrack e";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```
SELECT e FROM PlaylistTrack e
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT e FROM PlaylistTrack e WHERE e.PlaylistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT e FROM PlaylistTrack e WHERE e.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {
    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT e FROM PlaylistTrack e WHERE e.TrackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```
SELECT e FROM PlaylistTrack e WHERE e.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Track e";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```
SELECT e FROM Track e
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Track e WHERE e.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```
SELECT e FROM Track e WHERE e.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM InvoiceLine il JOIN il.Track t WHERE il.InvoiceId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```
SELECT t FROM InvoiceLine il JOIN il.Track t WHERE il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT e FROM Track e WHERE e.AlbumId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```
SELECT e FROM Track e WHERE e.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT e FROM Track e WHERE e.GenreId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```
SELECT e FROM Track e WHERE e.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT e FROM Track e WHERE e.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```
SELECT e FROM Track e WHERE e.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop for all classes, as in the example of the rules; the input namespaces Chinook.Domain.Entities and Chinook.DataDapper.Repositories were not used as package names.",
    "Only data access is translated. The Convert and ConvertAsync methods, IConvertModel and the ApiModel types are not carried over, because those types are not part of the input and do not belong to the mapping.",
    "Property and field names, method names and parameter names keep the input spelling in PascalCase (for example Id, ArtistId, GetById, id). Getters and setters are named getX and setX.",
    "Query classes and files are named RepositoryMethod (for example AlbumGetAll) so that every file name is unique. The method inside each class keeps the input method name. The JPQL files are named after the class, not after the method, for the same reason.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and has no query; no query file is produced for it.",
    "The input has no native SQL that needs a table-level feature; all 38 queries are translated to JPQL, so no SqlQuery file is produced.",
    "Each Dapper query maps to one JPQL query with the same rows: Select * maps to SELECT e, the Dapper joins map to JPQL joins, and inner-join duplicates (TrackGetByInvoiceId) are kept as in Dapper.",
    "TrackGetByArtistId keeps the input filter, which compares the album id (A.Id) with the parameter, although the name suggests an artist id.",
    "EmployeeGetReportsTo uses setMaxResults(1) to mirror QueryFirstOrDefault, which returns the first row of possibly several. Its caller should use getResultList, not getSingleResult. The other first-or-default queries are primary key lookups and need no limit.",
    "The AlbumGetById parameter is Integer, as the input int? id. A null value is bound as NULL and compares as unknown, so no row is returned, as in the Dapper query.",
    "Navigation properties are mapped with insertable and updatable set to false, because the foreign key columns are also mapped as basic attributes. Relationships are LAZY, but with weaving disabled EclipseLink may load ManyToOne navigations eagerly; this changes no returned row.",
    "PlaylistTrack uses @IdClass with the basic attributes PlaylistId and TrackId; PlaylistTrackId is a separate JavaEntity file. Its fields match the id attributes of PlaylistTrack.",
    "DATETIME columns map to java.time.LocalDateTime, NUMERIC(10,2) columns to java.math.BigDecimal with precision 10 and scale 2, NVARCHAR columns to String, and INT columns to int or Integer where the column is nullable.",
    "Result order is not defined in the input (no ORDER BY) and none is added in the translation.",
    "The {{schema}} placeholder is written only in the @Table annotations; the JPQL texts use entity names and attribute names, so they need no schema.",
    "The Dapper connection-per-call pattern is replaced by the EntityManager parameter supplied by the caller; the translation starts and ends no transaction and holds no connection."
  ]
}
```