SELECT oEmailAddress.HASVALUE AS oEmailAddress_hasValue
FROM {{schema}}.POSTALADDRESS oPostalAddress
INNER JOIN {{schema}}.COUNTRY Country1 ON oPostalAddress.HASCOUNTRY=Country1.COUNTRYID
INNER JOIN {{schema}}.PERSON oPerson ON Country1.COUNTRYID=oPerson.HASPLACEOFBIRTH
INNER JOIN {{schema}}.AUTONOMOUSAGENT AutonomousAgent1 ON oPerson.PERSONID=AutonomousAgent1.AUTONOMOUSAGENTID
INNER JOIN {{schema}}.ADDRESS Address1 ON AutonomousAgent1.AUTONOMOUSAGENTID=Address1.ISINDEXTO
INNER JOIN {{schema}}.VIRTUALADDRESS VirtualAddress1 ON Address1.VIRTUALADDRESS=VirtualAddress1.VIRTUALADDRESSID
INNER JOIN {{schema}}.EMAILADDRESS oEmailAddress ON VirtualAddress1.VIRTUALADDRESSID=oEmailAddress.EMAILADDRESSID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oPerson.PERSONID=oFinancialServiceAccount.ISOWNEDBY
WHERE oPostalAddress.HASSTATE = 'Texas'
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
WHERE oInnerCorporation.HASLEGALNAME = 'Alphabet Inc.'
  AND oInnerContract.HASEFFECTIVEDATE >= '2011-01-01 00:00:00.000'
  AND oInnerContract.HASEFFECTIVEDATE <= '2100-12-31 00:00:00.000'
