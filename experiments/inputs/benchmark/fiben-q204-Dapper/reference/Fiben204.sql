SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL AS oRevenue_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE AS oRevenue_hasMetricValue, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, oElementOfFinancialStatement.HASMETRICSTARTQUARTER AS oElementOfFinancialStatement_hasMetricStartQuarter
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oRevenue.REVENUEID=oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
  AND oElementOfFinancialStatement.HASMETRICVALUE < (
    SELECT oInnerElementOfFinancialStatement.HASMETRICVALUE AS oInnerRevenue_hasMetricValue
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement ON oInnerRevenue.REVENUEID=oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON oinnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
      AND oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
      AND oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
      AND oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
      AND oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
      AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
)
