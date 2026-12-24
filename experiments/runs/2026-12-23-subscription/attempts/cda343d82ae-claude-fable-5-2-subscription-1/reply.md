FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }
    public long historyId { get; set; }
    public long definitionId { get; set; }
    public long latestTimestamp { get; set; }
    public string maintenanceState { get; set; } = null!;
    public long originalTimestamp { get; set; }
    public string? latestText { get; set; }
    public long occurrences { get; set; }
    public string firmness { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long definitionId { get; set; }
    public string source { get; set; } = null!;
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string definitionName { get; set; } = null!;
    public string? label { get; set; }
    public string? helpURL { get; set; }
    public string? description { get; set; }
    public string scope { get; set; } = null!;
    public short enabled { get; set; }
    public string hash { get; set; } = null!;
    public int scheduleInterval { get; set; }
    public string serviceName { get; set; } = null!;
    public string sourceType { get; set; } = null!;
    public short ignoreHost { get; set; }
    public int repeatTolerance { get; set; }
    public short repeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long groupId { get; set; }
    public long clusterId { get; set; }
    public string groupName { get; set; } = null!;
    public short isDefault { get; set; }
    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long alertId { get; set; }
    public string? alertInstance { get; set; }
    public string? alertLabel { get; set; }
    public string alertState { get; set; } = null!;
    public string? alertText { get; set; }
    public long alertTimestamp { get; set; }
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string? hostName { get; set; }
    public string serviceName { get; set; } = null!;
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public string notifyState { get; set; } = null!;
    public string uuid { get; set; } = null!;
    public long historyId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long targetId { get; set; }
    public string? description { get; set; }
    public string notificationType { get; set; } = null!;
    public string? properties { get; set; }
    public string targetName { get; set; } = null!;
    public short isGlobal { get; set; }
    public short isEnabled { get; set; }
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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            WHERE h.[cluster_id] = @clusterId";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = alert.[definition_id]
            WHERE d.[definition_id] = @definitionId";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = h.[alert_definition_id]
            WHERE h.[cluster_id] = @clusterId
              AND h.[service_name] = @serviceName
              AND d.[scope] IN @inlist";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = h.[alert_definition_id]
            WHERE h.[cluster_id] = @clusterId
              AND d.[definition_name] = @definitionName
              AND h.[host_name] = @hostName";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = h.[alert_definition_id]
            WHERE h.[cluster_id] = @clusterId
              AND d.[definition_name] = @definitionName
              AND h.[host_name] IS NULL";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            WHERE h.[service_name] = @serviceName
              AND h.[component_name] = @componentName
              AND h.[host_name] = @hostName";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            WHERE h.[host_name] = @hostName";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = alert.[history_id]
            WHERE h.[service_name] = @serviceName";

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
    public static List<AlertCurrentEntity> AlertCurrentEntityFindDisabled(IDbConnection connection)
    {
        const string sql = @"
            SELECT alert.[alert_id] AS [alertId],
                   alert.[history_id] AS [historyId],
                   alert.[definition_id] AS [definitionId],
                   alert.[latest_timestamp] AS [latestTimestamp],
                   alert.[maintenance_state] AS [maintenanceState],
                   alert.[original_timestamp] AS [originalTimestamp],
                   alert.[latest_text] AS [latestText],
                   alert.[occurrences] AS [occurrences],
                   alert.[firmness] AS [firmness]
            FROM [{{schema}}].[alert_current] AS alert
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = alert.[definition_id]
            WHERE d.[enabled] = 0";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[cluster_id] = @clusterId";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[cluster_id] = @clusterId
              AND ad.[enabled] = 1";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[definition_name] = @definitionName
              AND ad.[cluster_id] = @clusterId";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[service_name] = @serviceName
              AND ad.[cluster_id] = @clusterId";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[service_name] = @serviceName
              AND ad.[component_name] = @componentName
              AND ad.[cluster_id] = @clusterId";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[definition_id] IN @definitionIds";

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
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM [{{schema}}].[alert_definition] AS ad
            WHERE ad.[cluster_id] = @clusterId
              AND ad.[source_type] = @sourceType";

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
    public static List<AlertGroupEntity> AlertGroupEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT alertGroup.[group_id] AS [groupId],
                   alertGroup.[cluster_id] AS [clusterId],
                   alertGroup.[group_name] AS [groupName],
                   alertGroup.[is_default] AS [isDefault],
                   alertGroup.[service_name] AS [serviceName]
            FROM [{{schema}}].[alert_group] AS alertGroup";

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
    public static List<AlertGroupEntity> AlertGroupEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT alertGroup.[group_id] AS [groupId],
                   alertGroup.[cluster_id] AS [clusterId],
                   alertGroup.[group_name] AS [groupName],
                   alertGroup.[is_default] AS [isDefault],
                   alertGroup.[service_name] AS [serviceName]
            FROM [{{schema}}].[alert_group] AS alertGroup
            WHERE alertGroup.[cluster_id] = @clusterId";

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
    public static List<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
            SELECT alertGroup.[group_id] AS [groupId],
                   alertGroup.[cluster_id] AS [clusterId],
                   alertGroup.[group_name] AS [groupName],
                   alertGroup.[is_default] AS [isDefault],
                   alertGroup.[service_name] AS [serviceName]
            FROM [{{schema}}].[alert_group] AS alertGroup
            WHERE alertGroup.[group_name] = @groupName
              AND alertGroup.[cluster_id] = @clusterId";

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
    public static List<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
            SELECT alertGroup.[group_id] AS [groupId],
                   alertGroup.[cluster_id] AS [clusterId],
                   alertGroup.[group_name] AS [groupName],
                   alertGroup.[is_default] AS [isDefault],
                   alertGroup.[service_name] AS [serviceName]
            FROM [{{schema}}].[alert_group] AS alertGroup
            WHERE alertGroup.[cluster_id] = @clusterId
              AND alertGroup.[service_name] = @serviceName
              AND alertGroup.[is_default] = 1";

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
    public static List<AlertGroupEntity> AlertGroupEntityFindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
            SELECT alertGroup.[group_id] AS [groupId],
                   alertGroup.[cluster_id] AS [clusterId],
                   alertGroup.[group_name] AS [groupName],
                   alertGroup.[is_default] AS [isDefault],
                   alertGroup.[service_name] AS [serviceName]
            FROM [{{schema}}].[alert_group] AS alertGroup
            WHERE alertGroup.[group_id] IN @groupIds";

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
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId],
                   alertHistory.[alert_instance] AS [alertInstance],
                   alertHistory.[alert_label] AS [alertLabel],
                   alertHistory.[alert_state] AS [alertState],
                   alertHistory.[alert_text] AS [alertText],
                   alertHistory.[alert_timestamp] AS [alertTimestamp],
                   alertHistory.[cluster_id] AS [clusterId],
                   alertHistory.[component_name] AS [componentName],
                   alertHistory.[host_name] AS [hostName],
                   alertHistory.[service_name] AS [serviceName],
                   alertHistory.[alert_definition_id] AS [alertDefinitionId]
            FROM [{{schema}}].[alert_history] AS alertHistory";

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
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId],
                   alertHistory.[alert_instance] AS [alertInstance],
                   alertHistory.[alert_label] AS [alertLabel],
                   alertHistory.[alert_state] AS [alertState],
                   alertHistory.[alert_text] AS [alertText],
                   alertHistory.[alert_timestamp] AS [alertTimestamp],
                   alertHistory.[cluster_id] AS [clusterId],
                   alertHistory.[component_name] AS [componentName],
                   alertHistory.[host_name] AS [hostName],
                   alertHistory.[service_name] AS [serviceName],
                   alertHistory.[alert_definition_id] AS [alertDefinitionId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[cluster_id] = @clusterId";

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
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId],
                   alertHistory.[alert_instance] AS [alertInstance],
                   alertHistory.[alert_label] AS [alertLabel],
                   alertHistory.[alert_state] AS [alertState],
                   alertHistory.[alert_text] AS [alertText],
                   alertHistory.[alert_timestamp] AS [alertTimestamp],
                   alertHistory.[cluster_id] AS [clusterId],
                   alertHistory.[component_name] AS [componentName],
                   alertHistory.[host_name] AS [hostName],
                   alertHistory.[service_name] AS [serviceName],
                   alertHistory.[alert_definition_id] AS [alertDefinitionId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[cluster_id] = @clusterId
              AND alertHistory.[alert_state] IN @alertStates";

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
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId],
                   alertHistory.[alert_instance] AS [alertInstance],
                   alertHistory.[alert_label] AS [alertLabel],
                   alertHistory.[alert_state] AS [alertState],
                   alertHistory.[alert_text] AS [alertText],
                   alertHistory.[alert_timestamp] AS [alertTimestamp],
                   alertHistory.[cluster_id] AS [clusterId],
                   alertHistory.[component_name] AS [componentName],
                   alertHistory.[host_name] AS [hostName],
                   alertHistory.[service_name] AS [serviceName],
                   alertHistory.[alert_definition_id] AS [alertDefinitionId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[cluster_id] = @clusterId
              AND alertHistory.[alert_timestamp] BETWEEN @startDate AND @endDate";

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
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId],
                   alertHistory.[alert_instance] AS [alertInstance],
                   alertHistory.[alert_label] AS [alertLabel],
                   alertHistory.[alert_state] AS [alertState],
                   alertHistory.[alert_text] AS [alertText],
                   alertHistory.[alert_timestamp] AS [alertTimestamp],
                   alertHistory.[cluster_id] AS [clusterId],
                   alertHistory.[component_name] AS [componentName],
                   alertHistory.[host_name] AS [hostName],
                   alertHistory.[service_name] AS [serviceName],
                   alertHistory.[alert_definition_id] AS [alertDefinitionId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[cluster_id] = @clusterId
              AND alertHistory.[alert_timestamp] <= @beforeDate";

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
    public static List<dynamic> AlertHistoryEntityFindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[cluster_id] = @clusterId
              AND alertHistory.[alert_timestamp] <= @beforeDate";

        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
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
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId],
                   alertHistory.[alert_instance] AS [alertInstance],
                   alertHistory.[alert_label] AS [alertLabel],
                   alertHistory.[alert_state] AS [alertState],
                   alertHistory.[alert_text] AS [alertText],
                   alertHistory.[alert_timestamp] AS [alertTimestamp],
                   alertHistory.[cluster_id] AS [clusterId],
                   alertHistory.[component_name] AS [componentName],
                   alertHistory.[host_name] AS [hostName],
                   alertHistory.[service_name] AS [serviceName],
                   alertHistory.[alert_definition_id] AS [alertDefinitionId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[cluster_id] = @clusterId
              AND alertHistory.[alert_timestamp] >= @afterDate";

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
    public static List<dynamic> AlertHistoryEntityFindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT alertHistory.[alert_id] AS [alertId]
            FROM [{{schema}}].[alert_history] AS alertHistory
            WHERE alertHistory.[alert_definition_id] = @definitionId
            ORDER BY alertHistory.[alert_id]";

        return connection.Query(sql, new { definitionId }).ToList();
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
    public static List<AlertNoticeEntity> AlertNoticeEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT notice.[notification_id] AS [notificationId],
                   notice.[notify_state] AS [notifyState],
                   notice.[uuid] AS [uuid],
                   notice.[history_id] AS [historyId]
            FROM [{{schema}}].[alert_notice] AS notice";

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
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
            SELECT notice.[notification_id] AS [notificationId],
                   notice.[notify_state] AS [notifyState],
                   notice.[uuid] AS [uuid],
                   notice.[history_id] AS [historyId]
            FROM [{{schema}}].[alert_notice] AS notice
            WHERE notice.[notify_state] = @notifyState
            ORDER BY notice.[notification_id]";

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
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
            SELECT notice.[notification_id] AS [notificationId],
                   notice.[notify_state] AS [notifyState],
                   notice.[uuid] AS [uuid],
                   notice.[history_id] AS [historyId]
            FROM [{{schema}}].[alert_notice] AS notice
            WHERE notice.[uuid] = @uuid";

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
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
            SELECT notice.[notification_id] AS [notificationId],
                   notice.[notify_state] AS [notifyState],
                   notice.[uuid] AS [uuid],
                   notice.[history_id] AS [historyId]
            FROM [{{schema}}].[alert_notice] AS notice
            WHERE notice.[history_id] IN @historyIds";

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
    public static List<AlertTargetEntity> AlertTargetEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT alertTarget.[target_id] AS [targetId],
                   alertTarget.[description] AS [description],
                   alertTarget.[notification_type] AS [notificationType],
                   alertTarget.[properties] AS [properties],
                   alertTarget.[target_name] AS [targetName],
                   alertTarget.[is_global] AS [isGlobal],
                   alertTarget.[is_enabled] AS [isEnabled]
            FROM [{{schema}}].[alert_target] AS alertTarget";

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
    public static List<AlertTargetEntity> AlertTargetEntityFindAllGlobal(IDbConnection connection)
    {
        const string sql = @"
            SELECT alertTarget.[target_id] AS [targetId],
                   alertTarget.[description] AS [description],
                   alertTarget.[notification_type] AS [notificationType],
                   alertTarget.[properties] AS [properties],
                   alertTarget.[target_name] AS [targetName],
                   alertTarget.[is_global] AS [isGlobal],
                   alertTarget.[is_enabled] AS [isEnabled]
            FROM [{{schema}}].[alert_target] AS alertTarget
            WHERE alertTarget.[is_global] = 1";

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
    public static List<AlertTargetEntity> AlertTargetEntityFindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
            SELECT alertTarget.[target_id] AS [targetId],
                   alertTarget.[description] AS [description],
                   alertTarget.[notification_type] AS [notificationType],
                   alertTarget.[properties] AS [properties],
                   alertTarget.[target_name] AS [targetName],
                   alertTarget.[is_global] AS [isGlobal],
                   alertTarget.[is_enabled] AS [isEnabled]
            FROM [{{schema}}].[alert_target] AS alertTarget
            WHERE alertTarget.[target_name] = @targetName";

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
    public static List<AlertTargetEntity> AlertTargetEntityFindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
            SELECT alertTarget.[target_id] AS [targetId],
                   alertTarget.[description] AS [description],
                   alertTarget.[notification_type] AS [notificationType],
                   alertTarget.[properties] AS [properties],
                   alertTarget.[target_name] AS [targetName],
                   alertTarget.[is_global] AS [isGlobal],
                   alertTarget.[is_enabled] AS [isEnabled]
            FROM [{{schema}}].[alert_target] AS alertTarget
            WHERE alertTarget.[target_id] IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (primary working directory, platform, shell, OS version, current date, handling notes for downloaded files); it was ignored.",
    "The interface supplied the model name and model ID; they were used only to fill the \"model\" field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and prior knowledge only.",
    "The namespace is the Java package, org.apache.ambari.server.orm.entities, written as a file-scoped C# namespace.",
    "Entity properties keep the names of the Java persistent fields (alertId, helpURL, source, isDefault, ...). Because the columns are snake_case and MatchNamesWithUnderscores is false, every query selects an explicit column list and aliases each column to its property name instead of using SELECT *.",
    "Property types follow the column types and their nullability in the DDL: BIGINT -> long, INTEGER -> int, SMALLINT -> short, VARCHAR/TEXT -> string, and string? where the column is nullable. The Java Integer fields enabled, ignoreHost and isDefault sit on SMALLINT columns and are therefore short.",
    "The Java field initialisers (\"OFF\", \"HARD\", 1, 0) were not carried over, so a property never shows a value that is not in the row. Non-nullable strings are initialised with null! only to avoid nullable warnings.",
    "Association and collection fields (alertHistory, alertDefinition, alertGroups, alertDefinitions, alertTargets, alertNotices, alertTarget) are not translated into properties, because Dapper has no relationship mapping and they are not columns read into the row. As a result alert_notice.target_id, which the source maps only through the alertTarget association, has no property on AlertNoticeEntity. The join tables alert_grouping and alert_group_target, and the tables ambari_sequences and alert_target_states, are used by none of the queries and have no class.",
    "Each named query \"Entity.name\" becomes a file <Entity><Name>Query.cs with a static class <Entity><Name>Query and one method <Entity><Name>, for example AlertCurrentEntity.findAll -> AlertCurrentEntityFindAllQuery.AlertCurrentEntityFindAll. The entity prefix is kept because names such as findAll, findByIds, findByService, findByName and findAllInCluster occur in several entities.",
    "Method parameters follow the connection in the order in which they first appear in the JPQL text and keep the JPQL parameter names.",
    "Parameter types are taken from the attribute each parameter is compared with: long for BIGINT attributes (clusterId, definitionId, startDate, endDate, beforeDate, afterDate), string for VARCHAR attributes, IEnumerable<long> for the id lists (definitionIds, groupIds, targetIds, historyIds) and IEnumerable<string> for inlist and alertStates.",
    "Collection parameters use Dapper's list expansion (IN @name). An empty list returns no rows in Dapper, whereas EclipseLink would emit an invalid IN (); callers are assumed to pass non-empty lists.",
    "String parameters are sent as Dapper's default NVARCHAR, which matches the Microsoft JDBC driver default (sendStringParametersAsUnicode=true), so comparisons with the VARCHAR columns behave the same under the given collation.",
    "A null value passed for an '=' parameter yields no rows, as in the source (= NULL); no IS NULL rewriting was added.",
    "JPQL path navigation in WHERE (alert.alertHistory.*, alert.alertHistory.alertDefinition.*, alert.alertDefinition.*) is translated to INNER JOINs on the foreign key columns, as EclipseLink generates. The joins are to-one over NOT NULL foreign keys, so no row is duplicated or lost.",
    "Columns whose @Column has no name (enabled, hash, uuid, description, properties) map to the columns of the same name; the case-insensitive collation makes EclipseLink's upper-cased default names match.",
    "The two scalar projections (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic> of Dapper rows with a single column named alertId, since the JPQL gives no alias.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName, the table generators, cascades, fetch types and lifecycle callbacks have no effect on the rows returned and are not translated.",
    "Tables are written as [{{schema}}].[table], the same bracketed placeholder form the DDL uses; identifiers are bracketed to avoid any keyword clash.",
    "Queries without ORDER BY in the source have none in the translation; their row order is undefined in both."
  ]
}
```