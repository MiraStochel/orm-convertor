SELECT oContract.HASEFFECTIVEDATE AS oContract_hasEffectiveDate, Person1.HASPERSONNAME AS oContractParty_hasPersonName
FROM {{schema}}.CONTRACT oContract
INNER JOIN {{schema}}.CONTRACTPARTY oContractParty ON oContract.HASCONTRACTPARTY=oContractParty.CONTRACTPARTYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON oContract.ISMANAGEDBY=oCorporation.CORPORATIONID
INNER JOIN {{schema}}.PERSON Person1 ON oContractParty.CONTRACTPARTYID=Person1.PERSONID
WHERE oCorporation.HASLEGALNAME = 'Synopsys'
  AND oContract.HASEFFECTIVEDATE >= '2010-01-01 00:00:00.000'
  AND oContract.HASEFFECTIVEDATE <= '2100-12-31 00:00:00.000'
