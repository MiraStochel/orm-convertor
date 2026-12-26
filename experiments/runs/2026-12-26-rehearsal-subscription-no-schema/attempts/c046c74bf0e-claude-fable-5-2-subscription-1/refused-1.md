FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int id;
    private String title;
    private int artistId;
    private Artist artist;
    private Collection<Track> tracks;

    public Album() {
        this.tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }

    public Artist getArtist() { return artist; }
    public void setArtist(Artist artist) { this.artist = artist; }

    public Collection<Track> getTracks() { return tracks; }
    public void setTracks(Collection<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int id;
    private String name;
    private Collection<Album> albums;

    public Artist() {
        this.albums = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Collection<Album> getAlbums() { return albums; }
    public void setAlbums(Collection<Album> albums) { this.albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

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
    private Collection<Invoice> invoices;

    public Customer() {
        this.invoices = new HashSet<>();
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

    public Collection<Invoice> getInvoices() { return invoices; }
    public void setInvoices(Collection<Invoice> invoices) { this.invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<Customer> customers;
    private Collection<Employee> inverseReportsToNavigation;

    public Employee() {
        this.customers = new HashSet<>();
        this.inverseReportsToNavigation = new HashSet<>();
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

    public Collection<Customer> getCustomers() { return customers; }
    public void setCustomers(Collection<Customer> customers) { this.customers = customers; }

    public Collection<Employee> getInverseReportsToNavigation() { return inverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Collection<Employee> inverseReportsToNavigation) { this.inverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int id;
    private String name;
    private Collection<Track> tracks;

    public Genre() {
        this.tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Collection<Track> getTracks() { return tracks; }
    public void setTracks(Collection<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<InvoiceLine> invoiceLines;

    public Invoice() {
        this.invoiceLines = new HashSet<>();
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

    public Collection<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {
    private int id;
    private int invoiceId;
    private int trackId;
    private BigDecimal unitPrice;
    private int quantity;
    private Invoice invoice;
    private Track track;

    public InvoiceLine() {
    }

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
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int id;
    private String name;
    private Collection<Track> tracks;

    public MediaType() {
        this.tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Collection<Track> getTracks() { return tracks; }
    public void setTracks(Collection<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int id;
    private String name;
    private Collection<PlaylistTrack> playlistTracks;

    public Playlist() {
        this.playlistTracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;
    private Playlist playlist;
    private Track track;

    public PlaylistTrack() {
    }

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
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<InvoiceLine> invoiceLines;
    private Collection<PlaylistTrack> playlistTracks;

    public Track() {
        this.invoiceLines = new HashSet<>();
        this.playlistTracks = new HashSet<>();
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

    public Collection<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: AlbumRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
    SELECT [a].[Id], [a].[ArtistId], [a].[Title]
    FROM [{{schema}}].[Album] AS [a]
  </select>
</mapper>
```

FILE: AlbumRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface AlbumRepository_GetAll {
    List<Album> GetAll();
}
```

FILE: AlbumRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Album">
    SELECT TOP(1) [a].[Id], [a].[ArtistId], [a].[Title]
    FROM [{{schema}}].[Album] AS [a]
    WHERE [a].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepository_GetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumRepository_GetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepository_GetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
    SELECT [a].[Id], [a].[ArtistId], [a].[Title]
    FROM [{{schema}}].[Album] AS [a]
    WHERE [a].[ArtistId] = #{id}
  </select>
</mapper>
```

FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepository_GetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
    SELECT [a].[Id], [a].[Name]
    FROM [{{schema}}].[Artist] AS [a]
  </select>
</mapper>
```

FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface ArtistRepository_GetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
    SELECT TOP(1) [a].[Id], [a].[Name]
    FROM [{{schema}}].[Artist] AS [a]
    WHERE [a].[Id] = #{id}
  </select>
</mapper>
```

FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepository_GetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
    SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM [{{schema}}].[Customer] AS [c]
  </select>
</mapper>
```

FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface CustomerRepository_GetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
    SELECT TOP(1) [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM [{{schema}}].[Customer] AS [c]
    WHERE [c].[Id] = #{id}
  </select>
</mapper>
```

FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepository_GetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerRepository_GetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepository_GetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
    SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM [{{schema}}].[Customer] AS [c]
    WHERE [c].[SupportRepId] = #{id}
  </select>
</mapper>
```

FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepository_GetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
    SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
  </select>
</mapper>
```

FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface EmployeeRepository_GetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
    SELECT TOP(1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
    WHERE [e].[Id] = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepository_GetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeRepository_GetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepository_GetReportsTo">
  <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
    SELECT TOP(1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
    WHERE [e].[Id] = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepository_GetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeRepository_GetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepository_GetDirectReports">
  <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
    SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
    WHERE [e].[ReportsTo] = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepository_GetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
    SELECT [g].[Id], [g].[Name]
    FROM [{{schema}}].[Genre] AS [g]
  </select>
</mapper>
```

FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GenreRepository_GetAll {
    List<Genre> GetAll();
}
```

FILE: GenreRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
    SELECT TOP(1) [g].[Id], [g].[Name]
    FROM [{{schema}}].[Genre] AS [g]
    WHERE [g].[Id] = #{id}
  </select>
</mapper>
```

FILE: GenreRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepository_GetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
  </select>
</mapper>
```

FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceLineRepository_GetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT TOP(1) [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
    WHERE [i].[Id] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepository_GetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepository_GetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
    WHERE [i].[InvoiceId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepository_GetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineRepository_GetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepository_GetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
    WHERE [i].[TrackId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepository_GetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
  </select>
</mapper>
```

FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceRepository_GetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
    SELECT TOP(1) [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
    WHERE [i].[Id] = #{id}
  </select>
</mapper>
```

FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepository_GetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepository_GetByEmployeeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepository_GetByEmployeeId">
  <select id="GetByEmployeeId" resultType="Chinook.Domain.Entities.Invoice">
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[Customer] AS [c]
        WHERE [c].[Id] = [i].[CustomerId] AND [c].[SupportRepId] = 5)
  </select>
</mapper>
```

FILE: InvoiceRepository_GetByEmployeeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepository_GetByEmployeeId {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceRepository_GetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepository_GetByCustomerId">
  <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
    WHERE [i].[CustomerId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepository_GetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
    SELECT [m].[Id], [m].[Name]
    FROM [{{schema}}].[MediaType] AS [m]
  </select>
</mapper>
```

FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface MediaTypeRepository_GetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
    SELECT TOP(1) [m].[Id], [m].[Name]
    FROM [{{schema}}].[MediaType] AS [m]
    WHERE [m].[Id] = #{id}
  </select>
</mapper>
```

FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepository_GetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
    SELECT [p].[Id], [p].[Name]
    FROM [{{schema}}].[Playlist] AS [p]
  </select>
</mapper>
```

FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistRepository_GetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
    SELECT TOP(1) [p].[Id], [p].[Name]
    FROM [{{schema}}].[Playlist] AS [p]
    WHERE [p].[Id] = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepository_GetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepository_GetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepository_GetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
    SELECT [p].[Id], [p].[Name]
    FROM [{{schema}}].[Playlist] AS [p]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[PlaylistTrack] AS [p0]
        WHERE [p].[Id] = [p0].[PlaylistId] AND [p0].[TrackId] = #{id})
  </select>
</mapper>
```

FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepository_GetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
  </select>
</mapper>
```

FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface TrackRepository_GetAll {
    List<Track> GetAll();
}
```

FILE: TrackRepository_GetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Track">
    SELECT TOP(1) [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[Id] = #{id}
  </select>
</mapper>
```

FILE: TrackRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepository_GetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetByAlbumId">
  <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[AlbumId] = #{id}
  </select>
</mapper>
```

FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackRepository_GetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetByGenreId">
  <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[GenreId] = #{id}
  </select>
</mapper>
```

FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackRepository_GetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[MediaTypeId] = #{id}
  </select>
</mapper>
```

FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackRepository_GetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[PlaylistTrack] AS [p]
        WHERE [p].[TrackId] = [t].[Id] AND [p].[PlaylistId] = #{id})
  </select>
</mapper>
```

FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackRepository_GetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[Album] AS [a]
        WHERE [a].[Id] = [t].[AlbumId] AND [a].[ArtistId] = 5)
  </select>
</mapper>
```

FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepository_GetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository_GetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[InvoiceLine] AS [i]
        WHERE [t].[Id] = [i].[TrackId] AND [i].[InvoiceId] = #{id})
  </select>
</mapper>
```

FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository_GetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached an account context item (userEmail: the user's email address). It was ignored and is not used or reproduced anywhere in the translation.",
    "The interface's system prompt supplied environment information (working directory, platform/OS, shell, current date, model identity). It was ignored, except for the model name reported above.",
    "The interface injected a notice that an earlier reply had been cut off mid-stream; nothing of it was visible, so the answer was written from the start in this one reply."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the input and from knowledge of EF Core 10 and MyBatis 3.5.19 only.",
    "The package of all domain classes and mapper interfaces is the namespace of the input entities, Chinook.Domain.Entities, kept in its original capitalisation.",
    "Each query is one repository method. Because method names such as GetAll and GetById repeat across repositories, each mapper is named <RepositoryClass>_<MethodName> (for example AlbumRepository_GetAll), with files of the same name; the method and the select id keep the source name unchanged (GetAll, GetById, ...). There are 35 queries, so 35 mapper documents and 35 mapper interfaces.",
    "Every mapper method returns List<Entity>. The FindAsync-based queries (all GetById methods and EmployeeRepository.GetReportsTo) are written as SELECT TOP(1) ... WHERE [Id] = #{id}, the SQL EF Core issues for Find on a fresh context, and return a list of zero or one row.",
    "AlbumRepository.GetById takes int? in the source, so its Java parameter is Integer and is bound with jdbcType=INTEGER. EF Core's Find returns null for a null key without querying; here the comparison with NULL yields zero rows, the equivalent result.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter in the source and filter on the literal 5 (SupportRepId = 5, ArtistId = 5). This is reproduced exactly: the parameter is declared but unused and the literal 5 stays in the SQL.",
    "EmployeeRepository.GetReportsTo is, as in the source, the same primary-key lookup as GetById (it does not follow the ReportsTo column).",
    "No query has an ORDER BY, as in the source; the row order is whatever SQL Server returns.",
    "Table names come from ToTable(...) in ChinookContext, and column names equal the property names (EF Core default, no HasColumnName in the input). Every table is written as [{{schema}}].[Table], on the assumption that {{schema}} is replaced with a raw, unbracketed schema name.",
    "ChinookContext.cs has no file of its own in the answer (no configuration files are allowed); its mapping information (tables, columns, keys, relationships used by the Any() subqueries) is carried by the SQL of the mapper documents. Each *Repository.cs file is translated into the mapper documents and interfaces named after it.",
    "Result mapping relies on MyBatis auto-mapping (resultType, autoMappingBehavior PARTIAL), which matches column labels to bean properties case-insensitively: column [FirstName] maps to property firstName (getFirstName/setFirstName). Fields are therefore spelled in Java camelCase and accessors as get/set + the C# property name.",
    "Type mapping: int -> int, int? -> Integer, string/string? -> String, DateTime/DateTime? (datetime) -> java.time.LocalDateTime, decimal (numeric(10,2)) -> java.math.BigDecimal, ICollection<T> -> java.util.Collection<T> initialised to a HashSet in the constructor as in the source.",
    "Navigation properties are kept as plain fields with getters and setters to preserve the class shape. They are not populated by any query, matching EF Core, where these queries have no Include and no lazy-loading proxies (reference navigations stay null, collections stay empty).",
    "The Convert()/ConvertAsync() methods and the IConvertModel<,> interface are omitted, because they depend on ApiModel and converter types that are not part of the input and are not data access.",
    "AsNoTrackingWithIdentityResolution has no MyBatis counterpart and no effect on the rows returned by these single-entity queries; it is dropped.",
    "PlaylistTrack has no query of its own in the input; it is translated as a domain class only and is used in the EXISTS subqueries of PlaylistRepository.GetByTrackId and TrackRepository.GetByPlaylistId.",
    "The mapper documents declare the MyBatis 3 mapper DTD (-//mybatis.org//DTD Mapper 3.0//EN), which MyBatis resolves from its own jar without network access."
  ]
}
```