SELECT Person1.HASPERSONNAME AS oContractParty_hasPersonName, oContract.HASEXPIRATIONDATE AS oContract_hasExpirationDate, oContract.HASEFFECTIVEDATE AS oContract_hasEffectiveDate, oContract.HASTITLE AS oContract_hasTitle, oContract.HASPOSITION AS oContract_hasPosition
FROM {{schema}}.CONTRACT oContract
INNER JOIN {{schema}}.CONTRACTPARTY oContractParty ON oContract.HASCONTRACTPARTY=oContractParty.CONTRACTPARTYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON oContract.ISMANAGEDBY=oCorporation.CORPORATIONID
INNER JOIN {{schema}}.PERSON Person1 ON oContractParty.CONTRACTPARTYID=Person1.PERSONID
WHERE oContract.HASPOSITION = 'Officer'
  AND oCorporation.HASLEGALNAME = 'International Business Machines Corporation'
  AND YEAR(oContract.HASEFFECTIVEDATE) = (
    SELECT YEAR(oInnerContract.HASEFFECTIVEDATE)
    FROM {{schema}}.CONTRACT oInnerContract
    INNER JOIN {{schema}}.CONTRACTPARTY oInnerContractParty ON oInnerContract.HASCONTRACTPARTY=oInnerContractParty.CONTRACTPARTYID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON oInnerContract.ISMANAGEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.PERSON innerPerson1 ON oInnerContractParty.CONTRACTPARTYID=innerPerson1.PERSONID
    WHERE oInnerContract.HASPOSITION = 'Officer'
      AND oInnerCorporation.HASLEGALNAME = 'International Business Machines Corporation'
      AND innerPerson1.HASPERSONNAME = 'Prakash Strater'
)
