FILE: AlertCurrentEntity.java | JavaEntity

```java
package Shop;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The most recently received alert data for a given instance. There will only
 * ever be a single entity for each given alert definition.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", schema = "{{schema}}",
        pkColumnName = "sequence_name", valueColumnName = "sequence_value",
        pkColumnValue = "alert_current_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertCurrentEntity.findAll", query = "SELECT alert FROM AlertCurrentEntity alert"),
    @NamedQuery(name = "AlertCurrentEntity.findByCluster", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId"),
    @NamedQuery(name = "AlertCurrentEntity.findByDefinitionId", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId"),
    @NamedQuery(name = "AlertCurrentEntity.findByService", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist"),
    @NamedQuery(name = "AlertCurrentEntity.findByHostAndName", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName"),
    @NamedQuery(name = "AlertCurrentEntity.findByNameAndNoHost", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL"),
    @NamedQuery(name = "AlertCurrentEntity.findByHostComponent", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName"),
    @NamedQuery(name = "AlertCurrentEntity.findByHost", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName"),
    @NamedQuery(name = "AlertCurrentEntity.findByServiceName", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName"),
    @NamedQuery(name = "AlertCurrentEntity.findDisabled", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0")
})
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

    @Column(name = "maintenance_state", length = 255)
    private String maintenanceState = "OFF";

    @Column(name = "original_timestamp", nullable = false)
    private Long originalTimestamp;

    @Column(name = "latest_text")
    private String latestText = null;

    @Column(name = "occurrences", nullable = false)
    private Long occurrences = Long.valueOf(1);

    @Column(name = "firmness", nullable = false)
    private String firmness = "HARD";

    /**
     * Unidirectional one-to-one association to AlertHistoryEntity.
     */
    @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
    @JoinColumn(name = "history_id", unique = true, nullable = false)
    private AlertHistoryEntity alertHistory;

    /**
     * Unidirectional one-to-one association to AlertDefinitionEntity.
     */
    @OneToOne
    @JoinColumn(name = "definition_id", nullable = false)
    private AlertDefinitionEntity alertDefinition;

    public AlertCurrentEntity() {
    }

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long alertId) {
        this.alertId = alertId;
    }

    public Long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(Long historyId) {
        this.historyId = historyId;
    }

    public Long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(Long definitionId) {
        this.definitionId = definitionId;
    }

    public Long getLatestTimestamp() {
        return latestTimestamp;
    }

    public void setLatestTimestamp(Long latestTimestamp) {
        this.latestTimestamp = latestTimestamp;
    }

    public String getMaintenanceState() {
        return maintenanceState;
    }

    public void setMaintenanceState(String maintenanceState) {
        this.maintenanceState = maintenanceState;
    }

    public Long getOriginalTimestamp() {
        return originalTimestamp;
    }

    public void setOriginalTimestamp(Long originalTimestamp) {
        this.originalTimestamp = originalTimestamp;
    }

    public String getLatestText() {
        return latestText;
    }

    public void setLatestText(String text) {
        latestText = text;
    }

    public Long getOccurrences() {
        return occurrences;
    }

    public void setOccurrences(long occurrences) {
        this.occurrences = Long.valueOf(occurrences);
    }

    public String getFirmness() {
        return firmness;
    }

    public void setFirmness(String firmness) {
        this.firmness = firmness;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity alertHistory) {
        this.alertHistory = alertHistory;
        historyId = alertHistory.getAlertId();
        alertDefinition = alertHistory.getAlertDefinition();
        definitionId = alertHistory.getAlertDefinitionId();
        latestText = alertHistory.getAlertText();
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
        this.alertDefinition = alertDefinition;
        if (null != alertDefinition) {
            definitionId = alertDefinition.getDefinitionId();
        }
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) {
            return true;
        }

        if (object == null || getClass() != object.getClass()) {
            return false;
        }

        AlertCurrentEntity that = (AlertCurrentEntity) object;

        return Objects.equals(alertId, that.alertId) && Objects.equals(alertHistory, that.alertHistory);
    }

    @Override
    public int hashCode() {
        return Objects.hash(alertId, alertHistory);
    }

    @Override
    public String toString() {
        StringBuilder buffer = new StringBuilder("AlertCurrentEntity{");
        buffer.append("alertId=").append(alertId);
        if (null != alertDefinition) {
            buffer.append(", name=").append(alertDefinition.getDefinitionName());
        }

        if (null != alertHistory) {
            buffer.append(", state=").append(alertHistory.getAlertState());
        }

        buffer.append(", latestTimestamp=").append(latestTimestamp);

        buffer.append("}");
        return buffer.toString();
    }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity

```java
package Shop;

