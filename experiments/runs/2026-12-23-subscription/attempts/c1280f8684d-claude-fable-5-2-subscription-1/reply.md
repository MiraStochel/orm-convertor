FILE: AlertCurrentEntity.java | JavaEntity
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The most recently received alert data for a given instance. This class always
 * has an associated matching {@link AlertHistoryEntity}.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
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

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  @Column(name = "definition_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long definitionId;

  @Column(name = "latest_timestamp", nullable = false)
  private Long latestTimestamp;

  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Lob
  @Column(name = "latest_text")
  private String latestText = null;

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

  /**
   * Sets the associated {@link AlertHistoryEntity} entry for this current alert
   * instance. This will update the internal fields of this current alert with
   * those from the alertHistory.
   */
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
    definitionId = null != alertDefinition ? alertDefinition.getDefinitionId() : null;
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

    return Objects.equals(alertId, that.alertId)
        && Objects.equals(alertHistory, that.alertHistory);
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
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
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
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * Models an alert that needs to run in the system. Each received alert from an
 * agent will essentially be an instance of this template.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = {
  "cluster_id", "definition_name"}))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertDefinitionEntity.findAll", query = "SELECT ad FROM AlertDefinitionEntity ad"),
  @NamedQuery(name = "AlertDefinitionEntity.findAllInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findAllEnabledInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1"),
  @NamedQuery(name = "AlertDefinitionEntity.findByName", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByService", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByServiceAndComponent", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByIds", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds"),
  @NamedQuery(name = "AlertDefinitionEntity.findBySourceType", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType")})
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  @Lob
  @Basic
  @Column(name = "alert_source", nullable = false, length = 32672)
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

  @Lob
  @Basic
  @Column(name = "description", nullable = true, length = 32672)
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
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(mappedBy = "alertDefinitions", cascade = {CascadeType.PERSIST,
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
    return !Objects.equals(repeatToleranceEnabled, Short.valueOf((short) 0));
  }

  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = Short.valueOf((short) (enabled ? 1 : 0));
  }

  /**
   * Adds the specified alert group to the groups that this definition is
   * associated with. This is used to complement the JPA bidirectional
   * association.
   */
  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  /**
   * Removes the specified alert group to the groups that this definition is
   * associated with. This is used to complement the JPA bidirectional
   * association.
   */
  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups && alertGroups.contains(alertGroup)) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Called before the entity is removed, removes the non-owning relationship
   * between definitions and groups.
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

    // use the unique ID if it exists
    if (null != definitionId) {
      return Objects.equals(definitionId, that.definitionId);
    }

    return Objects.equals(definitionId, that.definitionId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(definitionName, that.definitionName);
  }

  @Override
  public int hashCode() {
    // use the unique ID if it exists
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
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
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
 * Manages the logical groupings of {@link AlertDefinitionEntity}s in order to
 * easily define what alerts an {@link AlertTargetEntity} should be notified on.
 */
@Entity
@Table(
    name = "alert_group",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(
    name = "alert_group_id_generator",
    table = "ambari_sequences",
    schema = "{{schema}}",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq",
    initialValue = 0)
@NamedQueries({
    @NamedQuery(
        name = "AlertGroupEntity.findAll",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup"),
    @NamedQuery(
        name = "AlertGroupEntity.findAllInCluster",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId"),
    @NamedQuery(
        name = "AlertGroupEntity.findByNameInCluster",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId"),
    @NamedQuery(
        name = "AlertGroupEntity.findServiceDefaultGroup",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1"),
    @NamedQuery(
        name = "AlertGroupEntity.findByIds",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds")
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
   * Bi-directional many-to-many association to {@link AlertDefinitionEntity}
   */
  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(
      name = "alert_grouping",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  /**
   * Many-to-many association to {@link AlertTargetEntity}
   */
  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(
      name = "alert_group_target",
      schema = "{{schema}}",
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
    // for any existing associations, remove "this" from those associations
    if (null != this.alertTargets) {
      // make a copy to prevent ConcurrentModificiationExceptions
      Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
      for (AlertTargetEntity target : copyOfAssociatedTargets) {
        target.removeAlertGroup(this);
      }
    }

    // update all new targets to reflect "this" as an associated group
    if (null != alertTargets) {
      for (AlertTargetEntity target : alertTargets) {
        target.addAlertGroup(this);
      }
    }

    // update reference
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

    // use the unique ID if it exists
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
    // use the unique ID if it exists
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
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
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
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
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

  @Lob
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
   * Unidirectional many-to-one association to {@link AlertDefinitionEntity}
   */
  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false, length = 10)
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

    // use the unique ID if it exists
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
    // use the unique ID if it exists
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
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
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
 * Represents the need to dispatch a notification to an
 * {@link AlertTargetEntity}.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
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
   * Many-to-one association to {@link AlertHistoryEntity}.
   */
  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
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
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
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
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * Represents the audience that will receive dispatches when an alert is
 * triggered.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(
    name = "alert_target_id_generator",
    table = "ambari_sequences",
    schema = "{{schema}}",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq",
    initialValue = 0)
@NamedQueries({
    @NamedQuery(
        name = "AlertTargetEntity.findAll",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget"),
    @NamedQuery(
        name = "AlertTargetEntity.findAllGlobal",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1"),
    @NamedQuery(
        name = "AlertTargetEntity.findByName",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName"),
    @NamedQuery(
        name = "AlertTargetEntity.findByIds",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds")
})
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
  @Basic
  @Column(name = "properties", length = 32672)
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false, length = 1)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false, length = 1)
  private Short isEnabled = Short.valueOf((short) 1);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(
      fetch = FetchType.EAGER,
      mappedBy = "alertTargets",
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

  /**
   * Gets an immutable copy of the alert groups that this target is associated
   * with.
   */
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

  /**
   * Called before the entity is removed, removes the non-owning relationship
   * between targets and groups.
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

    // use the unique ID if it exists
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
    // use the unique ID if it exists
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

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindAll(EntityManager em) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert",
                AlertCurrentEntity.class);
    }
}
```

FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByClusterQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByCluster(EntityManager em, Long clusterId) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId",
                AlertCurrentEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByDefinitionIdQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByDefinitionId(EntityManager em, Long definitionId) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId",
                AlertCurrentEntity.class)
            .setParameter("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByServiceQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByServiceQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByService(EntityManager em, Long clusterId, String serviceName, Collection<String> inlist) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist",
                AlertCurrentEntity.class)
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

FILE: AlertCurrentEntityFindByHostAndNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostAndNameQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName",
                AlertCurrentEntity.class)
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

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByNameAndNoHostQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL",
                AlertCurrentEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponentQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostComponentQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName",
                AlertCurrentEntity.class)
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

FILE: AlertCurrentEntityFindByHostQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHost(EntityManager em, String hostName) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName",
                AlertCurrentEntity.class)
            .setParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByServiceNameQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByServiceName(EntityManager em, String serviceName) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName",
                AlertCurrentEntity.class)
            .setParameter("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabledQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindDisabledQuery {

    public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindDisabled(EntityManager em) {
        return em.createQuery(
                "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0",
                AlertCurrentEntity.class);
    }
}
```

FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAll(EntityManager em) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad",
                AlertDefinitionEntity.class);
    }
}
```

FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllInClusterQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId",
                AlertDefinitionEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllEnabledInClusterQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAllEnabledInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1",
                AlertDefinitionEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByNameQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByName(EntityManager em, String definitionName, Long clusterId) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId",
                AlertDefinitionEntity.class)
            .setParameter("definitionName", definitionName)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByServiceQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByService(EntityManager em, String serviceName, Long clusterId) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId",
                AlertDefinitionEntity.class)
            .setParameter("serviceName", serviceName)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByServiceAndComponentQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId",
                AlertDefinitionEntity.class)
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

FILE: AlertDefinitionEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByIdsQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByIds(EntityManager em, Collection<Long> definitionIds) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds",
                AlertDefinitionEntity.class)
            .setParameter("definitionIds", definitionIds);
    }
}
```

FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindBySourceTypeQuery {

    public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindBySourceType(EntityManager em, Long clusterId, String sourceType) {
        return em.createQuery(
                "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType",
                AlertDefinitionEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindAllQuery {

    public static TypedQuery<AlertGroupEntity> alertGroupEntityFindAll(EntityManager em) {
        return em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup",
                AlertGroupEntity.class);
    }
}
```

FILE: AlertGroupEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindAllInClusterQuery {

    public static TypedQuery<AlertGroupEntity> alertGroupEntityFindAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId",
                AlertGroupEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindByNameInClusterQuery {

    public static TypedQuery<AlertGroupEntity> alertGroupEntityFindByNameInCluster(EntityManager em, String groupName, Long clusterId) {
        return em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId",
                AlertGroupEntity.class)
            .setParameter("groupName", groupName)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindServiceDefaultGroupQuery {

    public static TypedQuery<AlertGroupEntity> alertGroupEntityFindServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
        return em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1",
                AlertGroupEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindByIdsQuery {

    public static TypedQuery<AlertGroupEntity> alertGroupEntityFindByIds(EntityManager em, Collection<Long> groupIds) {
        return em.createQuery(
                "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds",
                AlertGroupEntity.class)
            .setParameter("groupIds", groupIds);
    }
}
```

FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllQuery {

    public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAll(EntityManager em) {
        return em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory",
                AlertHistoryEntity.class);
    }
}
```

FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterQuery {

    public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId",
                AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterWithStateQuery {

    public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterWithState(EntityManager em, Long clusterId, Collection<String> alertStates) {
        return em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates",
                AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("alertStates", alertStates);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterBetweenDatesQuery {

    public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
        return em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate",
                AlertHistoryEntity.class)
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

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterBeforeDateQuery {

    public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
        return em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate",
                AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery {

    public static Query alertHistoryEntityFindAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
        return em.createQuery(
                "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate")
            .setParameter("clusterId", clusterId)
            .setParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery
```jpql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterAfterDateQuery {

    public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
        return em.createQuery(
                "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate",
                AlertHistoryEntity.class)
            .setParameter("clusterId", clusterId)
            .setParameter("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery {

    public static Query alertHistoryEntityFindHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
        return em.createQuery(
                "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
            .setParameter("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery
```jpql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindAllQuery {

    public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindAll(EntityManager em) {
        return em.createQuery(
                "SELECT notice FROM AlertNoticeEntity notice",
                AlertNoticeEntity.class);
    }
}
```

FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByStateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByStateQuery {

    public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByState(EntityManager em, String notifyState) {
        return em.createQuery(
                "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId",
                AlertNoticeEntity.class)
            .setParameter("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntityFindByUuidQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByUuidQuery {

    public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByUuid(EntityManager em, String uuid) {
        return em.createQuery(
                "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid",
                AlertNoticeEntity.class)
            .setParameter("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByHistoryIdsQuery {

    public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByHistoryIds(EntityManager em, Collection<Long> historyIds) {
        return em.createQuery(
                "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds",
                AlertNoticeEntity.class)
            .setParameter("historyIds", historyIds);
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindAllQuery {

    public static TypedQuery<AlertTargetEntity> alertTargetEntityFindAll(EntityManager em) {
        return em.createQuery(
                "SELECT alertTarget FROM AlertTargetEntity alertTarget",
                AlertTargetEntity.class);
    }
}
```

FILE: AlertTargetEntityFindAll.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobalQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindAllGlobalQuery {

    public static TypedQuery<AlertTargetEntity> alertTargetEntityFindAllGlobal(EntityManager em) {
        return em.createQuery(
                "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1",
                AlertTargetEntity.class);
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindByNameQuery {

    public static TypedQuery<AlertTargetEntity> alertTargetEntityFindByName(EntityManager em, String targetName) {
        return em.createQuery(
                "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName",
                AlertTargetEntity.class)
            .setParameter("targetName", targetName);
    }
}
```

FILE: AlertTargetEntityFindByName.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindByIdsQuery {

    public static TypedQuery<AlertTargetEntity> alertTargetEntityFindByIds(EntityManager em, Collection<Long> targetIds) {
        return em.createQuery(
                "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds",
                AlertTargetEntity.class)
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an account note with the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, operating system, shell, current date, model name); it was ignored, except that the model name is taken from it for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and Jakarta Persistence 3.2 only.",
    "The package of the input, org.apache.ambari.server.orm.entities, is kept for all entity and query classes.",
    "The input holds its queries as @NamedQuery annotations, not as query files. Each named query 'Entity.name' became one class EntityNameQuery with a static method entityName and a JPQL file EntityName.jpql (for example AlertCurrentEntity.findByCluster -> AlertCurrentEntityFindByClusterQuery.alertCurrentEntityFindByCluster and AlertCurrentEntityFindByCluster.jpql), because a dot cannot stand in a Java identifier and the local names (findAll, findByIds, ...) repeat across entities.",
    "The @NamedQuery annotations are also kept on the entities under their original names and with the same JPQL text, so Hibernate validates them when the persistence unit is built.",
    "The EclipseLink query hints (eclipselink.query-results-cache and its two companions) on AlertDefinitionEntity.findByName were dropped; they only control caching and do not change the rows returned.",
    "The JPQL texts are unchanged apart from the doubled spaces in AlertNoticeEntity.findByState; Hibernate turns the path navigations (alert.alertHistory.x, alert.alertHistory.alertDefinition.x, alert.alertDefinition.enabled) into inner joins, as EclipseLink does.",
    "Parameter types are derived from the mapped attributes they are compared with: Long for ids, clusterId and the timestamp parameters (startDate, endDate, beforeDate, afterDate are epoch milliseconds compared with the BIGINT column alert_timestamp), String for names, states and uuid, java.util.Collection<Long> or java.util.Collection<String> for the parameters used with IN (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds). Method parameters follow the order of first appearance in the query.",
    "The two queries that select alertHistory.alertId (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return a projection and therefore use Query with em.createQuery(jpql); all others return TypedQuery of the entity.",
    "The schema {{schema}} was added to every @Table, to both @JoinTable mappings (alert_grouping, alert_group_target) and to every @TableGenerator (ambari_sequences).",
    "The table alert_target_states is not mapped, because the input does not map it (the element collection is absent from the modified source).",
    "Imports of classes outside the class path were removed: the org.apache.ambari.server.state types were only used in comments; EqualsBuilder (commons-lang3) was replaced by java.util.Objects.equals; ImmutableSet.copyOf (Guava) was replaced by Collections.unmodifiableSet(new HashSet<>(...)). Unused jakarta.persistence imports were removed and most Javadoc was shortened.",
    "AlertCurrentEntity.alertDefinition had no accessor in the input; getAlertDefinition and setAlertDefinition were added because the task asks for a getter and a setter for every mapped field. All other accessors keep the names and signatures of the input (for example boolean getEnabled(), isHostIgnored(), isDefault(), isGlobal()).",
    "Explicit column names were written where the input relied on the default name (enabled, hash, uuid, description, properties); they equal the defaults and the columns of the DDL.",
    "@Lob is kept on the String attributes mapped to TEXT columns; Hibernate reads them with ResultSet.getClob, which the Microsoft JDBC driver is assumed to support for text columns.",
    "The @OneToOne associations of AlertCurrentEntity are kept as written, including the non-unique one on definition_id; Hibernate loads a unidirectional one-to-one over a foreign key like a many-to-one, so several current alerts sharing one definition is assumed to load without error.",
    "The @TableGenerator definitions are kept for mapping fidelity; id generation is not exercised by the queries. Hibernate's pooled table generator allocates id blocks differently from EclipseLink, so the two frameworks should not insert into these tables side by side without aligning the generator settings.",
    "Queries without ORDER BY return their rows in an order the database chooses; only the set of rows is expected to match.",
    "An empty collection passed to an IN parameter makes Hibernate render a predicate that is never true and return no rows, where EclipseLink would send IN () and fail on SQL Server; callers are assumed to pass non-empty collections."
  ]
}
```