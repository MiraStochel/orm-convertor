SELECT oContract.HASEXPIRATIONDATE AS oContract_hasExpirationDate, oContract.HASEFFECTIVEDATE AS oContract_hasEffectiveDate, oContract.HASTITLE AS oContract_hasTitle, oContract.HASPOSITION AS oContract_hasPosition
FROM {{schema}}.CONTRACT oContract
INNER JOIN {{schema}}.CONTRACTPARTY oContractParty ON oContract.HASCONTRACTPARTY=oContractParty.CONTRACTPARTYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON oContract.ISMANAGEDBY=oCorporation.CORPORATIONID
INNER JOIN {{schema}}.PERSON Person1 ON oContractParty.CONTRACTPARTYID=Person1.PERSONID
WHERE Person1.HASPERSONNAME = 'Yakov Lugannani'
  AND oCorporation.HASLEGALNAME = 'Synopsys'