import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * An alert that needs to run in the system. Each received alert from an agent
 * is essentially an instance of this template.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = {
        "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", schema = "{{schema}}",
        pkColumnName = "sequence_name", valueColumnName = "sequence_value",
        pkColumnValue = "alert_definition_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertDefinitionEntity.findAll", query = "SELECT ad FROM AlertDefinitionEntity ad"),
    @NamedQuery(name = "AlertDefinitionEntity.findAllInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findAllEnabledInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1"),
    @NamedQuery(name = "AlertDefinitionEntity.findByName", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findByService", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findByServiceAndComponent", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findByIds", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds"),
    @NamedQuery(name = "AlertDefinitionEntity.findBySourceType", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType")
})
public class AlertDefinitionEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
    @Column(name = "definition_id", nullable = false, updatable = false)
    private Long definitionId;

    @Basic
    @Column(name = "alert_source", nullable = false)
    private String source;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "component_name", length = 255)
    private String componentName;

    @Column(name = "definition_name", nullable = false, length = 255)
    private String definitionName;

    @Column(name = "label", nullable = true, length = 255)
    private String label;

    @Column(name = "help_url", nullable = true, length = 512)
    private String helpURL;

    @Basic
    @Column(name = "description", nullable = true)
    private String description;

    @Column(name = "scope", length = 255)
    private String scope;

    @Column(name = "enabled", nullable = false)
    private Integer enabled = Integer.valueOf(1);

    @Column(name = "hash", nullable = false, length = 64)
    private String hash;

    @Column(name = "schedule_interval", nullable = false)
    private Integer scheduleInterval;

    @Column(name = "service_name", nullable = false, length = 255)
    private String serviceName;

    @Column(name = "source_type", nullable = false, length = 255)
    private String sourceType;

    @Column(name = "ignore_host", nullable = false)
    private Integer ignoreHost = Integer.valueOf(0);

    @Column(name = "repeat_tolerance", nullable = false)
    private Integer repeatTolerance = Integer.valueOf(1);

    @Column(name = "repeat_tolerance_enabled", nullable = false)
    private Short repeatToleranceEnabled = Short.valueOf((short) 0);

    /**
     * Bi-directional many-to-many association to AlertGroupEntity.
     */
    @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST, CascadeType.MERGE,
            CascadeType.REFRESH })
    private Set<AlertGroupEntity> alertGroups;

    public AlertDefinitionEntity() {
    }

    public Long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(Long definitionId) {
        this.definitionId = definitionId;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String alertSource) {
        source = alertSource;
    }

    public Long getClusterId() {
        return clusterId;
    }

    public void setClusterId(Long clusterId) {
        this.clusterId = clusterId;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String componentName) {
        this.componentName = componentName;
    }

    public String getScope() {
        return scope;
    }

    public void setScope(String scope) {
        this.scope = scope;
    }

    public String getDefinitionName() {
        return definitionName;
    }

    public void setDefinitionName(String definitionName) {
        this.definitionName = definitionName;
    }

    public boolean getEnabled() {
        return !Objects.equals(enabled, 0);
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled ? Integer.valueOf(1) : Integer.valueOf(0);
    }

    public boolean isHostIgnored() {
        return !Objects.equals(ignoreHost, 0);
    }

    public void setHostIgnored(boolean ignoreHost) {
        this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0);
    }

    public String getHash() {
        return hash;
    }

    public void setHash(String hash) {
        this.hash = hash;
    }

    public Integer getScheduleInterval() {
        return scheduleInterval;
    }

    public void setScheduleInterval(Integer scheduleInterval) {
        this.scheduleInterval = scheduleInterval;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public String getSourceType() {
        return sourceType;
    }

    public void setSourceType(String sourceType) {
        this.sourceType = sourceType;
    }

    public Set<AlertGroupEntity> getAlertGroups() {
        return Collections.unmodifiableSet(alertGroups);
    }

    public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
        this.alertGroups = alertGroups;
    }

    public void setLabel(String label) {
        this.label = label;
    }

    public String getLabel() {
        return label;
    }

    public String getHelpURL() {
        return helpURL;
    }

    public void setHelpURL(String helpURL) {
        this.helpURL = helpURL;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public int getRepeatTolerance() {
        return repeatTolerance;
    }

    public void setRepeatTolerance(int repeatTolerance) {
        this.repeatTolerance = Integer.valueOf(repeatTolerance);
    }

    public boolean isRepeatToleranceEnabled() {
        return !Objects.equals(repeatToleranceEnabled, (short) 0);
    }

    public void setRepeatToleranceEnabled(boolean enabled) {
        repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
    }

    protected void addAlertGroup(AlertGroupEntity alertGroup) {
        if (null == alertGroups) {
            alertGroups = new HashSet<>();
        }

        alertGroups.add(alertGroup);
    }

    protected void removeAlertGroup(AlertGroupEntity alertGroup) {
        if (null != alertGroups && alertGroups.contains(alertGroup)) {
            alertGroups.remove(alertGroup);
        }
    }

    @PreRemove
    public void preRemove() {
        if (null == alertGroups || alertGroups.size() == 0) {
            return;
        }

        Iterator<AlertGroupEntity> iterator = alertGroups.iterator();
        while (iterator.hasNext()) {
            AlertGroupEntity group = iterator.next();
            iterator.remove();

            group.removeAlertDefinition(this);
        }
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) {
            return true;
        }

        if (object == null || getClass() != object.getClass()) {
            return false;
        }

        AlertDefinitionEntity that = (AlertDefinitionEntity) object;

        if (null != definitionId) {
            return Objects.equals(definitionId, that.definitionId);
        }

        return Objects.equals(definitionId, that.definitionId) && Objects.equals(clusterId, that.clusterId)
                && Objects.equals(definitionName, that.definitionName);
    }

    @Override
    public int hashCode() {
        if (null != definitionId) {
            return definitionId.hashCode();
        }

        return Objects.hash(definitionId, clusterId, definitionName);
    }

    @Override
    public String toString() {
        StringBuilder buffer = new StringBuilder();
        buffer.append(getClass().getSimpleName());
        buffer.append("{");
        buffer.append("id=").append(definitionId);
        buffer.append(", name=").append(definitionName);
        buffer.append(", serviceName=").append(serviceName);
        buffer.append(", componentName=").append(componentName);
        buffer.append(", enabled=").append(enabled);
        buffer.append(", hash=").append(hash);
        buffer.append("}");
        return buffer.toString();
    }
}
```

FILE: AlertGroupEntity.java | JavaEntity

```java
package Shop;

