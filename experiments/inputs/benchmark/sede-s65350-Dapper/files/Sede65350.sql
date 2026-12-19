SELECT  COUNT(*) as AnsweredVolume,
DATEPART(year, P.CreationDate) as [Year], 
DATEPART(month, P.CreationDate) as Month
FROM {{schema}}.[Posts] as P
WHERE (Tags like '%<php%'
or Tags like '%<cakephp%'
or Tags like '%<amfphp>%'
or Tags like '%<jqgrid-php>%'
or Tags like '%<easyphp>%'
or Tags like '%<fuelphp>%'
or Tags like '%<ffmpeg-php>%'
or Tags like '%<firephp>%'
or Tags like '%<suphp>%'
or Tags like '%<mod-php>%') 
and PostTypeId = 1 
and CommunityOwnedDate is null and ClosedDate is null
and AcceptedAnswerId > 0
GROUP by DATEPART(YEAR, P.CreationDate), DATEPART(MONTH, P.CreationDate)
ORDER by [Year], Month
