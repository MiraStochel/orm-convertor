SELECT oElementOfFinancialStatement.HASMETRICVALUE AS oRevenue_hasMetricValue, oFinancialReport.HASUNIQUEIDENTIFIER AS oFinancialReport_hasUniqueIdentifier, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, oElementOfFinancialStatement.HASMETRICYEARFISCAL AS oRevenue_hasMetricYearFiscal
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oRevenue.REVENUEID=oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT oFinancialReport ON ElementsOfFinancialReport1.ISMEMBEROF=oFinancialReport.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON oFinancialReport.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE oCorporation.HASLEGALNAME = 'International Business Machines Corporation'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2015
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
ORDER BY oFinancialReport.HASUNIQUEIDENTIFIER