import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinTable;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * Manages the logical groupings of alert definitions in order to easily define
 * what alerts an alert target should be notified on.
 */
@Entity
@Table(name = "alert_group", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = {
        "cluster_id", "group_name" }))
@TableGenerator(name = "alert_group_id_generator", table = "ambari_sequences", schema = "{{schema}}",
        pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_group_id_seq",
        initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertGroupEntity.findAll", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup"),
    @NamedQuery(name = "AlertGroupEntity.findAllInCluster", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId"),
    @NamedQuery(name = "AlertGroupEntity.findByNameInCluster", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId"),
    @NamedQuery(name = "AlertGroupEntity.findServiceDefaultGroup", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1"),
    @NamedQuery(name = "AlertGroupEntity.findByIds", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds")
})
public class AlertGroupEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
    @Column(name = "group_id", nullable = false, updatable = false)
    private Long groupId;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "group_name", nullable = false, length = 255)
    private String groupName;

    @Column(name = "is_default", nullable = false)
    private Integer isDefault = Integer.valueOf(0);

    @Column(name = "service_name", nullable = true, length = 255)
    private String serviceName;

    /**
     * Bi-directional many-to-many association to AlertDefinitionEntity.
     */
    @ManyToMany(cascade = CascadeType.MERGE)
    @JoinTable(name = "alert_grouping", schema = "{{schema}}", joinColumns = { @JoinColumn(name = "group_id", nullable = false) }, inverseJoinColumns = {
            @JoinColumn(name = "definition_id", nullable = false) })
    private Set<AlertDefinitionEntity> alertDefinitions;

    /**
     * Unidirectional many-to-many association to AlertTargetEntity.
     */
    @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
    @JoinTable(name = "alert_group_target", schema = "{{schema}}", joinColumns = { @JoinColumn(name = "group_id", nullable = false) }, inverseJoinColumns = {
            @JoinColumn(name = "target_id", nullable = false) })
    private Set<AlertTargetEntity> alertTargets;

    public AlertGroupEntity() {
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getClusterId() {
        return clusterId;
    }

    public void setClusterId(Long clusterId) {
        this.clusterId = clusterId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public boolean isDefault() {
        return isDefault == 0 ? false : true;
    }

    public void setDefault(boolean isDefault) {
        this.isDefault = isDefault == false ? Integer.valueOf(0) : Integer.valueOf(1);
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public Set<AlertDefinitionEntity> getAlertDefinitions() {
        if (null == alertDefinitions) {
            alertDefinitions = new HashSet<>();
        }

        return Collections.unmodifiableSet(alertDefinitions);
    }

    public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
        if (null != this.alertDefinitions) {
            for (AlertDefinitionEntity definition : this.alertDefinitions) {
                definition.removeAlertGroup(this);
            }
        }

        this.alertDefinitions = alertDefinitions;

        if (null != alertDefinitions) {
            for (AlertDefinitionEntity definition : alertDefinitions) {
                definition.addAlertGroup(this);
            }
        }
    }

    public void addAlertDefinition(AlertDefinitionEntity definition) {
        if (null == alertDefinitions) {
            alertDefinitions = new HashSet<>();
        }

        alertDefinitions.add(definition);
        definition.addAlertGroup(this);
    }

    public void removeAlertDefinition(AlertDefinitionEntity definition) {
        if (null != alertDefinitions) {
            alertDefinitions.remove(definition);
        }

        definition.removeAlertGroup(this);
    }

    public Set<AlertTargetEntity> getAlertTargets() {
        if (null == alertTargets) {
            return Collections.emptySet();
        }

        return Collections.unmodifiableSet(alertTargets);
    }

    public void addAlertTarget(AlertTargetEntity alertTarget) {
        if (null == alertTargets) {
            alertTargets = new HashSet<>();
        }

        alertTargets.add(alertTarget);
        alertTarget.addAlertGroup(this);
    }

    public void removeAlertTarget(AlertTargetEntity alertTarget) {
        if (null != alertTargets) {
            alertTargets.remove(alertTarget);
        }

        alertTarget.removeAlertGroup(this);
    }

    public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
        if (null != this.alertTargets) {
            Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
            for (AlertTargetEntity target : copyOfAssociatedTargets) {
                target.removeAlertGroup(this);
            }
        }

        if (null != alertTargets) {
            for (AlertTargetEntity target : alertTargets) {
                target.addAlertGroup(this);
            }
        }

        this.alertTargets = alertTargets;
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) {
            return true;
        }

        if (object == null || getClass() != object.getClass()) {
            return false;
        }

        AlertGroupEntity that = (AlertGroupEntity) object;

        if (null != groupId) {
            return Objects.equals(groupId, that.groupId);
        }

        return Objects.equals(groupId, that.groupId) && Objects.equals(clusterId, that.clusterId)
                && Objects.equals(groupName, that.groupName) && Objects.equals(serviceName, that.serviceName);
    }

    @Override
    public int hashCode() {
        if (null != groupId) {
            return groupId.hashCode();
        }

        return Objects.hash(groupId, clusterId, groupName, serviceName);
    }

    @Override
    public String toString() {
        StringBuilder buffer = new StringBuilder();
        buffer.append(getClass().getSimpleName());
        buffer.append("{");
        buffer.append("id=").append(groupId);
        buffer.append(", name=").append(groupName);
        buffer.append(", default=").append(isDefault);
        buffer.append("}");
        return buffer.toString();
    }
}
```

FILE: AlertHistoryEntity.java | JavaEntity

```java
package Shop;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * An instance of an alert state change that was received.
 */
