FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity {

    private Long alertId;
    private Long historyId;
    private Long definitionId;
    private Long latestTimestamp;
    private String maintenanceState;
    private Long originalTimestamp;
    private String latestText;
    private Long occurrences;
    private String firmness;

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
    public void setLatestText(String latestText) { this.latestText = latestText; }

    public Long getOccurrences() { return occurrences; }
    public void setOccurrences(Long occurrences) { this.occurrences = occurrences; }

    public String getFirmness() { return firmness; }
    public void setFirmness(String firmness) { this.firmness = firmness; }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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

    public Long getDefinitionId() { return definitionId; }
    public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }

    public String getSource() { return source; }
    public void setSource(String source) { this.source = source; }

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

    public Integer getEnabled() { return enabled; }
    public void setEnabled(Integer enabled) { this.enabled = enabled; }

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

    public Integer getRepeatTolerance() { return repeatTolerance; }
    public void setRepeatTolerance(Integer repeatTolerance) { this.repeatTolerance = repeatTolerance; }

    public Short getRepeatToleranceEnabled() { return repeatToleranceEnabled; }
    public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) { this.repeatToleranceEnabled = repeatToleranceEnabled; }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertGroupEntity {

    private Long groupId;
    private Long clusterId;
    private String groupName;
    private Integer isDefault;
    private String serviceName;

    public Long getGroupId() { return groupId; }
    public void setGroupId(Long groupId) { this.groupId = groupId; }

    public Long getClusterId() { return clusterId; }
    public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }

    public Integer getIsDefault() { return isDefault; }
    public void setIsDefault(Integer isDefault) { this.isDefault = isDefault; }

    public String getServiceName() { return serviceName; }
    public void setServiceName(String serviceName) { this.serviceName = serviceName; }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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

    public Long getAlertDefinitionId() { return alertDefinitionId; }
    public void setAlertDefinitionId(Long alertDefinitionId) { this.alertDefinitionId = alertDefinitionId; }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity {

    private Long notificationId;
    private String notifyState;
    private String uuid;
    private Long historyId;

    public Long getNotificationId() { return notificationId; }
    public void setNotificationId(Long notificationId) { this.notificationId = notificationId; }

    public String getNotifyState() { return notifyState; }
    public void setNotifyState(String notifyState) { this.notifyState = notifyState; }

    public String getUuid() { return uuid; }
    public void setUuid(String uuid) { this.uuid = uuid; }

    public Long getHistoryId() { return historyId; }
    public void setHistoryId(Long historyId) { this.historyId = historyId; }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertTargetEntity {

    private Long targetId;
    private String description;
    private String notificationType;
    private String properties;
    private String targetName;
    private Short isGlobal;
    private Short isEnabled;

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

    public Short getIsEnabled() { return isEnabled; }
    public void setIsEnabled(Short isEnabled) { this.isEnabled = isEnabled; }
}
```

FILE: AlertCurrentFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
  </select>
</mapper>
```

FILE: AlertCurrentFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentFindAll {
    List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentFindByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByCluster">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByCluster {
    List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentFindByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByDefinitionId">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ad.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByDefinitionId {
    List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ah.service_name = #{serviceName}
      AND ad.scope IN (<foreach collection="inlist" item="item" separator=",">#{item}</foreach>)
  </select>
</mapper>
```

FILE: AlertCurrentFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByService {
    List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
                                           @Param("serviceName") String serviceName,
                                           @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentFindByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByHostAndName">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByHostAndName {
    List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
                                               @Param("definitionName") String definitionName,
                                               @Param("hostName") String hostName);
}
```

FILE: AlertCurrentFindByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByNameAndNoHost {
    List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
                                                 @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentFindByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByHostComponent">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.service_name = #{serviceName}
      AND ah.component_name = #{componentName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByHostComponent {
    List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
                                                 @Param("componentName") String componentName,
                                                 @Param("hostName") String hostName);
}
```

FILE: AlertCurrentFindByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByHost">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByHost {
    List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentFindByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindByServiceName">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentFindByServiceName {
    List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentFindDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentFindDisabled">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ad.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentFindDisabled {
    List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
  </select>
</mapper>
```

FILE: AlertDefinitionFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionFindAll {
    List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindAllInCluster {
    List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionFindAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindAllEnabledInCluster {
    List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.definition_name = #{definitionName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindByName {
    List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
                                           @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindByService {
    List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
                                              @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionFindByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.component_name = #{componentName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindByServiceAndComponent {
    List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
                                                          @Param("componentName") String componentName,
                                                          @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.definition_id IN (<foreach collection="definitionIds" item="id" separator=",">#{id}</foreach>)
  </select>
</mapper>
```

FILE: AlertDefinitionFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindByIds {
    List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionFindBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionFindBySourceType">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionFindBySourceType {
    List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
                                                 @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
  </select>
</mapper>
```

FILE: AlertGroupFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupFindAll {
    List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupFindAllInCluster {
    List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupFindByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupFindByNameInCluster">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.group_name = #{groupName}
      AND ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupFindByNameInCluster {
    List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
                                               @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupFindServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupFindServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.cluster_id = #{clusterId}
      AND ag.service_name = #{serviceName}
      AND ag.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupFindServiceDefaultGroup {
    List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
                                                   @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.group_id IN (<foreach collection="groupIds" item="id" separator=",">#{id}</foreach>)
  </select>
</mapper>
```

FILE: AlertGroupFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupFindByIds {
    List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
  </select>
</mapper>
```

FILE: AlertHistoryFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryFindAll {
    List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindAllInCluster {
    List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryFindAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_state IN (<foreach collection="alertStates" item="state" separator=",">#{state}</foreach>)
  </select>
</mapper>
```

FILE: AlertHistoryFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindAllInClusterWithState {
    List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
                                                       @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryFindAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindAllInClusterBetweenDates {
    List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
                                                          @Param("startDate") Long startDate,
                                                          @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryFindAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindAllInClusterBeforeDate {
    List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
                                                        @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryFindAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindAllIdsInClusterBeforeDate {
    List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
                                                            @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryFindAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindAllInClusterAfterDate {
    List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
                                                       @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryFindHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryFindHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM [{{schema}}].alert_history ah
    WHERE ah.alert_definition_id = #{definitionId}
    ORDER BY ah.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryFindHistoryIdsByDefinitionId {
    List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
  </select>
</mapper>
```

FILE: AlertNoticeFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeFindAll {
    List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeFindByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeFindByState">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
    WHERE an.notify_state = #{notifyState}
    ORDER BY an.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeFindByState {
    List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeFindByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeFindByUuid">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
    WHERE an.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeFindByUuid {
    List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeFindByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeFindByHistoryIds">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
    WHERE an.history_id IN (<foreach collection="historyIds" item="id" separator=",">#{id}</foreach>)
  </select>
</mapper>
```

FILE: AlertNoticeFindByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeFindByHistoryIds {
    List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target t
  </select>
</mapper>
```

FILE: AlertTargetFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetFindAll {
    List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetFindAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetFindAllGlobal">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target t
    WHERE t.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetFindAllGlobal {
    List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target t
    WHERE t.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetFindByName {
    List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target t
    WHERE t.target_id IN (<foreach collection="targetIds" item="id" separator=",">#{id}</foreach>)
  </select>
</mapper>
```

FILE: AlertTargetFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetFindByIds {
    List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package and XML namespace are org.apache.ambari.server.orm.entities, the namespace of the input.",
    "Each of the 39 named queries becomes one mapper document and one mapper interface; the mapper name is the entity name without the suffix 'Entity' plus the query name (for example AlertCurrentFindByCluster); the method name is the query name.",
    "Only the scalar, column-mapped fields of each entity become properties of the domain classes. Relationship properties (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertTarget, alertGroups) are not mapped as objects; the paths of the JPQL queries are translated into INNER JOINs on the foreign-key columns, which are NOT NULL and enforced, so the rows returned are the rows of the root entity that EclipseLink would return.",
    "Queries return the root entity's rows; projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return resultType map with the key alertId, and their interfaces return List<Map<String, Object>>.",
    "mapUnderscoreToCamelCase is false and resultType is required, so every selected column is aliased to the property name (for example ad.alert_source AS source, ad.help_url AS helpURL) instead of relying on automatic mapping of underscored names.",
    "Domain accessors are standard bean accessors per field (for example getIsDefault returning Integer, getIsGlobal returning Short), not the boolean accessors of the source entities; the source's helper methods (equals, hashCode, toString, the boolean conversions, the association helpers) are not carried over.",
    "Table names are written as [{{schema}}].table with the aliases ac, ad, ag, ah, an and t; no table is created, altered or dropped, and ambari_sequences and the TableGenerator definitions are not translated because the queries do not generate identifiers.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName are dropped: MyBatis has no shared result cache, so the rows are always read fresh from the table, which can differ from an EclipseLink shared cache that could return stale rows.",
    "The ORDER BY clauses are kept only where the source has them (AlertNoticeFindByState, AlertHistoryFindHistoryIdsByDefinitionId); other queries have no ordering, as in the source.",
    "The IN lists (findByService, findByIds in three mappers, findAllInClusterWithState, findByHistoryIds) are expanded by foreach; an empty list would produce invalid SQL 'IN ()', and the translation does not handle that case; the caller must pass at least one element.",
    "Parameters are written as plain #{name}; a null value is bound with jdbcTypeForNull = OTHER, and comparisons with null (for example hostName in findByHostAndName) match no rows under ANSI_NULLS, as in the source; no explicit jdbcType was added.",
    "The comparison operators &lt;= and &gt;= are escaped in the XML text.",
    "TEXT columns (alert_source, description, properties, alert_text, latest_text) are selected but never compared, ordered or grouped, so the TEXT restriction of SQL Server does not apply.",
    "Length, nullable, unique, @Lob, and the other column attributes of the source are not reproduced, because the caller creates no schema and validates nothing."
  ]
}
```