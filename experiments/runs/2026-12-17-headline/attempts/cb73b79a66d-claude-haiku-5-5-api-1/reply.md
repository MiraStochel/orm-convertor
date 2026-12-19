FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long AlertId { get; set; }

    [Column("history_id")]
    public long HistoryId { get; set; }

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? MaintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text")]
    public string? LatestText { get; set; }

    [Column("occurrences")]
    public long Occurrences { get; set; } = 1;

    [Column("firmness")]
    public string Firmness { get; set; } = "HARD";

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Column("alert_source")]
    [MaxLength(32672)]
    public string Source { get; set; } = null!;

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Column("definition_name")]
    [MaxLength(255)]
    public string DefinitionName { get; set; } = null!;

    [Column("label")]
    [MaxLength(255)]
    public string? Label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? HelpURL { get; set; }

    [Column("description")]
    [MaxLength(32672)]
    public string? Description { get; set; }

    [Column("scope")]
    [MaxLength(255)]
    public string? Scope { get; set; }

    [Column("enabled")]
    public int Enabled { get; set; } = 1;

    [Column("hash")]
    [MaxLength(64)]
    public string Hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public string ServiceName { get; set; } = null!;

    [Column("source_type")]
    [MaxLength(255)]
    public string SourceType { get; set; } = null!;

    [Column("ignore_host")]
    public int IgnoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("group_name")]
    [MaxLength(255)]
    public string GroupName { get; set; } = null!;

    [Column("is_default")]
    public int IsDefault { get; set; } = 0;

    [Column("service_name")]
    [MaxLength(255)]
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long AlertId { get; set; }

    [Column("alert_instance")]
    [MaxLength(255)]
    public string? AlertInstance { get; set; }

    [Column("alert_label")]
    [MaxLength(1024)]
    public string? AlertLabel { get; set; }

    [Column("alert_state")]
    [MaxLength(255)]
    public string AlertState { get; set; } = null!;

    [Column("alert_text")]
    public string? AlertText { get; set; }

    [Column("alert_timestamp")]
    public long AlertTimestamp { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Column("host_name")]
    [MaxLength(255)]
    public string? HostName { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public string ServiceName { get; set; } = null!;

    [Column("alert_definition_id")]
    public long AlertDefinitionId { get; set; }

    [ForeignKey(nameof(AlertDefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("notification_id")]
    public long NotificationId { get; set; }

    [Column("notify_state")]
    [MaxLength(255)]
    public string NotifyState { get; set; } = null!;

    [Column("uuid")]
    [MaxLength(64)]
    public string Uuid { get; set; } = null!;

    [Column("history_id")]
    public long HistoryId { get; set; }

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [Column("target_id")]
    public long TargetId { get; set; }

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long TargetId { get; set; }

    [Column("description")]
    [MaxLength(1024)]
    public string? Description { get; set; }

    [Column("notification_type")]
    [MaxLength(64)]
    public string NotificationType { get; set; } = null!;

    [Column("properties")]
    [MaxLength(32672)]
    public string? Properties { get; set; }

    [Column("target_name")]
    [MaxLength(255)]
    public string TargetName { get; set; } = null!;

    [Column("is_global")]
    public short IsGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short IsEnabled { get; set; } = 1;

    [InverseProperty(nameof(AlertNoticeEntity.AlertTarget))]
    public List<AlertNoticeEntity> AlertNotices { get; set; } = new();
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert
public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertDefinition.DefinitionId == definitionId);
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string?> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId
                && serviceName != null && a.AlertHistory.ServiceName == serviceName
                && inlist.Contains(a.AlertHistory.AlertDefinition.Scope));
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(DbContext ctx, long clusterId, string definitionName, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId
                && definitionName != null && a.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && hostName != null && a.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId
                && definitionName != null && a.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && a.AlertHistory.HostName == null);
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(DbContext ctx, string serviceName, string componentName, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => serviceName != null && a.AlertHistory.ServiceName == serviceName
                && componentName != null && a.AlertHistory.ComponentName == componentName
                && hostName != null && a.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => hostName != null && a.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => serviceName != null && a.AlertHistory.ServiceName == serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertDefinition.Enabled == 0);
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad
public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
// EclipseLink query-results-cache hints are not carried over; they do not change the rows returned.
public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string definitionName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionName != null && ad.DefinitionName == definitionName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string serviceName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => serviceName != null && ad.ServiceName == serviceName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(DbContext ctx, string serviceName, string componentName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => serviceName != null && ad.ServiceName == serviceName
                && componentName != null && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId
                && sourceType != null && ad.SourceType == sourceType);
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup
public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string groupName, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupName != null && alertGroup.GroupName == groupName
                && alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && serviceName != null && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory
public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT notice FROM AlertNoticeEntity notice
public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notifyState != null && notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => uuid != null && notice.Uuid == uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget
public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetName != null && alertTarget.TargetName == targetName);
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is the Java package in lowercase: org.apache.ambari.server.orm.entities; query files use the same namespace.",
    "Java field names are capitalized to C# properties (helpURL becomes HelpURL, alertDefinitionId becomes AlertDefinitionId); query names are kept as method names and parameter names are kept as the JPQL names.",
    "Query classes are named EntityName_queryName, one per file; no SqlQuery files because every query is written in LINQ.",
    "Every [Table] carries Schema = {{schema}}.",
    "Many-to-many collections are not mapped: alertGroups (AlertDefinitionEntity, AlertTargetEntity), alertDefinitions and alertTargets (AlertGroupEntity). No attribute maps the join tables alert_grouping and alert_group_target, and no query reads them. The element collection alertStates, the clusterEntity association and the bulk-delete queries are left out as the input notes say.",
    "AlertTargetEntity.alertNotices (one-to-many mapped by alertTarget) is kept as an InverseProperty navigation.",
    "AlertNoticeEntity has no Java field for target_id, only the association alertTarget; a TargetId property mapped to target_id was added so that the navigation has a foreign key.",
    "Foreign key columns that also have a plain column field (history_id, definition_id, alert_definition_id) are mapped as one scalar property shared with the navigation through ForeignKey, instead of two mappings of the same column.",
    "Primary keys are DatabaseGenerated None because the values come from the ambari_sequences table generators, not from identity columns; the table generators are not mapped.",
    "The enum-typed columns are strings holding the constant names, as the input rewrote them.",
    "Non-nullable Java columns map to non-nullable C# types and nullable columns to nullable ones; non-nullable strings are required by nullable reference types, so no Required attribute is written.",
    "insertable and updatable flags are not carried; the translation is read-only. Length values of numeric columns are ignored, as they are in Java. String lengths are kept as MaxLength; Lob columns have no TypeName, so the database types stay as they are.",
    "Java field initializers (for example enabled = 1, firmness HARD, is_global = 0) are kept as C# initializers.",
    "The one-to-one unique constraint on history_id is expressed as a many-to-one navigation because the input has no inverse navigation; the database constraint itself is unchanged.",
    "A JPQL equality with a null parameter matches no rows; each string equality is therefore guarded with parameter != null in the same AND chain, so that Entity Framework null semantics do not match NULL columns.",
    "The EclipseLink query results cache hints on findByName are dropped; they affect caching, not the rows returned.",
    "Projections return IQueryable of long, and ORDER BY on a projection is applied before the Select.",
    "IN parameters are IEnumerable; the scope and nullable string collection parameters use IEnumerable of nullable strings so that Contains accepts a null column value.",
    "Entity getters, setters, equals, hashCode and toString are not translated; they have no mapping effect.",
    "Unique constraints and the TableGenerator definitions are not expressed as attributes."
  ]
}
```