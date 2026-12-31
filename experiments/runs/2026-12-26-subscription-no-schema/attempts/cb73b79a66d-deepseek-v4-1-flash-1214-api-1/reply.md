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

    [Required]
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

    [Required]
    [MaxLength(32672)]
    [Column("alert_source")]
    public string source { get; set; } = null!;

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

    [MaxLength(32672)]
    [Column("description")]
    public string? description { get; set; }

    [MaxLength(255)]
    [Column("scope")]
    public string? scope { get; set; }

    [Column("enabled")]
    public int enabled { get; set; } = 1;

    [Required]
    [MaxLength(64)]
    [Column("hash")]
    public string hash { get; set; } = null!;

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

    [Column("ignore_host")]
    public int ignoreHost { get; set; }

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; }

    [NotMapped]
    public HashSet<AlertGroupEntity> alertGroups { get; set; } = new();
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

    [Required]
    [MaxLength(255)]
    [Column("group_name")]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public int isDefault { get; set; }

    [MaxLength(255)]
    [Column("service_name")]
    public string? serviceName { get; set; }

    [NotMapped]
    public HashSet<AlertDefinitionEntity> alertDefinitions { get; set; } = new();

    [NotMapped]
    public HashSet<AlertTargetEntity> alertTargets { get; set; } = new();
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

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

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

    [Column("history_id")]
    public long historyId { get; set; }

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

    [Required]
    [MaxLength(64)]
    [Column("notification_type")]
    public string notificationType { get; set; } = null!;

    [MaxLength(32672)]
    [Column("properties")]
    public string? properties { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("target_name")]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; }

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    [NotMapped]
    public HashSet<AlertGroupEntity> alertGroups { get; set; } = new();

    public List<AlertNoticeEntity> alertNotices { get; set; } = new();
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

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByCluster(DbContext ctx, long? clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => clusterId != null && alert.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(DbContext ctx, long? definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => definitionId != null && alert.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByService(
        DbContext ctx,
        long? clusterId,
        string? serviceName,
        IEnumerable<string> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                clusterId != null &&
                serviceName != null &&
                alert.alertHistory.clusterId == clusterId &&
                alert.alertHistory.serviceName == serviceName &&
                alert.alertHistory.alertDefinition.scope != null &&
                inlist.Contains(alert.alertHistory.alertDefinition.scope!));
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(
        DbContext ctx,
        long? clusterId,
        string? definitionName,
        string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                clusterId != null &&
                definitionName != null &&
                hostName != null &&
                alert.alertHistory.clusterId == clusterId &&
                alert.alertHistory.alertDefinition.definitionName == definitionName &&
                alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(
        DbContext ctx,
        long? clusterId,
        string? definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                clusterId != null &&
                definitionName != null &&
                alert.alertHistory.clusterId == clusterId &&
                alert.alertHistory.alertDefinition.definitionName == definitionName &&
                alert.alertHistory.hostName == null);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(
        DbContext ctx,
        string? serviceName,
        string? componentName,
        string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                serviceName != null &&
                componentName != null &&
                hostName != null &&
                alert.alertHistory.serviceName == serviceName &&
                alert.alertHistory.componentName == componentName &&
                alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByHost(DbContext ctx, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                hostName != null &&
                alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(
        DbContext ctx,
        string? serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                serviceName != null &&
                alert.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findDisabled(DbContext ctx)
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

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(
        DbContext ctx,
        long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => clusterId != null && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(
        DbContext ctx,
        long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => clusterId != null && ad.clusterId == clusterId && ad.enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByName(
        DbContext ctx,
        string? definitionName,
        long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad =>
                definitionName != null &&
                clusterId != null &&
                ad.definitionName == definitionName &&
                ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByService(
        DbContext ctx,
        string? serviceName,
        long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad =>
                serviceName != null &&
                clusterId != null &&
                ad.serviceName == serviceName &&
                ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(
        DbContext ctx,
        string? serviceName,
        string? componentName,
        long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad =>
                serviceName != null &&
                componentName != null &&
                clusterId != null &&
                ad.serviceName == serviceName &&
                ad.componentName == componentName &&
                ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(
        DbContext ctx,
        IEnumerable<long> definitionIds)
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

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(
        DbContext ctx,
        long? clusterId,
        string? sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad =>
                clusterId != null &&
                sourceType != null &&
                ad.clusterId == clusterId &&
                ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findAllInCluster(
        DbContext ctx,
        long? clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => clusterId != null && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(
        DbContext ctx,
        string? groupName,
        long? clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup =>
                groupName != null &&
                clusterId != null &&
                alertGroup.groupName == groupName &&
                alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(
        DbContext ctx,
        long? clusterId,
        string? serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup =>
                clusterId != null &&
                serviceName != null &&
                alertGroup.clusterId == clusterId &&
                alertGroup.serviceName == serviceName &&
                alertGroup.isDefault == 1);
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findByIds(
        DbContext ctx,
        IEnumerable<long> groupIds)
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

public static class AlertHistoryEntity_findAllQuery
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(
        DbContext ctx,
        long? clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => clusterId != null && alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(
        DbContext ctx,
        long? clusterId,
        IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                clusterId != null &&
                alertHistory.clusterId == clusterId &&
                alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(
        DbContext ctx,
        long? clusterId,
        long? startDate,
        long? endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                clusterId != null &&
                startDate != null &&
                endDate != null &&
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp >= startDate &&
                alertHistory.alertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(
        DbContext ctx,
        long? clusterId,
        long? beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                clusterId != null &&
                beforeDate != null &&
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQueryable<long> AlertHistoryEntity_findAllIdsInClusterBeforeDate(
        DbContext ctx,
        long? clusterId,
        long? beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                clusterId != null &&
                beforeDate != null &&
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(
        DbContext ctx,
        long? clusterId,
        long? afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                clusterId != null &&
                afterDate != null &&
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQueryable<long> AlertHistoryEntity_findHistoryIdsByDefinitionId(
        DbContext ctx,
        long? definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                definitionId != null &&
                alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findByState(
        DbContext ctx,
        string? notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notifyState != null && notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findByUuid(
        DbContext ctx,
        string? uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => uuid != null && notice.uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(
        DbContext ctx,
        IEnumerable<long> historyIds)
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

public static class AlertTargetEntity_findAllQuery
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == (short)1);
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findByName(
        DbContext ctx,
        string? targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetName != null && alertTarget.targetName == targetName);
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findByIds(
        DbContext ctx,
        IEnumerable<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact version not exposed in this environment)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java field names were preserved as C# property names, including lower-camel-case names.",
    "Full JPA named-query names were converted to valid C# identifiers by replacing the separating dot with an underscore; query classes use the same identifier with a Query suffix.",
    "JPA TABLE key generation has no direct EF Core attribute equivalent, so entity primary keys use DatabaseGeneratedOption.None; the ambari_sequences table is not modeled because it is not an entity and no translated query accesses it.",
    "The alert_grouping and alert_group_target association tables are represented by explicit public link entity classes with composite primary keys, while the original direct many-to-many collection navigations are marked NotMapped because EF Core attributes alone cannot attach those skip navigations to the named join tables.",
    "AlertNoticeEntity has an added targetId property mapped to target_id so its required alertTarget relationship can be mapped by attributes.",
    "Java Long query parameters are represented as nullable long parameters, strings as nullable strings, and IN-list parameters as IEnumerable<long> or IEnumerable<string>; no external Java enum types are referenced.",
    "Equality and range predicates involving nullable query parameters are guarded to preserve SQL three-valued comparison behavior under EF Core's default null semantics, while the explicit hostName IS NULL predicate is preserved as an IS NULL query.",
    "JPA length annotations were translated to MaxLength, LOB strings were kept as string without special column type names, and unique constraints and table-generator hints were not modeled because they do not affect the translated queries or existing schema.",
    "The schema placeholder {{schema}} was used in every table mapping as required."
  ]
}
```