SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
FROM {{schema}}.CORPORATION oOuterCorporation
WHERE oOuterCorporation.HASLEGALNAME IN (
    SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
    FROM {{schema}}.EXPENSE oExpense
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oExpense.EXPENSEID=oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
    WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
      AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
      AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2016
      AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
    GROUP BY oCorporation.HASLEGALNAME
    HAVING MAX(oElementOfFinancialStatement.HASMETRICVALUE) < 1.0E5)
