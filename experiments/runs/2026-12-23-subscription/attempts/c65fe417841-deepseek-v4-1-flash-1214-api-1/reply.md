FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alert_id { get; set; }
    public long definition_id { get; set; }
    public long history_id { get; set; }
    public string maintenance_state { get; set; } = null!;
    public long original_timestamp { get; set; }
    public long latest_timestamp { get; set; }
    public string? latest_text { get; set; }
    public long occurrences { get; set; }
    public string firmness { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long definition_id { get; set; }
    public long cluster_id { get; set; }
    public string definition_name { get; set; } = null!;
    public string service_name { get; set; } = null!;
    public string? component_name { get; set; }
    public string scope { get; set; } = null!;
    public string? label { get; set; }
    public string? help_url { get; set; }
    public string? description { get; set; }
    public short enabled { get; set; }
    public int schedule_interval { get; set; }
    public string source_type { get; set; } = null!;
    public string alert_source { get; set; } = null!;
    public string hash { get; set; } = null!;
    public short ignore_host { get; set; }
    public int repeat_tolerance { get; set; }
    public short repeat_tolerance_enabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long group_id { get; set; }
    public long cluster_id { get; set; }
    public string group_name { get; set; } = null!;
    public short is_default { get; set; }
    public string? service_name { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long alert_id { get; set; }
    public long cluster_id { get; set; }
    public long alert_definition_id { get; set; }
    public string service_name { get; set; } = null!;
    public string? component_name { get; set; }
    public string? host_name { get; set; }
    public string? alert_instance { get; set; }
    public long alert_timestamp { get; set; }
    public string? alert_label { get; set; }
    public string alert_state { get; set; } = null!;
    public string? alert_text { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long notification_id { get; set; }
    public long target_id { get; set; }
    public long history_id { get; set; }
    public string notify_state { get; set; } = null!;
    public string uuid { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long target_id { get; set; }
    public string target_name { get; set; } = null!;
    public string notification_type { get; set; } = null!;
    public string? properties { get; set; }
    public string? description { get; set; }
    public short is_global { get; set; }
    public short is_enabled { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT ac.* FROM [{{schema}}].alert_current ac";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(
        IDbConnection connection,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(
        IDbConnection connection,
        long clusterId,
        string definitionName,
        string hostName)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(
        IDbConnection connection,
        long clusterId,
        string definitionName)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(
        IDbConnection connection,
        string serviceName,
        string componentName,
        string hostName)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.*
            FROM [{{schema}}].alert_current ac
            INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT ad.* FROM [{{schema}}].alert_definition ad";
        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(
        IDbConnection connection,
        string definitionName,
        long clusterId)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(
        IDbConnection connection,
        string serviceName,
        long clusterId)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(
        IDbConnection connection,
        string serviceName,
        string componentName,
        long clusterId)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(
        IDbConnection connection,
        IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(
        IDbConnection connection,
        long clusterId,
        string sourceType)
    {
        const string sql = """
            SELECT ad.*
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT ag.* FROM [{{schema}}].alert_group ag";
        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ag.*
            FROM [{{schema}}].alert_group ag
            WHERE ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(
        IDbConnection connection,
        string groupName,
        long clusterId)
    {
        const string sql = """
            SELECT ag.*
            FROM [{{schema}}].alert_group ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(
        IDbConnection connection,
        long clusterId,
        string serviceName)
    {
        const string sql = """
            SELECT ag.*
            FROM [{{schema}}].alert_group ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(
        IDbConnection connection,
        IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT ag.*
            FROM [{{schema}}].alert_group ag
            WHERE ag.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT ah.* FROM [{{schema}}].alert_history ah";
        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ah.*
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(
        IDbConnection connection,
        long clusterId,
        IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT ah.*
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(
        IDbConnection connection,
        long clusterId,
        long startDate,
        long endDate)
    {
        const string sql = """
            SELECT ah.*
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(
        IDbConnection connection,
        long clusterId,
        long beforeDate)
    {
        const string sql = """
            SELECT ah.*
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(
        IDbConnection connection,
        long clusterId,
        long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(
        IDbConnection connection,
        long clusterId,
        long afterDate)
    {
        const string sql = """
            SELECT ah.*
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(
        IDbConnection connection,
        long definitionId)
    {
        const string sql = """
            SELECT ah.alert_id
            FROM [{{schema}}].alert_history ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT an.* FROM [{{schema}}].alert_notice an";
        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT an.*
            FROM [{{schema}}].alert_notice an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT an.*
            FROM [{{schema}}].alert_notice an
            WHERE an.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(
        IDbConnection connection,
        IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT an.*
            FROM [{{schema}}].alert_notice an
            WHERE an.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT at.* FROM [{{schema}}].alert_target at";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT at.*
            FROM [{{schema}}].alert_target at
            WHERE at.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT at.*
            FROM [{{schema}}].alert_target at
            WHERE at.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(
        IDbConnection connection,
        IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT at.*
            FROM [{{schema}}].alert_target at
            WHERE at.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace org.apache.ambari.server.orm.entities is preserved as the C# file-scoped namespace.",
    "Entity property names use the exact database column names, including underscores, because Dapper runs with MatchNamesWithUnderscores disabled; nullable database strings are declared nullable and SMALLINT columns are declared short.",
    "Each named JPQL query is translated into one query file whose static class name is the full named-query name with '.' replaced by '_' and whose method name is the named query's local name, since a C# identifier cannot contain '.'.",
    "JPQL implicit to-one path navigation is translated to INNER JOINs; eager collection associations are not represented because entity classes contain only column properties.",
    "JPQL IN parameters are passed to Dapper as IEnumerable parameters and expanded with Dapper's IN @parameter support.",
    "Scalar projection queries return List<dynamic>, while entity-selecting queries return List of the corresponding entity class.",
    "No ordering was added where the JPQL query had none; explicit JPQL ordering was retained."
  ]
}
```