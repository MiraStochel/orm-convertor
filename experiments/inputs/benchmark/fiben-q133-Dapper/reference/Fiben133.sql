SELECT oEmailAddress.HASVALUE AS oEmailAddress_hasValue
FROM {{schema}}.EMAILADDRESS oEmailAddress
INNER JOIN {{schema}}.VIRTUALADDRESS VirtualAddress1 ON oEmailAddress.EMAILADDRESSID=VirtualAddress1.VIRTUALADDRESSID
INNER JOIN {{schema}}.ADDRESS Address1 ON VirtualAddress1.VIRTUALADDRESSID=Address1.VIRTUALADDRESS
INNER JOIN {{schema}}.AUTONOMOUSAGENT AutonomousAgent1 ON Address1.ISINDEXTO=AutonomousAgent1.AUTONOMOUSAGENTID
INNER JOIN {{schema}}.PERSON oPerson ON AutonomousAgent1.AUTONOMOUSAGENTID=oPerson.PERSONID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oPerson.PERSONID=oFinancialServiceAccount.ISOWNEDBY
INNER JOIN {{schema}}.HOLDING oHolding ON oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID=oHolding.ISHELDBY
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oListedSecurity.HASTICKERSYMBOL = 'ADBE'
UNION
SELECT oInnerEmailAddress.HASVALUE AS oInnerEmailAddress_hasValue
FROM {{schema}}.EMAILADDRESS oInnerEmailAddress
INNER JOIN {{schema}}.VIRTUALADDRESS innerVirtualAddress1 ON oInnerEmailAddress.EMAILADDRESSID=innerVirtualAddress1.VIRTUALADDRESSID
INNER JOIN {{schema}}.ADDRESS innerAddress1 ON innerVirtualAddress1.VIRTUALADDRESSID=innerAddress1.VIRTUALADDRESS
INNER JOIN {{schema}}.AUTONOMOUSAGENT innerAutonomousAgent1 ON innerAddress1.ISINDEXTO=innerAutonomousAgent1.AUTONOMOUSAGENTID
INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerAutonomousAgent1.AUTONOMOUSAGENTID=oInnerCorporation.CORPORATIONID
INNER JOIN {{schema}}.CONTRACT oInnerContract ON oInnerCorporation.CORPORATIONID=oInnerContract.ISMANAGEDBY
INNER JOIN {{schema}}.CONTRACTPARTY oInnerContractParty ON oInnerContract.HASCONTRACTPARTY=oInnerContractParty.CONTRACTPARTYID
INNER JOIN {{schema}}.PERSON innerPerson1 ON oInnerContractParty.CONTRACTPARTYID=innerPerson1.PERSONID
WHERE oInnerCorporation.HASLEGALNAME = 'Microsoft'
  AND oInnerContract.HASEFFECTIVEDATE >= '2019-01-01 00:00:00.000'
  AND oInnerContract.HASEFFECTIVEDATE <= '2019-12-31 00:00:00.000'
