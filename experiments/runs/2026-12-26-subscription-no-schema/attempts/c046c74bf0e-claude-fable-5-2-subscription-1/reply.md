FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class Album {

    private int Id;
    private String Title;
    private int ArtistId;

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
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class Artist {

    private int Id;
    private String Name;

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
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;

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
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class Genre {

    private int Id;
    private String Name;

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
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;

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
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class MediaType {

    private int Id;
    private String Name;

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
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class Playlist {

    private int Id;
    private String Name;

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
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {

    private int PlaylistId;
    private int TrackId;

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
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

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
}
```

FILE: AlbumRepository_GetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepository_GetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
    SELECT [a].[Id], [a].[ArtistId], [a].[Title]
    FROM {{schema}}.[Album] AS [a]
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
    SELECT TOP (1) [a].[Id], [a].[ArtistId], [a].[Title]
    FROM {{schema}}.[Album] AS [a]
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
    FROM {{schema}}.[Album] AS [a]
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
    FROM {{schema}}.[Artist] AS [a]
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
    SELECT TOP (1) [a].[Id], [a].[Name]
    FROM {{schema}}.[Artist] AS [a]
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
    SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax],
           [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM {{schema}}.[Customer] AS [c]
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
    SELECT TOP (1) [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax],
           [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM {{schema}}.[Customer] AS [c]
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
    SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax],
           [c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId]
    FROM {{schema}}.[Customer] AS [c]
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
    SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax],
           [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo],
           [e].[State], [e].[Title]
    FROM {{schema}}.[Employee] AS [e]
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
    SELECT TOP (1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax],
           [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo],
           [e].[State], [e].[Title]
    FROM {{schema}}.[Employee] AS [e]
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
    SELECT TOP (1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax],
           [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo],
           [e].[State], [e].[Title]
    FROM {{schema}}.[Employee] AS [e]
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
    SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax],
           [e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo],
           [e].[State], [e].[Title]
    FROM {{schema}}.[Employee] AS [e]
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
    FROM {{schema}}.[Genre] AS [g]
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
    SELECT TOP (1) [g].[Id], [g].[Name]
    FROM {{schema}}.[Genre] AS [g]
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
    FROM {{schema}}.[InvoiceLine] AS [i]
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
    SELECT TOP (1) [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice]
    FROM {{schema}}.[InvoiceLine] AS [i]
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
    FROM {{schema}}.[InvoiceLine] AS [i]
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
    FROM {{schema}}.[InvoiceLine] AS [i]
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
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode],
           [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM {{schema}}.[Invoice] AS [i]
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
    SELECT TOP (1) [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode],
           [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM {{schema}}.[Invoice] AS [i]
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
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode],
           [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM {{schema}}.[Invoice] AS [i]
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.[Customer] AS [c]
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
    SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode],
           [i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total]
    FROM {{schema}}.[Invoice] AS [i]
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
    FROM {{schema}}.[MediaType] AS [m]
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
    SELECT TOP (1) [m].[Id], [m].[Name]
    FROM {{schema}}.[MediaType] AS [m]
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
    FROM {{schema}}.[Playlist] AS [p]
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
    SELECT TOP (1) [p].[Id], [p].[Name]
    FROM {{schema}}.[Playlist] AS [p]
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
    FROM {{schema}}.[Playlist] AS [p]
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.[PlaylistTrack] AS [p0]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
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
    SELECT TOP (1) [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.[PlaylistTrack] AS [p]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.[Album] AS [a]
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
    SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId],
           [t].[Milliseconds], [t].[Name], [t].[UnitPrice]
    FROM {{schema}}.[Track] AS [t]
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.[InvoiceLine] AS [i]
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-supplied reminder containing the user's e-mail address; ignored and not reproduced.",
    "A system-supplied environment description (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported above."
  ],
  "assumptions": [
    "The package of all domain classes and mapper interfaces is Chinook.Domain.Entities, the namespace of the input entities; the repositories' namespace Chinook.DataEFCore.Repositories is not carried over because mapper interfaces must share the package of the domain classes.",
    "Several repositories declare a query with the same name (GetAll, GetById, ...), so each mapper is named <RepositoryClass>_<MethodName> (for example AlbumRepository_GetAll); the method inside keeps the source method name and capitalisation (GetAll, GetById, ...), and the parameter keeps the name id.",
    "Every public repository method is treated as one query (35 in total). ChinookContext.cs has no file of its own: its table names, column names and keys are carried into the SQL of the mapper documents. Dispose methods and constructors have no counterpart.",
    "Table names come from ToTable (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track) and column names equal the property names, as EF Core maps them by convention; every table is written as {{schema}}.[Table].",
    "Methods using FindAsync (GetById, GetReportsTo) return a List with zero or one element instead of a single object or null; the SQL is the SELECT TOP (1) ... WHERE [Id] = @p that EF Core issues on a fresh context with nothing tracked.",
    "AlbumRepository.GetById takes int? in the source, so its mapper takes Integer and binds it as #{id,jdbcType=INTEGER} so that a null can be sent to SQL Server; a null id returns no row, matching Find returning null for a null key. All other id parameters are the primitive int.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter in the source and filter on the constant 5; this is reproduced as written, so the mapper methods accept id and the SQL does not use it.",
    "No ORDER BY is added, since the source queries have none; row order is therefore as undefined as in the source.",
    "Domain classes contain only the scalar, column-mapped properties. Navigation properties (references and collections) and the Convert/ConvertAsync methods are omitted, because the queries load no related data, resultType auto-mapping cannot populate them and the ApiModel types are not part of the input.",
    "Private fields keep the exact PascalCase names of the source properties (Id, Title, ...) with JavaBean accessors getX/setX; MyBatis auto-mapping matches the result columns to them case-insensitively.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal (numeric(10,2)) -> java.math.BigDecimal, DateTime/DateTime? (datetime) -> java.time.LocalDateTime.",
    "AsNoTrackingWithIdentityResolution has no effect on which rows are returned and has no MyBatis counterpart.",
    "No result uses a projection, so every select uses resultType with the fully qualified domain class and none uses resultType=\"map\"."
  ]
}
```