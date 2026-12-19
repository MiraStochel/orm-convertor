SELECT  Tags.TagName
FROM {{schema}}.Tags
WHERE Tags.Count <= @MaxOccurences
AND NOT EXISTS(SELECT Id FROM {{schema}}.TagSynonyms WHERE SourceTagName = Tags.TagName);
