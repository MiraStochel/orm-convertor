FILE: AlertCurrentEntity.java | JavaEntity
```java
// Modified from the supplied Apache Software Foundation source, Apache License 2.0.
package Shop;

import jakarta.persistence.*;
import java.util.Objects;

@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(
    name = "alert_current_id_generator", schema = "{{schema}}", table = "ambari_sequences",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_current_id_seq", initialValue = 0)
@NamedQuery(name = "AlertCurrentEntity.findAll", query = AlertCurrentEntityFindAll.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByCluster", query = AlertCurrentEntityFindByCluster.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByDefinitionId", query = AlertCurrentEntityFindByDefinitionId.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByService", query = AlertCurrentEntityFindByService.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByHostAndName", query = AlertCurrentEntityFindByHostAndName.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByNameAndNoHost", query = AlertCurrentEntityFindByNameAndNoHost.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByHostComponent", query = AlertCurrentEntityFindByHostComponent.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByHost", query = AlertCurrentEntityFindByHost.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findByServiceName", query = AlertCurrentEntityFindByServiceName.JPQL)
@NamedQuery(name = "AlertCurrentEntity.findDisabled", query = AlertCurrentEntityFindDisabled.JPQL)
public class AlertCurrentEntity {
    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
    @Column(name = "alert_id", nullable = false, updatable = false)
    private Long alertId;

    @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
    private Long historyId;

    @Column(name = "definition_id", nullable = false, insertable = false, updatable = false)
    private Long definitionId;

    @Column(name = "latest_timestamp", nullable = false)
    private Long latestTimestamp;

    @Column(name = "maintenance_state", nullable = false)
    private String maintenanceState = "OFF";

    @Column(name = "original_timestamp", nullable = false)
    private Long originalTimestamp;

    @Lob
    @Column(name = "latest_text", columnDefinition = "text")
    private String latestText;

    @Column(name = "occurrences", nullable = false)
    private Long occurrences = 1L;

    @Column(name = "firmness", nullable = false)
    private String firmness = "HARD";

    @OneToOne(optional = false, cascade = {CascadeType.PERSIST, CascadeType.REFRESH})
    @JoinColumn(name = "history_id", unique = true, nullable = false)
    private AlertHistoryEntity alertHistory;

    @ManyToOne(optional = false)
    @JoinColumn(name = "definition_id", nullable = false)
    private AlertDefinitionEntity alertDefinition;

    public Long getAlertId() { return alertId; }
    public void setAlertId(Long alertId) { this.alertId = alertId; }

    public Long getHistoryId() { return historyId; }
    public void setHistoryId(Long historyId) { this.historyId = historyId; }

    public Long getDefinitionId() { return definitionId; }
    public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }

    public Long getLatestTimestamp() { return latestTimestamp; }
    public void setLatestTimestamp(Long latestTimestamp) { this.latestTimestamp = latestTimestamp; }

    public String getMaintenanceState() { return maintenanceState; }
    public void setMaintenanceState(String maintenanceState) { this.maintenanceState = maintenanceState; }

    public Long getOriginalTimestamp() { return originalTimestamp; }
    public void setOriginalTimestamp(Long originalTimestamp) { this.originalTimestamp = originalTimestamp; }

    public String getLatestText() { return latestText; }
    public void setLatestText(String text) { latestText = text; }

    public Long getOccurrences() { return occurrences; }
    public void setOccurrences(long occurrences) { this.occurrences = occurrences; }

    public String getFirmness() { return firmness; }
    public void setFirmness(String firmness) { this.firmness = firmness; }

    public AlertHistoryEntity getAlertHistory() { return alertHistory; }

    public void setAlertHistory(AlertHistoryEntity alertHistory) {
        this.alertHistory = alertHistory;
        historyId = alertHistory.getAlertId();
        alertDefinition = alertHistory.getAlertDefinition();
        definitionId = alertHistory.getAlertDefinitionId();
        latestText = alertHistory.getAlertText();
    }

    public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }

    public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
        this.alertDefinition = alertDefinition;
        definitionId = alertDefinition == null ? null : alertDefinition.getDefinitionId();
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) return true;
        if (object == null || getClass() != object.getClass()) return false;
        AlertCurrentEntity that = (AlertCurrentEntity) object;
        return Objects.equals(alertId, that.alertId)
            && Objects.equals(alertHistory, that.alertHistory);
    }

    @Override
    public int hashCode() {
        return Objects.hash(alertId, alertHistory);
    }

    @Override
    public String toString() {
        return "AlertCurrentEntity{alertId=" + alertId
            + (alertDefinition == null ? "" : ", name=" + alertDefinition.getDefinitionName())
            + (alertHistory == null ? "" : ", state=" + alertHistory.getAlertState())
            + ", latestTimestamp=" + latestTimestamp + "}";
    }
}
```
FILE: AlertDefinitionEntity.java | JavaEntity
```java
// Modified from the supplied Apache Software Foundation source, Apache License 2.0.
package Shop;

import jakarta.persistence.*;
import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "alert_definition", schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = {"cluster_id", "definition_name"}))
@TableGenerator(
    name = "alert_definition_id_generator", schema = "{{schema}}", table = "ambari_sequences",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_definition_id_seq", initialValue = 0)
@NamedQuery(name = "AlertDefinitionEntity.findAll", query = AlertDefinitionEntityFindAll.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findAllInCluster", query = AlertDefinitionEntityFindAllInCluster.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findAllEnabledInCluster", query = AlertDefinitionEntityFindAllEnabledInCluster.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findByName", query = AlertDefinitionEntityFindByName.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findByService", query = AlertDefinitionEntityFindByService.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findByServiceAndComponent", query = AlertDefinitionEntityFindByServiceAndComponent.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findByIds", query = AlertDefinitionEntityFindByIds.JPQL)
@NamedQuery(name = "AlertDefinitionEntity.findBySourceType", query = AlertDefinitionEntityFindBySourceType.JPQL)
public class AlertDefinitionEntity {
    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
    @Column(name = "definition_id", nullable = false, updatable = false)
    private Long definitionId;

    @Lob
    @Column(name = "alert_source", nullable = false, columnDefinition = "text")
    private String source;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "component_name")
    private String componentName;

    @Column(name = "definition_name", nullable = false)
    private String definitionName;

    @Column(name = "label")
    private String label;

    @Column(name = "help_url", length = 512)
    private String helpURL;

    @Lob
    @Column(name = "description", columnDefinition = "text")
    private String description;

    @Column(name = "scope", nullable = false)
    private String scope;

    @JdbcTypeCode(SqlTypes.SMALLINT)
    @Column(name = "enabled", nullable = false)
    private Integer enabled = 1;

    @Column(name = "hash", nullable = false, length = 64)
    private String hash;

    @Column(name = "schedule_interval", nullable = false)
    private Integer scheduleInterval;

    @Column(name = "service_name", nullable = false)
    private String serviceName;

    @Column(name = "source_type", nullable = false)
    private String sourceType;

    @JdbcTypeCode(SqlTypes.SMALLINT)
    @Column(name = "ignore_host", nullable = false)
    private Integer ignoreHost = 0;

    @Column(name = "repeat_tolerance", nullable = false)
    private Integer repeatTolerance = 1;

    @Column(name = "repeat_tolerance_enabled", nullable = false)
    private Short repeatToleranceEnabled = 0;

    @ManyToMany(mappedBy = "alertDefinitions",
        cascade = {CascadeType.PERSIST, CascadeType.MERGE, CascadeType.REFRESH})
    private Set<AlertGroupEntity> alertGroups = new HashSet<>();

    public Long getDefinitionId() { return definitionId; }
    public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }

    public String getSource() { return source; }
    public void setSource(String alertSource) { source = alertSource; }

    public Long getClusterId() { return clusterId; }
    public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

    public String getComponentName() { return componentName; }
    public void setComponentName(String componentName) { this.componentName = componentName; }

    public String getDefinitionName() { return definitionName; }
    public void setDefinitionName(String definitionName) { this.definitionName = definitionName; }

    public String getLabel() { return label; }
    public void setLabel(String label) { this.label = label; }

    public String getHelpURL() { return helpURL; }
    public void setHelpURL(String helpURL) { this.helpURL = helpURL; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getScope() { return scope; }
    public void setScope(String scope) { this.scope = scope; }

    public boolean getEnabled() { return !Objects.equals(enabled, 0); }
    public void setEnabled(boolean enabled) { this.enabled = enabled ? 1 : 0; }

    public String getHash() { return hash; }
    public void setHash(String hash) { this.hash = hash; }

    public Integer getScheduleInterval() { return scheduleInterval; }
    public void setScheduleInterval(Integer scheduleInterval) { this.scheduleInterval = scheduleInterval; }

    public String getServiceName() { return serviceName; }
    public void setServiceName(String serviceName) { this.serviceName = serviceName; }

    public String getSourceType() { return sourceType; }
    public void setSourceType(String sourceType) { this.sourceType = sourceType; }

    public Integer getIgnoreHost() { return ignoreHost; }
    public void setIgnoreHost(Integer ignoreHost) { this.ignoreHost = ignoreHost; }
    public boolean isHostIgnored() { return !Objects.equals(ignoreHost, 0); }
    public void setHostIgnored(boolean ignoreHost) { this.ignoreHost = ignoreHost ? 1 : 0; }

    public int getRepeatTolerance() { return repeatTolerance; }
    public void setRepeatTolerance(int repeatTolerance) { this.repeatTolerance = repeatTolerance; }

    public Short getRepeatToleranceEnabled() { return repeatToleranceEnabled; }
    public boolean isRepeatToleranceEnabled() { return !Objects.equals(repeatToleranceEnabled, (short) 0); }

    public void setRepeatToleranceEnabled(boolean enabled) {
        repeatToleranceEnabled = (short) (enabled ? 1 : 0);
    }

    public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) {
        this.repeatToleranceEnabled = repeatToleranceEnabled;
    }

    public Set<AlertGroupEntity> getAlertGroups() {
        return alertGroups == null ? Collections.emptySet() : Collections.unmodifiableSet(alertGroups);
    }

    public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
        this.alertGroups = alertGroups;
    }

    protected void addAlertGroup(AlertGroupEntity alertGroup) {
        if (alertGroups == null) alertGroups = new HashSet<>();
        alertGroups.add(alertGroup);
    }

    protected void removeAlertGroup(AlertGroupEntity alertGroup) {
        if (alertGroups != null) alertGroups.remove(alertGroup);
    }

    @PreRemove
    public void preRemove() {
        for (AlertGroupEntity group : new HashSet<>(getAlertGroups())) {
            group.removeAlertDefinition(this);
        }
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) return true;
        if (object == null || getClass() != object.getClass()) return false;
        AlertDefinitionEntity that = (AlertDefinitionEntity) object;
        if (definitionId != null) return definitionId.equals(that.definitionId);
        return that.definitionId == null && Objects.equals(clusterId, that.clusterId)
            && Objects.equals(definitionName, that.definitionName);
    }

    @Override
    public int hashCode() {
        return definitionId == null
            ? Objects.hash(definitionId, clusterId, definitionName) : definitionId.hashCode();
    }

    @Override
    public String toString() {
        return getClass().getSimpleName() + "{id=" + definitionId + ", name=" + definitionName
            + ", serviceName=" + serviceName + ", componentName=" + componentName
            + ", enabled=" + enabled + ", hash=" + hash + "}";
    }
}
```
FILE: AlertGroupEntity.java | JavaEntity
```java
// Modified from the supplied Apache Software Foundation source, Apache License 2.0.
package Shop;

import jakarta.persistence.*;
import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "alert_group", schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = {"cluster_id", "group_name"}))
@TableGenerator(
    name = "alert_group_id_generator", schema = "{{schema}}", table = "ambari_sequences",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq", initialValue = 0)
@NamedQuery(name = "AlertGroupEntity.findAll", query = AlertGroupEntityFindAll.JPQL)
@NamedQuery(name = "AlertGroupEntity.findAllInCluster", query = AlertGroupEntityFindAllInCluster.JPQL)
@NamedQuery(name = "AlertGroupEntity.findByNameInCluster", query = AlertGroupEntityFindByNameInCluster.JPQL)
@NamedQuery(name = "AlertGroupEntity.findServiceDefaultGroup", query = AlertGroupEntityFindServiceDefaultGroup.JPQL)
@NamedQuery(name = "AlertGroupEntity.findByIds", query = AlertGroupEntityFindByIds.JPQL)
public class AlertGroupEntity {
    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
    @Column(name = "group_id", nullable = false, updatable = false)
    private Long groupId;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "group_name", nullable = false)
    private String groupName;

    @JdbcTypeCode(SqlTypes.SMALLINT)
    @Column(name = "is_default", nullable = false)
    private Integer isDefault = 0;

    @Column(name = "service_name")
    private String serviceName;

    @ManyToMany(cascade = CascadeType.MERGE)
    @JoinTable(name = "alert_grouping", schema = "{{schema}}",
        joinColumns = @JoinColumn(name = "group_id", nullable = false),
        inverseJoinColumns = @JoinColumn(name = "definition_id", nullable = false))
    private Set<AlertDefinitionEntity> alertDefinitions = new HashSet<>();

    @ManyToMany(fetch = FetchType.EAGER, cascade = {CascadeType.MERGE, CascadeType.REFRESH})
    @JoinTable(name = "alert_group_target", schema = "{{schema}}",
        joinColumns = @JoinColumn(name = "group_id", nullable = false),
        inverseJoinColumns = @JoinColumn(name = "target_id", nullable = false))
    private Set<AlertTargetEntity> alertTargets = new HashSet<>();

    public Long getGroupId() { return groupId; }
    public void setGroupId(Long groupId) { this.groupId = groupId; }

    public Long getClusterId() { return clusterId; }
    public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }

    public Integer getIsDefault() { return isDefault; }
    public void setIsDefault(Integer isDefault) { this.isDefault = isDefault; }
    public boolean isDefault() { return isDefault != 0; }
    public void setDefault(boolean isDefault) { this.isDefault = isDefault ? 1 : 0; }

    public String getServiceName() { return serviceName; }
    public void setServiceName(String serviceName) { this.serviceName = serviceName; }

    public Set<AlertDefinitionEntity> getAlertDefinitions() {
        if (alertDefinitions == null) alertDefinitions = new HashSet<>();
        return Collections.unmodifiableSet(alertDefinitions);
    }

    public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
        if (this.alertDefinitions != null) {
            for (AlertDefinitionEntity definition : this.alertDefinitions) {
                definition.removeAlertGroup(this);
            }
        }
        this.alertDefinitions = alertDefinitions;
        if (alertDefinitions != null) {
            for (AlertDefinitionEntity definition : alertDefinitions) {
                definition.addAlertGroup(this);
            }
        }
    }

    public void addAlertDefinition(AlertDefinitionEntity definition) {
        if (alertDefinitions == null) alertDefinitions = new HashSet<>();
        alertDefinitions.add(definition);
        definition.addAlertGroup(this);
    }

    public void removeAlertDefinition(AlertDefinitionEntity definition) {
        if (alertDefinitions != null) alertDefinitions.remove(definition);
        definition.removeAlertGroup(this);
    }

    public Set<AlertTargetEntity> getAlertTargets() {
        return alertTargets == null ? Collections.emptySet() : Collections.unmodifiableSet(alertTargets);
    }

    public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
        for (AlertTargetEntity target : new HashSet<>(getAlertTargets())) {
            target.removeAlertGroup(this);
        }
        if (alertTargets != null) {
            for (AlertTargetEntity target : alertTargets) {
                target.addAlertGroup(this);
            }
        }
        this.alertTargets = alertTargets;
    }

    public void addAlertTarget(AlertTargetEntity alertTarget) {
        if (alertTargets == null) alertTargets = new HashSet<>();
        alertTargets.add(alertTarget);
        alertTarget.addAlertGroup(this);
    }

    public void removeAlertTarget(AlertTargetEntity alertTarget) {
        if (alertTargets != null) alertTargets.remove(alertTarget);
        alertTarget.removeAlertGroup(this);
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) return true;
        if (object == null || getClass() != object.getClass()) return false;
        AlertGroupEntity that = (AlertGroupEntity) object;
        if (groupId != null) return groupId.equals(that.groupId);
        return that.groupId == null && Objects.equals(clusterId, that.clusterId)
            && Objects.equals(groupName, that.groupName)
            && Objects.equals(serviceName, that.serviceName);
    }

    @Override
    public int hashCode() {
        return groupId == null
            ? Objects.hash(groupId, clusterId, groupName, serviceName) : groupId.hashCode();
    }

    @Override
    public String toString() {
        return getClass().getSimpleName() + "{id=" + groupId + ", name=" + groupName
            + ", default=" + isDefault + "}";
    }
}
```
FILE: AlertHistoryEntity.java | JavaEntity
```java
// Modified from the supplied Apache Software Foundation source, Apache License 2.0.
package Shop;

import jakarta.persistence.*;
import java.util.Objects;

@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(
    name = "alert_history_id_generator", schema = "{{schema}}", table = "ambari_sequences",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_history_id_seq", initialValue = 0)
@NamedQuery(name = "AlertHistoryEntity.findAll", query = AlertHistoryEntityFindAll.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findAllInCluster", query = AlertHistoryEntityFindAllInCluster.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findAllInClusterWithState", query = AlertHistoryEntityFindAllInClusterWithState.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findAllInClusterBetweenDates", query = AlertHistoryEntityFindAllInClusterBetweenDates.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findAllInClusterBeforeDate", query = AlertHistoryEntityFindAllInClusterBeforeDate.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findAllIdsInClusterBeforeDate", query = AlertHistoryEntityFindAllIdsInClusterBeforeDate.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findAllInClusterAfterDate", query = AlertHistoryEntityFindAllInClusterAfterDate.JPQL)
@NamedQuery(name = "AlertHistoryEntity.findHistoryIdsByDefinitionId", query = AlertHistoryEntityFindHistoryIdsByDefinitionId.JPQL)
public class AlertHistoryEntity {
    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
    @Column(name = "alert_id", nullable = false, updatable = false)
    private Long alertId;

    @Column(name = "alert_instance")
    private String alertInstance;

    @Column(name = "alert_label", length = 1024)
    private String alertLabel;

    @Column(name = "alert_state", nullable = false)
    private String alertState;

    @Lob
    @Column(name = "alert_text", columnDefinition = "text")
    private String alertText;

    @Column(name = "alert_timestamp", nullable = false)
    private Long alertTimestamp;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "component_name")
    private String componentName;

    @Column(name = "host_name")
    private String hostName;

    @Column(name = "service_name", nullable = false)
    private String serviceName;

    @ManyToOne(optional = false)
    @JoinColumn(name = "alert_definition_id", nullable = false)
    private AlertDefinitionEntity alertDefinition;

    @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false)
    private Long alertDefinitionId;

    public Long getAlertId() { return alertId; }
    public void setAlertId(Long alertId) { this.alertId = alertId; }

    public String getAlertInstance() { return alertInstance; }
    public void setAlertInstance(String alertInstance) { this.alertInstance = alertInstance; }

    public String getAlertLabel() { return alertLabel; }
    public void setAlertLabel(String alertLabel) { this.alertLabel = alertLabel; }

    public String getAlertState() { return alertState; }
    public void setAlertState(String alertState) { this.alertState = alertState; }

    public String getAlertText() { return alertText; }
    public void setAlertText(String alertText) { this.alertText = alertText; }

    public Long getAlertTimestamp() { return alertTimestamp; }
    public void setAlertTimestamp(Long alertTimestamp) { this.alertTimestamp = alertTimestamp; }

    public Long getClusterId() { return clusterId; }
    public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

    public String getComponentName() { return componentName; }
    public void setComponentName(String componentName) { this.componentName = componentName; }

    public String getHostName() { return hostName; }
    public void setHostName(String hostName) { this.hostName = hostName; }

    public String getServiceName() { return serviceName; }
    public void setServiceName(String serviceName) { this.serviceName = serviceName; }

    public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }

    public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
        this.alertDefinition = alertDefinition;
        alertDefinitionId = alertDefinition.getDefinitionId();
    }

    public Long getAlertDefinitionId() { return alertDefinitionId; }

    public void setAlertDefinitionId(Long alertDefinitionId) {
        this.alertDefinitionId = alertDefinitionId;
    }

    public int getAlertDefinitionHash() { return getAlertDefinition().hashCode(); }

    @Override
    public boolean equals(Object object) {
        if (this == object) return true;
        if (object == null || getClass() != object.getClass()) return false;
        AlertHistoryEntity that = (AlertHistoryEntity) object;
        if (alertId != null) return alertId.equals(that.alertId);
        return that.alertId == null
            && Objects.equals(clusterId, that.clusterId)
            && Objects.equals(alertInstance, that.alertInstance)
            && Objects.equals(alertLabel, that.alertLabel)
            && Objects.equals(alertState, that.alertState)
            && Objects.equals(alertText, that.alertText)
            && Objects.equals(alertTimestamp, that.alertTimestamp)
            && Objects.equals(serviceName, that.serviceName)
            && Objects.equals(componentName, that.componentName)
            && Objects.equals(hostName, that.hostName)
            && Objects.equals(alertDefinition, that.alertDefinition);
    }

    @Override
    public int hashCode() {
        if (alertId != null) return alertId.hashCode();
        return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText,
            alertTimestamp, serviceName, componentName, hostName, alertDefinition);
    }

    @Override
    public String toString() {
        return getClass().getSimpleName() + "{id=" + alertId + ", serviceName=" + serviceName
            + ", componentName=" + componentName + ", state=" + alertState
            + ", label=" + alertLabel + "}";
    }
}
```
FILE: AlertNoticeEntity.java | JavaEntity
```java
// Modified from the supplied Apache Software Foundation source, Apache License 2.0.
package Shop;

import jakarta.persistence.*;
import java.util.Objects;

@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(
    name = "alert_notice_id_generator", schema = "{{schema}}", table = "ambari_sequences",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_notice_id_seq", initialValue = 0)
@NamedQuery(name = "AlertNoticeEntity.findAll", query = AlertNoticeEntityFindAll.JPQL)
@NamedQuery(name = "AlertNoticeEntity.findByState", query = AlertNoticeEntityFindByState.JPQL)
@NamedQuery(name = "AlertNoticeEntity.findByUuid", query = AlertNoticeEntityFindByUuid.JPQL)
@NamedQuery(name = "AlertNoticeEntity.findByHistoryIds", query = AlertNoticeEntityFindByHistoryIds.JPQL)
public class AlertNoticeEntity {
    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
    @Column(name = "notification_id", nullable = false, updatable = false)
    private Long notificationId;

    @Column(name = "notify_state", nullable = false)
    private String notifyState;

    @Column(name = "uuid", nullable = false, unique = true, length = 64)
    private String uuid;

    @ManyToOne(optional = false)
    @JoinColumn(name = "history_id", nullable = false)
    private AlertHistoryEntity alertHistory;

    @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
    private Long historyId;

    @ManyToOne(optional = false, cascade = {CascadeType.MERGE, CascadeType.REFRESH})
    @JoinColumn(name = "target_id", nullable = false)
    private AlertTargetEntity alertTarget;

    public Long getNotificationId() { return notificationId; }
    public void setNotificationId(Long notificationId) { this.notificationId = notificationId; }

    public String getNotifyState() { return notifyState; }
    public void setNotifyState(String notifyState) { this.notifyState = notifyState; }

    public String getUuid() { return uuid; }
    public void setUuid(String uuid) { this.uuid = uuid; }

    public AlertHistoryEntity getAlertHistory() { return alertHistory; }

    public void setAlertHistory(AlertHistoryEntity alertHistory) {
        this.alertHistory = alertHistory;
        historyId = alertHistory.getAlertId();
    }

    public Long getHistoryId() { return historyId; }
    public void setHistoryId(Long historyId) { this.historyId = historyId; }

    public AlertTargetEntity getAlertTarget() { return alertTarget; }

    public void setAlertTarget(AlertTargetEntity alertTarget) {
        this.alertTarget = alertTarget;
        alertTarget.addAlertNotice(this);
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) return true;
        if (object == null || getClass() != object.getClass()) return false;
        AlertNoticeEntity that = (AlertNoticeEntity) object;
        return Objects.equals(uuid, that.uuid);
    }

    @Override
    public int hashCode() { return Objects.hashCode(uuid); }
}
```
FILE: AlertTargetEntity.java | JavaEntity
```java
// Modified from the supplied Apache Software Foundation source, Apache License 2.0.
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(
    name = "alert_target_id_generator", schema = "{{schema}}", table = "ambari_sequences",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq", initialValue = 0)
@NamedQuery(name = "AlertTargetEntity.findAll", query = AlertTargetEntityFindAll.JPQL)
@NamedQuery(name = "AlertTargetEntity.findAllGlobal", query = AlertTargetEntityFindAllGlobal.JPQL)
@NamedQuery(name = "AlertTargetEntity.findByName", query = AlertTargetEntityFindByName.JPQL)
@NamedQuery(name = "AlertTargetEntity.findByIds", query = AlertTargetEntityFindByIds.JPQL)
public class AlertTargetEntity {
    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
    @Column(name = "target_id", nullable = false, updatable = false)
    private Long targetId;

    @Column(name = "description", length = 1024)
    private String description;

    @Column(name = "notification_type", nullable = false, length = 64)
    private String notificationType;

    @Lob
    @Column(name = "properties", columnDefinition = "text")
    private String properties;

    @Column(name = "target_name", unique = true, nullable = false)
    private String targetName;

    @Column(name = "is_global", nullable = false)
    private Short isGlobal = 0;

    @Column(name = "is_enabled", nullable = false)
    private Short isEnabled = 1;

    @ManyToMany(fetch = FetchType.EAGER, mappedBy = "alertTargets",
        cascade = {CascadeType.MERGE, CascadeType.REFRESH})
    private Set<AlertGroupEntity> alertGroups = new HashSet<>();

    @ElementCollection
    @CollectionTable(name = "alert_target_states", schema = "{{schema}}",
        joinColumns = @JoinColumn(name = "target_id", nullable = false))
    @Column(name = "alert_state", nullable = false)
    private Set<String> alertStates = new HashSet<>();

    @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
    private List<AlertNoticeEntity> alertNotices = new ArrayList<>();

    public Long getTargetId() { return targetId; }
    public void setTargetId(Long targetId) { this.targetId = targetId; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getNotificationType() { return notificationType; }
    public void setNotificationType(String notificationType) { this.notificationType = notificationType; }

    public String getProperties() { return properties; }
    public void setProperties(String properties) { this.properties = properties; }

    public String getTargetName() { return targetName; }
    public void setTargetName(String targetName) { this.targetName = targetName; }

    public Short getIsGlobal() { return isGlobal; }
    public void setIsGlobal(Short isGlobal) { this.isGlobal = isGlobal; }
    public boolean isGlobal() { return isGlobal != 0; }
    public void setGlobal(boolean isGlobal) { this.isGlobal = (short) (isGlobal ? 1 : 0); }

    public Short getIsEnabled() { return isEnabled; }
    public void setIsEnabled(Short isEnabled) { this.isEnabled = isEnabled; }
    public boolean isEnabled() { return isEnabled != 0; }
    public void setEnabled(boolean isEnabled) { this.isEnabled = (short) (isEnabled ? 1 : 0); }

    public Set<String> getAlertStates() { return alertStates; }
    public void setAlertStates(Set<String> alertStates) { this.alertStates = alertStates; }

    public Set<AlertGroupEntity> getAlertGroups() {
        return alertGroups == null ? Collections.emptySet()
            : Collections.unmodifiableSet(new LinkedHashSet<>(alertGroups));
    }

    public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
        for (AlertGroupEntity group : getAlertGroups()) {
            group.removeAlertTarget(this);
        }
        this.alertGroups = alertGroups;
        if (alertGroups != null) {
            for (AlertGroupEntity group : alertGroups) {
                group.addAlertTarget(this);
            }
        }
    }

    protected void addAlertGroup(AlertGroupEntity alertGroup) {
        if (alertGroups == null) alertGroups = new HashSet<>();
        alertGroups.add(alertGroup);
    }

    protected void removeAlertGroup(AlertGroupEntity alertGroup) {
        if (alertGroups != null) alertGroups.remove(alertGroup);
    }

    protected void addAlertNotice(AlertNoticeEntity notice) {
        if (alertNotices == null) alertNotices = new ArrayList<>();
        alertNotices.add(notice);
    }

    public List<AlertNoticeEntity> getAlertNotices() { return alertNotices; }

    public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
        this.alertNotices = alertNotices;
    }

    @PreRemove
    public void preRemove() {
        for (AlertGroupEntity group : getAlertGroups()) {
            group.removeAlertTarget(this);
        }
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) return true;
        if (object == null || getClass() != object.getClass()) return false;
        AlertTargetEntity that = (AlertTargetEntity) object;
        if (targetId != null) return targetId.equals(that.targetId);
        return that.targetId == null
            && Objects.equals(targetName, that.targetName)
            && Objects.equals(notificationType, that.notificationType)
            && Objects.equals(isEnabled, that.isEnabled)
            && Objects.equals(description, that.description)
            && Objects.equals(isGlobal, that.isGlobal);
    }

    @Override
    public int hashCode() {
        return targetId == null
            ? Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal)
            : targetId.hashCode();
    }

    @Override
    public String toString() {
        return getClass().getSimpleName() + "{id=" + targetId + ", name=" + targetName + "}";
    }
}
```
FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindAll {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert";

    public static TypedQuery<AlertCurrentEntity> findAll(EntityManager em) {
        return em.createQuery(JPQL, AlertCurrentEntity.class);
    }
}
```
FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert
```
FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByCluster {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

    public static TypedQuery<AlertCurrentEntity> findByCluster(EntityManager em, Long clusterId) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```
FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByDefinitionId {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

    public static TypedQuery<AlertCurrentEntity> findByDefinitionId(EntityManager em, Long definitionId) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("definitionId", definitionId);
    }
}
```
FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```
FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class AlertCurrentEntityFindByService {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist";

    public static TypedQuery<AlertCurrentEntity> findByService(
            EntityManager em, Long clusterId, String serviceName, Collection<String> inlist) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("serviceName", serviceName)
            .setParameter("inlist", inlist);
    }
}
```
FILE: AlertCurrentEntityFindByService.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```
FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostAndName {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

    public static TypedQuery<AlertCurrentEntity> findByHostAndName(
            EntityManager em, Long clusterId, String definitionName, String hostName) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("definitionName", definitionName)
            .setParameter("hostName", hostName);
    }
}
```
FILE: AlertCurrentEntityFindByHostAndName.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```
FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByNameAndNoHost {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

    public static TypedQuery<AlertCurrentEntity> findByNameAndNoHost(
            EntityManager em, Long clusterId, String definitionName) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("definitionName", definitionName);
    }
}
```
FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```
FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostComponent {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

    public static TypedQuery<AlertCurrentEntity> findByHostComponent(
            EntityManager em, String serviceName, String componentName, String hostName) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("serviceName", serviceName)
            .setParameter("componentName", componentName)
            .setParameter("hostName", hostName);
    }
}
```
FILE: AlertCurrentEntityFindByHostComponent.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```
FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHost {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

    public static TypedQuery<AlertCurrentEntity> findByHost(EntityManager em, String hostName) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("hostName", hostName);
    }
}
```
FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```
FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByServiceName {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

    public static TypedQuery<AlertCurrentEntity> findByServiceName(EntityManager em, String serviceName) {
        return em.createQuery(JPQL, AlertCurrentEntity.class)
            .setParameter("serviceName", serviceName);
    }
}
```
FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```
FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindDisabled {
    static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

    public static TypedQuery<AlertCurrentEntity> findDisabled(EntityManager em) {
        return em.createQuery(JPQL, AlertCurrentEntity.class);
    }
}
```
FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```
FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAll {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad";

    public static TypedQuery<AlertDefinitionEntity> findAll(EntityManager em) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class);
    }
}
```
FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad
```
FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllInCluster {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

    public static TypedQuery<AlertDefinitionEntity> findAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```
FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllEnabledInCluster {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

    public static TypedQuery<AlertDefinitionEntity> findAllEnabledInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```
FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByName {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

    public static TypedQuery<AlertDefinitionEntity> findByName(
            EntityManager em, String definitionName, Long clusterId) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("definitionName", definitionName)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```
FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByService {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

    public static TypedQuery<AlertDefinitionEntity> findByService(
            EntityManager em, String serviceName, Long clusterId) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("serviceName", serviceName)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```
FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByServiceAndComponent {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

    public static TypedQuery<AlertDefinitionEntity> findByServiceAndComponent(
            EntityManager em, String serviceName, String componentName, Long clusterId) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("serviceName", serviceName)
            .setParameter("componentName", componentName)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertDefinitionEntityFindByServiceAndComponent.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```
FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class AlertDefinitionEntityFindByIds {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds";

    public static TypedQuery<AlertDefinitionEntity> findByIds(
            EntityManager em, Collection<Long> definitionIds) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("definitionIds", definitionIds);
    }
}
```
FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```
FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindBySourceType {
    static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

    public static TypedQuery<AlertDefinitionEntity> findBySourceType(
            EntityManager em, Long clusterId, String sourceType) {
        return em.createQuery(JPQL, AlertDefinitionEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("sourceType", sourceType);
    }
}
```
FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```
FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAll {
    static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

    public static TypedQuery<AlertGroupEntity> findAll(EntityManager em) {
        return em.createQuery(JPQL, AlertGroupEntity.class);
    }
}
```
FILE: AlertGroupEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup
```
FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAllInCluster {
    static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

    public static TypedQuery<AlertGroupEntity> findAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(JPQL, AlertGroupEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```
FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByNameInCluster {
    static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

    public static TypedQuery<AlertGroupEntity> findByNameInCluster(
            EntityManager em, String groupName, Long clusterId) {
        return em.createQuery(JPQL, AlertGroupEntity.class)
            .setParameter("groupName", groupName)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```
FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindServiceDefaultGroup {
    static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

    public static TypedQuery<AlertGroupEntity> findServiceDefaultGroup(
            EntityManager em, Long clusterId, String serviceName) {
        return em.createQuery(JPQL, AlertGroupEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("serviceName", serviceName);
    }
}
```
FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```
FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class AlertGroupEntityFindByIds {
    static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds";

    public static TypedQuery<AlertGroupEntity> findByIds(EntityManager em, Collection<Long> groupIds) {
        return em.createQuery(JPQL, AlertGroupEntity.class)
            .setParameter("groupIds", groupIds);
    }
}
```
FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```
FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAll {
    static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

    public static TypedQuery<AlertHistoryEntity> findAll(EntityManager em) {
        return em.createQuery(JPQL, AlertHistoryEntity.class);
    }
}
```
FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```
FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInCluster {
    static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

    public static TypedQuery<AlertHistoryEntity> findAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(JPQL, AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```
FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class AlertHistoryEntityFindAllInClusterWithState {
    static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates";

    public static TypedQuery<AlertHistoryEntity> findAllInClusterWithState(
            EntityManager em, Long clusterId, Collection<String> alertStates) {
        return em.createQuery(JPQL, AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("alertStates", alertStates);
    }
}
```
FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```
FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```
FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBetweenDates {
    static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

    public static TypedQuery<AlertHistoryEntity> findAllInClusterBetweenDates(
            EntityManager em, Long clusterId, Long startDate, Long endDate) {
        return em.createQuery(JPQL, AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("startDate", startDate)
            .setParameter("endDate", endDate);
    }
}
```
FILE: AlertHistoryEntityFindAllInClusterBetweenDates.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```
FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBeforeDate {
    static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static TypedQuery<AlertHistoryEntity> findAllInClusterBeforeDate(
            EntityManager em, Long clusterId, Long beforeDate) {
        return em.createQuery(JPQL, AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("beforeDate", beforeDate);
    }
}
```
FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```
FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindAllIdsInClusterBeforeDate {
    static final String JPQL = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static Query findAllIdsInClusterBeforeDate(
            EntityManager em, Long clusterId, Long beforeDate) {
        return em.createQuery(JPQL)
            .setParameter("clusterId", clusterId)
            .setParameter("beforeDate", beforeDate);
    }
}
```
FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery
```jpql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```
FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterAfterDate {
    static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

    public static TypedQuery<AlertHistoryEntity> findAllInClusterAfterDate(
            EntityManager em, Long clusterId, Long afterDate) {
        return em.createQuery(JPQL, AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("afterDate", afterDate);
    }
}
```
FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```
FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindHistoryIdsByDefinitionId {
    static final String JPQL = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

    public static Query findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
        return em.createQuery(JPQL)
            .setParameter("definitionId", definitionId);
    }
}
```
FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery
```jpql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```
FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindAll {
    static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice";

    public static TypedQuery<AlertNoticeEntity> findAll(EntityManager em) {
        return em.createQuery(JPQL, AlertNoticeEntity.class);
    }
}
```
FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice
```
FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByState {
    static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";

    public static TypedQuery<AlertNoticeEntity> findByState(EntityManager em, String notifyState) {
        return em.createQuery(JPQL, AlertNoticeEntity.class)
            .setParameter("notifyState", notifyState);
    }
}
```
FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```
FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByUuid {
    static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

    public static TypedQuery<AlertNoticeEntity> findByUuid(EntityManager em, String uuid) {
        return em.createQuery(JPQL, AlertNoticeEntity.class)
            .setParameter("uuid", uuid);
    }
}
```
FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```
FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class AlertNoticeEntityFindByHistoryIds {
    static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds";

    public static TypedQuery<AlertNoticeEntity> findByHistoryIds(
            EntityManager em, Collection<Long> historyIds) {
        return em.createQuery(JPQL, AlertNoticeEntity.class)
            .setParameter("historyIds", historyIds);
    }
}
```
FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```
FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAll {
    static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

    public static TypedQuery<AlertTargetEntity> findAll(EntityManager em) {
        return em.createQuery(JPQL, AlertTargetEntity.class);
    }
}
```
FILE: AlertTargetEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget
```
FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAllGlobal {
    static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

    public static TypedQuery<AlertTargetEntity> findAllGlobal(EntityManager em) {
        return em.createQuery(JPQL, AlertTargetEntity.class);
    }
}
```
FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```
FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByName {
    static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

    public static TypedQuery<AlertTargetEntity> findByName(EntityManager em, String targetName) {
        return em.createQuery(JPQL, AlertTargetEntity.class)
            .setParameter("targetName", targetName);
    }
}
```
FILE: AlertTargetEntityFindByName.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```
FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class AlertTargetEntityFindByIds {
    static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds";

    public static TypedQuery<AlertTargetEntity> findByIds(EntityManager em, Collection<Long> targetIds) {
        return em.createQuery(JPQL, AlertTargetEntity.class)
            .setParameter("targetIds", targetIds);
    }
}
```
FILE: AlertTargetEntityFindByIds.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```
REPORT:
```json
{
  "model": "OpenAI GPT-6 (Codex, exact build identifier unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex operating instructions, tool and skill descriptions, sandbox permissions, previously approved command prefixes, and workspace metadata for [redacted], including the shell, date and time zone. I ignored that workspace and prior activity context for the translation."
  ],
  "assumptions": [
    "The six entities and 39 named SELECT queries constitute the input. The comment about removal in AlertNoticeEntity supplies no additional query.",
    "Each query class and JPQL file uses the entity name followed by the capitalized method name to avoid collisions within Shop. The named queries retain their full original names. Each static method retains the portion after the dot and takes parameters in first-appearance order.",
    "The caller compiles the entity and query classes together. The named-query annotations reference compile-time string constants in the query classes so both entry points use identical JPQL.",
    "Identifiers and millisecond timestamps use Long. Textual states, scopes and source types use String. IN parameters accept collections of the corresponding element type. The two history ID projections return Query with Long elements.",
    "The database constraints determine association cardinality. Multiple current alerts can share a definition, so AlertCurrentEntity.alertDefinition uses ManyToOne. The unique history_id uses OneToOne. The current alert and its history may reference different definitions, so each query follows the association specified in the input.",
    "The supplied AlertTargetEntity contains comments for alert states but omits their declaration and accessors. I mapped alert_target_states as a lazy Set<String> named alertStates. Duplicate identical state rows collapse in that Java set. None of the supplied queries joins this collection.",
    "Numeric flags retain their stored values for JPQL comparisons. Integer fields backed by SMALLINT use Hibernate's SMALLINT JDBC type. Boolean convenience methods retain the source's nonzero semantics.",
    "I used standard Java collection and equality operations in place of Guava and Apache Commons, corrected the invalid lifecycle and LOB annotations, and omitted unavailable application imports and EclipseLink cache hints. The caller disables query caching.",
    "The table generators retain the source segment names, initial values and Jakarta Persistence default allocation size. The requested SELECT queries do not allocate identifiers. Compatibility of future writes with existing generator counters was not verified.",
    "I reviewed the translation from the supplied text only. Compilation, Hibernate bootstrap and database results remain unverified because the request prohibited tool use and execution."
  ]
}
```