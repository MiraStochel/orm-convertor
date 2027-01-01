FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;
    private Artist Artist;
    private List<Track> Tracks;

    public Album() {
        Tracks = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }
    public int getArtistId() { return ArtistId; }
    public void setArtistId(int value) { this.ArtistId = value; }
    public Artist getArtist() { return Artist; }
    public void setArtist(Artist value) { this.Artist = value; }
    public List<Track> getTracks() { return Tracks; }
    public void setTracks(List<Track> value) { this.Tracks = value; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Artist {
    private int Id;
    private String Name;
    private List<Album> Albums;

    public Artist() {
        Albums = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public List<Album> getAlbums() { return Albums; }
    public void setAlbums(List<Album> value) { this.Albums = value; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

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
    private List<Invoice> Invoices;

    public Customer() {
        Invoices = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }
    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }
    public String getCompany() { return Company; }
    public void setCompany(String value) { this.Company = value; }
    public String getAddress() { return Address; }
    public void setAddress(String value) { this.Address = value; }
    public String getCity() { return City; }
    public void setCity(String value) { this.City = value; }
    public String getState() { return State; }
    public void setState(String value) { this.State = value; }
    public String getCountry() { return Country; }
    public void setCountry(String value) { this.Country = value; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { this.PostalCode = value; }
    public String getPhone() { return Phone; }
    public void setPhone(String value) { this.Phone = value; }
    public String getFax() { return Fax; }
    public void setFax(String value) { this.Fax = value; }
    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }
    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer value) { this.SupportRepId = value; }
    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee value) { this.SupportRep = value; }
    public List<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(List<Invoice> value) { this.Invoices = value; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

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
    private List<Customer> Customers;
    private List<Employee> InverseReportsToNavigation;

    public Employee() {
        Customers = new ArrayList<>();
        InverseReportsToNavigation = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }
    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer value) { this.ReportsTo = value; }
    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime value) { this.BirthDate = value; }
    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime value) { this.HireDate = value; }
    public String getAddress() { return Address; }
    public void setAddress(String value) { this.Address = value; }
    public String getCity() { return City; }
    public void setCity(String value) { this.City = value; }
    public String getState() { return State; }
    public void setState(String value) { this.State = value; }
    public String getCountry() { return Country; }
    public void setCountry(String value) { this.Country = value; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { this.PostalCode = value; }
    public String getPhone() { return Phone; }
    public void setPhone(String value) { this.Phone = value; }
    public String getFax() { return Fax; }
    public void setFax(String value) { this.Fax = value; }
    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }
    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee value) { this.ReportsToNavigation = value; }
    public List<Customer> getCustomers() { return Customers; }
    public void setCustomers(List<Customer> value) { this.Customers = value; }
    public List<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(List<Employee> value) { this.InverseReportsToNavigation = value; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Genre {
    private int Id;
    private String Name;
    private List<Track> Tracks;

    public Genre() {
        Tracks = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public List<Track> getTracks() { return Tracks; }
    public void setTracks(List<Track> value) { this.Tracks = value; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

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
    private List<InvoiceLine> InvoiceLines;

    public Invoice() {
        InvoiceLines = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int value) { this.CustomerId = value; }
    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime value) { this.InvoiceDate = value; }
    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String value) { this.BillingAddress = value; }
    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String value) { this.BillingCity = value; }
    public String getBillingState() { return BillingState; }
    public void setBillingState(String value) { this.BillingState = value; }
    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String value) { this.BillingCountry = value; }
    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String value) { this.BillingPostalCode = value; }
    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal value) { this.Total = value; }
    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer value) { this.Customer = value; }
    public List<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(List<InvoiceLine> value) { this.InvoiceLines = value; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class InvoiceLine {
    private int Id;
    private int InvoiceId;
    private int TrackId;
    private BigDecimal UnitPrice;
    private int Quantity;
    private Invoice Invoice;
    private Track Track;

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int value) { this.InvoiceId = value; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }
    public int getQuantity() { return Quantity; }
    public void setQuantity(int value) { this.Quantity = value; }
    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice value) { this.Invoice = value; }
    public Track getTrack() { return Track; }
    public void setTrack(Track value) { this.Track = value; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class MediaType {
    private int Id;
    private String Name;
    private List<Track> Tracks;

    public MediaType() {
        Tracks = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public List<Track> getTracks() { return Tracks; }
    public void setTracks(List<Track> value) { this.Tracks = value; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Playlist {
    private int Id;
    private String Name;
    private List<PlaylistTrack> PlaylistTracks;

    public Playlist() {
        PlaylistTracks = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public List<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(List<PlaylistTrack> value) { this.PlaylistTracks = value; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;
    private Playlist Playlist;
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int value) { this.PlaylistId = value; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }
    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist value) { this.Playlist = value; }
    public Track getTrack() { return Track; }
    public void setTrack(Track value) { this.Track = value; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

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
    private List<InvoiceLine> InvoiceLines;
    private List<PlaylistTrack> PlaylistTracks;

    public Track() {
        InvoiceLines = new ArrayList<>();
        PlaylistTracks = new ArrayList<>();
    }

    public int getId() { return Id; }
    public void setId(int value) { this.Id = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer value) { this.AlbumId = value; }
    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int value) { this.MediaTypeId = value; }
    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer value) { this.GenreId = value; }
    public String getComposer() { return Composer; }
    public void setComposer(String value) { this.Composer = value; }
    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int value) { this.Milliseconds = value; }
    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer value) { this.Bytes = value; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }
    public Album getAlbum() { return Album; }
    public void setAlbum(Album value) { this.Album = value; }
    public Genre getGenre() { return Genre; }
    public void setGenre(Genre value) { this.Genre = value; }
    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType value) { this.MediaType = value; }
    public List<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(List<InvoiceLine> value) { this.InvoiceLines = value; }
    public List<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(List<PlaylistTrack> value) { this.PlaylistTracks = value; }
}
```

FILE: AlbumGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAllMapper">
  <select id="GetAll" resultType="Shop.Album">
    SELECT [Id], [Title], [ArtistId]
    FROM [{{schema}}].[Album]
  </select>
</mapper>
```

