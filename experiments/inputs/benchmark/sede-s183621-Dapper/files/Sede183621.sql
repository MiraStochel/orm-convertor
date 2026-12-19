SELECT  P.title
FROM {{schema}}.Posts P, {{schema}}.PostTags Pt, {{schema}}.Tags T
WHERE P.Id = Pt.PostId
AND T.Id = Pt.TagId
AND T.TagName = @tags
AND P.Tags LIKE ('<%' + @tag2 + '%>')
AND P.PostTypeId = 1
AND P.ClosedDate IS NULL
