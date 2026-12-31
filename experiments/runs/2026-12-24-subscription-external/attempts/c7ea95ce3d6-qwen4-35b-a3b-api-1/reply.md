FILE: AlertCurrentEntity.java | JavaEntity
```java
package Shop;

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
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package Shop;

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
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package Shop;

public class AlertGroupEntity {

    private Long groupId;
    private Long clusterId;
    private String groupName;
    private Integer isDefault;
    private String serviceName;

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
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package Shop;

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
package Shop;

public class AlertNoticeEntity {

    private Long notificationId;
    private Long targetId;
    private Long historyId;
    private String notifyState;
    private String uuid;

    public Long getNotificationId() {
        return notificationId;
    }

    public void setNotificationId(Long notificationId) {
        this.notificationId = notificationId;
    }

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long targetId) {
        this.targetId = targetId;
    }

    public Long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(Long historyId) {
        this.historyId = historyId;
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
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package Shop;

public class AlertTargetEntity {

    private Long targetId;
    private String description;
    private String notificationType;
    private String properties;
    private String targetName;
    private Short isGlobal;
    private Short isEnabled;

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
}
```

FILE: AlertCurrentEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByClusterMapper">
  <select id="findByCluster" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByDefinitionIdMapper">
  <select id="findByDefinitionId" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    WHERE ac.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByServiceMapper">
  <select id="findByService" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    INNER JOIN {{schema}}.alert_definition ad ON ac.definition_id = ad.definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ah.service_name = #{serviceName}
      AND ad.scope IN
      <foreach collection="inlist" item="scopeValue" open="(" separator="," close=")">
        #{scopeValue}
      </foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostAndNameMapper">
  <select id="findByHostAndName" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    INNER JOIN {{schema}}.alert_definition ad ON ah.alert_definition_id = ad.definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByNameAndNoHostMapper">
  <select id="findByNameAndNoHost" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    INNER JOIN {{schema}}.alert_definition ad ON ah.alert_definition_id = ad.definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostComponentMapper">
  <select id="findByHostComponent" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    WHERE ah.service_name = #{serviceName}
      AND ah.component_name = #{componentName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostMapper">
  <select id="findByHost" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    WHERE ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByServiceNameMapper">
  <select id="findByServiceName" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ac.history_id = ah.alert_id
    WHERE ah.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabledMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindDisabledMapper">
  <select id="findDisabled" resultType="Shop.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.definition_id AS definitionId, ac.history_id AS historyId,
           ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp,
           ac.latest_timestamp AS latestTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_definition ad ON ac.definition_id = ad.definition_id
    WHERE ad.enabled = 0
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllEnabledInClusterMapper">
  <select id="findAllEnabledInCluster" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByNameMapper">
  <select id="findByName" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.definition_name = #{definitionName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByServiceMapper">
  <select id="findByService" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByServiceAndComponentMapper">
  <select id="findByServiceAndComponent" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.component_name = #{componentName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByIdsMapper">
  <select id="findByIds" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.definition_id IN
    <foreach collection="definitionIds" item="definitionId" open="(" separator="," close=")">
      #{definitionId}
    </foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindBySourceTypeMapper">
  <select id="findBySourceType" resultType="Shop.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
           ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
           ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
           ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="Shop.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindByNameInClusterMapper">
  <select id="findByNameInCluster" resultType="Shop.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.group_name = #{groupName}
      AND ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindServiceDefaultGroupMapper">
  <select id="findServiceDefaultGroup" resultType="Shop.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.cluster_id = #{clusterId}
      AND ag.service_name = #{serviceName}
      AND ag.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindByIdsMapper">
  <select id="findByIds" resultType="Shop.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.group_id IN
    <foreach collection="groupIds" item="groupId" open="(" separator="," close=")">
      #{groupId}
    </foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.cluster_id AS clusterId, ah.alert_definition_id AS alertDefinitionId,
           ah.service_name AS serviceName, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.alert_instance AS alertInstance, ah.alert_timestamp AS alertTimestamp,
           ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText
    FROM {{schema}}.alert_history ah
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="Shop.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.cluster_id AS clusterId, ah.alert_definition_id AS alertDefinitionId,
           ah.service_name AS serviceName, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.alert_instance AS alertInstance, ah.alert_timestamp AS alertTimestamp,
           ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterWithStateMapper">
  <select id="findAllInClusterWithState" resultType="Shop.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.cluster_id AS clusterId, ah.alert_definition_id AS alertDefinitionId,
           ah.service_name AS serviceName, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.alert_instance AS alertInstance, ah.alert_timestamp AS alertTimestamp,
           ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_state IN
      <foreach collection="alertStates" item="alertState" open="(" separator="," close=")">
        #{alertState}
      </foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterBetweenDatesMapper">
  <select id="findAllInClusterBetweenDates" resultType="Shop.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.cluster_id AS clusterId, ah.alert_definition_id AS alertDefinitionId,
           ah.service_name AS serviceName, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.alert_instance AS alertInstance, ah.alert_timestamp AS alertTimestamp,
           ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterBeforeDateMapper">
  <select id="findAllInClusterBeforeDate" resultType="Shop.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.cluster_id AS clusterId, ah.alert_definition_id AS alertDefinitionId,
           ah.service_name AS serviceName, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.alert_instance AS alertInstance, ah.alert_timestamp AS alertTimestamp,
           ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterAfterDateMapper">
  <select id="findAllInClusterAfterDate" resultType="Shop.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.cluster_id AS clusterId, ah.alert_definition_id AS alertDefinitionId,
           ah.service_name AS serviceName, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.alert_instance AS alertInstance, ah.alert_timestamp AS alertTimestamp,
           ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM {{schema}}.alert_history ah
    WHERE ah.alert_definition_id = #{definitionId}
    ORDER BY ah.alert_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId,
           an.notify_state AS notifyState, an.uuid AS uuid
    FROM {{schema}}.alert_notice an
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByStateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByStateMapper">
  <select id="findByState" resultType="Shop.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId,
           an.notify_state AS notifyState, an.uuid AS uuid
    FROM {{schema}}.alert_notice an
    WHERE an.notify_state = #{notifyState}
    ORDER BY an.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuidMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByUuidMapper">
  <select id="findByUuid" resultType="Shop.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId,
           an.notify_state AS notifyState, an.uuid AS uuid
    FROM {{schema}}.alert_notice an
    WHERE an.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByHistoryIdsMapper">
  <select id="findByHistoryIds" resultType="Shop.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId,
           an.notify_state AS notifyState, an.uuid AS uuid
    FROM {{schema}}.alert_notice an
    WHERE an.history_id IN
    <foreach collection="historyIds" item="historyId" open="(" separator="," close=")">
      #{historyId}
    </foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertTargetEntity">
    SELECT at.target_id AS targetId, at.description AS description, at.notification_type AS notificationType,
           at.properties AS properties, at.target_name AS targetName, at.is_global AS isGlobal,
           at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobalMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindAllGlobalMapper">
  <select id="findAllGlobal" resultType="Shop.AlertTargetEntity">
    SELECT at.target_id AS targetId, at.description AS description, at.notification_type AS notificationType,
           at.properties AS properties, at.target_name AS targetName, at.is_global AS isGlobal,
           at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
    WHERE at.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindByNameMapper">
  <select id="findByName" resultType="Shop.AlertTargetEntity">
    SELECT at.target_id AS targetId, at.description AS description, at.notification_type AS notificationType,
           at.properties AS properties, at.target_name AS targetName, at.is_global AS isGlobal,
           at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
    WHERE at.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindByIdsMapper">
  <select id="findByIds" resultType="Shop.AlertTargetEntity">
    SELECT at.target_id AS targetId, at.description AS description, at.notification_type AS notificationType,
           at.properties AS properties, at.target_name AS targetName, at.is_global AS isGlobal,
           at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
    WHERE at.target_id IN
    <foreach collection="targetIds" item="targetId" open="(" separator="," close=")">
      #{targetId}
    </foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertCurrentEntityFindAllMapper {
    List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntityFindByClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByClusterMapper {
    List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionIdMapper {
    List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntityFindByServiceMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceMapper {
    List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
                                           @Param("serviceName") String serviceName,
                                           @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndNameMapper {
    List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
                                               @Param("definitionName") String definitionName,
                                               @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHostMapper {
    List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
                                                 @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponentMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponentMapper {
    List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
                                                 @Param("componentName") String componentName,
                                                 @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHostMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostMapper {
    List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByServiceNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceNameMapper {
    List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntityFindDisabledMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertCurrentEntityFindDisabledMapper {
    List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertDefinitionEntityFindAllMapper {
    List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInClusterMapper {
    List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInClusterMapper {
    List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByNameMapper {
    List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
                                           @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceMapper {
    List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
                                              @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponentMapper {
    List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
                                                         @Param("componentName") String componentName,
                                                         @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIdsMapper {
    List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceTypeMapper {
    List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
                                                 @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertGroupEntityFindAllMapper {
    List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntityFindAllInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInClusterMapper {
    List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindByNameInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInClusterMapper {
    List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
                                               @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroupMapper {
    List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
                                                   @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIdsMapper {
    List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertHistoryEntityFindAllMapper {
    List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntityFindAllInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterMapper {
    List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithStateMapper {
    List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
                                                       @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDatesMapper {
    List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
                                                          @Param("startDate") Long startDate,
                                                          @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDateMapper {
    List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
                                                        @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper {
    List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
                                                            @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDateMapper {
    List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
                                                       @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper {
    List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertNoticeEntityFindAllMapper {
    List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntityFindByStateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByStateMapper {
    List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntityFindByUuidMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuidMapper {
    List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIdsMapper {
    List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertTargetEntityFindAllMapper {
    List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntityFindAllGlobalMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertTargetEntityFindAllGlobalMapper {
    List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntityFindByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByNameMapper {
    List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntityFindByIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIdsMapper {
    List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:

```json
{
  "model": "Qwen (Alibaba Group); exact model version not self-reported by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Domain classes contain only the scalar columns of each mapped table. Object/association fields from the JPA entities (alertHistory, alertDefinition, alertGroups, alertDefinitions, alertTargets, alertNotices, alertTarget) were omitted because resultType auto-mapping cannot populate nested entities and those fields are not columns of the entity's own table.",
    "AlertNoticeEntity gained a targetId field so the target_id column of alert_notice is mapped; the input mapped that column only through the alertTarget association, which has no scalar equivalent.",
    "Non-standard accessors were renamed to standard bean accessors whose property name equals the field name, and their types were aligned to the column types so MyBatis can auto-map: isHostIgnored/setHostIgnored -> getIgnoreHost/setIgnoreHost(Integer); isDefault/setDefault -> getIsDefault/setIsDefault(Integer); isGlobal/setGlobal -> getIsGlobal/setIsGlobal(Short); isEnabled/setEnabled -> getIsEnabled/setIsEnabled(Short); isRepeatToleranceEnabled/setRepeatToleranceEnabled -> getRepeatToleranceEnabled/setRepeatToleranceEnabled(Short); getEnabled/setEnabled(boolean) -> getEnabled/setEnabled(Integer); getRepeatTolerance() int -> Integer; setOccurrences(long) -> setOccurrences(Long).",
    "Because mapUnderscoreToCamelCase is false, every column is aliased in SQL to its exact camelCase property name (e.g. alert_id AS alertId, help_url AS helpURL) so PARTIAL auto-mapping binds each column to the field.",
    "JPQL association paths were reconstructed as joins: alert.alertHistory -> INNER JOIN alert_history on alert_current.history_id = alert_history.alert_id; alert.alertDefinition (reached from the current row) -> INNER JOIN alert_definition on alert_current.definition_id = alert_definition.definition_id; alertHistory.alertDefinition -> INNER JOIN alert_definition on alert_history.alert_definition_id = alert_definition.definition_id.",
    "Collection parameters used inside IN clauses are bound with <foreach>; scalar parameters use #{name}. inlist is List<String> (scope), definitionIds/groupIds/historyIds/targetIds are List<Long>, alertStates is List<String>.",
    "Queries whose JPQL selects a single scalar (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId, both selecting alertHistory.alertId) are treated as projections: resultType=\"map\" and the mapper method returns List<Map<String,Object>> with the column aliased to alertId.",
    "BETWEEN is inclusive in both JPQL and T-SQL, so the date-range predicate is translated directly; alert_timestamp is BIGINT so the date parameters are Long.",
    "EclipseLink @QueryHint values (query-results-cache and friends) and @TableGenerator settings were not translated; MyBatis has no equivalent in scope and the caller supplies no configuration.",
    "The literal text {{schema}} is written before every table name in the SQL and is replaced by the caller before compilation, so MyBatis never sees the placeholder.",
    "Each named query became exactly one mapper document (one <select>) and one mapper interface (one method), per the stated one-per-query rule; mapper interface names are <Entity><Method>Mapper and each XML namespace equals the interface's fully qualified name in package Shop.",
    "The model could not verify its own exact version from within the reply; it identifies as Qwen."
  ]
}
```