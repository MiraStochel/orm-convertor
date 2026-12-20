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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album")
    private Set<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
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

    public Artist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Set<Album> value) {
        this.Albums = value;
    }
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer")
    private Set<Invoice> Invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public Set<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Set<Invoice> value) {
        this.Invoices = value;
    }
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep")
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation")
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public Set<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Set<Customer> value) {
        this.Customers = value;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> value) {
        this.InverseReportsToNavigation = value;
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

    public Genre() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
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

    public InvoiceLine() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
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

    public MediaType() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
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

    public Playlist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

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

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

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

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track")
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetAll {
    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT a FROM Album a
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```sql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```sql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT a FROM Artist a
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.Id = :id";
        TypedQuery<Artist> query = em.createQuery(jpql, Artist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```sql
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT c FROM Customer c
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```sql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```sql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT e FROM Employee e
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```sql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id ORDER BY e.Id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```sql
SELECT e FROM Employee e WHERE e.ReportsTo = :id ORDER BY e.Id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```sql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT g FROM Genre g
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        TypedQuery<Genre> query = em.createQuery(jpql, Genre.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```sql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT il FROM InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.Id = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```sql
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```sql
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.TrackId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```sql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT i FROM Invoice i
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```sql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```sql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT m FROM MediaType m
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.Id = :id";
        TypedQuery<MediaType> query = em.createQuery(jpql, MediaType.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```sql
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT p FROM Playlist p
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.Id = :id";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```sql
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetTrackByPlaylistId {
    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Playlist p, PlaylistTrack pt, Track t WHERE p.Id = pt.PlaylistId AND pt.TrackId = t.Id AND p.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```sql
SELECT t FROM Playlist p, PlaylistTrack pt, Track t WHERE p.Id = pt.PlaylistId AND pt.TrackId = t.Id AND p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p, PlaylistTrack pt WHERE p.Id = pt.PlaylistId AND pt.TrackId = :id";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```sql
SELECT p FROM Playlist p, PlaylistTrack pt WHERE p.Id = pt.PlaylistId AND pt.TrackId = :id
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetAll {
    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "SELECT pt FROM PlaylistTrack pt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT pt FROM PlaylistTrack pt
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id";
        TypedQuery<PlaylistTrack> query = em.createQuery(jpql, PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```sql
SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByTrackId {
    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id";
        TypedQuery<PlaylistTrack> query = em.createQuery(jpql, PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.jpql | JpqlQuery
```sql
SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepositoryGetAll.jpql | JpqlQuery
```sql
SELECT t FROM Track t
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```sql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```sql
SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack pt WHERE t.Id = pt.TrackId AND pt.PlaylistId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```sql
SELECT t FROM Track t, PlaylistTrack pt WHERE t.Id = pt.TrackId AND pt.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```sql
SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.AlbumId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```sql
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.GenreId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```sql
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```sql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface's system context supplied the user's account email address (userEmail). It was ignored and is not repeated here.",
    "The interface's system context supplied environment details: working directory, platform, shell, OS version, current date and a model name/ID. These were ignored apart from the model name, which is used for the 'model' field of this report."
  ],
  "assumptions": [
    "All classes are placed in package Shop, as the query-file description states explicitly, rather than in the C# namespaces Chinook.Domain.Entities / Chinook.DataDapper.Repositories.",
    "Several repositories share query method names (GetAll, GetById, GetByTrackId, ...). Each query class and its .jpql file is therefore named <Repository><Method>, e.g. AlbumRepositoryGetAll, while the static method keeps the source name, e.g. GetAll. Each method's parameter keeps the source name id.",
    "Property names keep the input's PascalCase spelling: Java fields Id, Title, ArtistId, ... with field access, so JPQL refers to a.Id, t.AlbumId and so on. Getters and setters follow the JavaBean pattern (getId/setId).",
    "Column types: NOT NULL INT maps to int, nullable INT to Integer, NVARCHAR to String, DATETIME to java.time.LocalDateTime, and NUMERIC(10,2) to java.math.BigDecimal.",
    "Every table and column is mapped explicitly with schema {{schema}} and its exact column name.",
    "Navigation properties are mapped as relationships. ManyToOne uses FetchType.LAZY and a JoinColumn with insertable=false, updatable=false on the same column as the scalar FK property, which keeps the writable owner of the column. OneToMany collections use mappedBy and are Set initialised to HashSet, mirroring the C# HashSet. Without weaving, EclipseLink loads the ManyToOne references eagerly; this adds selects but does not change the rows a query returns.",
    "PlaylistTrack has a composite key. It is mapped with @IdClass(PlaylistTrackId.class), using an extra public Serializable key class PlaylistTrackId with fields PlaylistId and TrackId.",
    "All Dapper queries select full rows of one table: SELECT *, Track.*, or the full column list of Track or Playlist. They are therefore translated to JPQL entity queries returning TypedQuery<Entity>; no native SQL was needed.",
    "INNER JOINs on scalar key columns are written as JPQL theta joins (FROM A a, B b WHERE a.x = b.y). Like the SQL, these keep duplicate rows, e.g. a track that appears on several lines of one invoice in TrackRepositoryGetByInvoiceId.",
    "TrackRepository.GetByArtistId is translated literally: it filters on Album.Id = :id through the join, exactly as the source SQL does, even though the method name suggests an artist filter.",
    "AlbumRepository.GetById takes int? in the source, so its parameter is Integer. If null is passed, no row matches, as in the source, because Id is a NOT NULL primary key.",
    "The QueryFirstOrDefault methods on the primary key (all GetById) can return at most one row, so they are left as plain queries; the caller takes the single row or none.",
    "EmployeeRepository.GetReportsTo uses QueryFirstOrDefault on the non-unique column ReportsTo. It is translated with setMaxResults(1) to return only the first row. It also adds ORDER BY e.Id, which makes the first row deterministic (the lowest Id, which matches a clustered-index scan) and gives SQL Server's OFFSET/FETCH paging the ORDER BY it requires.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and runs no query, so no query file is produced for it.",
    "The write methods and the Convert/ConvertAsync API-model mappers are left out: they are outside the read-only data access and reference types (ApiModels, IConvertModel) that the input does not define.",
    "The JpqlQuery files are fenced with the sql language tag only for display; their content is the bare JPQL text."
  ]
}
```