SELECT oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT > (
    SELECT oInnerMonetaryAmount.HASAMOUNT AS oInnerMonetaryAmount_hasAmount
    FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
    INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
    INNER JOIN {{schema}}.SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID=oInnerSecurity.SECURITYID
    INNER JOIN {{schema}}.FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON=oInnerFinancialMarket.FINANCIALMARKETID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
)
