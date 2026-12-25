FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "VenueId")
    private Integer VenueId;

    @Column(name = "Name", length = 100, nullable = false)
    @Nationalized
    private String Name;

    @Column(name = "City", length = 60, nullable = false)
    @Nationalized
    private String City;

    public Integer getVenueId() {
        return VenueId;
    }

    public void setVenueId(Integer value) {
        this.VenueId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }
}
```

FILE: Member.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "FullName", length = 100, nullable = false)
    @Nationalized
    private String FullName;

    @Column(name = "City", length = 60, nullable = true)
    @Nationalized
    private String City;

    @Column(name = "Country", length = 2, nullable = true, columnDefinition = "char(2)")
    private String Country;

    @Column(name = "JoinedAt", secondPrecision = 3, nullable = false, columnDefinition = "datetime")
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        this.MemberId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        this.FullName = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime value) {
        this.JoinedAt = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        this.IsActive = value;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId")
    private Integer EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Title", length = 200, nullable = false)
    @Nationalized
    private String Title;

    @Column(name = "StartsAt", secondPrecision = 0, nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getEventId() {
        return EventId;
    }

    public void setEventId(Integer value) {
        this.EventId = value;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int value) {
        this.VenueId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        this.StartsAt = value;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int value) {
        this.Capacity = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {

    @Id
    @Column(name = "TicketId")
    private Integer TicketId;

    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "MemberId", nullable = true)
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    @Column(name = "SoldAt", secondPrecision = 3, nullable = false, columnDefinition = "datetime")
    private LocalDateTime SoldAt;

    public Integer getTicketId() {
        return TicketId;
    }

    public void setTicketId(Integer value) {
        this.TicketId = value;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int value) {
        this.EventId = value;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        this.MemberId = value;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int value) {
        this.Seats = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime value) {
        this.SoldAt = value;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindTicketsSoldAtQuery {
public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
    return em.createNativeQuery("""
        SELECT t.TicketId, t.Seats
        FROM {{schema}}.Tickets AS t
        WHERE t.SoldAt = cast(cast(?1 as datetime2) as datetime)
        """)
        .setParameter(1, java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(soldAt));
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
WHERE t.SoldAt = @soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMembersFromPilsenQuery {
public static Query findMembersFromPilsen(EntityManager em) {
    return em.createNativeQuery("""
        SELECT m.MemberId, m.FullName
        FROM {{schema}}.Members AS m
        WHERE m.City = N'Plzeň'
        """);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindEventsWithGroupBookingsQuery {
public static Query findEventsWithGroupBookings(EntityManager em) {
    return em.createNativeQuery("""
        SELECT e.*
        FROM {{schema}}.Events AS e
        INNER JOIN {{schema}}.Tickets t ON t.EventId = e.EventId
        WHERE t.Seats >= 4
        """, Event.class);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT e.*
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLargestBookingsQuery {
public static Query findLargestBookings(EntityManager em) {
    return em.createNativeQuery("""
        SELECT TOP (3) WITH TIES t.TicketId, t.Seats
        FROM {{schema}}.Tickets AS t
        ORDER BY t.Seats DESC
        """);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindMayEventsQuery {
public static Query findMayEvents(EntityManager em) {
    return em.createQuery("""
        select e.EventId, e.Title
        from Event e
        where e.StartsAt >= cast('2025-05-01T00:00:00' as LocalDateTime) and e.StartsAt < cast('2025-06-01T00:00:00' as LocalDateTime)
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select e.EventId, e.Title
from Event e
where e.StartsAt >= cast('2025-05-01T00:00:00' as LocalDateTime) and e.StartsAt < cast('2025-06-01T00:00:00' as LocalDateTime)
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountOpenEventsByVenueQuery {
public static Query countOpenEventsByVenue(EntityManager em) {
    return em.createQuery("""
        select e.VenueId, count(e) as Events
        from Event e
        where e.IsCancelled = false
        group by e.VenueId
        """);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select e.VenueId, count(e) as Events
from Event e
where e.IsCancelled = false
group by e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindFirstSalePerEventQuery {
public static Query findFirstSalePerEvent(EntityManager em) {
    return em.createQuery("""
        with x as (
            select t.TicketId as TicketId, t.EventId as EventId, row_number() over (partition by t.EventId order by t.SoldAt asc, t.TicketId asc) as RowNumber from Ticket t
        )
        select e.EventId, x.TicketId
        from Event e
            join x x on (x.EventId = e.EventId and x.RowNumber <= 1)
        """);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
with x as (
    select t.TicketId as TicketId, t.EventId as EventId, row_number() over (partition by t.EventId order by t.SoldAt asc, t.TicketId asc) as RowNumber from Ticket t
)
select e.EventId, x.TicketId
from Event e
    join x x on (x.EventId = e.EventId and x.RowNumber <= 1)
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Convention (unit FindTicketsSoldAt.cs, artifact CSharp): The class 'FindTicketsSoldAtQuery' hands a query over to the framework in its member 'FindTicketsSoldAt', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindMembersFromPilsen.cs, artifact CSharp): The class 'FindMembersFromPilsenQuery' hands a query over to the framework in its member 'FindMembersFromPilsen', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindEventsWithGroupBookings.cs, artifact CSharp): The class 'FindEventsWithGroupBookingsQuery' hands a query over to the framework in its member 'FindEventsWithGroupBookings', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindLargestBookings.cs, artifact CSharp): The class 'FindLargestBookingsQuery' hands a query over to the framework in its member 'FindLargestBookings', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindMayEvents.cs, artifact CSharp): The class 'FindMayEventsQuery' hands a query over to the framework in its member 'FindMayEvents', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CountOpenEventsByVenue.cs, artifact CSharp): The class 'CountOpenEventsByVenueQuery' hands a query over to the framework in its member 'CountOpenEventsByVenue', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindFirstSalePerEvent.cs, artifact CSharp): The class 'FindFirstSalePerEventQuery' hands a query over to the framework in its member 'FindFirstSalePerEvent', so it is read as the code around its queries and not as an entity.",
    "Supplied (Venue): Table name 'Venues' supplied by the database catalog.",
    "Supplied (Venue): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Venue.VenueId): Database type Integer supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.VenueId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.Name): Length 100 supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.City): Database type VarChar supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.City): Length 60 supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.City): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue): Primary key (VenueId) supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Member): Table name 'Members' supplied by the database catalog.",
    "Supplied (Member): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Member.MemberId): Database type Integer supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.MemberId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.FullName): Database type VarChar supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.FullName): Length 100 supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.FullName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.City): Database type VarChar supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.City): Length 60 supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.Country): Database type Char supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.Country): Length 2 supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.JoinedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.JoinedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.JoinedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.IsActive): Database type Boolean supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.IsActive): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member): Primary key (MemberId) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Event): Table name 'Events' supplied by the database catalog.",
    "Supplied (Event): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Event.EventId): Database type Integer supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.EventId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.VenueId): Database type Integer supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.VenueId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.Title): Length 200 supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.Title): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.StartsAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.StartsAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.StartsAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.Capacity): Database type Integer supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.Capacity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.IsCancelled): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event): Primary key (EventId) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Ticket): Table name 'Tickets' supplied by the database catalog.",
    "Supplied (Ticket): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Ticket.TicketId): Database type Integer supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.TicketId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.EventId): Database type Integer supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.EventId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.MemberId): Database type Integer supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.MemberId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.Seats): Database type Integer supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.Seats): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.Price): Database type Decimal supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.Price): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.Price): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.SoldAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.SoldAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.SoldAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket): Primary key (TicketId) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Incompleteness (Event): The catalog states the foreign key FK_Events_Venues towards 'Venue', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Ticket): The catalog states the foreign key FK_Tickets_Events towards 'Event', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Ticket): The catalog states the foreign key FK_Tickets_Members towards 'Member', but the entity has no navigation property of that type; the relation is not generated.",
    "Fallback (query FindTicketsSoldAt, unit FindTicketsSoldAt.cs, artifact JavaQuery): JPQL in Hibernate has no conversion of a parameter into datetime, which a moment compared with a datetime column needs, because the driver binds it as a datetime2, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindMembersFromPilsen, unit FindMembersFromPilsen.cs, artifact JavaQuery): The string constant 'Plzeň' holds a character outside ASCII, which the query language of Hibernate hands to SQL Server without the N of a national literal, so the server reads it in the code page of the database, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindEventsWithGroupBookings, unit FindEventsWithGroupBookings.cs, artifact JavaQuery): Hibernate hands each entity of a result of one entity over once, and the query selects the entity 'e' alone over a join onto '{{schema}}.Tickets', which may repeat its row, so its JPQL would return fewer rows, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindLargestBookings, unit FindLargestBookings.cs, artifact JavaQuery): The query takes with its slice the rows that tie with the last one (WITH TIES), which the query language of Hibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Convention (query FindFirstSalePerEvent, unit FindFirstSalePerEvent.cs, artifact SqlQuery): CROSS APPLY onto the first 1 row(s) of 'x' is read as an inner join onto the applied SELECT with its rows numbered per value of the correlated column; the number is projected as 'RowNumber' and held to 1 in the join condition; the rows are the same."
  ]
}
```
