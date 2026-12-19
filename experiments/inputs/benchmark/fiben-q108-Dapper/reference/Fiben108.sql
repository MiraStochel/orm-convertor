SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, oIndustrySectorClassifier.HASFORMALNAME AS oIndustrySectorClassifier_hasFormalName
FROM {{schema}}.CORPORATION oCorporation
INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier ON oCorporation.ISCLASSIFIEDBY=oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
WHERE oIndustrySectorClassifier.HASFORMALNAME NOT IN (
    SELECT oInnerIndustrySectorClassifier.HASFORMALNAME AS oInnerIndustrySectorClassifier_hasFormalName
    FROM {{schema}}.CORPORATION oInnerCorporation
    INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oInnerIndustrySectorClassifier ON oInnerCorporation.ISCLASSIFIEDBY=oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
    WHERE oInnerCorporation.HASLEGALNAME = 'Microsoft'
)
