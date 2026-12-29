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

/**
 * The most recently received alert data for a given instance (table
 * alert_current).
 */
public class AlertCurrentEntity {

  private Long alertId;
  private Long historyId;
  private Long definitionId;
  private Long latestTimestamp;
  // No "OFF" initializer: MyBatis does not call setters for NULL columns, so a
  // default would hide a NULL read from the database.
  private String maintenanceState;
  private Long originalTimestamp;
  private String latestText;
  private Long occurrences;
  private String firmness;
  private AlertHistoryEntity alertHistory;
  private AlertDefinitionEntity alertDefinition;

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

  public void setLatestText(String latestText) {
    this.latestText = latestText;
  }

  public Long getOccurrences() {
    return occurrences;
  }

  public void setOccurrences(Long occurrences) {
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
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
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

import java.util.Set;

/**
 * An alert that needs to run in the system (table alert_definition).
 */
public class AlertDefinitionEntity {

  private Long definitionId;
  private String source;
  private Long clusterId;
  private String componentName;
  private String definitionName;
  private String label;
  private String helpURL;
  private String description;
  private String scope;
  private Integer enabled;
  private String hash;
  private Integer scheduleInterval;
  private String serviceName;
  private String sourceType;
  private Integer ignoreHost;
  private Integer repeatTolerance;
  private Short repeatToleranceEnabled;
  private Set<AlertGroupEntity> alertGroups;

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public String getSource() {
    return source;
  }

  public void setSource(String source) {
    this.source = source;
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

  public String getDefinitionName() {
    return definitionName;
  }

  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  public String getLabel() {
    return label;
  }

  public void setLabel(String label) {
    this.label = label;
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

  public String getScope() {
    return scope;
  }

  public void setScope(String scope) {
    this.scope = scope;
  }

  public Integer getEnabled() {
    return enabled;
  }

  public void setEnabled(Integer enabled) {
    this.enabled = enabled;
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

  public Integer getIgnoreHost() {
    return ignoreHost;
  }

  public void setIgnoreHost(Integer ignoreHost) {
    this.ignoreHost = ignoreHost;
  }

  public Integer getRepeatTolerance() {
    return repeatTolerance;
  }

  public void setRepeatTolerance(Integer repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  public Short getRepeatToleranceEnabled() {
    return repeatToleranceEnabled;
  }

  public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) {
    this.repeatToleranceEnabled = repeatToleranceEnabled;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return alertGroups;
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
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

import java.util.Set;

/**
 * A logical grouping of alert definitions (table alert_group).
 */
public class AlertGroupEntity {

  private Long groupId;
  private Long clusterId;
  private String groupName;
  private Integer isDefault;
  private String serviceName;
  private Set<AlertDefinitionEntity> alertDefinitions;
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

  public Integer getIsDefault() {
    return isDefault;
  }

  public void setIsDefault(Integer isDefault) {
    this.isDefault = isDefault;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public Set<AlertDefinitionEntity> getAlertDefinitions() {
    return alertDefinitions;
  }

  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    this.alertDefinitions = alertDefinitions;
  }

  public Set<AlertTargetEntity> getAlertTargets() {
    return alertTargets;
  }

  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    this.alertTargets = alertTargets;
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

/**
 * An alert state change that was received (table alert_history).
 */
public class AlertHistoryEntity {

  private Long alertId;
  private String alertInstance;
  private String alertLabel;
  private String alertState;
  private String alertText;
  private Long alertTimestamp;
  private Long clusterId;
  private String componentName;
  private String hostName;
  private String serviceName;
  private AlertDefinitionEntity alertDefinition;
  private Long alertDefinitionId;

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
  }

  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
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

/**
 * The need to dispatch a notification to an alert target (table alert_notice).
 */
public class AlertNoticeEntity {

  private Long notificationId;
  private String notifyState;
  private String uuid;
  private AlertHistoryEntity alertHistory;
  private Long historyId;
  private AlertTargetEntity alertTarget;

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

import java.util.List;
import java.util.Set;

/**
 * The audience that will receive dispatches when an alert is triggered (table
 * alert_target).
 */
public class AlertTargetEntity {

  private Long targetId;
  private String description;
  private String notificationType;
  private String properties;
  private String targetName;
  private Short isGlobal;
  private Short isEnabled;
  private Set<AlertGroupEntity> alertGroups;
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

  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  public Short getIsGlobal() {
    return isGlobal;
  }

  public void setIsGlobal(Short isGlobal) {
    this.isGlobal = isGlobal;
  }

  public Short getIsEnabled() {
    return isEnabled;
  }

  public void setIsEnabled(Short isEnabled) {
    this.isEnabled = isEnabled;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return alertGroups;
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }
}
```

FILE: AlertCurrentEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindAllMapper">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindAllMapper {

  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntityFindByClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByClusterMapper">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByClusterMapper {

  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByDefinitionIdMapper">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    WHERE c.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionIdMapper {

  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntityFindByServiceMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceMapper">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND h.service_name = #{serviceName}
    <choose>
      <when test="inlist != null and !inlist.isEmpty()">
        AND d.scope IN
        <foreach collection="inlist" item="item" open="(" separator=", " close=")">#{item}</foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceMapper {

  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName, @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostAndNameMapper">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndNameMapper {

  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName, @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByNameAndNoHostMapper">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHostMapper {

  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostComponentMapper">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.service_name = #{serviceName}
      AND h.component_name = #{componentName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponentMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponentMapper {

  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName, @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHostMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostMapper">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostMapper {

  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByServiceNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceNameMapper">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceNameMapper {

  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntityFindDisabledMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindDisabledMapper">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      c.alert_id AS alertId,
      c.history_id AS historyId,
      c.definition_id AS definitionId,
      c.latest_timestamp AS latestTimestamp,
      c.maintenance_state AS maintenanceState,
      c.original_timestamp AS originalTimestamp,
      c.latest_text AS latestText,
      c.occurrences AS occurrences,
      c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = c.definition_id
    WHERE d.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabledMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindDisabledMapper {

  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllMapper">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntityFindAllMapper {

  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInClusterMapper {

  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllEnabledInClusterMapper">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.cluster_id = #{clusterId}
      AND d.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInClusterMapper {

  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByNameMapper">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.definition_name = #{definitionName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByNameMapper {

  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceMapper">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.service_name = #{serviceName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceMapper {

  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceAndComponentMapper">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.service_name = #{serviceName}
      AND d.component_name = #{componentName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponentMapper {

  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByIdsMapper">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    <choose>
      <when test="definitionIds != null and !definitionIds.isEmpty()">
        WHERE d.definition_id IN
        <foreach collection="definitionIds" item="item" open="(" separator=", " close=")">#{item}</foreach>
      </when>
      <otherwise>
        WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIdsMapper {

  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindBySourceTypeMapper">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      d.definition_id AS definitionId,
      d.alert_source AS source,
      d.cluster_id AS clusterId,
      d.component_name AS componentName,
      d.definition_name AS definitionName,
      d.label AS label,
      d.help_url AS helpURL,
      d.description AS description,
      d.scope AS scope,
      d.enabled AS enabled,
      d.hash AS hash,
      d.schedule_interval AS scheduleInterval,
      d.service_name AS serviceName,
      d.source_type AS sourceType,
      d.ignore_host AS ignoreHost,
      d.repeat_tolerance AS repeatTolerance,
      d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.cluster_id = #{clusterId}
      AND d.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceTypeMapper {

  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllMapper">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      g.group_id AS groupId,
      g.cluster_id AS clusterId,
      g.group_name AS groupName,
      g.is_default AS isDefault,
      g.service_name AS serviceName
    FROM {{schema}}.alert_group g
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntityFindAllMapper {

  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      g.group_id AS groupId,
      g.cluster_id AS clusterId,
      g.group_name AS groupName,
      g.is_default AS isDefault,
      g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInClusterMapper {

  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindByNameInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByNameInClusterMapper">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      g.group_id AS groupId,
      g.cluster_id AS clusterId,
      g.group_name AS groupName,
      g.is_default AS isDefault,
      g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.group_name = #{groupName}
      AND g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInClusterMapper {

  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindServiceDefaultGroupMapper">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      g.group_id AS groupId,
      g.cluster_id AS clusterId,
      g.group_name AS groupName,
      g.is_default AS isDefault,
      g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.cluster_id = #{clusterId}
      AND g.service_name = #{serviceName}
      AND g.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroupMapper {

  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByIdsMapper">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      g.group_id AS groupId,
      g.cluster_id AS clusterId,
      g.group_name AS groupName,
      g.is_default AS isDefault,
      g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    <choose>
      <when test="groupIds != null and !groupIds.isEmpty()">
        WHERE g.group_id IN
        <foreach collection="groupIds" item="item" open="(" separator=", " close=")">#{item}</foreach>
      </when>
      <otherwise>
        WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIdsMapper {

  List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllMapper">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      h.alert_id AS alertId,
      h.alert_instance AS alertInstance,
      h.alert_label AS alertLabel,
      h.alert_state AS alertState,
      h.alert_text AS alertText,
      h.alert_timestamp AS alertTimestamp,
      h.cluster_id AS clusterId,
      h.component_name AS componentName,
      h.host_name AS hostName,
      h.service_name AS serviceName,
      h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntityFindAllMapper {

  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      h.alert_id AS alertId,
      h.alert_instance AS alertInstance,
      h.alert_label AS alertLabel,
      h.alert_state AS alertState,
      h.alert_text AS alertText,
      h.alert_timestamp AS alertTimestamp,
      h.cluster_id AS clusterId,
      h.component_name AS componentName,
      h.host_name AS hostName,
      h.service_name AS serviceName,
      h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterMapper {

  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterWithStateMapper">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      h.alert_id AS alertId,
      h.alert_instance AS alertInstance,
      h.alert_label AS alertLabel,
      h.alert_state AS alertState,
      h.alert_text AS alertText,
      h.alert_timestamp AS alertTimestamp,
      h.cluster_id AS clusterId,
      h.component_name AS componentName,
      h.host_name AS hostName,
      h.service_name AS serviceName,
      h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
    <choose>
      <when test="alertStates != null and !alertStates.isEmpty()">
        AND h.alert_state IN
        <foreach collection="alertStates" item="item" open="(" separator=", " close=")">#{item}</foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithStateMapper {

  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
      @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBetweenDatesMapper">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      h.alert_id AS alertId,
      h.alert_instance AS alertInstance,
      h.alert_label AS alertLabel,
      h.alert_state AS alertState,
      h.alert_text AS alertText,
      h.alert_timestamp AS alertTimestamp,
      h.cluster_id AS clusterId,
      h.component_name AS componentName,
      h.host_name AS hostName,
      h.service_name AS serviceName,
      h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDatesMapper {

  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate, @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBeforeDateMapper">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      h.alert_id AS alertId,
      h.alert_instance AS alertInstance,
      h.alert_label AS alertLabel,
      h.alert_state AS alertState,
      h.alert_text AS alertText,
      h.alert_timestamp AS alertTimestamp,
      h.cluster_id AS clusterId,
      h.component_name AS componentName,
      h.host_name AS hostName,
      h.service_name AS serviceName,
      h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDateMapper {

  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT
      h.alert_id AS alertId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper {

  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterAfterDateMapper">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      h.alert_id AS alertId,
      h.alert_instance AS alertInstance,
      h.alert_label AS alertLabel,
      h.alert_state AS alertState,
      h.alert_text AS alertText,
      h.alert_timestamp AS alertTimestamp,
      h.cluster_id AS clusterId,
      h.component_name AS componentName,
      h.host_name AS hostName,
      h.service_name AS serviceName,
      h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDateMapper {

  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT
      h.alert_id AS alertId
    FROM {{schema}}.alert_history h
    WHERE h.alert_definition_id = #{definitionId}
    ORDER BY h.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper {

  List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindAllMapper">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      n.notification_id AS notificationId,
      n.notify_state AS notifyState,
      n.uuid AS uuid,
      n.history_id AS historyId,
      n.target_id AS [alertTarget.targetId]
    FROM {{schema}}.alert_notice n
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntityFindAllMapper {

  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntityFindByStateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByStateMapper">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      n.notification_id AS notificationId,
      n.notify_state AS notifyState,
      n.uuid AS uuid,
      n.history_id AS historyId,
      n.target_id AS [alertTarget.targetId]
    FROM {{schema}}.alert_notice n
    WHERE n.notify_state = #{notifyState}
    ORDER BY n.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByStateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByStateMapper {

  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntityFindByUuidMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByUuidMapper">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      n.notification_id AS notificationId,
      n.notify_state AS notifyState,
      n.uuid AS uuid,
      n.history_id AS historyId,
      n.target_id AS [alertTarget.targetId]
    FROM {{schema}}.alert_notice n
    WHERE n.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuidMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuidMapper {

  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByHistoryIdsMapper">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      n.notification_id AS notificationId,
      n.notify_state AS notifyState,
      n.uuid AS uuid,
      n.history_id AS historyId,
      n.target_id AS [alertTarget.targetId]
    FROM {{schema}}.alert_notice n
    <choose>
      <when test="historyIds != null and !historyIds.isEmpty()">
        WHERE n.history_id IN
        <foreach collection="historyIds" item="item" open="(" separator=", " close=")">#{item}</foreach>
      </when>
      <otherwise>
        WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIdsMapper {

  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllMapper">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      t.target_id AS targetId,
      t.description AS description,
      t.notification_type AS notificationType,
      t.properties AS properties,
      t.target_name AS targetName,
      t.is_global AS isGlobal,
      t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAllMapper {

  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntityFindAllGlobalMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllGlobalMapper">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      t.target_id AS targetId,
      t.description AS description,
      t.notification_type AS notificationType,
      t.properties AS properties,
      t.target_name AS targetName,
      t.is_global AS isGlobal,
      t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
    WHERE t.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobalMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAllGlobalMapper {

  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntityFindByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByNameMapper">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      t.target_id AS targetId,
      t.description AS description,
      t.notification_type AS notificationType,
      t.properties AS properties,
      t.target_name AS targetName,
      t.is_global AS isGlobal,
      t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
    WHERE t.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByNameMapper {

  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByIdsMapper">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      t.target_id AS targetId,
      t.description AS description,
      t.notification_type AS notificationType,
      t.properties AS properties,
      t.target_name AS targetName,
      t.is_global AS isGlobal,
      t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
    <choose>
      <when test="targetIds != null and !targetIds.isEmpty()">
        WHERE t.target_id IN
        <foreach collection="targetIds" item="item" open="(" separator=", " close=")">#{item}</foreach>
      </when>
      <otherwise>
        WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIdsMapper {

  List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored and is not reproduced here.",
    "The interface supplied a system prompt with agent instructions, a note on writing speed, and environment details (working directory, platform, shell, OS version, current date, model name); none of it was used for the translation, only the model name for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the input and from knowledge of MyBatis, EclipseLink and T-SQL.",
    "Each of the 39 named queries became one mapper document and one interface. The query 'AlertCurrentEntity.findAll' became AlertCurrentEntityFindAllMapper with the method findAll, and so on; the entity name is part of the mapper name because query names such as findAll repeat between entities.",
    "Domain classes have a plain getter and setter per persistent field, with the type and name of the field. The accessors that converted flags to boolean (getEnabled, isHostIgnored, isRepeatToleranceEnabled, isDefault, isGlobal, isEnabled) are replaced by getters and setters of the raw Integer or Short value (getEnabled, getIgnoreHost, getRepeatToleranceEnabled, getIsDefault, getIsGlobal, getIsEnabled).",
    "equals, hashCode, toString, the add/remove helper methods, the pre-remove callbacks and the side effects in setters were left out, because the requested shape is fields with getters and setters and because commons-lang3 and Guava are not on the class path.",
    "Field initializers were removed. With callSettersOnNulls=false MyBatis does not call a setter for a NULL column, so the default 'OFF' of maintenanceState would hide a NULL that EclipseLink returns as null. New instances created in code therefore no longer carry default values.",
    "Relationship properties are kept as fields, but the queries fill only the columns of the root table, because the requested form is resultType with the domain class. Associations and collections that EclipseLink loads eagerly or lazily stay null; the foreign keys are available in historyId, definitionId and alertDefinitionId.",
    "alert_notice.target_id has no scalar property in the input, so it is selected as [alertTarget.targetId]. MyBatis auto-mapping then creates an AlertTargetEntity that holds only its targetId.",
    "The join tables alert_grouping and alert_group_target are read by no query of the input and therefore appear in no mapper document.",
    "JPQL paths through alertHistory and alertDefinition are inner joins. findByDefinitionId filters on alert_current.definition_id without joining alert_definition, assuming that every definition_id refers to an existing row.",
    "IN parameters are typed as List and expanded with foreach. An empty or null list returns no rows instead of producing invalid SQL. Lists are assumed to stay below the SQL Server limit of 2100 parameters.",
    "Parameter types come from the mapped fields: Long for ids and for the epoch-millisecond timestamps (startDate, endDate, beforeDate, afterDate), String for names, states, scopes and types.",
    "Scalar parameters are assumed to be non-null; they are written as plain #{name} without a jdbcType.",
    "The two queries that select only alertHistory.alertId are treated as projections: resultType map, List<Map<String, Object>>, with the key alertId.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName were dropped; they do not change the rows read from the database.",
    "The table generators and unique constraints were dropped, because the translation contains only queries and must not change the schema."
  ]
}
```