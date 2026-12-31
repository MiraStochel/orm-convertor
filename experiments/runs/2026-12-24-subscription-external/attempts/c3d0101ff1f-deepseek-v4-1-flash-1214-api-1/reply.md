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
@Table(name = "\"Album\"", schema = "\"{{schema}}\"")
public class Album {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"Title\"", nullable = false, length = 160)
    private String Title;

    @Column(name = "\"ArtistId\"", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ArtistId\"", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int ArtistId) {
        this.ArtistId = ArtistId;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist Artist) {
        this.Artist = Artist;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> Tracks) {
        this.Tracks = Tracks;
    }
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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Artist\"", schema = "\"{{schema}}\"")
public class Artist {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"Name\"", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Set<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Set<Album> Albums) {
        this.Albums = Albums;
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
@Table(name = "\"Customer\"", schema = "\"{{schema}}\"")
public class Customer {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"FirstName\"", nullable = false, length = 40)
    private String FirstName;

    @Column(name = "\"LastName\"", nullable = false, length = 20)
    private String LastName;

    @Column(name = "\"Company\"", length = 80)
    private String Company;

    @Column(name = "\"Address\"", length = 70)
    private String Address;

    @Column(name = "\"City\"", length = 40)
    private String City;

    @Column(name = "\"State\"", length = 40)
    private String State;

    @Column(name = "\"Country\"", length = 40)
    private String Country;

    @Column(name = "\"PostalCode\"", length = 10)
    private String PostalCode;

    @Column(name = "\"Phone\"", length = 24)
    private String Phone;

    @Column(name = "\"Fax\"", length = 24)
    private String Fax;

    @Column(name = "\"Email\"", nullable = false, length = 60)
    private String Email;

    @Column(name = "\"SupportRepId\"")
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"SupportRepId\"", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String Company) {
        this.Company = Company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer SupportRepId) {
        this.SupportRepId = SupportRepId;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee SupportRep) {
        this.SupportRep = SupportRep;
    }

    public Set<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Set<Invoice> Invoices) {
        this.Invoices = Invoices;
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
@Table(name = "\"Employee\"", schema = "\"{{schema}}\"")
public class Employee {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"LastName\"", nullable = false, length = 20)
    private String LastName;

    @Column(name = "\"FirstName\"", nullable = false, length = 20)
    private String FirstName;

    @Column(name = "\"Title\"", length = 30)
    private String Title;

    @Column(name = "\"ReportsTo\"")
    private Integer ReportsTo;

    @Column(name = "\"BirthDate\"")
    private LocalDateTime BirthDate;

    @Column(name = "\"HireDate\"")
    private LocalDateTime HireDate;

    @Column(name = "\"Address\"", length = 70)
    private String Address;

    @Column(name = "\"City\"", length = 40)
    private String City;

    @Column(name = "\"State\"", length = 40)
    private String State;

    @Column(name = "\"Country\"", length = 40)
    private String Country;

    @Column(name = "\"PostalCode\"", length = 10)
    private String PostalCode;

    @Column(name = "\"Phone\"", length = 24)
    private String Phone;

    @Column(name = "\"Fax\"", length = 24)
    private String Fax;

    @Column(name = "\"Email\"", length = 60)
    private String Email;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ReportsTo\"", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer ReportsTo) {
        this.ReportsTo = ReportsTo;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime BirthDate) {
        this.BirthDate = BirthDate;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime HireDate) {
        this.HireDate = HireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee ReportsToNavigation) {
        this.ReportsToNavigation = ReportsToNavigation;
    }

    public Set<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Set<Customer> Customers) {
        this.Customers = Customers;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> InverseReportsToNavigation) {
        this.InverseReportsToNavigation = InverseReportsToNavigation;
    }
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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Genre\"", schema = "\"{{schema}}\"")
public class Genre {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"Name\"", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> Tracks) {
        this.Tracks = Tracks;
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
@Table(name = "\"Invoice\"", schema = "\"{{schema}}\"")
public class Invoice {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"CustomerId\"", nullable = false)
    private int CustomerId;

    @Column(name = "\"InvoiceDate\"", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "\"BillingAddress\"", length = 70)
    private String BillingAddress;

    @Column(name = "\"BillingCity\"", length = 40)
    private String BillingCity;

    @Column(name = "\"BillingState\"", length = 40)
    private String BillingState;

    @Column(name = "\"BillingCountry\"", length = 40)
    private String BillingCountry;

