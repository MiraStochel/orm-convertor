WITH MemberCount AS (
    SELECT f.Id AS ForumId, co.Id AS CountryId, COUNT(*) AS Members
    FROM {{schema}}.Forum AS f
    JOIN {{schema}}.Forum_hasMember_Person AS fm ON fm.ForumId = f.Id
    JOIN {{schema}}.Person AS p ON p.Id = fm.PersonId
    JOIN {{schema}}.Place AS ci ON ci.Id = p.LocationCityId
    JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
    WHERE f.CreationDate > @date
    GROUP BY f.Id, co.Id),
TopForum AS (
    SELECT TOP (100) mc.ForumId, MAX(mc.Members) AS Popularity
    FROM MemberCount AS mc
    GROUP BY mc.ForumId
    ORDER BY Popularity DESC, mc.ForumId ASC),
TopForumMessage AS (
    SELECT m.Id AS MessageId, m.CreatorPersonId AS CreatorPersonId
    FROM {{schema}}.Message AS m
    JOIN TopForum AS t2 ON t2.ForumId = m.ContainerForumId)
SELECT TOP (100) p.Id AS PersonId, p.FirstName AS PersonFirstName, p.LastName AS PersonLastName,
       p.CreationDate AS PersonCreationDate, COUNT(DISTINCT tm.MessageId) AS MessageCount
FROM TopForum AS tf
JOIN {{schema}}.Forum_hasMember_Person AS fm ON fm.ForumId = tf.ForumId
JOIN {{schema}}.Person AS p ON p.Id = fm.PersonId
LEFT JOIN TopForumMessage AS tm ON tm.CreatorPersonId = p.Id
GROUP BY p.Id, p.FirstName, p.LastName, p.CreationDate
ORDER BY MessageCount DESC, p.Id ASC
