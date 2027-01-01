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
    public long alertId { get; set; }

    [Column("history_id")]
    public long historyId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    [MaxLength(255)]
    [Column("maintenance_state")]
    public string? maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; }

    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [MaxLength(255)]
    [Column("firmness")]
    public string firmness { get; set; } = "HARD";

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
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
    public long definitionId { get; set; }

    [Column("alert_source")]
    public string source { get; set; } = null!;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [MaxLength(255)]
    [Column("component_name")]
    public string? componentName { get; set; }

    [MaxLength(255)]
    [Column("definition_name")]
    public string definitionName { get; set; } = null!;

    [MaxLength(255)]
    [Column("label")]
    public string? label { get; set; }

    [MaxLength(512)]
    [Column("help_url")]
    public string? helpURL { get; set; }

    [Column("description")]
    public string? description { get; set; }

    [MaxLength(255)]
    [Column("scope")]
    public string? scope { get; set; }

    [Column("enabled")]
    public int enabled { get; set; } = 1;

    [MaxLength(64)]
    [Column("hash")]
    public string hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    [MaxLength(255)]
    [Column("source_type")]
    public string sourceType { get; set; } = null!;

    [Column("ignore_host")]
    public int ignoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; } = 0;

    [InverseProperty(nameof(AlertGroupingEntity.alertDefinition))]
    public List<AlertGroupingEntity> alertGroupings { get; set; } = new();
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
    public long groupId { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [MaxLength(255)]
    [Column("group_name")]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public int isDefault { get; set; } = 0;

    [MaxLength(255)]
    [Column("service_name")]
    public string? serviceName { get; set; }

    [InverseProperty(nameof(AlertGroupingEntity.alertGroup))]
    public List<AlertGroupingEntity> alertGroupings { get; set; } = new();

    [InverseProperty(nameof(AlertGroupTargetEntity.alertGroup))]
    public List<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new();
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [ForeignKey(nameof(groupId))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(groupId))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(targetId))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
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
    public long alertId { get; set; }

    [MaxLength(255)]
    [Column("alert_instance")]
    public string? alertInstance { get; set; }

    [MaxLength(1024)]
    [Column("alert_label")]
    public string? alertLabel { get; set; }

    [MaxLength(255)]
    [Column("alert_state")]
    public string alertState { get; set; } = null!;

    [Column("alert_text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [MaxLength(255)]
    [Column("component_name")]
    public string? componentName { get; set; }

    [MaxLength(255)]
    [Column("host_name")]
    public string? hostName { get; set; }

    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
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
    public long notificationId { get; set; }

    [MaxLength(255)]
    [Column("notify_state")]
    public string notifyState { get; set; } = null!;

    [MaxLength(64)]
    [Column("uuid")]
    public string uuid { get; set; } = null!;

    [Column("history_id")]
    public long historyId { get; set; }

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(targetId))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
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
    public long targetId { get; set; }

    [MaxLength(1024)]
    [Column("description")]
    public string? description { get; set; }

    [MaxLength(64)]
    [Column("notification_type")]
    public string notificationType { get; set; } = null!;

    [Column("properties")]
    public string? properties { get; set; }

    [MaxLength(255)]
    [Column("target_name")]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    [InverseProperty(nameof(AlertGroupTargetEntity.alertTarget))]
    public List<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new();

    [InverseProperty(nameof(AlertNoticeEntity.alertTarget))]
    public List<AlertNoticeEntity> alertNotices { get; set; } = new();
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.serviceName == serviceName
                && inlist.Contains(alert.alertHistory.alertDefinition.scope));
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx, long clusterId, string definitionName, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx, long clusterId, string definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName == null);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx, string serviceName, string componentName, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName
                && alert.alertHistory.componentName == componentName
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx, string definitionName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx, string serviceName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx, string serviceName, string componentName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName
                && ad.componentName == componentName
                && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx, long clusterId, string sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx, string groupName, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName
                && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx, long clusterId, string serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId
                && alertGroup.serviceName == serviceName
                && alertGroup.isDefault == 1);
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx, long clusterId, IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx, long clusterId, long startDate, long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= startDate
                && alertHistory.alertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx, long clusterId, long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation and I cannot verify it",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (org.apache.ambari.server.orm.entities) is kept as a file-scoped namespace in every file.",
    "Java camelCase names are kept for properties, navigations, query methods and parameters, as the rules require; the static query classes are named <Entity>_<query> because the query names contain a dot.",
    "Each named query of the input is one query file. Its JPQL alias is kept as the lambda parameter name, and the JPQL order of the parameters is kept.",
    "Every table is written in the schema {{schema}} through the Table attribute. The table ambari_sequences, named only in the TableGenerator annotations, is not mapped, since no query reads it.",
    "The TABLE id generators (ambari_sequences) have no Entity Framework Core equivalent that uses attributes alone. All id properties are therefore mapped with DatabaseGeneratedOption.None, so the caller must supply ids on insert. Inserts were not checked against the real table definitions.",
    "Java Long, Integer and Short map to the CLR types long, int and short (bigint, int, smallint). The JPA length of numeric columns has no meaning and is dropped.",
    "String columns without a JPA length get MaxLength(255) (the JPA default). Explicit lengths are kept. Columns are assumed to be Unicode (nvarchar); the actual column types were not visible to me.",
    "Lob strings (alert_source, description, alert_text, latest_text, properties) map to nvarchar(max). The JPA length 32672 is not applied.",
    "Nullability follows the JPA nullable flag: a non-nullable string is a non-nullable reference type, a nullable string is string?, and a non-nullable numeric column is a value type.",
    "The JPA unique flags and unique constraints (cluster_id with definition_name, group_name, uuid, target_name, alert_current.history_id) are not mapped, since the caller creates no schema and no query depends on them.",
    "The one-to-one and many-to-one associations are mapped as reference navigations with a required foreign key. The inverse side of the one-to-one associations is not mapped, so EF Core maps them as many-to-one; this does not change the rows returned.",
    "Each JPA join column that is also a scalar property (history_id and definition_id in AlertCurrentEntity, alert_definition_id in AlertHistoryEntity, history_id in AlertNoticeEntity) is one foreign-key property. The JPA insertable=false and updatable=false flags are dropped, so these values are writable and must agree with the navigation.",
    "AlertNoticeEntity gets a targetId foreign-key property, because EF Core needs a CLR property for the foreign key of alertTarget and the Java class had none.",
    "The two ManyToMany associations (alert_grouping and alert_group_target) are mapped through explicit join entities AlertGroupingEntity and AlertGroupTargetEntity with composite keys (PrimaryKey attribute). The Java Set collections are therefore replaced by List collections of join entities; alertGroups on AlertDefinitionEntity and alertGroups on AlertTargetEntity are named alertGroupings and alertGroupTargets accordingly.",
    "The OneToMany alertNotices of AlertTargetEntity is mapped with InverseProperty to AlertNoticeEntity.alertTarget.",
    "Cascade types, EAGER fetch types, the JPA @PreRemove callbacks, the EclipseLink query-results-cache hints, the Java equals, hashCode and toString methods, and the business setters with their side effects are not translated; only the mapped state is. Cascades and eager loading have no attribute-based equivalent.",
    "Java parameter types: Long becomes long, the IN collections become IEnumerable<long> or IEnumerable<string>, and the IN of the string scope is a Contains on the collection.",
    "BETWEEN is translated as an inclusive range (>= and <=), which is what JPQL means.",
    "The projection queries return IQueryable<long> of the alertId property. The ORDER BY of findHistoryIdsByDefinitionId is applied before the projection.",
    "Null parameters: with relational null semantics off, an equality with a captured null parameter matches NULL columns, while JPQL = :param with a null value matches no row. This affects only the nullable string columns host_name and component_name when the caller passes null; the translation does not work around it.",
    "Queries with parameters compare the nullable and non-nullable string columns with the collation SQL_Latin1_General_CP1_CI_AS, as JPQL does. Queries return their rows unordered unless the source has an ORDER BY.",
    "Nothing was run or compiled. The code was written from the given source only, without any tool, web access or outside material."
  ]
}
```