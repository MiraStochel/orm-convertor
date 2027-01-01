FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.HashSet;
import java.util.Set;

public class Album {
    private int id;
    private String title;
    private int artistId;
    private Artist artist;
    private Set<Track> tracks;

    public Album() {
        tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }
    public Artist getArtist() { return artist; }
    public void setArtist(Artist artist) { this.artist = artist; }
    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import java.util.HashSet;
import java.util.Set;

public class Artist {
    private int id;
    private String name;
    private Set<Album> albums;

    public Artist() {
        albums = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Set<Album> getAlbums() { return albums; }
    public void setAlbums(Set<Album> albums) { this.albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import java.util.HashSet;
import java.util.Set;

public class Customer {
    private int id;
    private String firstName;
    private String lastName;
    private String company;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Integer supportRepId;
    private Employee supportRep;
    private Set<Invoice> invoices;

    public Customer() {
        invoices = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getCompany() { return company; }
    public void setCompany(String company) { this.company = company; }
    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }
    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }
    public String getState() { return state; }
    public void setState(String state) { this.state = state; }
    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }
    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public Integer getSupportRepId() { return supportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.supportRepId = supportRepId; }
    public Employee getSupportRep() { return supportRep; }
    public void setSupportRep(Employee supportRep) { this.supportRep = supportRep; }
    public Set<Invoice> getInvoices() { return invoices; }
    public void setInvoices(Set<Invoice> invoices) { this.invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

public class Employee {
    private int id;
    private String lastName;
    private String firstName;
    private String title;
    private Integer reportsTo;
    private LocalDateTime birthDate;
    private LocalDateTime hireDate;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Employee reportsToNavigation;
    private Set<Customer> customers;
    private Set<Employee> inverseReportsToNavigation;

    public Employee() {
        customers = new HashSet<>();
        inverseReportsToNavigation = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public Integer getReportsTo() { return reportsTo; }
    public void setReportsTo(Integer reportsTo) { this.reportsTo = reportsTo; }
    public LocalDateTime getBirthDate() { return birthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.birthDate = birthDate; }
    public LocalDateTime getHireDate() { return hireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.hireDate = hireDate; }
    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }
    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }
    public String getState() { return state; }
    public void setState(String state) { this.state = state; }
    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }
    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public Employee getReportsToNavigation() { return reportsToNavigation; }
    public void setReportsToNavigation(Employee reportsToNavigation) { this.reportsToNavigation = reportsToNavigation; }
    public Set<Customer> getCustomers() { return customers; }
    public void setCustomers(Set<Customer> customers) { this.customers = customers; }
    public Set<Employee> getInverseReportsToNavigation() { return inverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) { this.inverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import java.util.HashSet;
import java.util.Set;

public class Genre {
    private int id;
    private String name;
    private Set<Track> tracks;

    public Genre() {
        tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

public class Invoice {
    private int id;
    private int customerId;
    private LocalDateTime invoiceDate;
    private String billingAddress;
    private String billingCity;
    private String billingState;
    private String billingCountry;
    private String billingPostalCode;
    private BigDecimal total;
    private Customer customer;
    private Set<InvoiceLine> invoiceLines;

    public Invoice() {
        invoiceLines = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }
    public LocalDateTime getInvoiceDate() { return invoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.invoiceDate = invoiceDate; }
    public String getBillingAddress() { return billingAddress; }
    public void setBillingAddress(String billingAddress) { this.billingAddress = billingAddress; }
    public String getBillingCity() { return billingCity; }
    public void setBillingCity(String billingCity) { this.billingCity = billingCity; }
    public String getBillingState() { return billingState; }
    public void setBillingState(String billingState) { this.billingState = billingState; }
    public String getBillingCountry() { return billingCountry; }
    public void setBillingCountry(String billingCountry) { this.billingCountry = billingCountry; }
    public String getBillingPostalCode() { return billingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.billingPostalCode = billingPostalCode; }
    public BigDecimal getTotal() { return total; }
    public void setTotal(BigDecimal total) { this.total = total; }
    public Customer getCustomer() { return customer; }
    public void setCustomer(Customer customer) { this.customer = customer; }
    public Set<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class InvoiceLine {
    private int id;
    private int invoiceId;
    private int trackId;
    private BigDecimal unitPrice;
    private int quantity;
    private Invoice invoice;
    private Track track;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public int getInvoiceId() { return invoiceId; }
    public void setInvoiceId(int invoiceId) { this.invoiceId = invoiceId; }
    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }
    public Invoice getInvoice() { return invoice; }
    public void setInvoice(Invoice invoice) { this.invoice = invoice; }
    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import java.util.HashSet;
import java.util.Set;

public class MediaType {
    private int id;
    private String name;
    private Set<Track> tracks;

    public MediaType() {
        tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import java.util.HashSet;
import java.util.Set;

public class Playlist {
    private int id;
    private String name;
    private Set<PlaylistTrack> playlistTracks;

    public Playlist() {
        playlistTracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Set<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;
    private Playlist playlist;
    private Track track;

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }
    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
    public Playlist getPlaylist() { return playlist; }
    public void setPlaylist(Playlist playlist) { this.playlist = playlist; }
    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;

public class Track {
    private int id;
    private String name;
    private Integer albumId;
    private int mediaTypeId;
    private Integer genreId;
    private String composer;
    private int milliseconds;
    private Integer bytes;
    private BigDecimal unitPrice;
    private Album album;
    private Genre genre;
    private MediaType mediaType;
    private Set<InvoiceLine> invoiceLines;
    private Set<PlaylistTrack> playlistTracks;

    public Track() {
        invoiceLines = new HashSet<>();
        playlistTracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getAlbumId() { return albumId; }
    public void setAlbumId(Integer albumId) { this.albumId = albumId; }
    public int getMediaTypeId() { return mediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.mediaTypeId = mediaTypeId; }
    public Integer getGenreId() { return genreId; }
    public void setGenreId(Integer genreId) { this.genreId = genreId; }
    public String getComposer() { return composer; }
    public void setComposer(String composer) { this.composer = composer; }
    public int getMilliseconds() { return milliseconds; }
    public void setMilliseconds(int milliseconds) { this.milliseconds = milliseconds; }
    public Integer getBytes() { return bytes; }
    public void setBytes(Integer bytes) { this.bytes = bytes; }
    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
    public Album getAlbum() { return album; }
    public void setAlbum(Album album) { this.album = album; }
    public Genre getGenre() { return genre; }
    public void setGenre(Genre genre) { this.genre = genre; }
    public MediaType getMediaType() { return mediaType; }
    public void setMediaType(MediaType mediaType) { this.mediaType = mediaType; }
    public Set<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
    public Set<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: AlbumGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAll">
  <select id="GetAll" resultType="Shop.Album">
    SELECT * FROM [{{schema}}].[Album]
  </select>
</mapper>
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetById">
  <select id="GetById" resultType="Shop.Album">
    SELECT TOP (1) * FROM [{{schema}}].[Album] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistId">
  <select id="GetByArtistId" resultType="Shop.Album">
    SELECT * FROM [{{schema}}].[Album] WHERE ArtistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAll">
  <select id="GetAll" resultType="Shop.Artist">
    SELECT * FROM [{{schema}}].[Artist]
  </select>
</mapper>
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetById">
  <select id="GetById" resultType="Shop.Artist">
    SELECT TOP (1) * FROM [{{schema}}].[Artist] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAll">
  <select id="GetAll" resultType="Shop.Customer">
    SELECT * FROM [{{schema}}].[Customer]
  </select>
</mapper>
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetById">
  <select id="GetById" resultType="Shop.Customer">
    SELECT TOP (1) * FROM [{{schema}}].[Customer] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Shop.Customer">
    SELECT * FROM [{{schema}}].[Customer] WHERE SupportRepId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAll">
  <select id="GetAll" resultType="Shop.Employee">
    SELECT * FROM [{{schema}}].[Employee]
  </select>
</mapper>
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetById">
  <select id="GetById" resultType="Shop.Employee">
    SELECT TOP (1) * FROM [{{schema}}].[Employee] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsTo">
  <select id="GetReportsTo" resultType="Shop.Employee">
    SELECT TOP (1) * FROM [{{schema}}].[Employee] WHERE ReportsTo = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReports">
  <select id="GetDirectReports" resultType="Shop.Employee">
    SELECT * FROM [{{schema}}].[Employee] WHERE ReportsTo = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAll">
  <select id="GetAll" resultType="Shop.Genre">
    SELECT * FROM [{{schema}}].[Genre]
  </select>
</mapper>
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetById">
  <select id="GetById" resultType="Shop.Genre">
    SELECT TOP (1) * FROM [{{schema}}].[Genre] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAll">
  <select id="GetAll" resultType="Shop.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine]
  </select>
</mapper>
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetById">
  <select id="GetById" resultType="Shop.InvoiceLine">
    SELECT TOP (1) * FROM [{{schema}}].[InvoiceLine] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine] WHERE InvoiceId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine] WHERE TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAll">
  <select id="GetAll" resultType="Shop.Invoice">
    SELECT * FROM [{{schema}}].[Invoice]
  </select>
</mapper>
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetById">
  <select id="GetById" resultType="Shop.Invoice">
    SELECT TOP (1) * FROM [{{schema}}].[Invoice] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerId">
  <select id="GetByCustomerId" resultType="Shop.Invoice">
    SELECT * FROM [{{schema}}].[Invoice] WHERE CustomerId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAll">
  <select id="GetAll" resultType="Shop.MediaType">
    SELECT * FROM [{{schema}}].[MediaType]
  </select>
</mapper>
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetById">
  <select id="GetById" resultType="Shop.MediaType">
    SELECT TOP (1) * FROM [{{schema}}].[MediaType] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAll">
  <select id="GetAll" resultType="Shop.Playlist">
    SELECT * FROM [{{schema}}].[Playlist]
  </select>
</mapper>
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetById">
  <select id="GetById" resultType="Shop.Playlist">
    SELECT TOP (1) * FROM [{{schema}}].[Playlist] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetTrackByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetTrackByPlaylistId">
  <select id="GetTrackByPlaylistId" resultType="Shop.Track">
    SELECT Track.* FROM [{{schema}}].[Playlist] INNER JOIN [{{schema}}].[PlaylistTrack] ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN [{{schema}}].[Track] ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.Playlist">
    SELECT PL.Id, PL.Name FROM [{{schema}}].[Playlist] AS PL INNER JOIN [{{schema}}].[PlaylistTrack] AS PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetAll">
  <select id="GetAll" resultType="Shop.PlaylistTrack">
    SELECT * FROM [{{schema}}].[PlaylistTrack]
  </select>
</mapper>
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistTrackGetAll {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Shop.PlaylistTrack">
    SELECT * FROM [{{schema}}].[PlaylistTrack] WHERE PlaylistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
    SELECT * FROM [{{schema}}].[PlaylistTrack] WHERE TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAll">
  <select id="GetAll" resultType="Shop.Track">
    SELECT * FROM [{{schema}}].[Track]
  </select>
</mapper>
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackGetAll {
    List<Track> GetAll();
}
```

FILE: TrackGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetById">
  <select id="GetById" resultType="Shop.Track">
    SELECT TOP (1) * FROM [{{schema}}].[Track] WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM [{{schema}}].[Track] AS T INNER JOIN [{{schema}}].[InvoiceLine] AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM [{{schema}}].[Track] AS T INNER JOIN [{{schema}}].[PlaylistTrack] AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlaylistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistId">
  <select id="GetByArtistId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM [{{schema}}].[Track] AS T INNER JOIN [{{schema}}].[Album] AS A ON T.AlbumId = A.Id WHERE A.Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumId">
  <select id="GetByAlbumId" resultType="Shop.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE AlbumId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreId">
  <select id="GetByGenreId" resultType="Shop.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE GenreId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Shop.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE MediaTypeId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input query became one mapper document and one mapper interface, named <Entity><Method> (for example AlbumGetAll); the namespace is Shop.<that name>; the method names and the parameter name id are kept from the source.",
    "Every method returns List<TRow> as the answer format requires. Queries that the source runs with QueryFirstOrDefault use SELECT TOP (1) so that they return at most one row, as the source did; for the primary-key lookups this changes nothing. EmployeeGetReportsTo is the case where it matters: ReportsTo is not unique, and the source returns the first row only.",
    "Every table reference is written as [{{schema}}].[Table], because the default schema dbo does not hold the tables. Column names are written as in the source; SQL Server's CI collation makes the source's mixed-case references (InvoiceID, PlayListId, TRackID) resolve to the same columns.",
    "Integer parameters carry jdbcType=INTEGER, so that a null value from a nullable int (Album GetById) is bound as an INTEGER null and not through jdbcTypeForNull OTHER.",
    "Every domain class has the source's scalar properties, its navigation properties (Artist, Customer, Track, and so on) and its collections as fields with getters and setters. The navigation properties and collections are not mapped by any query, and collections are initialised to HashSet as the source constructors do.",
    "Field names are lower camel case, the Java bean form of the C# property names (Id becomes field id with getId and setId), so that MyBatis's property lookup is unambiguous. Otherwise the property names of the source are kept.",
    "Convert and ConvertAsync and the IConvertModel interface are not data access and were not translated; the ApiModel types were not provided.",
    "Nullable C# int types map to Integer, C# string maps to String, DateTime maps to java.time.LocalDateTime (no time zone conversion, which suits the UTC environment), and decimal maps to java.math.BigDecimal, which keeps the scale of NUMERIC(10,2).",
    "Queries with a projection (PlaylistGetByTrackId selects only Id and Name of Playlist; the Track queries name all nine columns of Track) use the domain class as resultType, as Dapper did with the domain type. No resultType=\"map\" was needed.",
    "PlaylistGetTrackByPlaylistId keeps the source's SELECT Track.* form; the table Track is referenced as [{{schema}}].[Track], so the qualifier Track resolves.",
    "TrackGetByArtistId joins Album on T.AlbumId = A.Id and filters on A.Id = @Id, as the source does. The source's filter therefore selects the tracks of the album whose Id equals the parameter, not the tracks of an artist. This was translated as written and is noted here as a probable defect of the source.",
    "EmployeeGetDirectReports and InvoiceGetByCustomerId and the other list queries are plain SELECTs with no ORDER BY, as in the source; the row order is whatever SQL Server returns, as with Dapper.",
    "InvoiceRepository.GetAll ran its query on a second connection, leaving the opened connection unused; the translation runs one query, which returns the same rows.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and runs no query, so it has no mapper.",
    "The SQL comment in PlaylistRepository.GetByTrackId was not carried over; the unused imports of the source were not carried over either.",
    "The XML mapper documents use the public identifier of the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar, so no network access is needed for validation.",
    "The reply contains no configuration, no connection string and no table creation, as the answer form requires."
  ]
}
```