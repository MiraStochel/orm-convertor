SELECT oContract.HASEXPIRATIONDATE AS oContract_hasExpirationDate, oContract.HASEFFECTIVEDATE AS oContract_hasEffectiveDate, oContract.HASTITLE AS oContract_hasTitle, oContract.HASPOSITION AS oContract_hasPosition, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
FROM {{schema}}.CONTRACT oContract
INNER JOIN {{schema}}.CORPORATION oCorporation ON oContract.ISMANAGEDBY=oCorporation.CORPORATIONID
WHERE oCorporation.HASLEGALNAME IN ('Microsoft', 'International Business Machines Corporation')
  AND oContract.HASPOSITION = 'Officer'
