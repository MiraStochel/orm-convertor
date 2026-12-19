SELECT MAX(oElementOfFinancialStatement.HASMETRICVALUE) AS AggResult1
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oRevenue.REVENUEID=oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2017
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2017