@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", schema = "{{schema}}",
        pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq",
        initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertHistoryEntity.findAll", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInCluster", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterWithState", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBetweenDates", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBeforeDate", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate"),
    @NamedQuery(name = "AlertHistoryEntity.findAllIdsInClusterBeforeDate", query = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterAfterDate", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate"),
    @NamedQuery(name = "AlertHistoryEntity.findHistoryIdsByDefinitionId", query = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
})
public class AlertHistoryEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
    @Column(name = "alert_id", nullable = false, updatable = false)
    private Long alertId;

    @Column(name = "alert_instance", length = 255)
    private String alertInstance;

    @Column(name = "alert_label", length = 1024)
    private String alertLabel;

    @Column(name = "alert_state", nullable = false, length = 255)
    private String alertState;

    @Column(name = "alert_text")
    private String alertText;

    @Column(name = "alert_timestamp", nullable = false)
    private Long alertTimestamp;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "component_name", length = 255)
    private String componentName;

    @Column(name = "host_name", length = 255)
    private String hostName;

    @Column(name = "service_name", nullable = false, length = 255)
    private String serviceName;

    /**
     * Unidirectional many-to-one association to AlertDefinitionEntity.
     */
    @ManyToOne
    @JoinColumn(name = "alert_definition_id", nullable = false)
    private AlertDefinitionEntity alertDefinition;

    @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false)
    private Long alertDefinitionId;

    public AlertHistoryEntity() {
    }

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long alertId) {
        this.alertId = alertId;
    }

    public String getAlertInstance() {
        return alertInstance;
    }

    public void setAlertInstance(String alertInstance) {
        this.alertInstance = alertInstance;
    }

    public String getAlertLabel() {
        return alertLabel;
    }

    public void setAlertLabel(String alertLabel) {
        this.alertLabel = alertLabel;
    }

    public String getAlertState() {
        return alertState;
    }

    public void setAlertState(String alertState) {
        this.alertState = alertState;
    }

    public String getAlertText() {
        return alertText;
    }

    public void setAlertText(String alertText) {
        this.alertText = alertText;
    }

    public Long getAlertTimestamp() {
        return alertTimestamp;
    }

    public void setAlertTimestamp(Long alertTimestamp) {
        this.alertTimestamp = alertTimestamp;
    }

    public Long getClusterId() {
        return clusterId;
    }

    public void setClusterId(Long clusterId) {
        this.clusterId = clusterId;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String componentName) {
        this.componentName = componentName;
    }

    public String getHostName() {
        return hostName;
    }

    public void setHostName(String hostName) {
        this.hostName = hostName;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
        this.alertDefinition = alertDefinition;
        alertDefinitionId = alertDefinition.getDefinitionId();
    }

    public Long getAlertDefinitionId() {
        return alertDefinitionId;
    }

    public void setAlertDefinitionId(Long alertDefinitionId) {
        this.alertDefinitionId = alertDefinitionId;
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) {
            return true;
        }

        if (object == null || getClass() != object.getClass()) {
            return false;
        }

        AlertHistoryEntity that = (AlertHistoryEntity) object;

        if (null != alertId) {
            return Objects.equals(alertId, that.alertId);
        }

        return Objects.equals(alertId, that.alertId) && Objects.equals(clusterId, that.clusterId)
                && Objects.equals(alertInstance, that.alertInstance) && Objects.equals(alertLabel, that.alertLabel)
                && Objects.equals(alertState, that.alertState) && Objects.equals(alertText, that.alertText)
                && Objects.equals(alertTimestamp, that.alertTimestamp)
                && Objects.equals(serviceName, that.serviceName)
                && Objects.equals(componentName, that.componentName) && Objects.equals(hostName, that.hostName)
                && Objects.equals(alertDefinition, that.alertDefinition);
    }

    @Override
    public int hashCode() {
        if (null != alertId) {
            return alertId.hashCode();
        }

        return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText, alertTimestamp,
                serviceName, componentName, hostName, alertDefinition);
    }

    @Override
    public String toString() {
        StringBuilder buffer = new StringBuilder();
        buffer.append(getClass().getSimpleName());
        buffer.append("{");
        buffer.append("id=").append(alertId);
        buffer.append(", serviceName=").append(serviceName);
        buffer.append(", componentName=").append(componentName);
        buffer.append(", state=").append(alertState);
        buffer.append(", label=").append(alertLabel);
        buffer.append("}");
        return buffer.toString();
    }

    public int getAlertDefinitionHash() {
        return this.getAlertDefinition().hashCode();
    }
}
```

FILE: AlertNoticeEntity.java | JavaEntity

```java
package Shop;