FILE: AlbumGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumGetAllMapper {
    List<Album> GetAll();
}
```

FILE: AlbumGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByIdMapper">
  <select id="GetById" resultType="Shop.Album">
    SELECT [Id], [Title], [ArtistId]
    FROM [{{schema}}].[Album]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: AlbumGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByIdMapper {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistIdMapper">
  <select id="GetByArtistId" resultType="Shop.Album">
    SELECT [Id], [Title], [ArtistId]
    FROM [{{schema}}].[Album]
    WHERE [ArtistId] = #{id}
  </select>
</mapper>
```

FILE: AlbumGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAllMapper">
  <select id="GetAll" resultType="Shop.Artist">
    SELECT [Id], [Name]
    FROM [{{schema}}].[Artist]
  </select>
</mapper>
```

FILE: ArtistGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistGetAllMapper {
    List<Artist> GetAll();
}
```

FILE: ArtistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetByIdMapper">
  <select id="GetById" resultType="Shop.Artist">
    SELECT [Id], [Name]
    FROM [{{schema}}].[Artist]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: ArtistGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetByIdMapper {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAllMapper">
  <select id="GetAll" resultType="Shop.Customer">
    SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
    FROM [{{schema}}].[Customer]
  </select>
</mapper>
```

FILE: CustomerGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerGetAllMapper {
    List<Customer> GetAll();
}
```

FILE: CustomerGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetByIdMapper">
  <select id="GetById" resultType="Shop.Customer">
    SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
    FROM [{{schema}}].[Customer]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: CustomerGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetByIdMapper {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepIdMapper">
  <select id="GetBySupportRepId" resultType="Shop.Customer">
    SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
    FROM [{{schema}}].[Customer]
    WHERE [SupportRepId] = #{id}
  </select>
</mapper>
```

FILE: CustomerGetBySupportRepIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAllMapper">
  <select id="GetAll" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee]
  </select>
</mapper>
```

FILE: EmployeeGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeGetAllMapper {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetByIdMapper">
  <select id="GetById" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: EmployeeGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetByIdMapper {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsToMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsToMapper">
  <select id="GetReportsTo" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: EmployeeGetReportsToMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReportsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReportsMapper">
  <select id="GetDirectReports" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee]
    WHERE [ReportsTo] = #{id}
  </select>
</mapper>
```

FILE: EmployeeGetDirectReportsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAllMapper">
  <select id="GetAll" resultType="Shop.Genre">
    SELECT [Id], [Name]
    FROM [{{schema}}].[Genre]
  </select>
</mapper>
```

FILE: GenreGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreGetAllMapper {
    List<Genre> GetAll();
}
```

FILE: GenreGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetByIdMapper">
  <select id="GetById" resultType="Shop.Genre">
    SELECT [Id], [Name]
    FROM [{{schema}}].[Genre]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: GenreGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetByIdMapper {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAllMapper">
  <select id="GetAll" resultType="Shop.Invoice">
    SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
    FROM [{{schema}}].[Invoice]
  </select>
</mapper>
```

FILE: InvoiceGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceGetAllMapper {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByIdMapper">
  <select id="GetById" resultType="Shop.Invoice">
    SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
    FROM [{{schema}}].[Invoice]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: InvoiceGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByIdMapper {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByEmployeeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByEmployeeIdMapper">
  <select id="GetByEmployeeId" resultType="Shop.Invoice">
    SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total]
    FROM [{{schema}}].[Invoice] i
    WHERE EXISTS (
      SELECT 1
      FROM [{{schema}}].[Customer] c
      WHERE c.[Id] = i.[CustomerId]
        AND c.[SupportRepId] = 5
    )
  </select>
</mapper>
```

FILE: InvoiceGetByEmployeeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByEmployeeIdMapper {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerIdMapper">
  <select id="GetByCustomerId" resultType="Shop.Invoice">
    SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
    FROM [{{schema}}].[Invoice]
    WHERE [CustomerId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceGetByCustomerIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: InvoiceLineGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAllMapper">
  <select id="GetAll" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
    FROM [{{schema}}].[InvoiceLine]
  </select>
</mapper>
```

FILE: InvoiceLineGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineGetAllMapper {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByIdMapper">
  <select id="GetById" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
    FROM [{{schema}}].[InvoiceLine]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceIdMapper">
  <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
    FROM [{{schema}}].[InvoiceLine]
    WHERE [InvoiceId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
    FROM [{{schema}}].[InvoiceLine]
    WHERE [TrackId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: MediaTypeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAllMapper">
  <select id="GetAll" resultType="Shop.MediaType">
    SELECT [Id], [Name]
    FROM [{{schema}}].[MediaType]
  </select>
</mapper>
```

FILE: MediaTypeGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeGetAllMapper {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetByIdMapper">
  <select id="GetById" resultType="Shop.MediaType">
    SELECT [Id], [Name]
    FROM [{{schema}}].[MediaType]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: MediaTypeGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetByIdMapper {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAllMapper">
  <select id="GetAll" resultType="Shop.Playlist">
    SELECT [Id], [Name]
    FROM [{{schema}}].[Playlist]
  </select>
</mapper>
```

FILE: PlaylistGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistGetAllMapper {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByIdMapper">
  <select id="GetById" resultType="Shop.Playlist">
    SELECT [Id], [Name]
    FROM [{{schema}}].[Playlist]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: PlaylistGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByIdMapper {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Shop.Playlist">
    SELECT p.[Id], p.[Name]
    FROM [{{schema}}].[Playlist] p
    WHERE EXISTS (
      SELECT 1
      FROM [{{schema}}].[PlaylistTrack] pt
      WHERE pt.[PlaylistId] = p.[Id]
        AND pt.[TrackId] = #{id}
    )
  </select>
</mapper>
```

FILE: PlaylistGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAllMapper">
  <select id="GetAll" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track]
  </select>
</mapper>
```

FILE: TrackGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackGetAllMapper {
    List<Track> GetAll();
}
```

FILE: TrackGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByIdMapper">
  <select id="GetById" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track]
    WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByIdMapper {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumIdMapper">
  <select id="GetByAlbumId" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track]
    WHERE [AlbumId] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByAlbumIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreIdMapper">
  <select id="GetByGenreId" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track]
    WHERE [GenreId] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByGenreIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeIdMapper">
  <select id="GetByMediaTypeId" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track]
    WHERE [MediaTypeId] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByMediaTypeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistIdMapper">
  <select id="GetByPlaylistId" resultType="Shop.Track">
    SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
    FROM [{{schema}}].[Track] t
    WHERE EXISTS (
      SELECT 1
      FROM [{{schema}}].[PlaylistTrack] pt
      WHERE pt.[TrackId] = t.[Id]
        AND pt.[PlaylistId] = #{id}
    )
  </select>
</mapper>
```

FILE: TrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistIdMapper">
  <select id="GetByArtistId" resultType="Shop.Track">
    SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
    FROM [{{schema}}].[Track] t
    WHERE EXISTS (
      SELECT 1
      FROM [{{schema}}].[Album] a
      WHERE a.[Id] = t.[AlbumId]
        AND a.[ArtistId] = 5
    )
  </select>
</mapper>
```

FILE: TrackGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceIdMapper">
  <select id="GetByInvoiceId" resultType="Shop.Track">
    SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
    FROM [{{schema}}].[Track] t
    WHERE EXISTS (
      SELECT 1
      FROM [{{schema}}].[InvoiceLine] il
      WHERE il.[TrackId] = t.[Id]
        AND il.[InvoiceId] = #{id}
    )
  </select>
</mapper>
```

FILE: TrackGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: every class and interface is in package Shop, as the example in the rules states, although the input namespace is Chinook.Domain.Entities.",
    "Mapper naming: each query has its own mapper, named <Entity><Method>Mapper (for example AlbumGetAllMapper), with namespace Shop.<Entity><Method>Mapper; the statement id equals the source method name.",
    "Result mapping: every query returns List of the entity class named by resultType (Shop.<Entity>); no projections exist, so no resultType=map is used.",
    "Column mapping: columns are selected explicitly and matched to the properties by MyBatis auto-mapping (mapUnderscoreToCamelCase is false but the names are identical). Fields keep the C# property names (Id, Title, ...); getters and setters are the bean accessors.",
    "Navigation properties (Album.Artist, Album.Tracks, Track.Album, and so on) are translated as fields with getters and setters; collections are initialised to empty ArrayList in the constructors as in the C# constructors. No query maps them.",
    "Types: int -> int, int? -> Integer, string -> String, DateTime / DateTime? -> java.time.LocalDateTime, decimal -> java.math.BigDecimal (NUMERIC(10,2) keeps its scale).",
    "Hard-coded value in Invoice.GetByEmployeeId: the source filters on c.SupportRepId == 5 and ignores the parameter id; the translation keeps the literal 5 and the unused parameter id, so the same rows are returned. The same applies to Track.GetByArtistId (a.ArtistId == 5, parameter id unused).",
    "Employee.GetReportsTo: the source calls FindAsync(id) on the Employee set, so it returns the employee whose Id equals id, not the manager. The translation keeps that behaviour (WHERE Id = #{id}).",
    "Album.GetById takes int? in the source; the translation uses Integer. With a null id the SQL comparison Id = NULL matches no row, which I take to be the result of the source call; the exact EF behaviour for a null key is not verified.",
    "FindAsync calls are translated as WHERE on the primary key; with a primary key at most one row is returned, so List is the return shape required by the rules.",
    "Equality with nullable foreign keys (Track.AlbumId, Track.GenreId, Customer.SupportRepId, Employee.ReportsTo) is translated as plain SQL equality, which excludes NULLs as EF's == translation does.",
    "EXISTS subqueries translate the source Any(...) calls; they return each outer row once, as EF does.",
    "No ORDER BY is added, because the source has no ordering.",
    "AsNoTrackingWithIdentityResolution has no effect on the returned rows and is not translated. The commented-out code in InvoiceRepository is ignored.",
    "Schema: every table is written as [{{schema}}].[Table] in the SQL text; the tables are not in dbo.",
    "The DOCTYPE uses the public identifier -//mybatis.org//DTD Mapper 3.0//EN, which MyBatis resolves locally, so no network access is needed.",
    "Parameter types: entity ids are passed as int, except Album.GetById which is Integer (source int?). Non-null SQL columns are mapped to primitive Java types; nullable columns to wrapper or reference types.",
    "Parameters are written as #{name} without explicit jdbcType; the only nullable parameter is Album.GetById.id, so a null value relies on the driver's handling of jdbcTypeForNull = OTHER."
  ]
}
```