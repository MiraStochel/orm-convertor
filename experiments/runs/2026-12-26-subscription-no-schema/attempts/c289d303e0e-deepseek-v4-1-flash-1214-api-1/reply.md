FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Album() {
        Tracks = new HashSet<>();
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public Artist() {
        Albums = new HashSet<>();
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public Customer() {
        Invoices = new HashSet<>();
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.Temporal;
import jakarta.persistence.TemporalType;
import java.util.Date;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "BirthDate")
    private Date BirthDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "HireDate")
    private Date HireDate;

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

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
        Customers = new HashSet<>();
        InverseReportsToNavigation = new HashSet<>();
    }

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

    public Date getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(Date BirthDate) {
        this.BirthDate = BirthDate;
    }

    public Date getHireDate() {
        return HireDate;
    }

    public void setHireDate(Date HireDate) {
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Genre() {
        Tracks = new HashSet<>();
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.Temporal;
import jakarta.persistence.TemporalType;
import java.math.BigDecimal;
import java.util.Date;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "InvoiceDate", nullable = false)
    private Date InvoiceDate;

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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
        InvoiceLines = new HashSet<>();
    }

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

    public Date getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(Date InvoiceDate) {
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public InvoiceLine() {
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public MediaType() {
        Tracks = new HashSet<>();
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
        PlaylistTracks = new HashSet<>();
    }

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

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PK.class)
public class PlaylistTrack {
    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public PlaylistTrack() {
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

    public static class PK implements Serializable {
        private static final long serialVersionUID = 1L;

        public int PlaylistId;
        public int TrackId;

        public PK() {
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof PK)) {
                return false;
            }
            PK other = (PK) o;
            return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
        }

        @Override
        public int hashCode() {
            int result = 17;
            result = 31 * result + PlaylistId;
            result = 31 * result + TrackId;
            return result;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
        InvoiceLines = new HashSet<>();
        PlaylistTracks = new HashSet<>();
    }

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
        TypedQuery<Album> q = em.createQuery("SELECT a FROM Album a WHERE a.Id = :id", Album.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Album> q = em.createQuery("SELECT a FROM Album a WHERE a.ArtistId = :id", Album.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Artist> q = em.createQuery("SELECT a FROM Artist a WHERE a.Id = :id", Artist.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Customer> q = em.createQuery("SELECT c FROM Customer c WHERE c.Id = :id", Customer.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Customer> q = em.createQuery("SELECT c FROM Customer c WHERE c.SupportRepId = :id", Customer.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Employee> q = em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Employee> q = em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```
FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        TypedQuery<Employee> q = em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Genre> q = em.createQuery("SELECT g FROM Genre g WHERE g.Id = :id", Genre.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: GenreRepository_GetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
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
        TypedQuery<Invoice> q = em.createQuery("SELECT i FROM Invoice i WHERE i.Id = :id", Invoice.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```
FILE: InvoiceRepository_GetByEmployeeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByEmployeeId {
    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)", Invoice.class);
    }
}
```
FILE: InvoiceRepository_GetByEmployeeId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
```
FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        TypedQuery<Invoice> q = em.createQuery("SELECT i FROM Invoice i WHERE i.CustomerId = :id", Invoice.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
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
        TypedQuery<InvoiceLine> q = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.Id = :id", InvoiceLine.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<InvoiceLine> q = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id", InvoiceLine.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<InvoiceLine> q = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.TrackId = :id", InvoiceLine.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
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
        TypedQuery<MediaType> q = em.createQuery("SELECT m FROM MediaType m WHERE m.Id = :id", MediaType.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Playlist> q = em.createQuery("SELECT p FROM Playlist p WHERE p.Id = :id", Playlist.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.Id = :id
```
FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        TypedQuery<Playlist> q = em.createQuery("SELECT p FROM Playlist p WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = p.Id AND pt.TrackId = :id)", Playlist.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = p.Id AND pt.TrackId = :id)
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
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.Id = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: TrackRepository_GetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```
FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.AlbumId = :id", Track.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.GenreId = :id", Track.class);
        q.setParameter("id", id);
        return q;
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
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.MediaTypeId = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: TrackRepository_GetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```
FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = t.Id AND pt.PlaylistId = :id)", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = t.Id AND pt.PlaylistId = :id)
```
FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)", Track.class);
    }
}
```
FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
```
FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE EXISTS (SELECT il FROM InvoiceLine il WHERE il.TrackId = t.Id AND il.InvoiceId = :id)", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```
FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT il FROM InvoiceLine il WHERE il.TrackId = t.Id AND il.InvoiceId = :id)
```
REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All Java classes use package Shop, and the schema placeholder is emitted literally as {{schema}} in every @Table annotation.",
    "Repository methods are treated as the input queries. Because the same method names occur in multiple repositories, query classes and JPQL files are qualified with the repository name (for example, AlbumRepository_GetAll), while each Java method retains the original method name and parameter name.",
    "EF Core FindAsync calls are represented by JPQL primary-key equality queries; a null AlbumRepository.GetById key is bound as null and therefore returns no rows.",
    "The hard-coded SupportRepId value 5 in InvoiceRepository.GetByEmployeeId and ArtistId value 5 in TrackRepository.GetByArtistId are preserved exactly; the id parameters remain in the method signatures but are unused.",
    "Scalar foreign-key properties are mapped as basic columns, and the corresponding many-to-one associations use read-only join columns to avoid duplicate writable mappings.",
    "PlaylistTrack uses a nested public IdClass named PK for its composite primary key.",
    "Nullable C# int properties map to Integer, non-nullable int properties to int, decimal properties to BigDecimal, and DateTime properties to java.util.Date with TemporalType.TIMESTAMP.",
    "Domain conversion methods, repository infrastructure, and DbContext configuration are not separate Java outputs; their persistence-relevant configuration is represented by entity annotations and query files. No native SQL was needed."
  ]
}
```