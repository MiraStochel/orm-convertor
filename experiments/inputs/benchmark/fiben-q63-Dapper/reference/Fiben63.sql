SELECT oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oFinancialMarket.HASNAME AS oFinancialMarket_hasName, FinancialInstrument1.ISTRANSFERABLE AS oSecurity_isTransferable
FROM {{schema}}.SECURITY oSecurity
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecurity.SECURITYID=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON oSecurity.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN {{schema}}.FINANCIALINSTRUMENT FinancialInstrument1 ON oSecurity.SECURITYID=FinancialInstrument1.FINANCIALINSTRUMENTID
WHERE oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
