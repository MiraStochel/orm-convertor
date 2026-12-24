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

    public void setId(int value) {
        this.Id = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return this.ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return this.Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public Collection<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Collection<Track> value) {
        this.Tracks = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<Album> getAlbums() {
        return this.Albums;
    }

    public void setAlbums(Collection<Album> value) {
        this.Albums = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getCompany() {
        return this.Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Integer getSupportRepId() {
        return this.SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return this.SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public Collection<Invoice> getInvoices() {
        return this.Invoices;
    }

    public void setInvoices(Collection<Invoice> value) {
        this.Invoices = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return this.ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return this.BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return this.HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Employee getReportsToNavigation() {
        return this.ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public Collection<Customer> getCustomers() {
        return this.Customers;
    }

    public void setCustomers(Collection<Customer> value) {
        this.Customers = value;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return this.InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> value) {
        this.InverseReportsToNavigation = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Collection<Track> value) {
        this.Tracks = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return this.InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public String getBillingAddress() {
        return this.BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return this.BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingState() {
        return this.BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public String getBillingCountry() {
        return this.BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return this.BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> value) {
        this.InvoiceLines = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public int getInvoiceId() {
        return this.InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return this.Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Collection<Track> value) {
        this.Tracks = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> value) {
        this.PlaylistTracks = value;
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

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return this.Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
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

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAlbumId() {
        return this.AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return this.MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return this.GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public String getComposer() {
        return this.Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public int getMilliseconds() {
        return this.Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return this.Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Album getAlbum() {
        return this.Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return this.Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return this.MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: AlbumRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
    SELECT [a].[Id], [a].[ArtistId], [a].[Title]
    FROM [{{schema}}].[Album] AS [a]
  </select>
</mapper>
```

FILE: AlbumRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface AlbumRepositoryGetAllMapper {
    List<Album> GetAll();
}
```

FILE: AlbumRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Album">
    SELECT TOP(1) [a].[Id], [a].[ArtistId], [a].[Title]
    FROM [{{schema}}].[Album] AS [a]
    WHERE [a].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByIdMapper {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumRepositoryGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetByArtistIdMapper">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
    SELECT [a].[Id], [a].[ArtistId], [a].[Title]
    FROM [{{schema}}].[Album] AS [a]
    WHERE [a].[ArtistId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetByArtistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
    SELECT [a].[Id], [a].[Name]
    FROM [{{schema}}].[Artist] AS [a]
  </select>
</mapper>
```

FILE: ArtistRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface ArtistRepositoryGetAllMapper {
    List<Artist> GetAll();
}
```

FILE: ArtistRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
    SELECT TOP(1) [a].[Id], [a].[Name]
    FROM [{{schema}}].[Artist] AS [a]
    WHERE [a].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: ArtistRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepositoryGetByIdMapper {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
    SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM [{{schema}}].[Customer] AS [c]
  </select>
</mapper>
```

FILE: CustomerRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface CustomerRepositoryGetAllMapper {
    List<Customer> GetAll();
}
```

FILE: CustomerRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
    SELECT TOP(1) [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM [{{schema}}].[Customer] AS [c]
    WHERE [c].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetByIdMapper {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetBySupportRepIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetBySupportRepIdMapper">
  <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
    SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM [{{schema}}].[Customer] AS [c]
    WHERE [c].[SupportRepId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetBySupportRepIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
    SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface EmployeeRepositoryGetAllMapper {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
    SELECT TOP(1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
    WHERE [e].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetByIdMapper {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetReportsToMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetReportsToMapper">
  <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
    SELECT TOP(1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
    WHERE [e].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetReportsToMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetDirectReportsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetDirectReportsMapper">
  <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
    SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], [e].[State], [e].[Title]
    FROM [{{schema}}].[Employee] AS [e]
    WHERE [e].[ReportsTo] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetDirectReportsMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
    SELECT [g].[Id], [g].[Name]
    FROM [{{schema}}].[Genre] AS [g]
  </select>
</mapper>
```

FILE: GenreRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GenreRepositoryGetAllMapper {
    List<Genre> GetAll();
}
```

FILE: GenreRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
    SELECT TOP(1) [g].[Id], [g].[Name]
    FROM [{{schema}}].[Genre] AS [g]
    WHERE [g].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GenreRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepositoryGetByIdMapper {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceLineRepositoryGetAllMapper {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT TOP(1) [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
    WHERE [i].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByInvoiceIdMapper">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
    WHERE [i].[InvoiceId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByInvoiceIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM [{{schema}}].[InvoiceLine] AS [i]
    WHERE [i].[TrackId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceRepositoryGetAllMapper {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
    SELECT TOP(1) [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
    WHERE [i].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByIdMapper {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByEmployeeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetByEmployeeIdMapper">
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

FILE: InvoiceRepositoryGetByEmployeeIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByEmployeeIdMapper {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetByCustomerIdMapper">
  <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM [{{schema}}].[Invoice] AS [i]
    WHERE [i].[CustomerId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetByCustomerIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
    SELECT [m].[Id], [m].[Name]
    FROM [{{schema}}].[MediaType] AS [m]
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface MediaTypeRepositoryGetAllMapper {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
    SELECT TOP(1) [m].[Id], [m].[Name]
    FROM [{{schema}}].[MediaType] AS [m]
    WHERE [m].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepositoryGetByIdMapper {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
    SELECT [p].[Id], [p].[Name]
    FROM [{{schema}}].[Playlist] AS [p]
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistRepositoryGetAllMapper {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
    SELECT TOP(1) [p].[Id], [p].[Name]
    FROM [{{schema}}].[Playlist] AS [p]
    WHERE [p].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByIdMapper {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
    SELECT [p].[Id], [p].[Name]
    FROM [{{schema}}].[Playlist] AS [p]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[PlaylistTrack] AS [p0]
        WHERE [p].[Id] = [p0].[PlaylistId] AND [p0].[TrackId] = #{id,jdbcType=INTEGER})
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetAllMapper">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
  </select>
</mapper>
```

FILE: TrackRepositoryGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface TrackRepositoryGetAllMapper {
    List<Track> GetAll();
}
```

FILE: TrackRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByIdMapper">
  <select id="GetById" resultType="Chinook.Domain.Entities.Track">
    SELECT TOP(1) [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[Id] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByIdMapper {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByAlbumIdMapper">
  <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[AlbumId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByAlbumIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByGenreIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByGenreIdMapper">
  <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[GenreId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByGenreIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByMediaTypeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByMediaTypeIdMapper">
  <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE [t].[MediaTypeId] = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByMediaTypeIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByPlaylistIdMapper">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[PlaylistTrack] AS [p]
        WHERE [p].[TrackId] = [t].[Id] AND [p].[PlaylistId] = #{id,jdbcType=INTEGER})
  </select>
</mapper>
```

FILE: TrackRepositoryGetByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByArtistIdMapper">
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

FILE: TrackRepositoryGetByArtistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByInvoiceIdMapper">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM [{{schema}}].[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[InvoiceLine] AS [i]
        WHERE [t].[Id] = [i].[TrackId] AND [i].[InvoiceId] = #{id,jdbcType=INTEGER})
  </select>
</mapper>
```

FILE: TrackRepositoryGetByInvoiceIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that contains the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "Environment information in the system prompt (primary working directory, platform, shell, OS version, current date, rules for handling downloaded files); it was ignored.",
    "The identity statement in the system prompt (a Claude agent built on the Claude Agent SDK, powered by the model Fable 5.2); it was used only to fill in the model field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge only.",
    "Package: the phrase 'package Shop; - the namespace of the input where it has one' was read as 'use the namespace of the input'. All domain classes and all mapper interfaces are therefore in the package Chinook.Domain.Entities (the namespace of the entity classes), spelled as in the input.",
    "Every public repository method that reads data is one query: 35 queries, each with one mapper document and one mapper interface. The mapper is named <RepositoryClass><MethodName>Mapper (e.g. AlbumRepositoryGetByArtistIdMapper); the method and the select id keep the source name unchanged (GetAll, GetById, ...), and the parameter keeps the name id.",
    "ChinookContext.cs has no MyBatis file of its own: its table mapping (table names, columns) is carried by the SQL of the mapper documents and by the domain classes. Indexes, constraint names and delete behaviours configured there have no effect on the queries and are not translated.",
    "The repository constructors and Dispose methods have no MyBatis counterpart and are not translated.",
    "The Convert/ConvertAsync methods and the IConvertModel interface of the entities are not data access (the ApiModel types are not part of the input) and are not translated.",
    "Domain class fields keep the property names of the input exactly (e.g. Id, ArtistId) with JavaBean accessors getId/setId; MyBatis auto-mapping matches column labels to properties case-insensitively, so the columns Id, ArtistId, ... are mapped without a resultMap.",
    "Navigation properties are kept as plain fields with accessors (references null, collections initialised to an empty HashSet as in the source constructors); no query loads them, as the EF queries use no Include and each runs in its own context.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> java.math.BigDecimal, DateTime/DateTime? -> java.time.LocalDateTime (read by MyBatis' built-in LocalDateTimeTypeHandler via the SQL Server JDBC driver).",
    "FindAsync(id) is translated to SELECT TOP(1) ... WHERE [Id] = #{id}; the method returns List<T> with zero or one element in place of the entity or null. For AlbumRepository.GetById(int? id) the parameter is Integer; a null id yields an empty list (EF's Find returns null for a null key).",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter in the source and filter on the constant 5; the translation keeps the id parameter in the method signature and keeps the literal 5 in the SQL.",
    "EmployeeRepository.GetReportsTo is, as in the source, the same primary-key lookup as GetById.",
    "The SQL mirrors what EF Core generates for SQL Server (same predicates, EXISTS subqueries, no ORDER BY); row order is therefore unspecified, as in the source.",
    "All parameters are written as #{id,jdbcType=INTEGER} so that a null value is bound as a typed INTEGER null instead of relying on jdbcTypeForNull=OTHER.",
    "The DOCTYPE uses the MyBatis mapper DTD (public id -//mybatis.org//DTD Mapper 3.0//EN), which MyBatis resolves offline from its own jar.",
    "The mapper documents are parsed by the caller from the answer; the interfaces carry no annotations with SQL, and no mybatis-config.xml is supplied."
  ]
}
```