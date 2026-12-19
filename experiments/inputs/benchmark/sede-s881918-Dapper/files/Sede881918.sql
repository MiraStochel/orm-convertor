WITH  post AS(SELECT DATEPART(HH, CreationDate) AS Hour, PostTypeId AS Id FROM {{schema}}.Posts WHERE DATEPART(YYYY, CreationDate) = @year)
    , data AS(SELECT Hour, Id, COUNT(*) AS Num FROM post GROUP BY Id, Hour)
    , totals AS(SELECT COUNT(*) AS Num, Id FROM post GROUP BY Id)
SELECT Hour, PostTypes.Name, data.Num * 1. / totals.Num AS Activity FROM data JOIN totals ON data.Id = totals.Id JOIN {{schema}}.PostTypes ON data.Id = PostTypes.Id ORDER BY PostTypes.Id, Hour;
