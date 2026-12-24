FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "VenueId")
    private Integer venueId;

    @Column(name = "Name", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String name;

    @Column(name = "City", length = 60, nullable = false, columnDefinition = "nvarchar(60)")
    private String city;

    public Integer getVenueId() {
        return venueId;
    }

    public void setVenueId(Integer value) {
        this.venueId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        this.city = value;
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

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "FullName", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String fullName;

    @Column(name = "City", length = 60, nullable = true, columnDefinition = "nvarchar(60)")
    private String city;

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer value) {
        this.memberId = value;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String value) {
        this.fullName = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        this.city = value;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId")
    private Integer eventId;

    @Column(name = "Title", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String title;

    @Column(name = "StartsAt", secondPrecision = 0, nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean cancelled;

    @ManyToOne(optional = false)
    @JoinColumn(name = "VenueId", referencedColumnName = "VenueId", nullable = false)
    private Venue venue;

    @OneToMany(mappedBy = "event")
    private List<Ticket> tickets = new ArrayList<>();

    public Integer getEventId() {
        return eventId;
    }

    public void setEventId(Integer value) {
        this.eventId = value;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String value) {
        this.title = value;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        this.startsAt = value;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int value) {
        this.capacity = value;
    }

    public boolean isCancelled() {
        return cancelled;
    }

    public void setCancelled(boolean value) {
        this.cancelled = value;
    }

    public Venue getVenue() {
        return venue;
    }

    public void setVenue(Venue value) {
        this.venue = value;
    }

    public List<Ticket> getTickets() {
        return tickets;
    }

    public void setTickets(List<Ticket> value) {
        this.tickets = value;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {

    @Id
    @Column(name = "TicketId")
    private Integer ticketId;

    @Column(name = "Seats", nullable = false)
    private int seats;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal price;

    @ManyToOne(optional = false)
    @JoinColumn(name = "EventId", referencedColumnName = "EventId", nullable = false)
    private Event event;

    @ManyToOne
    @JoinColumn(name = "MemberId", referencedColumnName = "MemberId")
    private Member member;

    public Integer getTicketId() {
        return ticketId;
    }

    public void setTicketId(Integer value) {
        this.ticketId = value;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int value) {
        this.seats = value;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal value) {
        this.price = value;
    }

    public Event getEvent() {
        return event;
    }

    public void setEvent(Event value) {
        this.event = value;
    }

    public Member getMember() {
        return member;
    }

    public void setMember(Member value) {
        this.member = value;
    }
}
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindEventsWithGroupBookingsQuery {
public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
    return em.createQuery("""
        select distinct e
        from Event e
            join Ticket t on t.event = e
        where t.seats >= 4
        """, Event.class);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select distinct e
from Event e
    join Ticket t on t.event = e
where t.seats >= 4
```

FILE: FindTicketHoldersQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindTicketHoldersQuery {
public static Query findTicketHolders(EntityManager em) {
    return em.createNativeQuery("""
        SELECT t.TicketId, t.MemberId
        FROM {{schema}}.Tickets AS t
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT t.TicketId, t.MemberId
FROM {{schema}}.Tickets AS t
```

FILE: FindRegularBuyersQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindRegularBuyersQuery {
public static Query findRegularBuyers(EntityManager em) {
    return em.createNativeQuery("""
        SELECT DISTINCT t_member.*
        FROM {{schema}}.Tickets AS t
        INNER JOIN {{schema}}.Members t_member ON t.MemberId = t_member.MemberId
        WHERE t.Seats >= 2
        """, Member.class);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT DISTINCT t_member.*
FROM {{schema}}.Tickets AS t
INNER JOIN {{schema}}.Members t_member ON t.MemberId = t_member.MemberId
WHERE t.Seats >= 2
```

FILE: FindFeaturedNamesQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindFeaturedNamesQuery {
public static Query findFeaturedNames(EntityManager em) {
    return em.createNativeQuery("""
        SELECT v.Name
        FROM {{schema}}.Venues AS v
        WHERE v.City = 'Brno'
        
        UNION ALL
        
        SELECT sliced.*
        FROM (
            SELECT TOP (2) e.Title
            FROM {{schema}}.Events AS e
            WHERE e.Capacity >= 500
            ORDER BY e.Title DESC
        ) AS sliced
        """);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT v.Name
FROM {{schema}}.Venues AS v
WHERE v.City = 'Brno'

UNION ALL

SELECT sliced.*
FROM (
    SELECT TOP (2) e.Title
    FROM {{schema}}.Events AS e
    WHERE e.Capacity >= 500
    ORDER BY e.Title DESC
) AS sliced
```

FILE: FindTicketBuyersQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindTicketBuyersQuery {
public static Query findTicketBuyers(EntityManager em) {
    return em.createNativeQuery("""
        SELECT t.TicketId, m.FullName
        FROM {{schema}}.Tickets AS t
        LEFT JOIN {{schema}}.Members m ON t.MemberId = m.MemberId
        """);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT t.TicketId, m.FullName
FROM {{schema}}.Tickets AS t
LEFT JOIN {{schema}}.Members m ON t.MemberId = m.MemberId
```

FILE: FindAverageSeatsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindAverageSeatsQuery {
public static Query findAverageSeats(EntityManager em) {
    return em.createNativeQuery("""
        SELECT e.EventId, AVG(CAST(t.Seats AS FLOAT)) AS averageSeats
        FROM {{schema}}.Events AS e
        INNER JOIN {{schema}}.Tickets t ON t.EventId = e.EventId
        GROUP BY e.EventId
        """);
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT e.EventId, AVG(CAST(t.Seats AS FLOAT)) AS averageSeats
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets t ON t.EventId = e.EventId
GROUP BY e.EventId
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
    "Loss (Event.tickets, unit Event.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Convention (unit FindEventsWithGroupBookings.java, artifact Java): The class 'FindEventsWithGroupBookings' hands a query over to the framework in its member 'findEventsWithGroupBookings', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindTicketHolders.java, artifact Java): The class 'FindTicketHolders' hands a query over to the framework in its member 'findTicketHolders', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindRegularBuyers.java, artifact Java): The class 'FindRegularBuyers' hands a query over to the framework in its member 'findRegularBuyers', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindFeaturedNames.java, artifact Java): The class 'FindFeaturedNames' hands a query over to the framework in its member 'findFeaturedNames', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindTicketBuyers.java, artifact Java): The class 'FindTicketBuyers' hands a query over to the framework in its member 'findTicketBuyers', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindAverageSeats.java, artifact Java): The class 'FindAverageSeats' hands a query over to the framework in its member 'findAverageSeats', so it is read as the code around its queries and not as an entity.",
    "Supplied (Venue.venueId): Database type Integer supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.venueId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.name): Database type VarChar supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.name): Length 100 supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.city): Database type VarChar supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.city): Length 60 supplied by the database catalog from '{{schema}}.Venues'.",
    "Supplied (Venue.venueId): Assigned generation supplied by the database catalog: 'VenueId' of '{{schema}}.Venues' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (Member.memberId): Database type Integer supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.memberId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.fullName): Database type VarChar supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.fullName): Length 100 supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.city): Database type VarChar supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.city): Length 60 supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.city): Nullability (NULL) supplied by the database catalog from '{{schema}}.Members'.",
    "Supplied (Member.memberId): Assigned generation supplied by the database catalog: 'MemberId' of '{{schema}}.Members' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (Event.eventId): Database type Integer supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.eventId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.title): Database type VarChar supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.title): Length 200 supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.startsAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.startsAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.capacity): Database type Integer supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.cancelled): Database type Boolean supplied by the database catalog from '{{schema}}.Events'.",
    "Supplied (Event.eventId): Assigned generation supplied by the database catalog: 'EventId' of '{{schema}}.Events' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (Ticket.ticketId): Database type Integer supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.ticketId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.seats): Database type Integer supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.price): Database type Decimal supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.price): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Tickets'.",
    "Supplied (Ticket.ticketId): Assigned generation supplied by the database catalog: 'TicketId' of '{{schema}}.Tickets' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Convention (query findEventsWithGroupBookings, unit FindEventsWithGroupBookings.java, artifact JpqlQuery): The query selects the entity 'e' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Fallback (query findTicketHolders, unit FindTicketHolders.java, artifact JavaQuery): JPQL in EclipseLink reaches the key 'memberId' the reference 'member' holds as 'MemberId' only through an inner join of the referenced table, which drops the rows whose foreign key is NULL, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Convention (query findRegularBuyers, unit FindRegularBuyers.java, artifact JpqlQuery): The query selects the entity 't_member' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Fallback (query findRegularBuyers, unit FindRegularBuyers.java, artifact JavaQuery): JPQL in EclipseLink does not read 'Member', which is spelled like a word of its grammar, as the entity of a join, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query findFeaturedNames, unit FindFeaturedNames.java, artifact JavaQuery): A pagination inside a set operation operand cannot be carried in JPQL text, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query findTicketBuyers, unit FindTicketBuyers.java, artifact JavaQuery): JPQL in EclipseLink does not read 'Member', which is spelled like a word of its grammar, as the entity of a join, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query findAverageSeats, unit FindAverageSeats.java, artifact JavaQuery): The function Cast is not one the query language of EclipseLink speaks, and the tool does not invent a spelling for it, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
