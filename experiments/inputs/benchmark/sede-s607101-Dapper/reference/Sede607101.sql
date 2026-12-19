SELECT  P.title, P.tags, P.creationdate
FROM {{schema}}.Posts P, {{schema}}.PostTags Pt, {{schema}}.Tags T
WHERE P.Id = Pt.PostId
AND T.Id = Pt.TagId
AND T.TagName = @tags
AND T.TagName <>@tags2
