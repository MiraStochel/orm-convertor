IF DB_ID(N'ExperimentsSede') IS NULL THROW 50000, N'The data set dba.stackexchange.com-2024-04-06 is not loaded into this server: bash datasets/load.sh sede', 1;
GO
IF NOT EXISTS (SELECT 1 FROM [ExperimentsSede].sys.extended_properties WHERE class = 0 AND name = N'experiments.dataset' AND CAST(value AS NVARCHAR(200)) = N'dba.stackexchange.com-2024-04-06')
    THROW 50000, N'The data set dba.stackexchange.com-2024-04-06 is not loaded into this server: bash datasets/load.sh sede', 1;
GO
CREATE SYNONYM [{{schema}}].[Badges] FOR [ExperimentsSede].[dbo].[Badges];
CREATE SYNONYM [{{schema}}].[CloseAsOffTopicReasonTypes] FOR [ExperimentsSede].[dbo].[CloseAsOffTopicReasonTypes];
CREATE SYNONYM [{{schema}}].[CloseReasonTypes] FOR [ExperimentsSede].[dbo].[CloseReasonTypes];
CREATE SYNONYM [{{schema}}].[Comments] FOR [ExperimentsSede].[dbo].[Comments];
CREATE SYNONYM [{{schema}}].[FlagTypes] FOR [ExperimentsSede].[dbo].[FlagTypes];
CREATE SYNONYM [{{schema}}].[PendingFlags] FOR [ExperimentsSede].[dbo].[PendingFlags];
CREATE SYNONYM [{{schema}}].[PostFeedback] FOR [ExperimentsSede].[dbo].[PostFeedback];
CREATE SYNONYM [{{schema}}].[PostHistory] FOR [ExperimentsSede].[dbo].[PostHistory];
CREATE SYNONYM [{{schema}}].[PostHistoryTypes] FOR [ExperimentsSede].[dbo].[PostHistoryTypes];
CREATE SYNONYM [{{schema}}].[PostLinks] FOR [ExperimentsSede].[dbo].[PostLinks];
CREATE SYNONYM [{{schema}}].[PostNotices] FOR [ExperimentsSede].[dbo].[PostNotices];
CREATE SYNONYM [{{schema}}].[PostNoticeTypes] FOR [ExperimentsSede].[dbo].[PostNoticeTypes];
CREATE SYNONYM [{{schema}}].[Posts] FOR [ExperimentsSede].[dbo].[Posts];
CREATE SYNONYM [{{schema}}].[PostsWithDeleted] FOR [ExperimentsSede].[dbo].[PostsWithDeleted];
CREATE SYNONYM [{{schema}}].[PostTags] FOR [ExperimentsSede].[dbo].[PostTags];
CREATE SYNONYM [{{schema}}].[PostTypes] FOR [ExperimentsSede].[dbo].[PostTypes];
CREATE SYNONYM [{{schema}}].[ReviewRejectionReasons] FOR [ExperimentsSede].[dbo].[ReviewRejectionReasons];
CREATE SYNONYM [{{schema}}].[ReviewTaskResults] FOR [ExperimentsSede].[dbo].[ReviewTaskResults];
CREATE SYNONYM [{{schema}}].[ReviewTaskResultTypes] FOR [ExperimentsSede].[dbo].[ReviewTaskResultTypes];
CREATE SYNONYM [{{schema}}].[ReviewTasks] FOR [ExperimentsSede].[dbo].[ReviewTasks];
CREATE SYNONYM [{{schema}}].[ReviewTaskStates] FOR [ExperimentsSede].[dbo].[ReviewTaskStates];
CREATE SYNONYM [{{schema}}].[ReviewTaskTypes] FOR [ExperimentsSede].[dbo].[ReviewTaskTypes];
CREATE SYNONYM [{{schema}}].[SuggestedEdits] FOR [ExperimentsSede].[dbo].[SuggestedEdits];
CREATE SYNONYM [{{schema}}].[SuggestedEditVotes] FOR [ExperimentsSede].[dbo].[SuggestedEditVotes];
CREATE SYNONYM [{{schema}}].[Tags] FOR [ExperimentsSede].[dbo].[Tags];
CREATE SYNONYM [{{schema}}].[TagSynonyms] FOR [ExperimentsSede].[dbo].[TagSynonyms];
CREATE SYNONYM [{{schema}}].[Users] FOR [ExperimentsSede].[dbo].[Users];
CREATE SYNONYM [{{schema}}].[Votes] FOR [ExperimentsSede].[dbo].[Votes];
CREATE SYNONYM [{{schema}}].[VoteTypes] FOR [ExperimentsSede].[dbo].[VoteTypes];
GO
