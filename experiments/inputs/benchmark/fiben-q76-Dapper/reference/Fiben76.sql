SELECT oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oFinancialMarket.HASNAME AS oFinancialMarket_hasName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN {{schema}}.SECURITY oSecurity ON oListedSecurity.LISTEDSECURITYID=oSecurity.SECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON oSecurity.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
WHERE oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
