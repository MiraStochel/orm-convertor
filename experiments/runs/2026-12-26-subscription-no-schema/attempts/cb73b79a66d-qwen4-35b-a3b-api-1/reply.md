FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// The <see cref="AlertCurrentEntity" /> class represents the most recently received alert data for a
/// given instance. This class always has an associated matching <see cref="AlertHistoryEntity" />
/// that defines the actual data of the alert. There will only ever be a single entity for each given
/// <see cref="AlertDefinitionEntity" />.
/// </summary>
[Table("{{schema}}.alert_current")]
public class AlertCurrentEntity
{
    /// <summary>
    /// The unique ID for this current alert. The Java entity obtained it from the ambari_sequences
    /// table generator, so it is not a store generated (identity) value.
    /// </summary>
    [Key]
    [Column("alert_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long AlertId { get; set; }

    /// <summary>
    /// The related alert history id. In the Java entity this column was mapped twice, once as an
    /// insertable/updatable = false scalar and once as the join column of the association; a single
    /// property maps the column for both.
    /// </summary>
    [Column("history_id")]
    [ForeignKey(nameof(AlertHistory))]
    public long HistoryId { get; set; }

    /// <summary>
    /// Unidirectional association to <see cref="AlertHistoryEntity" /> (join column history_id).
    /// </summary>
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    /// <summary>
    /// The parent alert definition id. Mapped once for both the scalar column and the join column.
    /// </summary>
    [Column("definition_id")]
    [ForeignKey(nameof(AlertDefinition))]
    public long DefinitionId { get; set; }

    /// <summary>
    /// Unidirectional association to <see cref="AlertDefinitionEntity" /> (join column definition_id).
    /// </summary>
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? MaintenanceState { get; set; }

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text")]
    public string? LatestText { get; set; }

    /// <summary>
    /// The number of occurrences of this alert in its current state.
    /// </summary>
    [Column("occurrences")]
    public long Occurrences { get; set; }

    [Column("firmness")]
    [Required]
    [MaxLength(255)]
    public string Firmness { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// The <see cref="AlertDefinitionEntity" /> class is used to model an alert that needs to run in the
/// system. Each received alert from an agent will essentially be an instance of this template.
/// </summary>
[Table("{{schema}}.alert_definition")]
public class AlertDefinitionEntity
{
    /// <summary>
    /// The unique identifier for this alert definition, taken by the Java entity from the
    /// ambari_sequences table generator, hence not an identity column.
    /// </summary>
    [Key]
    [Column("definition_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long DefinitionId { get; set; }

    /// <summary>
    /// The source that defines the type of alert and the alert properties, typically a JSON
    /// structure. A @Lob column, mapped here without a maximum length so the SQL Server provider
    /// uses nvarchar(max).
    /// </summary>
    [Column("alert_source")]
    [Required]
    public string Source { get; set; } = null!;

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Column("definition_name")]
    [Required]
    [MaxLength(255)]
    public string DefinitionName { get; set; } = null!;

    [Column("label")]
    [MaxLength(255)]
    public string? Label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? HelpURL { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("scope")]
    [MaxLength(255)]
    public string? Scope { get; set; }

    [Column("enabled")]
    public int Enabled { get; set; }

    [Column("hash")]
    [Required]
    [MaxLength(64)]
    public string Hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Column("service_name")]
    [Required]
    [MaxLength(255)]
    public string ServiceName { get; set; } = null!;

    [Column("source_type")]
    [Required]
    [MaxLength(255)]
    public string SourceType { get; set; } = null!;

    [Column("ignore_host")]
    public int IgnoreHost { get; set; }

    /// <summary>
    /// How many sequential alerts must be received for a non-OK state change to be considered
    /// correct.
    /// </summary>
    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; }

    /// <summary>
    /// If set, the value of <see cref="RepeatTolerance" /> overrides the global alert tolerance.
    /// </summary>
    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; }

    /// <summary>
    /// Many-to-many association to <see cref="AlertGroupEntity" />; the inverse of
    /// <see cref="AlertGroupEntity.AlertDefinitions" />, whose join table is alert_grouping.
    /// </summary>
    [InverseProperty(nameof(AlertGroupEntity.AlertDefinitions))]
    public ICollection<AlertGroupEntity> AlertGroups { get; } = new HashSet<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// The <see cref="AlertGroupEntity" /> class manages the logical groupings of
/// <see cref="AlertDefinitionEntity" />s in order to easily define what alerts an
/// <see cref="AlertTargetEntity" /> should be notified on.
/// </summary>
[Table("{{schema}}.alert_group")]
public class AlertGroupEntity
{
    /// <summary>
    /// The unique ID of this grouping of alerts, taken by the Java entity from the ambari_sequences
    /// table generator, hence not an identity column.
    /// </summary>
    [Key]
    [Column("group_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long GroupId { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("group_name")]
    [Required]
    [MaxLength(255)]
    public string GroupName { get; set; } = null!;

    [Column("is_default")]
    public int IsDefault { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public string? ServiceName { get; set; }

    /// <summary>
    /// Many-to-many association to <see cref="AlertDefinitionEntity" /> through the join table
    /// alert_grouping (group_id, definition_id).
    /// </summary>
    [InverseProperty(nameof(AlertDefinitionEntity.AlertGroups))]
    public ICollection<AlertDefinitionEntity> AlertDefinitions { get; } = new HashSet<AlertDefinitionEntity>();

    /// <summary>
    /// Many-to-many association to <see cref="AlertTargetEntity" /> through the join table
    /// alert_group_target (group_id, target_id).
    /// </summary>
    [InverseProperty(nameof(AlertTargetEntity.AlertGroups))]
    public ICollection<AlertTargetEntity> AlertTargets { get; } = new HashSet<AlertTargetEntity>();
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// The <see cref="AlertHistoryEntity" /> class is an instance of an alert state change that was
/// received. Instances are only stored in the history if there is a state change event.
/// </summary>
[Table("{{schema}}.alert_history")]
public class AlertHistoryEntity
{
    /// <summary>
    /// The unique ID for this alert instance, taken by the Java entity from the ambari_sequences
    /// table generator, hence not an identity column.
    /// </summary>
    [Key]
    [Column("alert_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long AlertId { get; set; }

    [Column("alert_instance")]
    [MaxLength(255)]
    public string? AlertInstance { get; set; }

    [Column("alert_label")]
    [MaxLength(1024)]
    public string? AlertLabel { get; set; }

    [Column("alert_state")]
    [Required]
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
    [Required]
    [MaxLength(255)]
    public string ServiceName { get; set; } = null!;

    /// <summary>
    /// The parent alert definition id. Mapped once for both the scalar column and the join column
    /// of the many-to-one association.
    /// </summary>
    [Column("alert_definition_id")]
    [ForeignKey(nameof(AlertDefinition))]
    public long AlertDefinitionId { get; set; }

    /// <summary>
    /// Many-to-one association to <see cref="AlertDefinitionEntity" />.
    /// </summary>
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// The <see cref="AlertNoticeEntity" /> class represents the need to dispatch a notification to an
/// <see cref="AlertTargetEntity" />. These instances are persisted indefinitely for historical
/// reference.
/// </summary>
[Table("{{schema}}.alert_notice")]
public class AlertNoticeEntity
{
    /// <summary>
    /// The unique ID for this alert notice, taken by the Java entity from the ambari_sequences
    /// table generator, hence not an identity column.
    /// </summary>
    [Key]
    [Column("notification_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long NotificationId { get; set; }

    [Column("notify_state")]
    [Required]
    [MaxLength(255)]
    public string NotifyState { get; set; } = null!;

    [Column("uuid")]
    [Required]
    [MaxLength(64)]
    public string Uuid { get; set; } = null!;

    /// <summary>
    /// The parent alert history id. Mapped once for both the scalar column and the join column of
    /// the many-to-one association.
    /// </summary>
    [Column("history_id")]
    [ForeignKey(nameof(AlertHistory))]
    public long HistoryId { get; set; }

    /// <summary>
    /// Many-to-one association to <see cref="AlertHistoryEntity" />; the inverse of
    /// nothing on the principal side (a unidirectional association from this entity).
    /// </summary>
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    /// <summary>
    /// The join column of the association to <see cref="AlertTargetEntity" />, exposed as a scalar
    /// property the same way the Java entity does for history_id and alert_definition_id.
    /// </summary>
    [Column("target_id")]
    [ForeignKey(nameof(AlertTarget))]
    public long TargetId { get; set; }

    /// <summary>
    /// Many-to-one association to <see cref="AlertTargetEntity" />.
    /// </summary>
    public AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// The <see cref="AlertTargetEntity" /> class represents an audience that will receive dispatches
/// when an alert is triggered.
/// </summary>
[Table("{{schema}}.alert_target")]
public class AlertTargetEntity
{
    /// <summary>
    /// The unique ID of this alert target, taken by the Java entity from the ambari_sequences table
    /// generator, hence not an identity column.
    /// </summary>
    [Key]
    [Column("target_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long TargetId { get; set; }

    [Column("description")]
    [MaxLength(1024)]
    public string? Description { get; set; }

    [Column("notification_type")]
    [Required]
    [MaxLength(64)]
    public string NotificationType { get; set; } = null!;

    /// <summary>
    /// The target properties, a @Lob column mapped without a maximum length so the SQL Server
    /// provider uses nvarchar(max).
    /// </summary>
    [Column("properties")]
    public string? Properties { get; set; }

    [Column("target_name")]
    [Required]
    [MaxLength(255)]
    public string TargetName { get; set; } = null!;

    [Column("is_global")]
    public short IsGlobal { get; set; }

    [Column("is_enabled")]
    public short IsEnabled { get; set; }

    /// <summary>
    /// Many-to-many association to <see cref="AlertGroupEntity" /> through the join table
    /// alert_group_target; the inverse of <see cref="AlertGroupEntity.AlertTargets" />.
    /// </summary>
    [InverseProperty(nameof(AlertGroupEntity.AlertTargets))]
    public ICollection<AlertGroupEntity> AlertGroups { get; } = new HashSet<AlertGroupEntity>();

    /// <summary>
    /// One-to-many association to <see cref="AlertNoticeEntity" />; the inverse of
    /// <see cref="AlertNoticeEntity.AlertTarget" />.
    /// </summary>
    [InverseProperty(nameof(AlertNoticeEntity.AlertTarget))]
    public List<AlertNoticeEntity> AlertNotices { get; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findAll: SELECT alert FROM AlertCurrentEntity alert
public static class AlertCurrentEntityFindAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByCluster:
// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
public static class AlertCurrentEntityFindByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByDefinitionId:
// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
public static class AlertCurrentEntityFindByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.DefinitionId == definitionId);
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByService:
// SELECT alert FROM AlertCurrentEntity alert
// WHERE alert.alertHistory.clusterId = :clusterId
//   AND alert.alertHistory.serviceName = :serviceName
//   AND alert.alertHistory.alertDefinition.scope IN :inlist
public static class AlertCurrentEntityFindByService
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.ServiceName == serviceName
                && inlist.Contains(alert.AlertHistory.AlertDefinition.Scope!));
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByHostAndName:
// SELECT alert FROM AlertCurrentEntity alert
// WHERE alert.alertHistory.clusterId = :clusterId
//   AND alert.alertHistory.alertDefinition.definitionName = :definitionName
//   AND alert.alertHistory.hostName = :hostName
public static class AlertCurrentEntityFindByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx,
        long clusterId,
        string definitionName,
        string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByNameAndNoHost:
// SELECT alert FROM AlertCurrentEntity alert
// WHERE alert.alertHistory.clusterId = :clusterId
//   AND alert.alertHistory.alertDefinition.definitionName = :definitionName
//   AND alert.alertHistory.hostName IS NULL
public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx,
        long clusterId,
        string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == null);
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByHostComponent:
// SELECT alert FROM AlertCurrentEntity alert
// WHERE alert.alertHistory.serviceName = :serviceName
//   AND alert.alertHistory.componentName = :componentName
//   AND alert.alertHistory.hostName = :hostName
public static class AlertCurrentEntityFindByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx,
        string serviceName,
        string componentName,
        string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName
                && alert.AlertHistory.ComponentName == componentName
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByHost:
// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
public static class AlertCurrentEntityFindByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findByServiceName:
// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
public static class AlertCurrentEntityFindByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName);
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertCurrentEntity.findDisabled:
// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
public static class AlertCurrentEntityFindDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.Enabled == 0);
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findAll: SELECT ad FROM AlertDefinitionEntity ad
public static class AlertDefinitionEntityFindAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findAllInCluster:
// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
public static class AlertDefinitionEntityFindAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findAllEnabledInCluster:
// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findByName (the EclipseLink query results cache hints of the Java named
// query have no Entity Framework Core equivalent):
// SELECT ad FROM AlertDefinitionEntity ad
// WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
public static class AlertDefinitionEntityFindByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string definitionName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findByService:
// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
public static class AlertDefinitionEntityFindByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string serviceName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findByServiceAndComponent:
// SELECT ad FROM AlertDefinitionEntity ad
// WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx,
        string serviceName,
        string componentName,
        long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findByIds:
// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
public static class AlertDefinitionEntityFindByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertDefinitionEntity.findBySourceType:
// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
public static class AlertDefinitionEntityFindBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertGroupEntity.findAll: SELECT alertGroup FROM AlertGroupEntity alertGroup
public static class AlertGroupEntityFindAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertGroupEntity.findAllInCluster:
// SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
public static class AlertGroupEntityFindAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertGroupEntity.findByNameInCluster:
// SELECT alertGroup FROM AlertGroupEntity alertGroup
// WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
public static class AlertGroupEntityFindByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string groupName, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName && alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertGroupEntity.findServiceDefaultGroup:
// SELECT alertGroup FROM AlertGroupEntity alertGroup
// WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName
//   AND alertGroup.isDefault = 1
public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertGroupEntity.findByIds:
// SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
public static class AlertGroupEntityFindByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
}
```

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAll: SELECT alertHistory FROM AlertHistoryEntity alertHistory
public static class AlertHistoryEntityFindAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAllInCluster:
// SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
public static class AlertHistoryEntityFindAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAllInClusterWithState:
// SELECT alertHistory FROM AlertHistoryEntity alertHistory
// WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx,
        long clusterId,
        IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAllInClusterBetweenDates:
// SELECT alertHistory FROM AlertHistoryEntity alertHistory
// WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx,
        long clusterId,
        long startDate,
        long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAllInClusterBeforeDate:
// SELECT alertHistory FROM AlertHistoryEntity alertHistory
// WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAllIdsInClusterBeforeDate:
// SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory
// WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findAllInClusterAfterDate:
// SELECT alertHistory FROM AlertHistoryEntity alertHistory
// WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertHistoryEntity.findHistoryIdsByDefinitionId:
// SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory
// WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertNoticeEntity.findAll: SELECT notice FROM AlertNoticeEntity notice
public static class AlertNoticeEntityFindAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertNoticeEntity.findByState:
// SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState
// ORDER BY notice.notificationId
public static class AlertNoticeEntityFindByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
}
```

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertNoticeEntity.findByUuid:
// SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
public static class AlertNoticeEntityFindByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.Uuid == uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertNoticeEntity.findByHistoryIds:
// SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
public static class AlertNoticeEntityFindByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
}
```

FILE: AlertTargetEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertTargetEntity.findAll: SELECT alertTarget FROM AlertTargetEntity alertTarget
public static class AlertTargetEntityFindAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertTargetEntity.findAllGlobal:
// SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
public static class AlertTargetEntityFindAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
}
```

FILE: AlertTargetEntityFindByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertTargetEntity.findByName:
// SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
public static class AlertTargetEntityFindByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.TargetName == targetName);
}
```

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// AlertTargetEntity.findByIds:
// SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
public static class AlertTargetEntityFindByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
}
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All files use the file-scoped namespace Shop, as the task's answer shape names it, replacing the Java package org.apache.ambari.server.orm.entities.",
    "Java Long/Integer/Short were mapped to long/int/short. Where the column is nullable=false the CLR type is non-nullable, which makes Entity Framework Core treat the column as required; where the column is nullable the CLR type is nullable (string?, long?, int?). No C# 'required' members were used so that materialisation stays simple.",
    "Every table annotation is schema qualified: [Table(\"{{schema}}.<table>\")], including the join tables described below.",
    "The @TableGenerator on ambari_sequences has no Entity Framework Core equivalent. The key columns are mapped with [DatabaseGenerated(DatabaseGeneratedOption.None)] because the values come from the sequence table, not from an identity column; no sequence/table-generator behaviour is reproduced.",
    "In the Java entities several columns are mapped twice: a scalar field with insertable=false/updatable=false plus the @JoinColumn of the association (alert_current.history_id, alert_current.definition_id, alert_history.alert_definition_id, alert_notice.history_id). In the translation a single scalar property per column serves both the column and the foreign key, so the column is mapped once and no duplicate mapping is produced. A side effect is that the column becomes updatable through Entity Framework Core, which the read-only queries never do.",
    "AlertCurrentEntity.alertHistory is declared @OneToOne with a unique join column. Data annotations cannot declare a one-to-one, so it is mapped as a required many-to-one reference navigation on the same column history_id; the produced JOIN and the returned rows are unchanged for data that satisfies the uniqueness.",
    "AlertDefinitionEntity.alertGroups / AlertGroupEntity.alertDefinitions and AlertGroupEntity.alertTargets / AlertTargetEntity.alertGroups are modelled as conventional many-to-many skip navigations paired with [InverseProperty]. Entity Framework Core has no data annotation for naming a many-to-many join table, so the implicit join tables (alert_grouping, alert_group_target) keep the provider's default names. No translated named query navigates through either association, so no query result is affected; nothing is created or validated against the database.",
    "AlertNoticeEntity had no scalar property for the join column target_id of its association to AlertTargetEntity. A public scalar property TargetId mapped to column target_id was added so the association maps to the right column, following the pattern the Java entity already uses for historyId and alertDefinitionId. No existing name was changed.",
    "@Lob String fields (alert_current.latest_text, alert_definition.alert_source, alert_definition.description, alert_history.alert_text, alert_target.properties) are mapped as string without [MaxLength], which the SQL Server provider maps to nvarchar(max). The Java length 32672 is a character limit of the source database, not a store type of SQL Server 2022, and it is not reproduced. Fields with an explicit JPA length use [MaxLength].",
    "The Java field initialisers (maintenance_state = \"OFF\", occurrences = 1, firmness = \"HARD\", enabled = 1, ignore_host = 0, repeat_tolerance = 1, repeat_tolerance_enabled = 0, is_default = 0, is_global = 0, is_enabled = 1) were dropped. They are Java object defaults, not database defaults; Entity Framework Core overwrites every mapped property from the result set, so they cannot influence which rows a query returns.",
    "The unique constraints (@Table(uniqueConstraints) on alert_definition and alert_group, unique=true on alert_notice.uuid and alert_target.target_name) and the @UniqueConstraint of the join columns are not declared, because no DDL, migration or schema validation is performed and they do not change which rows a SELECT returns.",
    "Java behaviour that is not part of the mapping was not translated: equals, hashCode, toString, the @PreRemove callbacks, the collection maintenance helpers (addAlertGroup, removeAlertGroup, addAlertDefinition, addAlertNotice, ...) and getAlertDefinitionHash. Entity Framework Core tracks entity identity itself.",
    "Each named query became one file with one public static class named <Entity><MethodName> (the names must be unique in the single shared namespace) and one public static method named exactly as the named query, keeping the source's lower camel case spelling, for example AlertCurrentEntityFindAll.findAll. The query class is not registered as an entity type.",
    "Query parameters keep the JPQL parameter names and their order of appearance, for example findByName(DbContext ctx, string definitionName, long clusterId). JPQL 'IN :collection' parameters became IEnumerable<long> or IEnumerable<string> parameters translated with Contains, which Entity Framework Core renders as an IN predicate.",
    "JPQL navigation paths (alert.alertHistory.clusterId, alert.alertHistory.alertDefinition.scope, ...) are translated through the mapped navigations, so Entity Framework Core emits the same inner joins; because every foreign key column is NOT NULL and the navigations are non-nullable, the joins are inner joins, matching the EclipseLink output for these non-nullable associations.",
    "JPQL ORDER BY became OrderBy before the projection (AlertNoticeEntity.findByState, AlertHistoryEntity.findHistoryIdsByDefinitionId). The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName have no Entity Framework Core equivalent and were dropped; they do not change the rows returned.",
    "The three named queries that select alertHistory.alertId return IQueryable<long>; the rest return IQueryable of their entity type. No query is executed, no tracking or split-query setting is applied (the caller's context defaults apply), and no SQL text was needed, so there are no SqlQuery files."
  ]
}
```