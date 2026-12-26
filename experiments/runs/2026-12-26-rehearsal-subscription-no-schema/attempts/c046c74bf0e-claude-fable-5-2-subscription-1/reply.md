FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;
    private Artist Artist;
    private Collection<Track> Tracks;

    public Album() {
        this.Tracks = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public int getArtistId() {
        return this.ArtistId;
    }

    public void setArtistId(int ArtistId) {
        this.ArtistId = ArtistId;
    }

    public Artist getArtist() {
        return this.Artist;
    }

    public void setArtist(Artist Artist) {
        this.Artist = Artist;
    }

    public Collection<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Collection<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int Id;
    private String Name;
    private Collection<Album> Albums;

    public Artist() {
        this.Albums = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<Album> getAlbums() {
        return this.Albums;
    }

    public void setAlbums(Collection<Album> Albums) {
        this.Albums = Albums;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Customer {
    private int Id;
    private String FirstName;
    private String LastName;
    private String Company;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;
    private Integer SupportRepId;
    private Employee SupportRep;
    private Collection<Invoice> Invoices;

    public Customer() {
        this.Invoices = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getCompany() {
        return this.Company;
    }

    public void setCompany(String Company) {
        this.Company = Company;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Integer getSupportRepId() {
        return this.SupportRepId;
    }

    public void setSupportRepId(Integer SupportRepId) {
        this.SupportRepId = SupportRepId;
    }

    public Employee getSupportRep() {
        return this.SupportRep;
    }

    public void setSupportRep(Employee SupportRep) {
        this.SupportRep = SupportRep;
    }

    public Collection<Invoice> getInvoices() {
        return this.Invoices;
    }

    public void setInvoices(Collection<Invoice> Invoices) {
        this.Invoices = Invoices;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

public class Employee {
    private int Id;
    private String LastName;
    private String FirstName;
    private String Title;
    private Integer ReportsTo;
    private LocalDateTime BirthDate;
    private LocalDateTime HireDate;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;
    private Employee ReportsToNavigation;
    private Collection<Customer> Customers;
    private Collection<Employee> InverseReportsToNavigation;

    public Employee() {
        this.Customers = new HashSet<>();
        this.InverseReportsToNavigation = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public Integer getReportsTo() {
        return this.ReportsTo;
    }

    public void setReportsTo(Integer ReportsTo) {
        this.ReportsTo = ReportsTo;
    }

    public LocalDateTime getBirthDate() {
        return this.BirthDate;
    }

    public void setBirthDate(LocalDateTime BirthDate) {
        this.BirthDate = BirthDate;
    }

    public LocalDateTime getHireDate() {
        return this.HireDate;
    }

    public void setHireDate(LocalDateTime HireDate) {
        this.HireDate = HireDate;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Employee getReportsToNavigation() {
        return this.ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee ReportsToNavigation) {
        this.ReportsToNavigation = ReportsToNavigation;
    }

    public Collection<Customer> getCustomers() {
        return this.Customers;
    }

    public void setCustomers(Collection<Customer> Customers) {
        this.Customers = Customers;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return this.InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> InverseReportsToNavigation) {
        this.InverseReportsToNavigation = InverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int Id;
    private String Name;
    private Collection<Track> Tracks;

    public Genre() {
        this.Tracks = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Collection<Track> Tracks) {
        this.Tracks = Tracks;
    }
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
    private int Id;
    private int CustomerId;
    private LocalDateTime InvoiceDate;
    private String BillingAddress;
    private String BillingCity;
    private String BillingState;
    private String BillingCountry;
    private String BillingPostalCode;
    private BigDecimal Total;
    private Customer Customer;
    private Collection<InvoiceLine> InvoiceLines;

    public Invoice() {
        this.InvoiceLines = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getInvoiceDate() {
        return this.InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime InvoiceDate) {
        this.InvoiceDate = InvoiceDate;
    }

    public String getBillingAddress() {
        return this.BillingAddress;
    }

    public void setBillingAddress(String BillingAddress) {
        this.BillingAddress = BillingAddress;
    }

    public String getBillingCity() {
        return this.BillingCity;
    }

    public void setBillingCity(String BillingCity) {
        this.BillingCity = BillingCity;
    }

    public String getBillingState() {
        return this.BillingState;
    }

    public void setBillingState(String BillingState) {
        this.BillingState = BillingState;
    }

    public String getBillingCountry() {
        return this.BillingCountry;
    }

    public void setBillingCountry(String BillingCountry) {
        this.BillingCountry = BillingCountry;
    }

    public String getBillingPostalCode() {
        return this.BillingPostalCode;
    }

    public void setBillingPostalCode(String BillingPostalCode) {
        this.BillingPostalCode = BillingPostalCode;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer Customer) {
        this.Customer = Customer;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {
    private int Id;
    private int InvoiceId;
    private int TrackId;
    private BigDecimal UnitPrice;
    private int Quantity;
    private Invoice Invoice;
    private Track Track;

    public InvoiceLine() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getInvoiceId() {
        return this.InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public Invoice getInvoice() {
        return this.Invoice;
    }

    public void setInvoice(Invoice Invoice) {
        this.Invoice = Invoice;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track Track) {
        this.Track = Track;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int Id;
    private String Name;
    private Collection<Track> Tracks;

    public MediaType() {
        this.Tracks = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Collection<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int Id;
    private String Name;
    private Collection<PlaylistTrack> PlaylistTracks;

    public Playlist() {
        this.PlaylistTracks = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;
    private Playlist Playlist;
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return this.PlaylistId;
    }

    public void setPlaylistId(int PlaylistId) {
        this.PlaylistId = PlaylistId;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public Playlist getPlaylist() {
        return this.Playlist;
    }

    public void setPlaylist(Playlist Playlist) {
        this.Playlist = Playlist;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track Track) {
        this.Track = Track;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

public class Track {
    private int Id;
    private String Name;
    private Integer AlbumId;
    private int MediaTypeId;
    private Integer GenreId;
    private String Composer;
    private int Milliseconds;
    private Integer Bytes;
    private BigDecimal UnitPrice;
    private Album Album;
    private Genre Genre;
    private MediaType MediaType;
    private Collection<InvoiceLine> InvoiceLines;
    private Collection<PlaylistTrack> PlaylistTracks;

    public Track() {
        this.InvoiceLines = new HashSet<>();
        this.PlaylistTracks = new HashSet<>();
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAlbumId() {
        return this.AlbumId;
    }

    public void setAlbumId(Integer AlbumId) {
        this.AlbumId = AlbumId;
    }

    public int getMediaTypeId() {
        return this.MediaTypeId;
    }

    public void setMediaTypeId(int MediaTypeId) {
        this.MediaTypeId = MediaTypeId;
    }

    public Integer getGenreId() {
        return this.GenreId;
    }

    public void setGenreId(Integer GenreId) {
        this.GenreId = GenreId;
    }

    public String getComposer() {
        return this.Composer;
    }

    public void setComposer(String Composer) {
        this.Composer = Composer;
    }

    public int getMilliseconds() {
        return this.Milliseconds;
    }

    public void setMilliseconds(int Milliseconds) {
        this.Milliseconds = Milliseconds;
    }

    public Integer getBytes() {
        return this.Bytes;
    }

    public void setBytes(Integer Bytes) {
        this.Bytes = Bytes;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public Album getAlbum() {
        return this.Album;
    }

    public void setAlbum(Album Album) {
        this.Album = Album;
    }

    public Genre getGenre() {
        return this.Genre;
    }

    public void setGenre(Genre Genre) {
        this.Genre = Genre;
    }

    public MediaType getMediaType() {
        return this.MediaType;
    }

    public void setMediaType(MediaType MediaType) {
        this.MediaType = MediaType;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
    }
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
    <choose>
      <when test="id != null">WHERE [a].[Id] = #{id}</when>
      <otherwise>WHERE 1 = 0</otherwise>
    </choose>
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The package of all domain classes and mapper interfaces is the input namespace of the entities, written unchanged as 'Chinook.Domain.Entities'.",
    "Each repository method is one query. Its mapper is named '<RepositoryClass>_<MethodName>' (for example 'AlbumRepository_GetAll'), because method names such as GetAll and GetById repeat across repositories. The mapper method and the select id keep the exact input method name (for example 'GetAll'), and the parameter keeps the name 'id'.",
    "File names carry no directory path.",
    "ChinookContext.cs and the repository files are translated into the mapper documents and interfaces; no Java class is produced for the context, and the indexes, constraint names and delete behaviours of the model produce no code because the translation creates no schema.",
    "The interfaces of the entities (IConvertModel) and their Convert/ConvertAsync methods are not data access and are omitted, because the ApiModel types are not part of the input.",
    "Column names equal the property names and table names are those given by ToTable, since the model configures no column names. The primary key is 'Id' by convention, and (PlaylistId, TrackId) for PlaylistTrack.",
    "Every table is written as [{{schema}}].[Table], assuming the placeholder is replaced by a raw, unbracketed schema name.",
    "FindAsync(id) is translated as SELECT TOP(1) ... WHERE [Id] = #{id}, returned as a list of zero or one row. The first-level-cache behaviour of Find is irrelevant because every query runs in a context of its own.",
    "AlbumRepository.GetById takes int? and is mapped to Integer; a null id returns no row through a dynamic 'WHERE 1 = 0' branch, as EF Core's Find returns null for a null key. This also avoids binding a NULL parameter with jdbcTypeForNull = OTHER.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter and filter on the constant 5, exactly as the source does. The parameter 'id' is still declared on the mapper method and is not used in the SQL.",
    "No ORDER BY is added, because the source queries have none; the row order is therefore as unspecified as in the source.",
    "AsNoTrackingWithIdentityResolution does not change the rows returned and has no MyBatis counterpart.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal (numeric(10,2)) -> java.math.BigDecimal, DateTime/DateTime? (datetime) -> java.time.LocalDateTime, read through the built-in LocalDateTimeTypeHandler of MyBatis.",
    "Private fields keep the exact C# property names (for example 'Id', 'ArtistId') with JavaBean accessors getX/setX. MyBatis auto-mapping matches column labels to properties case-insensitively, so no resultMap is needed.",
    "Navigation properties are kept as plain unmapped fields with getters and setters: references stay null, and collections are java.util.Collection initialised to an empty HashSet in the constructor, as in the source. No query loads them, since the source uses no Include and no lazy loading."
  ]
}
```