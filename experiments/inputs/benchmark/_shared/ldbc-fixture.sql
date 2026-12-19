IF DB_ID(N'ExperimentsLdbc') IS NULL THROW 50000, N'The data set ldbc-snb-interactive-v1-sf1 is not loaded into this server: bash datasets/load.sh ldbc', 1;
GO
IF NOT EXISTS (SELECT 1 FROM [ExperimentsLdbc].sys.extended_properties WHERE class = 0 AND name = N'experiments.dataset' AND CAST(value AS NVARCHAR(200)) = N'ldbc-snb-interactive-v1-sf1')
    THROW 50000, N'The data set ldbc-snb-interactive-v1-sf1 is not loaded into this server: bash datasets/load.sh ldbc', 1;
GO
CREATE SYNONYM [{{schema}}].[Forum] FOR [ExperimentsLdbc].[dbo].[Forum];
CREATE SYNONYM [{{schema}}].[Forum_hasMember_Person] FOR [ExperimentsLdbc].[dbo].[Forum_hasMember_Person];
CREATE SYNONYM [{{schema}}].[Forum_hasTag_Tag] FOR [ExperimentsLdbc].[dbo].[Forum_hasTag_Tag];
CREATE SYNONYM [{{schema}}].[Message] FOR [ExperimentsLdbc].[dbo].[Message];
CREATE SYNONYM [{{schema}}].[Message_hasTag_Tag] FOR [ExperimentsLdbc].[dbo].[Message_hasTag_Tag];
CREATE SYNONYM [{{schema}}].[Organisation] FOR [ExperimentsLdbc].[dbo].[Organisation];
CREATE SYNONYM [{{schema}}].[Person] FOR [ExperimentsLdbc].[dbo].[Person];
CREATE SYNONYM [{{schema}}].[Person_email_EmailAddress] FOR [ExperimentsLdbc].[dbo].[Person_email_EmailAddress];
CREATE SYNONYM [{{schema}}].[Person_hasInterest_Tag] FOR [ExperimentsLdbc].[dbo].[Person_hasInterest_Tag];
CREATE SYNONYM [{{schema}}].[Person_knows_Person] FOR [ExperimentsLdbc].[dbo].[Person_knows_Person];
CREATE SYNONYM [{{schema}}].[Person_likes_Message] FOR [ExperimentsLdbc].[dbo].[Person_likes_Message];
CREATE SYNONYM [{{schema}}].[Person_speaks_Language] FOR [ExperimentsLdbc].[dbo].[Person_speaks_Language];
CREATE SYNONYM [{{schema}}].[Person_studyAt_University] FOR [ExperimentsLdbc].[dbo].[Person_studyAt_University];
CREATE SYNONYM [{{schema}}].[Person_workAt_Company] FOR [ExperimentsLdbc].[dbo].[Person_workAt_Company];
CREATE SYNONYM [{{schema}}].[Place] FOR [ExperimentsLdbc].[dbo].[Place];
CREATE SYNONYM [{{schema}}].[Tag] FOR [ExperimentsLdbc].[dbo].[Tag];
CREATE SYNONYM [{{schema}}].[TagClass] FOR [ExperimentsLdbc].[dbo].[TagClass];
GO