    @Column(name = "\"BillingPostalCode\"", length = 10)
    private String BillingPostalCode;

    @Column(name = "\"Total\"", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CustomerId\"", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime InvoiceDate) {
        this.InvoiceDate = InvoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String BillingAddress) {
        this.BillingAddress = BillingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String BillingCity) {
        this.BillingCity = BillingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String BillingState) {
        this.BillingState = BillingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String BillingCountry) {
        this.BillingCountry = BillingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String BillingPostalCode) {
        this.BillingPostalCode = BillingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer Customer) {
        this.Customer = Customer;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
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
@Table(name = "\"InvoiceLine\"", schema = "\"{{schema}}\"")
public class InvoiceLine {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"InvoiceId\"", nullable = false)
    private int InvoiceId;

    @Column(name = "\"TrackId\"", nullable = false)
    private int TrackId;

    @Column(name = "\"UnitPrice\"", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "\"Quantity\"", nullable = false)
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"InvoiceId\"", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"TrackId\"", insertable = false, updatable = false)
    private Track Track;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice Invoice) {
        this.Invoice = Invoice;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track Track) {
        this.Track = Track;
    }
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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"MediaType\"", schema = "\"{{schema}}\"")
public class MediaType {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"Name\"", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> Tracks) {
        this.Tracks = Tracks;
    }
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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Playlist\"", schema = "\"{{schema}}\"")
public class Playlist {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"Name\"", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@IdClass(PlaylistTrack.PlaylistTrackId.class)
@Table(name = "\"PlaylistTrack\"", schema = "\"{{schema}}\"")
public class PlaylistTrack {
    @Id
    @Column(name = "\"PlaylistId\"", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "\"TrackId\"", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PlaylistId\"", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"TrackId\"", insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int PlaylistId) {
        this.PlaylistId = PlaylistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist Playlist) {
        this.Playlist = Playlist;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track Track) {
        this.Track = Track;
    }

    public static class PlaylistTrackId implements Serializable {
        private static final long serialVersionUID = 1L;

        private int PlaylistId;
        private int TrackId;

        public PlaylistTrackId() {
        }

        public int getPlaylistId() {
            return PlaylistId;
        }

        public void setPlaylistId(int PlaylistId) {
            this.PlaylistId = PlaylistId;
        }

        public int getTrackId() {
            return TrackId;
        }

        public void setTrackId(int TrackId) {
            this.TrackId = TrackId;
        }

        @Override
        public boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof PlaylistTrackId other)) {
                return false;
            }
            return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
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
@Table(name = "\"Track\"", schema = "\"{{schema}}\"")
public class Track {
    @Id
    @Column(name = "\"Id\"", nullable = false)
    private int Id;

    @Column(name = "\"Name\"", nullable = false, length = 200)
    private String Name;

    @Column(name = "\"AlbumId\"")
    private Integer AlbumId;

    @Column(name = "\"MediaTypeId\"", nullable = false)
    private int MediaTypeId;

    @Column(name = "\"GenreId\"")
    private Integer GenreId;

    @Column(name = "\"Composer\"", length = 220)
    private String Composer;

    @Column(name = "\"Milliseconds\"", nullable = false)
    private int Milliseconds;

    @Column(name = "\"Bytes\"")
    private Integer Bytes;

    @Column(name = "\"UnitPrice\"", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"AlbumId\"", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"GenreId\"", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"MediaTypeId\"", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer AlbumId) {
        this.AlbumId = AlbumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int MediaTypeId) {
        this.MediaTypeId = MediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer GenreId) {
        this.GenreId = GenreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String Composer) {
        this.Composer = Composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int Milliseconds) {
        this.Milliseconds = Milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer Bytes) {
        this.Bytes = Bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album Album) {
        this.Album = Album;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre Genre) {
        this.Genre = Genre;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType MediaType) {
        this.MediaType = MediaType;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
    }
}
```

FILE: AlbumRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetAll {
    public static TypedQuery<Album> GetAll(EntityManager em) {
        return em.createQuery("select a from Album a", Album.class);
    }
}
```

FILE: AlbumRepository_GetAll.jpql | JpqlQuery
```text
select a from Album a
```

FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        return em.createQuery("select a from Album a where a.Id = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepository_GetById.jpql | JpqlQuery
```text
select a from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        return em.createQuery("select a from Album a where a.ArtistId = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.jpql | JpqlQuery
```text
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery("select a from Artist a", Artist.class);
    }
}
```

FILE: ArtistRepository_GetAll.jpql | JpqlQuery
```text
select a from Artist a
```

FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        return em.createQuery("select a from Artist a where a.Id = :id", Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: ArtistRepository_GetById.jpql | JpqlQuery
```text
select a from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        return em.createQuery("select c from Customer c", Customer.class);
    }
}
```

FILE: CustomerRepository_GetAll.jpql | JpqlQuery
```text
select c from Customer c
```

FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.Id = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepository_GetById.jpql | JpqlQuery
```text
select c from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.SupportRepId = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.jpql | JpqlQuery
```text
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        return em.createQuery("select e from Employee e", Employee.class);
    }
}
```

