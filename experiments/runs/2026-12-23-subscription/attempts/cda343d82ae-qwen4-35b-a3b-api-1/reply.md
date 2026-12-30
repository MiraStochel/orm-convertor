FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long DefinitionId { get; set; }
    public long HistoryId { get; set; }
    public string MaintenanceState { get; set; }
    public long OriginalTimestamp { get; set; }
    public long LatestTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; }
    public string Firmness { get; set; }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public long ClusterId { get; set; }
    public string DefinitionName { get; set; }
    public string ServiceName { get; set; }
    public string? ComponentName { get; set; }
    public string Scope { get; set; }
    public string? Label { get; set; }
    public string? HelpURL { get; set; }
    public string? Description { get; set; }
    public short Enabled { get; set; }
    public int ScheduleInterval { get; set; }
    public string SourceType { get; set; }
    public string Source { get; set; }
    public string Hash { get; set; }
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; }
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long GroupId { get; set; }
    public long ClusterId { get; set; }
    public string GroupName { get; set; }
    public short IsDefault { get; set; }
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long AlertId { get; set; }
    public long ClusterId { get; set; }
    public long AlertDefinitionId { get; set; }
    public string ServiceName { get; set; }
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string? AlertInstance { get; set; }
    public long AlertTimestamp { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; }
    public string? AlertText { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public string NotifyState { get; set; }
    public string Uuid { get; set; }
    public long HistoryId { get; set; }
    public long TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string TargetName { get; set; }
    public string NotificationType { get; set; }
    public string? Properties { get; set; }
    public string? Description { get; set; }
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId";

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId,
                   ac.definition_id AS DefinitionId,
                   ac.history_id AS HistoryId,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad";

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_id IN @definitionIds";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId,
                   ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName,
                   ad.scope AS Scope,
                   ad.label AS Label,
                   ad.help_url AS HelpURL,
                   ad.description AS Description,
                   ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval,
                   ad.source_type AS SourceType,
                   ad.alert_source AS Source,
                   ad.hash AS Hash,
                   ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag";

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_id IN @groupIds";

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId,
                   ah.cluster_id AS ClusterId,
                   ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName,
                   ah.component_name AS ComponentName,
                   ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance,
                   ah.alert_timestamp AS AlertTimestamp,
                   ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState,
                   ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah";

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId,
                   ah.cluster_id AS ClusterId,
                   ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName,
                   ah.component_name AS ComponentName,
                   ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance,
                   ah.alert_timestamp AS AlertTimestamp,
                   ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState,
                   ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId,
                   ah.cluster_id AS ClusterId,
                   ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName,
                   ah.component_name AS ComponentName,
                   ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance,
                   ah.alert_timestamp AS AlertTimestamp,
                   ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState,
                   ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_state IN @alertStates";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId,
                   ah.cluster_id AS ClusterId,
                   ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName,
                   ah.component_name AS ComponentName,
                   ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance,
                   ah.alert_timestamp AS AlertTimestamp,
                   ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState,
                   ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId,
                   ah.cluster_id AS ClusterId,
                   ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName,
                   ah.component_name AS ComponentName,
                   ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance,
                   ah.alert_timestamp AS AlertTimestamp,
                   ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState,
                   ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    public static List<long> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";

        return connection.Query<long>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId,
                   ah.cluster_id AS ClusterId,
                   ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName,
                   ah.component_name AS ComponentName,
                   ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance,
                   ah.alert_timestamp AS AlertTimestamp,
                   ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState,
                   ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp >= @afterDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    public static List<long> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ah.alert_id
            FROM {{schema}}.alert_history AS ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id";

        return connection.Query<long>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId,
                   an.notify_state AS NotifyState,
                   an.uuid AS Uuid,
                   an.history_id AS HistoryId,
                   an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an";

        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId,
                   an.notify_state AS NotifyState,
                   an.uuid AS Uuid,
                   an.history_id AS HistoryId,
                   an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id";

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId,
                   an.notify_state AS NotifyState,
                   an.uuid AS Uuid,
                   an.history_id AS HistoryId,
                   an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.uuid = @uuid";

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId,
                   an.notify_state AS NotifyState,
                   an.uuid AS Uuid,
                   an.history_id AS HistoryId,
                   an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.history_id IN @historyIds";

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId,
                   tgt.target_name AS TargetName,
                   tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties,
                   tgt.description AS Description,
                   tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt";

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId,
                   tgt.target_name AS TargetName,
                   tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties,
                   tgt.description AS Description,
                   tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.is_global = 1";

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId,
                   tgt.target_name AS TargetName,
                   tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties,
                   tgt.description AS Description,
                   tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.target_name = @targetName";

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId,
                   tgt.target_name AS TargetName,
                   tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties,
                   tgt.description AS Description,
                   tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.target_id IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated to me anywhere in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input files carry the Java package org.apache.ambari.server.orm.entities, so every translated file uses the file-scoped namespace org.apache.ambari.server.orm.entities;.",
    "One entity file per input entity file, named after the input file with a .cs extension; entity classes keep the input class names.",
    "Each JPQL @NamedQuery became one query file named <EntityName><QueryName>Query.cs, holding one public static class of the same name and one public static method named after the part of the named-query name after the dot with its first letter capitalized (AlertCurrentEntity.findAll -> AlertCurrentEntityFindAllQuery.FindAll). Query parameter names are the JPQL named-parameter names unchanged (:clusterId -> @clusterId / long clusterId).",
    "Since Dapper runs with DefaultTypeMap.MatchNamesWithUnderscores = false, snake_case columns would not bind to PascalCase properties, so every entity SELECT lists each mapped column with an explicit alias equal to the property name (SELECT * is never used).",
    "Property names are the Java field names in PascalCase (help_url -> HelpURL, alert_source -> Source).",
    "Numeric property types follow the SQL column types rather than the Java field types where the two disagree: BIGINT -> long, INTEGER -> int, SMALLINT -> short. That affects alert_definition.enabled, alert_definition.ignore_host and alert_group.is_default, which are SMALLINT in the database but Integer in Java. Dapper cannot unbox a numeric column into a bool, so the boolean accessors getEnabled/isHostIgnored/isRepeatToleranceEnabled/isDefault/isGlobal/isEnabled are represented by their underlying numeric property; the Java field initializers (\"OFF\", \"HARD\", 0, 1) are dropped because the classes are pure read-models.",
    "Association properties with no column of their own (alertHistory/alertDefinition references, alertGroups, alertDefinitions, alertTargets, alertNotices) are not translated; Dapper has no equivalent and the named queries never select them. Every JPQL path that crosses an association became an INNER JOIN.",
    "The joins never multiply rows: alert_current.history_id is UNIQUE and references alert_history.alert_id, and alert_history.alert_definition_id references the primary key alert_definition.definition_id, exactly as the foreign keys in the database guarantee.",
    "alert.alertDefinition.definitionId and alert.alertDefinition.enabled are tested against alert_current.definition_id (the join column is the referenced primary key). FindByDefinitionId still names alert_definition in an INNER JOIN, and FindDisabled joins alert_definition, because EclipseLink would resolve the association path the same way and the row sets are identical.",
    "AlertNoticeEntity gained a TargetId property: the source reaches alert_notice.target_id only through the alertTarget association, and mapping the whole table needed a scalar property for it. It is the only property not present as a field in the input.",
    "IN parameters (inlist, alertStates, definitionIds, groupIds, targetIds, historyIds) are typed IEnumerable<string>/IEnumerable<long> and passed straight to Dapper, which expands a collection parameter into an IN list.",
    "The two queries that select a single column (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<long> via connection.Query<long> instead of List<dynamic>, so the returned elements are the alert ids themselves and the rows compare equal to the source query's results.",
    "Legacy TEXT columns (alert_definition.alert_source, alert_definition.description, alert_history.alert_text, alert_current.latest_text, alert_target.properties) are typed string / string? according to nullability.",
    "The ORDER BY clauses of the source queries are kept verbatim (AlertNoticeEntity.findByState, AlertHistoryEntity.findHistoryIdsByDefinitionId); no ORDER BY was added anywhere else, because EclipseLink does not guarantee order for the other queries.",
    "EclipseLink-only concerns are not translated: @TableGenerator sequences over ambari_sequences, query hints and the query results cache, cascade/equals/hashCode/toString behaviour, and @PreRemove callbacks. ambari_sequences is not mapped because no query reads it.",
    "No tool, repository, file or outside context was used; everything above comes from this message alone."
  ]
}
```