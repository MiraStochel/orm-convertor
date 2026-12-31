FILE: Venue.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {
    @Id
    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
    @Column(name = "City", nullable = false, length = 60)
    private String City;

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int VenueId) {
        this.VenueId = VenueId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }
}
```
FILE: Member.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

    @Nationalized
    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Nationalized
    @Column(name = "City", length = 60)
    private String City;

    @Column(name = "Country", length = 2, columnDefinition = "char(2)")
    private String Country;

    @Column(name = "JoinedAt", nullable = false, columnDefinition = "datetime")
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public int getMemberId() {
        return MemberId;
    }

    public void setMemberId(int MemberId) {
        this.MemberId = MemberId;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String FullName) {
        this.FullName = FullName;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime JoinedAt) {
        this.JoinedAt = JoinedAt;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean IsActive) {
        this.IsActive = IsActive;
    }
}
```
FILE: Event.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {
    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
    private String Title;

    @Column(name = "StartsAt", nullable = false, columnDefinition = "datetime2(0)")
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int EventId) {
        this.EventId = EventId;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int VenueId) {
        this.VenueId = VenueId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime StartsAt) {
        this.StartsAt = StartsAt;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int Capacity) {
        this.Capacity = Capacity;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
}
```
FILE: Ticket.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {
    @Id
    @Column(name = "TicketId", nullable = false)
    private int TicketId;

    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false, columnDefinition = "datetime")
    private LocalDateTime SoldAt;

    public int getTicketId() {
        return TicketId;
    }

    public void setTicketId(int TicketId) {
        this.TicketId = TicketId;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int EventId) {
        this.EventId = EventId;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer MemberId) {
        this.MemberId = MemberId;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int Seats) {
        this.Seats = Seats;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal Price) {
        this.Price = Price;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime SoldAt) {
        this.SoldAt = SoldAt;
    }
}
```
FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketsSoldAtQuery {
    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String sql = """
            SELECT t.TicketId, t.Seats
            FROM [{{schema}}].[Tickets] AS t
            WHERE t.SoldAt = CAST(:soldAt AS datetime)
            """;
        return em.createNativeQuery(sql).setParameter("soldAt", soldAt);
    }
}
```
FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM [{{schema}}].[Tickets] AS t
WHERE t.SoldAt = CAST(:soldAt AS datetime)
```
FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {
    public static Query FindMembersFromPilsen(EntityManager em) {
        String sql = """
            SELECT m.MemberId, m.FullName
            FROM [{{schema}}].[Members] AS m
            WHERE m.City = N'Plzeň'
            """;
        return em.createNativeQuery(sql);
    }
}
```
FILE: FindMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM [{{schema}}].[Members] AS m
WHERE m.City = N'Plzeň'
```
FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.hibernate.Session;

public class FindEventsWithGroupBookingsQuery {
    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String sql = """
            SELECT e.*
            FROM [{{schema}}].[Events] AS e
            INNER JOIN [{{schema}}].[Tickets] AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;
        return em.unwrap(Session.class).createNativeQuery(sql, Event.class);
    }
}
```
FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.*
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```
FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {
    public static Query FindLargestBookings(EntityManager em) {
        String sql = """
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM [{{schema}}].[Tickets] AS t
            ORDER BY t.Seats DESC
            """;
        return em.createNativeQuery(sql);
    }
}
```
FILE: FindLargestBookings.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM [{{schema}}].[Tickets] AS t
ORDER BY t.Seats DESC
```
FILE: FindMayEventsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEventsQuery {
    public static Query FindMayEvents(EntityManager em) {
        String jpql = """
            SELECT e.EventId, e.Title
            FROM Event e
            WHERE e.StartsAt >= LOCAL DATETIME 2025-05-01 00:00:00
              AND e.StartsAt < LOCAL DATETIME 2025-06-01 00:00:00
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindMayEvents.jpql | JpqlQuery
```sql
SELECT e.EventId, e.Title
FROM Event e
WHERE e.StartsAt >= LOCAL DATETIME 2025-05-01 00:00:00
  AND e.StartsAt < LOCAL DATETIME 2025-06-01 00:00:00
```
FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {
    public static Query CountOpenEventsByVenue(EntityManager em) {
        String sql = """
            SELECT e.VenueId, COUNT(*) AS Events
            FROM [{{schema}}].[Events] AS e
            WHERE e.IsCancelled = 0
            GROUP BY e.VenueId
            """;
        return em.createNativeQuery(sql);
    }
}
```
FILE: CountOpenEventsByVenue.sql | SqlQuery
```sql
SELECT e.VenueId, COUNT(*) AS Events
FROM [{{schema}}].[Events] AS e
WHERE e.IsCancelled = 0
GROUP BY e.VenueId
```
FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {
    public static Query FindFirstSalePerEvent(EntityManager em) {
        String jpql = """
            SELECT e.EventId, t.TicketId
            FROM Event e, Ticket t
            WHERE t.EventId = e.EventId
              AND NOT EXISTS (
                  SELECT earlier.TicketId
                  FROM Ticket earlier
                  WHERE earlier.EventId = e.EventId
                    AND (earlier.SoldAt < t.SoldAt
                         OR (earlier.SoldAt = t.SoldAt
                             AND earlier.TicketId < t.TicketId))
              )
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```sql
SELECT e.EventId, t.TicketId
FROM Event e, Ticket t
WHERE t.EventId = e.EventId
  AND NOT EXISTS (
      SELECT earlier.TicketId
      FROM Ticket earlier
      WHERE earlier.EventId = e.EventId
        AND (earlier.SoldAt < t.SoldAt
             OR (earlier.SoldAt = t.SoldAt
                 AND earlier.TicketId < t.TicketId))
  )
```
REPORT:
```json
{
  "model": "OpenAI Codex, GPT-6 (exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied developer instructions, a skills catalog, tool descriptions, sandbox permissions, previously approved command prefixes, and workspace metadata for [redacted], including the shell, date and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The explicit package Shop takes precedence over the BoxOffice namespace. The source method names retain their initial capitals.",
    "Each native query has a standalone .sql file. Only queries passed to createQuery have a .jpql file. FindMayEvents uses Hibernate HQL local datetime literals in that file.",
    "DateTime values represent wall-clock timestamps without an offset. I assumed the source SQL Server provider binds soldAt as SQL Server datetime, so the native query casts the JDBC timestamp parameter to datetime to apply SQL Server rounding.",
    "FindEventsWithGroupBookings must retain one result entry per qualifying ticket. I used Hibernate Session.createNativeQuery through the supplied EntityManager for its typed return and native result-list semantics. Repeated entries for one EventId can reference the same managed Event instance.",
    "Queries without ORDER BY may return rows in any order. Rows tied on Seats in FindLargestBookings may appear in any order within the tie.",
    "I did not compile or execute the translation, as requested."
  ]
}
```