FILE: EmployeeRepository_GetAll.jpql | JpqlQuery
```text
select e from Employee e
```

FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.Id = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetById.jpql | JpqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.Id = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        return em.createQuery("select g from Genre g", Genre.class);
    }
}
```

FILE: GenreRepository_GetAll.jpql | JpqlQuery
```text
select g from Genre g
```

FILE: GenreRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        return em.createQuery("select g from Genre g where g.Id = :id", Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: GenreRepository_GetById.jpql | JpqlQuery
```text
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        return em.createQuery("select il from InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepository_GetAll.jpql | JpqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.Id = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetById.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.InvoiceId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.TrackId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        return em.createQuery("select i from Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceRepository_GetAll.jpql | JpqlQuery
```text
select i from Invoice i
```

FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.Id = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```text
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByEmployeeId {
    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        return em.createQuery(
                "select i from Invoice i where exists (select c from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)",
                Invoice.class);
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.jpql | JpqlQuery
```text
select i from Invoice i where exists (select c from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.CustomerId = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```text
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery("select m from MediaType m", MediaType.class);
    }
}
```

FILE: MediaTypeRepository_GetAll.jpql | JpqlQuery
```text
select m from MediaType m
```

FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        return em.createQuery("select m from MediaType m where m.Id = :id", MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeRepository_GetById.jpql | JpqlQuery
```text
select m from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        return em.createQuery("select p from Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistRepository_GetAll.jpql | JpqlQuery
```text
select p from Playlist p
```

FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        return em.createQuery("select p from Playlist p where p.Id = :id", Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select p from Playlist p where exists (select pt from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```text
select p from Playlist p where exists (select pt from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        return em.createQuery("select t from Track t", Track.class);
    }
}
```

FILE: TrackRepository_GetAll.jpql | JpqlQuery
```text
select t from Track t
```

FILE: TrackRepository_GetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.Id = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetById.jpql | JpqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.AlbumId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByAlbumId.jpql | JpqlQuery
```text
select t from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.GenreId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByGenreId.jpql | JpqlQuery
```text
select t from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.MediaTypeId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.jpql | JpqlQuery
```text
select t from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where exists (select pt from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```text
select t from Track t where exists (select pt from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where exists (select a from Album a where a.Id = t.AlbumId and a.ArtistId = 5)",
                Track.class);
    }
}
```

FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```text
select t from Track t where exists (select a from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where exists (select il from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```text
select t from Track t where exists (select il from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 series (exact model and version not exposed in this session)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each repository data-access method was translated into one JavaQuery class and one matching JPQL file; tracking, identity-resolution and disposal behavior were omitted because they do not change the returned rows and have no counterpart in the required output shape.",
    "Because GetAll, GetById and other source method names repeat across repositories, query classes and their .jpql files are prefixed with the repository name (for example AlbumRepository_GetAll), while each public static query method retains the source method name exactly.",
    "Album GetById retains the nullable source parameter as Integer; all other integer parameters use int. Unused source parameters in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId are retained.",
    "The hard-coded value 5 in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId is preserved exactly rather than replaced with the method parameter.",
    "Entity property names retain the PascalCase spelling from the input so JPQL property paths match the source expressions. Quoted table, schema, column and join-column identifiers are used to prevent default naming-strategy transformations of mixed-case or compound names.",
    "Foreign-key scalar properties and their navigation associations are both mapped; the association join columns are marked read-only to avoid duplicate writable mappings.",
    "PlaylistTrack uses @IdClass with a nested serializable identifier class because the table has a composite primary key.",
    "Convert, ConvertAsync, repository Dispose, DbContext configuration, OnModelCreating metadata that only describes indexes or constraints, and IConvertModel/API-model dependencies were not translated because they are not entities or row-returning queries and their referenced types are outside the required answer.",
    "No native SQL was needed; all translated queries use JPQL."
  ]
}
```