import java.util.Objects;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The need to dispatch a notification to an alert target.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", schema = "{{schema}}",
        pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq",
        initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertNoticeEntity.findAll", query = "SELECT notice FROM AlertNoticeEntity notice"),
    @NamedQuery(name = "AlertNoticeEntity.findByState", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId"),
    @NamedQuery(name = "AlertNoticeEntity.findByUuid", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid"),
    @NamedQuery(name = "AlertNoticeEntity.findByHistoryIds", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds")
})
public class AlertNoticeEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
    @Column(name = "notification_id", nullable = false, updatable = false)
    private Long notificationId;

    @Column(name = "notify_state", nullable = false, length = 255)
    private String notifyState;

    @Basic
    @Column(name = "uuid", nullable = false, length = 64, unique = true)
    private String uuid;

    /**
     * Bi-directional many-to-one association to AlertHistoryEntity.
     */
    @ManyToOne
    @JoinColumn(name = "history_id", nullable = false)
    private AlertHistoryEntity alertHistory;

    @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
    private Long historyId;

    /**
     * Bi-directional many-to-one association to AlertTargetEntity.
     */
    @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
    @JoinColumn(name = "target_id", nullable = false)
    private AlertTargetEntity alertTarget;

    public AlertNoticeEntity() {
    }

    public Long getNotificationId() {
        return notificationId;
    }

    public void setNotificationId(Long notificationId) {
        this.notificationId = notificationId;
    }

    public String getNotifyState() {
        return notifyState;
    }

    public void setNotifyState(String notifyState) {
        this.notifyState = notifyState;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity alertHistory) {
        this.alertHistory = alertHistory;
        historyId = alertHistory.getAlertId();
    }

    public Long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(Long historyId) {
        this.historyId = historyId;
    }

    public AlertTargetEntity getAlertTarget() {
        return alertTarget;
    }

    public void setAlertTarget(AlertTargetEntity alertTarget) {
        this.alertTarget = alertTarget;
        alertTarget.addAlertNotice(this);
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) {
            return true;
        }

        if (object == null || getClass() != object.getClass()) {
            return false;
        }

        AlertNoticeEntity that = (AlertNoticeEntity) object;

        return Objects.equals(uuid, that.uuid);
    }

    @Override
    public int hashCode() {
        int result = null != uuid ? uuid.hashCode() : 0;
        return result;
    }
}
```

FILE: AlertTargetEntity.java | JavaEntity

```java
package Shop;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The audience that will receive dispatches when an alert is triggered.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(name = "alert_target_id_generator", table = "ambari_sequences", schema = "{{schema}}",
        pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_target_id_seq",
        initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertTargetEntity.findAll", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget"),
    @NamedQuery(name = "AlertTargetEntity.findAllGlobal", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1"),
    @NamedQuery(name = "AlertTargetEntity.findByName", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName"),
    @NamedQuery(name = "AlertTargetEntity.findByIds", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds")
})
public class AlertTargetEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
    @Column(name = "target_id", nullable = false, updatable = false)
    private Long targetId;

    @Column(name = "description", nullable = true, length = 1024)
    private String description;

    @Column(name = "notification_type", nullable = false, length = 64)
    private String notificationType;

    @Basic
    @Column(name = "properties", nullable = true)
    private String properties;

    @Column(name = "target_name", unique = true, nullable = false, length = 255)
    private String targetName;

    @Column(name = "is_global", nullable = false)
    private Short isGlobal = Short.valueOf((short) 0);

    @Column(name = "is_enabled", nullable = false)
    private Short isEnabled = Short.valueOf((short) 1);

    /**
     * Bi-directional many-to-many association to AlertGroupEntity.
     */
    @ManyToMany(fetch = FetchType.EAGER, mappedBy = "alertTargets", cascade = { CascadeType.MERGE,
            CascadeType.REFRESH })
    private Set<AlertGroupEntity> alertGroups;

    /**
     * Bi-directional one-to-many association to AlertNoticeEntity.
     */
    @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
    private List<AlertNoticeEntity> alertNotices;

    public AlertTargetEntity() {
    }

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long targetId) {
        this.targetId = targetId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getNotificationType() {
        return notificationType;
    }

    public void setNotificationType(String notificationType) {
        this.notificationType = notificationType;
    }

    public String getProperties() {
        return properties;
    }

    public void setProperties(String properties) {
        this.properties = properties;
    }

    public String getTargetName() {
        return targetName;
    }

    public void setTargetName(String targetName) {
        this.targetName = targetName;
    }

    public boolean isGlobal() {
        return isGlobal == 0 ? false : true;
    }

    public void setGlobal(boolean isGlobal) {
        this.isGlobal = isGlobal ? (short) 1 : (short) 0;
    }

    public boolean isEnabled() {
        return isEnabled == 0 ? false : true;
    }

    public void setEnabled(boolean isEnabled) {
        this.isEnabled = isEnabled ? (short) 1 : (short) 0;
    }

    public Set<AlertGroupEntity> getAlertGroups() {
        if (null == alertGroups) {
            return Collections.emptySet();
        }

        return Collections.unmodifiableSet(new HashSet<>(alertGroups));
    }

    public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
        Set<AlertGroupEntity> groups = getAlertGroups();
        for (AlertGroupEntity group : groups) {
            group.removeAlertTarget(this);
        }

        this.alertGroups = alertGroups;

        if (null != alertGroups) {
            for (AlertGroupEntity group : alertGroups) {
                group.addAlertTarget(this);
            }
        }
    }

    protected void addAlertGroup(AlertGroupEntity alertGroup) {
        if (null == alertGroups) {
            alertGroups = new HashSet<>();
        }

        alertGroups.add(alertGroup);
    }

    protected void removeAlertGroup(AlertGroupEntity alertGroup) {
        if (null != alertGroups) {
            alertGroups.remove(alertGroup);
        }
    }

    protected void addAlertNotice(AlertNoticeEntity notice) {
        if (null == alertNotices) {
            alertNotices = new ArrayList<>();
        }

        alertNotices.add(notice);
    }

    public List<AlertNoticeEntity> getAlertNotices() {
        return alertNotices;
    }

    public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
        this.alertNotices = alertNotices;
    }

    @PreRemove
    public void preRemove() {
        Set<AlertGroupEntity> groups = getAlertGroups();
        if (!groups.isEmpty()) {
            for (AlertGroupEntity group : groups) {
                group.removeAlertTarget(this);
            }
        }
    }

    @Override
    public boolean equals(Object object) {
        if (this == object) {
            return true;
        }

        if (object == null || getClass() != object.getClass()) {
            return false;
        }

        AlertTargetEntity that = (AlertTargetEntity) object;

        if (null != targetId) {
            return Objects.equals(targetId, that.targetId);
        }

        return Objects.equals(targetId, that.targetId) && Objects.equals(targetName, that.targetName)
                && Objects.equals(notificationType, that.notificationType)
                && Objects.equals(isEnabled, that.isEnabled) && Objects.equals(description, that.description)
                && Objects.equals(isGlobal, that.isGlobal);
    }

    @Override
    public int hashCode() {
        if (null != targetId) {
            return targetId.hashCode();
        }

        return Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal);
    }

    @Override
    public String toString() {
        StringBuilder buffer = new StringBuilder();
        buffer.append(getClass().getSimpleName());
        buffer.append("{");
        buffer.append("id=").append(targetId);
        buffer.append(", name=").append(targetName);
        buffer.append("}");
        return buffer.toString();
    }
}
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindAll {

    public static TypedQuery<AlertCurrentEntity> findAll(EntityManager em) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert", AlertCurrentEntity.class);
    }
}
```

FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByCluster {

    public static TypedQuery<AlertCurrentEntity> findByCluster(EntityManager em, Long clusterId) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId",
                AlertCurrentEntity.class);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByDefinitionId {

    public static TypedQuery<AlertCurrentEntity> findByDefinitionId(EntityManager em, Long definitionId) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId",
                AlertCurrentEntity.class);
        query.setParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery

```java
package Shop;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByService {

    public static TypedQuery<AlertCurrentEntity> findByService(EntityManager em, Long clusterId, String serviceName,
            Collection<String> inlist) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist",
                AlertCurrentEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("serviceName", serviceName);
        query.setParameter("inlist", inlist);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByService.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostAndName {

    public static TypedQuery<AlertCurrentEntity> findByHostAndName(EntityManager em, Long clusterId,
            String definitionName, String hostName) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName",
                AlertCurrentEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("definitionName", definitionName);
        query.setParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByNameAndNoHost {

    public static TypedQuery<AlertCurrentEntity> findByNameAndNoHost(EntityManager em, Long clusterId,
            String definitionName) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL",
                AlertCurrentEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("definitionName", definitionName);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostComponent {

    public static TypedQuery<AlertCurrentEntity> findByHostComponent(EntityManager em, String serviceName,
            String componentName, String hostName) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName",
                AlertCurrentEntity.class);
        query.setParameter("serviceName", serviceName);
        query.setParameter("componentName", componentName);
        query.setParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHost {

    public static TypedQuery<AlertCurrentEntity> findByHost(EntityManager em, String hostName) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName",
                AlertCurrentEntity.class);
        query.setParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByServiceName {

    public static TypedQuery<AlertCurrentEntity> findByServiceName(EntityManager em, String serviceName) {
        TypedQuery<AlertCurrentEntity> query = em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName",
                AlertCurrentEntity.class);
        query.setParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindDisabled {

    public static TypedQuery<AlertCurrentEntity> findDisabled(EntityManager em) {
        return em
                .createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0",
                        AlertCurrentEntity.class);
    }
}
```

FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAll {

    public static TypedQuery<AlertDefinitionEntity> findAll(EntityManager em) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad", AlertDefinitionEntity.class);
    }
}
```

FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllInCluster {

    public static TypedQuery<AlertDefinitionEntity> findAllInCluster(EntityManager em, Long clusterId) {
        TypedQuery<AlertDefinitionEntity> query = em
                .createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId",
                        AlertDefinitionEntity.class);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllEnabledInCluster {

    public static TypedQuery<AlertDefinitionEntity> findAllEnabledInCluster(EntityManager em, Long clusterId) {
        TypedQuery<AlertDefinitionEntity> query = em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1",
                AlertDefinitionEntity.class);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByName {

    public static TypedQuery<AlertDefinitionEntity> findByName(EntityManager em, String definitionName,
            Long clusterId) {
        TypedQuery<AlertDefinitionEntity> query = em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId",
                AlertDefinitionEntity.class);
        query.setParameter("definitionName", definitionName);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByService {

    public static TypedQuery<AlertDefinitionEntity> findByService(EntityManager em, String serviceName,
            Long clusterId) {
        TypedQuery<AlertDefinitionEntity> query = em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId",
                AlertDefinitionEntity.class);
        query.setParameter("serviceName", serviceName);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByServiceAndComponent {

    public static TypedQuery<AlertDefinitionEntity> findByServiceAndComponent(EntityManager em, String serviceName,
            String componentName, Long clusterId) {
        TypedQuery<AlertDefinitionEntity> query = em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId",
                AlertDefinitionEntity.class);
        query.setParameter("serviceName", serviceName);
        query.setParameter("componentName", componentName);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery

```java
package Shop;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByIds {

    public static TypedQuery<AlertDefinitionEntity> findByIds(EntityManager em, Collection<Long> definitionIds) {
        TypedQuery<AlertDefinitionEntity> query = em
                .createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds",
                        AlertDefinitionEntity.class);
        query.setParameter("definitionIds", definitionIds);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindBySourceType {

    public static TypedQuery<AlertDefinitionEntity> findBySourceType(EntityManager em, Long clusterId,
            String sourceType) {
        TypedQuery<AlertDefinitionEntity> query = em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType",
                AlertDefinitionEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("sourceType", sourceType);
        return query;
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAll.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAll {

    public static TypedQuery<AlertGroupEntity> findAll(EntityManager em) {
        return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup", AlertGroupEntity.class);
    }
}
```

FILE: AlertGroupEntityFindAll.jpql | JpqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAllInCluster {

    public static TypedQuery<AlertGroupEntity> findAllInCluster(EntityManager em, Long clusterId) {
        TypedQuery<AlertGroupEntity> query = em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId",
                AlertGroupEntity.class);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByNameInCluster {

    public static TypedQuery<AlertGroupEntity> findByNameInCluster(EntityManager em, String groupName,
            Long clusterId) {
        TypedQuery<AlertGroupEntity> query = em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId",
                AlertGroupEntity.class);
        query.setParameter("groupName", groupName);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindServiceDefaultGroup {

    public static TypedQuery<AlertGroupEntity> findServiceDefaultGroup(EntityManager em, Long clusterId,
            String serviceName) {
        TypedQuery<AlertGroupEntity> query = em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1",
                AlertGroupEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery

```java
package Shop;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByIds {

    public static TypedQuery<AlertGroupEntity> findByIds(EntityManager em, Collection<Long> groupIds) {
        TypedQuery<AlertGroupEntity> query = em
                .createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds",
                        AlertGroupEntity.class);
        query.setParameter("groupIds", groupIds);
        return query;
    }
}
```

FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAll {

    public static TypedQuery<AlertHistoryEntity> findAll(EntityManager em) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory", AlertHistoryEntity.class);
    }
}
```

FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInCluster {

    public static TypedQuery<AlertHistoryEntity> findAllInCluster(EntityManager em, Long clusterId) {
        TypedQuery<AlertHistoryEntity> query = em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId",
                AlertHistoryEntity.class);
        query.setParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery

```java
package Shop;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterWithState {

    public static TypedQuery<AlertHistoryEntity> findAllInClusterWithState(EntityManager em, Long clusterId,
            Collection<String> alertStates) {
        TypedQuery<AlertHistoryEntity> query = em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates",
                AlertHistoryEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("alertStates", alertStates);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBetweenDates {

    public static TypedQuery<AlertHistoryEntity> findAllInClusterBetweenDates(EntityManager em, Long clusterId,
            Long startDate, Long endDate) {
        TypedQuery<AlertHistoryEntity> query = em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate",
                AlertHistoryEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("startDate", startDate);
        query.setParameter("endDate", endDate);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.jpql | JpqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBeforeDate {

    public static TypedQuery<AlertHistoryEntity> findAllInClusterBeforeDate(EntityManager em, Long clusterId,
            Long beforeDate) {
        TypedQuery<AlertHistoryEntity> query = em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate",
                AlertHistoryEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindAllIdsInClusterBeforeDate {

    public static Query findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
        Query query = em.createQuery(
                "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate");
        query.setParameter("clusterId", clusterId);
        query.setParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery

```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterAfterDate {

    public static TypedQuery<AlertHistoryEntity> findAllInClusterAfterDate(EntityManager em, Long clusterId,
            Long afterDate) {
        TypedQuery<AlertHistoryEntity> query = em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate",
                AlertHistoryEntity.class);
        query.setParameter("clusterId", clusterId);
        query.setParameter("afterDate", afterDate);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindHistoryIdsByDefinitionId {

    public static Query findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
        Query query = em.createQuery(
                "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId");
        query.setParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery

```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindAll {

    public static TypedQuery<AlertNoticeEntity> findAll(EntityManager em) {
        return em.createQuery("SELECT notice FROM AlertNoticeEntity notice", AlertNoticeEntity.class);
    }
}
```

FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery

```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByState {

    public static TypedQuery<AlertNoticeEntity> findByState(EntityManager em, String notifyState) {
        TypedQuery<AlertNoticeEntity> query = em.createQuery(
                "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId",
                AlertNoticeEntity.class);
        query.setParameter("notifyState", notifyState);
        return query;
    }
}
```

FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByUuid {

    public static TypedQuery<AlertNoticeEntity> findByUuid(EntityManager em, String uuid) {
        TypedQuery<AlertNoticeEntity> query = em
                .createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid",
                        AlertNoticeEntity.class);
        query.setParameter("uuid", uuid);
        return query;
    }
}
```

FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery

```java
package Shop;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByHistoryIds {

    public static TypedQuery<AlertNoticeEntity> findByHistoryIds(EntityManager em, Collection<Long> historyIds) {
        TypedQuery<AlertNoticeEntity> query = em.createQuery(
                "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds",
                AlertNoticeEntity.class);
        query.setParameter("historyIds", historyIds);
        return query;
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntityFindAll.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAll {

    public static TypedQuery<AlertTargetEntity> findAll(EntityManager em) {
        return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget", AlertTargetEntity.class);
    }
}
```

FILE: AlertTargetEntityFindAll.jpql | JpqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAllGlobal {

    public static TypedQuery<AlertTargetEntity> findAllGlobal(EntityManager em) {
        return em
                .createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1",
                        AlertTargetEntity.class);
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByName.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByName {

    public static TypedQuery<AlertTargetEntity> findByName(EntityManager em, String targetName) {
        TypedQuery<AlertTargetEntity> query = em
                .createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName",
                        AlertTargetEntity.class);
        query.setParameter("targetName", targetName);
        return query;
    }
}
```

FILE: AlertTargetEntityFindByName.jpql | JpqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery

```java
package Shop;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByIds {

    public static TypedQuery<AlertTargetEntity> findByIds(EntityManager em, Collection<Long> targetIds) {
        TypedQuery<AlertTargetEntity> query = em
                .createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds",
                        AlertTargetEntity.class);
        query.setParameter("targetIds", targetIds);
        return query;
    }
}
```

FILE: AlertTargetEntityFindByIds.jpql | JpqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes were moved to the single package `Shop`; every @Table, @TableGenerator and @JoinTable carries schema = \"{{schema}}\" so that all six tables plus the ambari_sequences identifier table are read from that schema.",
    "Every @NamedQuery of the input was kept on its entity (names and JPQL text unchanged) AND was translated into one JavaQuery class plus one .jpql file, as required by the answer format. Query names could not be used verbatim as Java identifiers because they contain a dot, so each query class is named <EntityName><QuerySimpleName> (e.g. AlertCurrentEntityFindAll) and holds one public static method named after the simple query name (e.g. findAll).",
    "The JPQL text is inlined in the query class (needed to compile) and repeated verbatim in the matching .jpql file.",
    "The two queries that select only alertHistory.alertId return jakarta.persistence.Query via em.createQuery(jpql), as the rules prescribe for projections; all other queries return TypedQuery<Entity>.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName were dropped: no query cache is configured and the hints are not Jakarta Persistence hints. The JPQL and its parameters are unchanged.",
    "@Lob was removed from the columns that the database declares as TEXT (varchar(max)): alert_definition.alert_source, alert_definition.description, alert_target.properties, alert_history.alert_text and alert_current.latest_text. They are mapped as ordinary String columns, which Hibernate reads with getString and writes with setString/setNString; SQL Server has no native CLOB type, so the CLOB access path only adds risk without changing the rows read. The explicit 32672 lengths were dropped for the same reason; no schema generation takes place, so lengths only affect DDL.",
    "Identifier generation is kept as a table generator on {{schema}}.ambari_sequences (same names, pkColumnValue, initialValue) with the schema attribute added, since Hibernate supports GenerationType.TABLE and the tables must not be altered.",
    "The duplicated read-only columns (history_id, definition_id in AlertCurrentEntity; alert_definition_id in AlertHistoryEntity; history_id in AlertNoticeEntity) are kept as basic attributes with insertable=false, updatable=false next to the owning association, exactly as in the input; Hibernate permits this because the basic attribute never writes.",
    "org.apache.commons.lang3 EqualsBuilder (AlertCurrentEntity, AlertNoticeEntity) was replaced by java.util.Objects.equals comparisons preserving the same equality criteria.",
    "com.google.common.collect.ImmutableSet.copyOf in AlertTargetEntity.getAlertGroups() was replaced by Collections.unmodifiableSet(new HashSet<>(alertGroups)); the defensive copy is required so that setAlertGroups and preRemove can mutate the associated set while iterating it, as the original did.",
    "Imports and javadoc references to org.apache.ambari.server.state.* (AlertState, AlertFirmness, MaintenanceState, NotificationState, Scope, SourceType) were removed because only Hibernate and Jakarta Persistence are on the class path; the mapped fields remain plain String/Integer/Short as in the input, and no @Enumerated was used (the input mapped none of them).",
    "Unused imports from the input (jakarta.persistence.FetchType where unused, jakarta.persistence.EntityManager where only used in javadoc, java.util.EnumSet) were dropped; the setters that the input passed unboxed primitives to Integer/Short fields now box explicitly so the code compiles.",
    "The alert_target_states table has no entity in the input and is therefore not mapped; nothing is created, altered or dropped by the translated code.",
    "Query method parameters are typed after the mapped attributes: Long for ids and timestamps, String for names and states, java.util.Collection for IN lists (Collection<String> for inlist and alertStates, Collection<Long> for definitionIds, groupIds, targetIds, historyIds).",
    "Field access is used throughout because @Id is on the field, so the input's non-JavaBean-style accessors (getEnabled returning boolean, getRepeatTolerance returning int, isGlobal/isEnabled, isDefault) are kept unchanged and Hibernate does not derive properties from them."
  ]
}
```