SELECT  TOP 500
*
FROM {{schema}}.Badges
WHERE Name IN ('Copy Editor', 'Electorate', 'Fanatic', 'Illuminator', 'Legendary', 'Marshal', 'Socratic')
   OR Name IN ('Archaeologist', 'Civic Duty', 'Deputy', 'Enthusiast', 'Epic', 'Inquisitive', 'Necromancer', 'Refiner', 'Research Assistant', 'Sportsmanship', 'Strunk & White')
