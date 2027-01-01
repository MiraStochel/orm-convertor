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

    [Required]
    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    [MaxLength(255)]
    [Column("maintenance_state")]
    public string? maintenanceState { get; set; } = "OFF";

    [Required]
    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; } = null;

    [Required]
    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [Required]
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

    [Required]
    [Column("alert_source")]
    public string source { get; set; } = null!;

    [Required]
    [Column("cluster_id")]
    public long clusterId { get; set; }

    [MaxLength(255)]
    [Column("component_name")]
    public string? componentName { get; set; }

    [Required]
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

    [Required]
    [Column("enabled")]
    public int enabled { get; set; } = 1;

    [Required]
    [MaxLength(64)]
    [Column("hash")]
    public string hash { get; set; } = null!;

    [Required]
    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    [Column("source_type")]
    public string sourceType { get; set; } = null!;

    [Required]
    [Column("ignore_host")]
    public int ignoreHost { get; set; } = 0;

    [Required]
    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Required]
    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; } = 0;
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

    [Required]
    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("group_name")]
    public string groupName { get; set; } = null!;

    [Required]
    [Column("is_default")]
    public int isDefault { get; set; } = 0;

    [MaxLength(255)]
    [Column("service_name")]
    public string? serviceName { get; set; }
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

    [Required]
    [MaxLength(255)]
    [Column("alert_state")]
    public string alertState { get; set; } = null!;

    [Column("alert_text")]
    public string? alertText { get; set; }

    [Required]
    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Required]
    [Column("cluster_id")]
    public long clusterId { get; set; }

    [MaxLength(255)]
    [Column("component_name")]
    public string? componentName { get; set; }

    [MaxLength(255)]
    [Column("host_name")]
    public string? hostName { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    [Required]
    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }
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

    [Required]
    [MaxLength(255)]
    [Column("notify_state")]
    public string notifyState { get; set; } = null!;

    [Required]
    [MaxLength(64)]
    [Column("uuid")]
    public string uuid { get; set; } = null!;

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Required]
    [Column("history_id")]
    public long historyId { get; set; }

    [ForeignKey(nameof(targetId))]
    public AlertTargetEntity alertTarget { get; set; } = null!;

    [Required]
    [Column("target_id")]
    public long targetId { get; set; }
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

    [Required]
    [MaxLength(64)]
    [Column("notification_type")]
    public string notificationType { get; set; } = null!;

    [Column("properties")]
    public string? properties { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("target_name")]
    public string targetName { get; set; } = null!;

    [Required]
    [Column("is_global")]
    public short isGlobal { get; set; } = 0;

    [Required]
    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    public List<AlertNoticeEntity> alertNotices { get; set; } = new();
}
```

FILE: AlertGrouping.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGrouping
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

FILE: AlertGroupTarget.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTarget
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

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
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

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => a.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => a.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string?> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => a.alertHistory.clusterId == clusterId
                && a.alertHistory.serviceName == serviceName
                && inlist.Contains(a.alertHistory.alertDefinition.scope));
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(DbContext ctx, long clusterId, string definitionName, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => hostName != null
                && a.alertHistory.clusterId == clusterId
                && a.alertHistory.alertDefinition.definitionName == definitionName
                && a.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => a.alertHistory.clusterId == clusterId
                && a.alertHistory.alertDefinition.definitionName == definitionName
                && a.alertHistory.hostName == null);
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(DbContext ctx, string serviceName, string? componentName, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => componentName != null
                && hostName != null
                && a.alertHistory.serviceName == serviceName
                && a.alertHistory.componentName == componentName
                && a.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => hostName != null && a.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => a.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(a => a.alertDefinition.enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string definitionName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string serviceName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(DbContext ctx, string serviceName, string? componentName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => componentName != null
                && ad.serviceName == serviceName
                && ad.componentName == componentName
                && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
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

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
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

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string groupName, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string? serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => serviceName != null
                && alertGroup.clusterId == clusterId
                && alertGroup.serviceName == serviceName
                && alertGroup.isDefault == 1);
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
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

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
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

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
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

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= startDate
                && alertHistory.alertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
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

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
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

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == (short)1);
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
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

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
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
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the six entity classes of the input, plus two join entity classes (AlertGrouping for alert_grouping, AlertGroupTarget for alert_group_target), are translated as CSharpEntity files; the two join classes are additions needed to map the join tables with attributes alone.",
    "All 39 named queries of the input are translated, one CSharpQuery file each; no query needs raw SQL, so no SqlQuery file is written.",
    "Every table is written as Schema = \"{{schema}}\".",
    "Java field names are kept as C# property names (camelCase, e.g. alertId, clusterId), and class and query names are kept; query method names equal the JPQL query names after the last dot; the per-query class names are the entity name plus the query name joined by an underscore.",
    "The namespace is the Java package kept as written: org.apache.ambari.server.orm.entities.",
    "Java Long and Integer fields that are NOT NULL map to long and int; nullable ones map to string? for strings. Short fields map to short. Query parameters of Java Long map to long, of collections to IEnumerable<T>; parameters compared to nullable columns are string? where a null guard is used.",
    "Primary keys are declared DatabaseGenerated None: the TableGenerator of the input (ambari_sequences) cannot be expressed with attributes, and the keys are assumed to be assigned by the application. ambari_sequences itself is not mapped, since it is not an entity.",
    "The length attributes on Java Long and Integer columns are ignored, since they do not apply to numeric types. MaxLength is set from the length of string columns; Lob columns carry no MaxLength because their SQL type is not given in the input.",
    "The SQL column types (varchar or nvarchar, text or max types) are not given in the input and are assumed to follow the default string mapping of the provider.",
    "The unique constraints of the input (alert_definition on cluster_id and definition_name, alert_group on cluster_id and group_name, the unique target_name of alert_target, the unique uuid of alert_notice) are not expressed, since they are not needed for queries and no index attribute is used.",
    "Scalar columns that the input maps a second time next to a relationship (history_id, definition_id, alert_definition_id) are mapped once as the scalar property, and the navigation property reads them through ForeignKey; the scalar property carries no insertable or updatable restriction.",
    "AlertNoticeEntity has a new scalar property targetId mapped to the column target_id, because the JoinColumn of alertTarget needs a foreign-key property in EF Core; this is an addition.",
    "The many-to-many associations alertGroups, alertDefinitions and alertTargets of the input are not exposed as skip navigations; the join tables are mapped by the join entity classes instead, so the principal entities have no collection to them. No query of the input uses them.",
    "The EAGER fetch on AlertGroupEntity.alertTargets cannot be expressed with attributes, so loading an AlertGroupEntity does not load its targets; no query is affected, since the rows returned by the queries are the same.",
    "The one-to-many association alertNotices of AlertTargetEntity is kept as a List<AlertNoticeEntity>, paired by EF Core with AlertNoticeEntity.alertTarget.",
    "Java methods that are not persistence mapping (equals, hashCode, toString, the derived boolean accessors, the setters with side effects, the @PreRemove callback, getAlertDefinitionHash) are not translated, since they do not affect the mapped tables or the rows returned.",
    "The EclipseLink query result cache hints of AlertDefinitionEntity.findByName are ignored; they do not change the rows returned.",
    "Relational null semantics are off in the environment, so EF Core would compare a null parameter with a nullable column as null equals null, which JPQL does not do. The queries that compare a nullable column with a parameter (findByHostAndName, findByHost, findByHostComponent, findByServiceAndComponent, findServiceDefaultGroup) therefore add a guard that the parameter is not null, so that a null parameter returns no rows as in JPQL.",
    "The comparisons of IS NULL are written as == null, which EF Core translates to IS NULL.",
    "BETWEEN is written as the two inclusive comparisons >= and <=, as JPQL defines it.",
    "Comparisons with the Short columns is_global use (short)1 as the constant, and the Integer enabled and is_default columns compare with int constants.",
    "The IN :inlist and IN :alertStates, :definitionIds, :groupIds, :historyIds, :targetIds lists are written as Contains on the IEnumerable parameter; an empty list returns no rows, where EclipseLink would reject the query.",
    "ORDER BY clauses of findByState and findHistoryIdsByDefinitionId are kept as OrderBy; no other query orders its rows, as in the input.",
    "Projections return IQueryable<long> for the alertId queries, as the JPQL SELECT of a single column of a Long field.",
    "No context class, no configuration and no connection string are written, as the task requires; the caller registers every public class of the entity files."
  ]
}
```