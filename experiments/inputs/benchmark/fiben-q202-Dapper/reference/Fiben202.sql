SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oHolding.HASCOUNT AS oHolding_hasCount, oHolding.HASDESCRIPTION AS oHolding_hasDescription
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON Security1.ISPROVIDEDBY=oCorporation.CORPORATIONID
  AND oCorporation.HASLEGALNAME IN (
    SELECT oInnerCorporation.HASLEGALNAME AS oInnerCorporation_HASLEGALNAME
    FROM {{schema}}.CONTRACT oInnerContract
    INNER JOIN {{schema}}.CONTRACTPARTY oInnerContractParty ON oInnerContract.HASCONTRACTPARTY=oInnerContractParty.CONTRACTPARTYID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON oInnerContract.ISMANAGEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.PERSON innerPerson1 ON oInnerContractParty.CONTRACTPARTYID=innerPerson1.PERSONID
    WHERE innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME
      AND oInnerContract.HASPOSITION='Officer'
)
