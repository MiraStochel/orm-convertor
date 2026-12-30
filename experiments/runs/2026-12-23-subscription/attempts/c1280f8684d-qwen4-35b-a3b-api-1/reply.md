FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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
 * The {@link AlertCurrentEntity} class represents the most recently received
 * alert data for a given instance. This class always has an associated matching
 * {@link AlertHistoryEntity} that defines the actual data of the alert.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_current_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertCurrentEntity.findAll", query = "select alert from AlertCurrentEntity alert"),
  @NamedQuery(name = "AlertCurrentEntity.findByCluster", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory where alertHistory.clusterId = :clusterId"),
  @NamedQuery(name = "AlertCurrentEntity.findByDefinitionId", query = "select alert from AlertCurrentEntity alert inner join alert.alertDefinition alertDefinition where alertDefinition.definitionId = :definitionId"),
  @NamedQuery(name = "AlertCurrentEntity.findByService", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory inner join alertHistory.alertDefinition alertDefinition where alertHistory.clusterId = :clusterId and alertHistory.serviceName = :serviceName and alertDefinition.scope in :inlist"),
  @NamedQuery(name = "AlertCurrentEntity.findByHostAndName", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory inner join alertHistory.alertDefinition alertDefinition where alertHistory.clusterId = :clusterId and alertDefinition.definitionName = :definitionName and alertHistory.hostName = :hostName"),
  @NamedQuery(name = "AlertCurrentEntity.findByNameAndNoHost", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory inner join alertHistory.alertDefinition alertDefinition where alertHistory.clusterId = :clusterId and alertDefinition.definitionName = :definitionName and alertHistory.hostName is null"),
  @NamedQuery(name = "AlertCurrentEntity.findByHostComponent", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory where alertHistory.serviceName = :serviceName and alertHistory.componentName = :componentName and alertHistory.hostName = :hostName"),
  @NamedQuery(name = "AlertCurrentEntity.findByHost", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory where alertHistory.hostName = :hostName"),
  @NamedQuery(name = "AlertCurrentEntity.findByServiceName", query = "select alert from AlertCurrentEntity alert inner join alert.alertHistory alertHistory where alertHistory.serviceName = :serviceName"),
  @NamedQuery(name = "AlertCurrentEntity.findDisabled", query = "select alert from AlertCurrentEntity alert inner join alert.alertDefinition alertDefinition where alertDefinition.enabled = 0")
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

  @Column(name = "maintenance_state")
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Column(name = "latest_text")
  private String latestText = null;

  /**
   * The number of occurrences of this alert in its current state.
   */
  @Column(name = "occurrences", nullable = false)
  private Long occurrences = Long.valueOf(1);

  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  /**
   * Unidirectional one-to-one association to {@link AlertHistoryEntity}
   */
  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", unique = true, nullable = false)
  private AlertHistoryEntity alertHistory;

  /**
   * Unidirectional one-to-one association to {@link AlertDefinitionEntity}
   */
  @OneToOne
  @JoinColumn(name = "definition_id", unique = false, nullable = false)
  private AlertDefinitionEntity alertDefinition;

  /**
   * Constructor.
   */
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
    this.occurrences = occurrences;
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

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertCurrentEntity that = (AlertCurrentEntity) object;

    return Objects.equals(alertId, that.alertId) &&
        Objects.equals(alertHistory, that.alertHistory);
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
package org.apache.ambari.server.orm.entities;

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
 * The {@link AlertDefinitionEntity} class is used to model an alert that needs
 * to run in the system. Each received alert from an agent will essentially be
 * an instance of this template.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = {
  "cluster_id", "definition_name"}))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_definition_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertDefinitionEntity.findAll", query = "select ad from AlertDefinitionEntity ad"),
  @NamedQuery(name = "AlertDefinitionEntity.findAllInCluster", query = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findAllEnabledInCluster", query = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1"),
  @NamedQuery(name = "AlertDefinitionEntity.findByName", query = "select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByService", query = "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByServiceAndComponent", query = "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByIds", query = "select ad from AlertDefinitionEntity ad where ad.definitionId in :definitionIds"),
  @NamedQuery(name = "AlertDefinitionEntity.findBySourceType", query = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType")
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

  @Column(name = "component_name")
  private String componentName;

  @Column(name = "definition_name", nullable = false)
  private String definitionName;

  @Column(name = "label", nullable = true)
  private String label;

  @Column(name = "help_url", nullable = true)
  private String helpURL;

  @Basic
  @Column(name = "description", nullable = true)
  private String description;

  @Column(name = "scope")
  private String scope;

  @Column(nullable = false)
  private Integer enabled = Integer.valueOf(1);

  @Column(nullable = false)
  private String hash;

  @Column(name = "schedule_interval", nullable = false)
  private Integer scheduleInterval;

  @Column(name = "service_name", nullable = false)
  private String serviceName;

  @Column(name = "source_type", nullable = false)
  private String sourceType;

  @Column(name = "ignore_host", nullable = false)
  private Integer ignoreHost = Integer.valueOf(0);

  /**
   * Indicates how many sequential alerts must be received for a non-OK state
   * change to be considered correct.
   */
  @Column(name = "repeat_tolerance", nullable = false)
  private Integer repeatTolerance = Integer.valueOf(1);

  /**
   * If {@code 1}, then the value of {@link #repeatTolerance} is used to
   * override the global alert tolerance value.
   */
  @Column(name = "repeat_tolerance_enabled", nullable = false)
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST,
    CascadeType.MERGE, CascadeType.REFRESH})
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Constructor.
   */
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
    this.repeatTolerance = repeatTolerance;
  }

  public boolean isRepeatToleranceEnabled() {
    return !Objects.equals(repeatToleranceEnabled, (short) 0);
  }

  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : 0;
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

  /**
   * Called before {@link jakarta.persistence.EntityManager#remove(Object)} for
   * this entity, removes the non-owning relationship between definitions and
   * groups.
   */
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

    return Objects.equals(definitionId, that.definitionId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(definitionName, that.definitionName);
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
package org.apache.ambari.server.orm.entities;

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
 * The {@link AlertGroupEntity} class manages the logical groupings of
 * {@link AlertDefinitionEntity}s in order to easily define what alerts an
 * {@link AlertTargetEntity} should be notified on.
 */
@Entity
@Table(name = "alert_group", schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(name = "alert_group_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertGroupEntity.findAll", query = "select alertGroup from AlertGroupEntity alertGroup"),
    @NamedQuery(name = "AlertGroupEntity.findAllInCluster", query = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId"),
    @NamedQuery(name = "AlertGroupEntity.findByNameInCluster", query = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId"),
    @NamedQuery(name = "AlertGroupEntity.findServiceDefaultGroup", query = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1"),
    @NamedQuery(name = "AlertGroupEntity.findByIds", query = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in :groupIds")
})
public class AlertGroupEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
  @Column(name = "group_id", nullable = false, updatable = false)
  private Long groupId;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "group_name", nullable = false)
  private String groupName;

  @Column(name = "is_default", nullable = false)
  private Integer isDefault = Integer.valueOf(0);

  @Column(name = "service_name", nullable = true)
  private String serviceName;

  /**
   * Bi-directional many-to-many association to {@link AlertDefinitionEntity}
   */
  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(name = "alert_grouping", schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  /**
   * Unidirectional many-to-many association to {@link AlertTargetEntity}
   */
  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(name = "alert_group_target", schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
  private Set<AlertTargetEntity> alertTargets;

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
    this.isDefault = isDefault == false ? 0 : 1;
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

    return Objects.equals(groupId, that.groupId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(groupName, that.groupName) &&
        Objects.equals(serviceName, that.serviceName);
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
package org.apache.ambari.server.orm.entities;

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
 * The {@link AlertHistoryEntity} class is an instance of an alert state change
 * that was received.
 */
@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_history_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertHistoryEntity.findAll", query = "select alertHistory from AlertHistoryEntity alertHistory"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInCluster", query = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterWithState", query = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertState in :alertStates"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBetweenDates", query = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp between :startDate and :endDate"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBeforeDate", query = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate"),
  @NamedQuery(name = "AlertHistoryEntity.findAllIdsInClusterBeforeDate", query = "select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterAfterDate", query = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate"),
  @NamedQuery(name = "AlertHistoryEntity.findHistoryIdsByDefinitionId", query = "select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.alertDefinitionId = :definitionId order by alertHistory.alertId")
})
public class AlertHistoryEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "alert_instance")
  private String alertInstance;

  @Column(name = "alert_label")
  private String alertLabel;

  @Column(name = "alert_state", nullable = false)
  private String alertState;

  @Column(name = "alert_text")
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

  /**
   * Unidirectional many-to-one association to {@link AlertDefinitionEntity}
   */
  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false)
  private Long alertDefinitionId;

  /**
   * Constructor.
   */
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

    return Objects.equals(alertId, that.alertId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(alertInstance, that.alertInstance) &&
        Objects.equals(alertLabel, that.alertLabel) &&
        Objects.equals(alertState, that.alertState) &&
        Objects.equals(alertText, that.alertText) &&
        Objects.equals(alertTimestamp, that.alertTimestamp) &&
        Objects.equals(serviceName, that.serviceName) &&
        Objects.equals(componentName, that.componentName) &&
        Objects.equals(hostName, that.hostName) &&
        Objects.equals(alertDefinition, that.alertDefinition);
  }

  @Override
  public int hashCode() {
    if (null != alertId) {
      return alertId.hashCode();
    }

    return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText,
        alertTimestamp, serviceName, componentName, hostName, alertDefinition);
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
package org.apache.ambari.server.orm.entities;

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
 * The {@link AlertNoticeEntity} class represents the need to dispatch a
 * notification to an {@link AlertTargetEntity}.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_notice_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertNoticeEntity.findAll", query = "select notice from AlertNoticeEntity notice"),
  @NamedQuery(name = "AlertNoticeEntity.findByState", query = "select notice from AlertNoticeEntity notice where notice.notifyState = :notifyState order by notice.notificationId"),
  @NamedQuery(name = "AlertNoticeEntity.findByUuid", query = "select notice from AlertNoticeEntity notice where notice.uuid = :uuid"),
  @NamedQuery(name = "AlertNoticeEntity.findByHistoryIds", query = "select notice from AlertNoticeEntity notice where notice.historyId in :historyIds")
})
public class AlertNoticeEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
  @Column(name = "notification_id", nullable = false, updatable = false)
  private Long notificationId;

  @Column(name = "notify_state", nullable = false)
  private String notifyState;

  @Basic
  @Column(nullable = false, unique = true)
  private String uuid;

  /**
   * Bi-directional many-to-one association to {@link AlertHistoryEntity}.
   */
  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
  private Long historyId;

  /**
   * Bi-directional many-to-one association to {@link AlertTargetEntity}
   */
  @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinColumn(name = "target_id", nullable = false)
  private AlertTargetEntity alertTarget;

  /**
   * Constructor.
   */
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
package org.apache.ambari.server.orm.entities;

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
 * The {@link AlertTargetEntity} class represents audience that will receive
 * dispatches when an alert is triggered.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(name = "alert_target_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertTargetEntity.findAll", query = "select alertTarget from AlertTargetEntity alertTarget"),
    @NamedQuery(name = "AlertTargetEntity.findAllGlobal", query = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1"),
    @NamedQuery(name = "AlertTargetEntity.findByName", query = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName"),
    @NamedQuery(name = "AlertTargetEntity.findByIds", query = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in :targetIds")
})
public class AlertTargetEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
  @Column(name = "target_id", nullable = false, updatable = false)
  private Long targetId;

  @Column
  private String description;

  @Column(name = "notification_type", nullable = false)
  private String notificationType;

  @Basic
  @Column
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false)
  private String targetName;

  @Column(name = "is_global", nullable = false)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false)
  private Short isEnabled = Short.valueOf((short) 1);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(fetch = FetchType.EAGER, mappedBy = "alertTargets",
      cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Bi-directional one-to-many association to {@link AlertNoticeEntity}.
   */
  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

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

  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    if (null == alertGroups) {
      return Collections.emptySet();
    }

    return Collections.unmodifiableSet(alertGroups);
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

  /**
   * Called before {@link jakarta.persistence.EntityManager#remove(Object)} for
   * this entity, removes the non-owning relationship between targets and groups.
   */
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

    return Objects.equals(targetId, that.targetId) &&
        Objects.equals(targetName, that.targetName) &&
        Objects.equals(notificationType, that.notificationType) &&
        Objects.equals(isEnabled, that.isEnabled) &&
        Objects.equals(description, that.description) &&
        Objects.equals(isGlobal, that.isGlobal);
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

FILE: AlertCurrentEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindAllQuery {

  public static TypedQuery<AlertCurrentEntity> findAll(EntityManager em) {
    return em.createQuery(
        "select alert from AlertCurrentEntity alert",
        AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByClusterQuery {

  public static TypedQuery<AlertCurrentEntity> findByCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "where alertHistory.clusterId = :clusterId",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
where alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByDefinitionIdQuery {

  public static TypedQuery<AlertCurrentEntity> findByDefinitionId(EntityManager em, Long definitionId) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertDefinition alertDefinition "
        + "where alertDefinition.definitionId = :definitionId",
        AlertCurrentEntity.class);
    query.setParameter("definitionId", definitionId);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertDefinition alertDefinition
where alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByServiceQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByServiceQuery {

  public static TypedQuery<AlertCurrentEntity> findByService(EntityManager em, Long clusterId,
      String serviceName, Collection<String> inlist) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "inner join alertHistory.alertDefinition alertDefinition "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertHistory.serviceName = :serviceName "
        + "and alertDefinition.scope in :inlist",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("serviceName", serviceName);
    query.setParameter("inlist", inlist);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByService.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
inner join alertHistory.alertDefinition alertDefinition
where alertHistory.clusterId = :clusterId
and alertHistory.serviceName = :serviceName
and alertDefinition.scope in :inlist
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostAndNameQuery {

  public static TypedQuery<AlertCurrentEntity> findByHostAndName(EntityManager em, Long clusterId,
      String definitionName, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "inner join alertHistory.alertDefinition alertDefinition "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertDefinition.definitionName = :definitionName "
        + "and alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHostAndName.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
inner join alertHistory.alertDefinition alertDefinition
where alertHistory.clusterId = :clusterId
and alertDefinition.definitionName = :definitionName
and alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByNameAndNoHostQuery {

  public static TypedQuery<AlertCurrentEntity> findByNameAndNoHost(EntityManager em, Long clusterId,
      String definitionName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "inner join alertHistory.alertDefinition alertDefinition "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertDefinition.definitionName = :definitionName "
        + "and alertHistory.hostName is null",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
inner join alertHistory.alertDefinition alertDefinition
where alertHistory.clusterId = :clusterId
and alertDefinition.definitionName = :definitionName
and alertHistory.hostName is null
```

FILE: AlertCurrentEntityFindByHostComponentQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostComponentQuery {

  public static TypedQuery<AlertCurrentEntity> findByHostComponent(EntityManager em, String serviceName,
      String componentName, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "where alertHistory.serviceName = :serviceName "
        + "and alertHistory.componentName = :componentName "
        + "and alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("componentName", componentName);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHostComponent.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
where alertHistory.serviceName = :serviceName
and alertHistory.componentName = :componentName
and alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHostQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostQuery {

  public static TypedQuery<AlertCurrentEntity> findByHost(EntityManager em, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "where alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
where alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByServiceNameQuery {

  public static TypedQuery<AlertCurrentEntity> findByServiceName(EntityManager em, String serviceName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertHistory alertHistory "
        + "where alertHistory.serviceName = :serviceName",
        AlertCurrentEntity.class);
    query.setParameter("serviceName", serviceName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertHistory alertHistory
where alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabledQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindDisabledQuery {

  public static TypedQuery<AlertCurrentEntity> findDisabled(EntityManager em) {
    return em.createQuery(
        "select alert from AlertCurrentEntity alert "
        + "inner join alert.alertDefinition alertDefinition "
        + "where alertDefinition.enabled = 0",
        AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery
```jpql
select alert from AlertCurrentEntity alert
inner join alert.alertDefinition alertDefinition
where alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllQuery {

  public static TypedQuery<AlertDefinitionEntity> findAll(EntityManager em) {
    return em.createQuery(
        "select ad from AlertDefinitionEntity ad",
        AlertDefinitionEntity.class);
  }
}
```

FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllInClusterQuery {

  public static TypedQuery<AlertDefinitionEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllEnabledInClusterQuery {

  public static TypedQuery<AlertDefinitionEntity> findAllEnabledInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByNameQuery {

  public static TypedQuery<AlertDefinitionEntity> findByName(EntityManager em, String definitionName,
      Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("definitionName", definitionName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByServiceQuery {

  public static TypedQuery<AlertDefinitionEntity> findByService(EntityManager em, String serviceName,
      Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByServiceAndComponentQuery {

  public static TypedQuery<AlertDefinitionEntity> findByServiceAndComponent(EntityManager em,
      String serviceName, String componentName, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad "
        + "where ad.serviceName = :serviceName "
        + "and ad.componentName = :componentName "
        + "and ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("componentName", componentName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad
where ad.serviceName = :serviceName
and ad.componentName = :componentName
and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByIdsQuery {

  public static TypedQuery<AlertDefinitionEntity> findByIds(EntityManager em,
      Collection<Long> definitionIds) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad where ad.definitionId in :definitionIds",
        AlertDefinitionEntity.class);
    query.setParameter("definitionIds", definitionIds);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad where ad.definitionId in :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindBySourceTypeQuery {

  public static TypedQuery<AlertDefinitionEntity> findBySourceType(EntityManager em, Long clusterId,
      String sourceType) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("sourceType", sourceType);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery
```jpql
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindAllQuery {

  public static TypedQuery<AlertGroupEntity> findAll(EntityManager em) {
    return em.createQuery(
        "select alertGroup from AlertGroupEntity alertGroup",
        AlertGroupEntity.class);
  }
}
```

FILE: AlertGroupEntityFindAll.jpql | JpqlQuery
```jpql
select alertGroup from AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindAllInClusterQuery {

  public static TypedQuery<AlertGroupEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId",
        AlertGroupEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery
```jpql
select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindByNameInClusterQuery {

  public static TypedQuery<AlertGroupEntity> findByNameInCluster(EntityManager em, String groupName,
      Long clusterId) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "select alertGroup from AlertGroupEntity alertGroup "
        + "where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId",
        AlertGroupEntity.class);
    query.setParameter("groupName", groupName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery
```jpql
select alertGroup from AlertGroupEntity alertGroup
where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindServiceDefaultGroupQuery {

  public static TypedQuery<AlertGroupEntity> findServiceDefaultGroup(EntityManager em, Long clusterId,
      String serviceName) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "select alertGroup from AlertGroupEntity alertGroup "
        + "where alertGroup.clusterId = :clusterId "
        + "and alertGroup.serviceName = :serviceName "
        + "and alertGroup.isDefault = 1",
        AlertGroupEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("serviceName", serviceName);
    return query;
  }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery
```jpql
select alertGroup from AlertGroupEntity alertGroup
where alertGroup.clusterId = :clusterId
and alertGroup.serviceName = :serviceName
and alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindByIdsQuery {

  public static TypedQuery<AlertGroupEntity> findByIds(EntityManager em, Collection<Long> groupIds) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in :groupIds",
        AlertGroupEntity.class);
    query.setParameter("groupIds", groupIds);
    return query;
  }
}
```

FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery
```jpql
select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in :groupIds
```

FILE: AlertHistoryEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllQuery {

  public static TypedQuery<AlertHistoryEntity> findAll(EntityManager em) {
    return em.createQuery(
        "select alertHistory from AlertHistoryEntity alertHistory",
        AlertHistoryEntity.class);
  }
}
```

FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery
```jpql
select alertHistory from AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterQuery {

  public static TypedQuery<AlertHistoryEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery
```jpql
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterWithStateQuery {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterWithState(EntityManager em, Long clusterId,
      Collection<String> alertStates) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "select alertHistory from AlertHistoryEntity alertHistory "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertHistory.alertState in :alertStates",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("alertStates", alertStates);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery
```jpql
select alertHistory from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
and alertHistory.alertState in :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterBetweenDatesQuery {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterBetweenDates(EntityManager em, Long clusterId,
      Long startDate, Long endDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "select alertHistory from AlertHistoryEntity alertHistory "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertHistory.alertTimestamp between :startDate and :endDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("startDate", startDate);
    query.setParameter("endDate", endDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.jpql | JpqlQuery
```jpql
select alertHistory from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
and alertHistory.alertTimestamp between :startDate and :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterBeforeDateQuery {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterBeforeDate(EntityManager em, Long clusterId,
      Long beforeDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "select alertHistory from AlertHistoryEntity alertHistory "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertHistory.alertTimestamp <= :beforeDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("beforeDate", beforeDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery
```jpql
select alertHistory from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery {

  public static Query findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    Query query = em.createQuery(
        "select alertHistory.alertId from AlertHistoryEntity alertHistory "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertHistory.alertTimestamp <= :beforeDate");
    query.setParameter("clusterId", clusterId);
    query.setParameter("beforeDate", beforeDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery
```jpql
select alertHistory.alertId from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterAfterDateQuery {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterAfterDate(EntityManager em, Long clusterId,
      Long afterDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "select alertHistory from AlertHistoryEntity alertHistory "
        + "where alertHistory.clusterId = :clusterId "
        + "and alertHistory.alertTimestamp >= :afterDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("afterDate", afterDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery
```jpql
select alertHistory from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
and alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery {

  public static Query findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    Query query = em.createQuery(
        "select alertHistory.alertId from AlertHistoryEntity alertHistory "
        + "where alertHistory.alertDefinitionId = :definitionId "
        + "order by alertHistory.alertId");
    query.setParameter("definitionId", definitionId);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery
```jpql
select alertHistory.alertId from AlertHistoryEntity alertHistory
where alertHistory.alertDefinitionId = :definitionId
order by alertHistory.alertId
```

FILE: AlertNoticeEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindAllQuery {

  public static TypedQuery<AlertNoticeEntity> findAll(EntityManager em) {
    return em.createQuery(
        "select notice from AlertNoticeEntity notice",
        AlertNoticeEntity.class);
  }
}
```

FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery
```jpql
select notice from AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByStateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByStateQuery {

  public static TypedQuery<AlertNoticeEntity> findByState(EntityManager em, String notifyState) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "select notice from AlertNoticeEntity notice "
        + "where notice.notifyState = :notifyState "
        + "order by notice.notificationId",
        AlertNoticeEntity.class);
    query.setParameter("notifyState", notifyState);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery
```jpql
select notice from AlertNoticeEntity notice
where notice.notifyState = :notifyState
order by notice.notificationId
```

FILE: AlertNoticeEntityFindByUuidQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByUuidQuery {

  public static TypedQuery<AlertNoticeEntity> findByUuid(EntityManager em, String uuid) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "select notice from AlertNoticeEntity notice where notice.uuid = :uuid",
        AlertNoticeEntity.class);
    query.setParameter("uuid", uuid);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery
```jpql
select notice from AlertNoticeEntity notice where notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByHistoryIdsQuery {

  public static TypedQuery<AlertNoticeEntity> findByHistoryIds(EntityManager em,
      Collection<Long> historyIds) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "select notice from AlertNoticeEntity notice where notice.historyId in :historyIds",
        AlertNoticeEntity.class);
    query.setParameter("historyIds", historyIds);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery
```jpql
select notice from AlertNoticeEntity notice where notice.historyId in :historyIds
```

FILE: AlertTargetEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindAllQuery {

  public static TypedQuery<AlertTargetEntity> findAll(EntityManager em) {
    return em.createQuery(
        "select alertTarget from AlertTargetEntity alertTarget",
        AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAll.jpql | JpqlQuery
```jpql
select alertTarget from AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobalQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindAllGlobalQuery {

  public static TypedQuery<AlertTargetEntity> findAllGlobal(EntityManager em) {
    return em.createQuery(
        "select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1",
        AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery
```jpql
select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindByNameQuery {

  public static TypedQuery<AlertTargetEntity> findByName(EntityManager em, String targetName) {
    TypedQuery<AlertTargetEntity> query = em.createQuery(
        "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName",
        AlertTargetEntity.class);
    query.setParameter("targetName", targetName);
    return query;
  }
}
```

FILE: AlertTargetEntityFindByName.jpql | JpqlQuery
```jpql
select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindByIdsQuery {

  public static TypedQuery<AlertTargetEntity> findByIds(EntityManager em, Collection<Long> targetIds) {
    TypedQuery<AlertTargetEntity> query = em.createQuery(
        "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in :targetIds",
        AlertTargetEntity.class);
    query.setParameter("targetIds", targetIds);
    return query;
  }
}
```

FILE: AlertTargetEntityFindByIds.jpql | JpqlQuery
```jpql
select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in :targetIds
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-1: thinking)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package kept from the input: org.apache.ambari.server.orm.entities (all classes and query classes in that one package).",
    "The classpath holds only Hibernate ORM and Jakarta Persistence, so the non-JPA dependencies of the input were removed: commons-lang3 EqualsBuilder replaced by java.util.Objects.equals in AlertCurrentEntity.equals and AlertNoticeEntity.equals, and Guava ImmutableSet.copyOf replaced by Collections.unmodifiableSet in AlertTargetEntity.getAlertGroups. All property names, getter/setter names and return types are unchanged.",
    "The schema {{schema}} was written into every @Table, into both @JoinTable (alert_grouping, alert_group_target) and into the @TableGenerator table (ambari_sequences).",
    "The input's GenerationType.TABLE with @TableGenerator was kept verbatim (same generator names, pkColumnValue and initialValue), since it only affects id generation on insert and never the rows returned by a query.",
    "The EclipseLink-specific @QueryHint entries on AlertDefinitionEntity.findByName (eclipselink.query-results-cache ...) were dropped: Hibernate has no equivalent property and the caller configures no query cache, so the query text and its rows are unchanged.",
    "Hibernate 6/7 requires explicit joins, so every named query that used an implicit path (alert.alertHistory.clusterId and similar) was rewritten with explicit 'inner join' clauses on the same association paths and the same aliases. This returns exactly the same rows because alert_current.history_id, alert_current.definition_id and alert_history.alert_definition_id are all NOT NULL foreign keys, so the implicit joins were inner joins.",
    "@Lob/@Basic large-object mappings on the SQL Server TEXT columns (alert_definition.alert_source and description, alert_history.alert_text, alert_current.latest_text, alert_target.properties) were mapped as plain String. No DDL is generated or validated, so the column type is irrelevant; Hibernate binds and reads them with the ordinary character-string JDBC accessors, which is what the mssql driver does for a TEXT column. Column lengths that only feed DDL (length = 10 on FK columns, length = 32672 on the former @Lob columns, length = 64/1/1024/255 on ordinary varchars) were left off for the same reason; the nullability and insertable/updatable flags were kept.",
    "The read-only duplicate mappings of the same column (basic field with insertable=false/updatable=false next to the @OneToOne/@ManyToOne @JoinColumn on the same column: alert_current.history_id and definition_id, alert_history.alert_definition_id, alert_notice.history_id) were kept as in the input, since the association owns the write and the basic field only reads.",
    "The @NamedQueries were kept on the entities (rewritten with the explicit joins above so that Hibernate can parse them at bootstrap) and, in addition, every named query was translated into one query class plus one .jpql file.",
    "Naming of the query files: class/file <EntityName><QueryName>Query.java with a method named after the query-name suffix (findAll, findByCluster, ...), and the JPQL side file <EntityName><QueryName>.jpql. Parameters keep the names of the input (:clusterId -> Long clusterId, :inlist -> Collection<String> inlist, etc.) in the order the input lists them.",
    "Parameter types were inferred from the mapped columns: Long for the id and timestamp parameters, String for the name/type/state parameters, Collection<String> for :inlist and :alertStates, Collection<Long> for :definitionIds, :groupIds, :historyIds, :targetIds.",
    "Queries that select only alertHistory.alertId return an untyped jakarta.persistence.Query (a scalar projection); all other queries return TypedQuery<Entity>.",
    "Tables present in the database but unmapped by the input (ambari_sequences outside the id generator, and alert_target_states) were not given entity classes, since the input has no file for them.",
    "Javadoc {@link} references to Ambari classes outside the answer (AlertState, Scope, SourceType, NotificationState, jakarta EntityManager#remove) were reduced to plain text or fully qualified names; this has no effect on compilation or on the mapping."
  ]
}
```