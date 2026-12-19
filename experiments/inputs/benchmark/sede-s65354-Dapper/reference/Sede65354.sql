SELECT  COUNT(*) as AnsweredVolume,
DATEPART(year, P.CreationDate) as Year, 
DATEPART(month, P.CreationDate) as Month
FROM {{schema}}.Posts as P
WHERE (Tags like '%<flash%'
or Tags like '%<open-flash-chart>%'
or Tags like '%<usb-flash-drive>%'
or Tags like '%<adobe-flash-cs3>%'
or Tags like '%<openflashchart2>%'
or Tags like '%<embedded-flashplayer>%'
or Tags like '%<axshockwaveflash>%'
or Tags like '%<openflashchart>%'
or Tags like '%<rails-flash>%') 
and PostTypeId = 1 
and CommunityOwnedDate is null and ClosedDate is null
and AcceptedAnswerId > 0
GROUP by DATEPART(YEAR, P.CreationDate), DATEPART(MONTH, P.CreationDate)
ORDER by Year, Month
