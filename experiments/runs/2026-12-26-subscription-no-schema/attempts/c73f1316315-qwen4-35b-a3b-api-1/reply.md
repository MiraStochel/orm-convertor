FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientAttributeEntity {

    private String client;
    private String name;
    private String value;

    public String getClient() {
        return client;
    }

    public void setClient(String client) {
        this.client = client;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package Shop;

public class ClientEntity {

    private String id;
    private String name;
    private String description;
    private String clientId;
    private boolean enabled;
    private boolean alwaysDisplayInConsole;
    private String secret;
    private String registrationToken;
    private String clientAuthenticatorType;
    private int notBefore;
    private boolean publicClient;
    private String protocol;
    private boolean frontchannelLogout;
    private boolean fullScopeAllowed;
    private String realmId;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private boolean surrogateAuthRequired;
    private String rootUrl;
    private String baseUrl;
    private String managementUrl;
    private boolean bearerOnly;
    private boolean consentRequired;
    private boolean standardFlowEnabled;
    private boolean implicitFlowEnabled;
    private boolean directAccessGrantsEnabled;
    private boolean serviceAccountsEnabled;
    private int nodeReRegistrationTimeout;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public boolean isAlwaysDisplayInConsole() {
        return alwaysDisplayInConsole;
    }

    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) {
        this.alwaysDisplayInConsole = alwaysDisplayInConsole;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String secret) {
        this.secret = secret;
    }

    public String getRegistrationToken() {
        return registrationToken;
    }

    public void setRegistrationToken(String registrationToken) {
        this.registrationToken = registrationToken;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String clientAuthenticatorType) {
        this.clientAuthenticatorType = clientAuthenticatorType;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int notBefore) {
        this.notBefore = notBefore;
    }

    public boolean isPublicClient() {
        return publicClient;
    }

    public void setPublicClient(boolean publicClient) {
        this.publicClient = publicClient;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public boolean isFrontchannelLogout() {
        return frontchannelLogout;
    }

    public void setFrontchannelLogout(boolean frontchannelLogout) {
        this.frontchannelLogout = frontchannelLogout;
    }

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean fullScopeAllowed) {
        this.fullScopeAllowed = fullScopeAllowed;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    public boolean isSurrogateAuthRequired() {
        return surrogateAuthRequired;
    }

    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) {
        this.surrogateAuthRequired = surrogateAuthRequired;
    }

    public String getRootUrl() {
        return rootUrl;
    }

    public void setRootUrl(String rootUrl) {
        this.rootUrl = rootUrl;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String baseUrl) {
        this.baseUrl = baseUrl;
    }

    public String getManagementUrl() {
        return managementUrl;
    }

    public void setManagementUrl(String managementUrl) {
        this.managementUrl = managementUrl;
    }

    public boolean isBearerOnly() {
        return bearerOnly;
    }

    public void setBearerOnly(boolean bearerOnly) {
        this.bearerOnly = bearerOnly;
    }

    public boolean isConsentRequired() {
        return consentRequired;
    }

    public void setConsentRequired(boolean consentRequired) {
        this.consentRequired = consentRequired;
    }

    public boolean isStandardFlowEnabled() {
        return standardFlowEnabled;
    }

    public void setStandardFlowEnabled(boolean standardFlowEnabled) {
        this.standardFlowEnabled = standardFlowEnabled;
    }

    public boolean isImplicitFlowEnabled() {
        return implicitFlowEnabled;
    }

    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) {
        this.implicitFlowEnabled = implicitFlowEnabled;
    }

    public boolean isDirectAccessGrantsEnabled() {
        return directAccessGrantsEnabled;
    }

    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) {
        this.directAccessGrantsEnabled = directAccessGrantsEnabled;
    }

    public boolean isServiceAccountsEnabled() {
        return serviceAccountsEnabled;
    }

    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) {
        this.serviceAccountsEnabled = serviceAccountsEnabled;
    }

    public int getNodeReRegistrationTimeout() {
        return nodeReRegistrationTimeout;
    }

    public void setNodeReRegistrationTimeout(int nodeReRegistrationTimeout) {
        this.nodeReRegistrationTimeout = nodeReRegistrationTimeout;
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeAttributeEntity {

    private String clientScope;
    private String name;
    private String value;

    public String getClientScope() {
        return clientScope;
    }

    public void setClientScope(String clientScope) {
        this.clientScope = clientScope;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeClientMappingEntity {

    private String clientScopeId;
    private String clientId;
    private boolean defaultScope;

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String clientScopeId) {
        this.clientScopeId = clientScopeId;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public boolean isDefaultScope() {
        return defaultScope;
    }

    public void setDefaultScope(boolean defaultScope) {
        this.defaultScope = defaultScope;
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeEntity {

    private String id;
    private String name;
    private String description;
    private String realmId;
    private String protocol;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeRoleMappingEntity {

    private String clientScope;
    private String role;

    public String getClientScope() {
        return clientScope;
    }

    public void setClientScope(String clientScope) {
        this.clientScope = clientScope;
    }

    public String getRole() {
        return role;
    }

    public void setRole(String role) {
        this.role = role;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package Shop;

public class CompositeRoleEntity {

    private String parentRole;
    private String childRole;

    public String getParentRole() {
        return parentRole;
    }

    public void setParentRole(String parentRole) {
        this.parentRole = parentRole;
    }

    public String getChildRole() {
        return childRole;
    }

    public void setChildRole(String childRole) {
        this.childRole = childRole;
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package Shop;

public class CredentialEntity {

    private String id;
    private String type;
    private String userLabel;
    private Long createdDate;
    private String user;
    private String secretData;
    private String credentialData;
    private int priority;
    private byte[] salt;
    private int version;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getUserLabel() {
        return userLabel;
    }

    public void setUserLabel(String userLabel) {
        this.userLabel = userLabel;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getSecretData() {
        return secretData;
    }

    public void setSecretData(String secretData) {
        this.secretData = secretData;
    }

    public String getCredentialData() {
        return credentialData;
    }

    public void setCredentialData(String credentialData) {
        this.credentialData = credentialData;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int priority) {
        this.priority = priority;
    }

    public byte[] getSalt() {
        return salt;
    }

    public void setSalt(byte[] salt) {
        this.salt = salt;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package Shop;

public class FederatedIdentityEntity {

    private String user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getIdentityProvider() {
        return identityProvider;
    }

    public void setIdentityProvider(String identityProvider) {
        this.identityProvider = identityProvider;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package Shop;

public class GroupAttributeEntity {

    private String id;
    private String group;
    private String name;
    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getGroup() {
        return group;
    }

    public void setGroup(String group) {
        this.group = group;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package Shop;

public class GroupEntity {

    private String id;
    private String name;
    private String description;
    private String parentId;
    private String realm;
    private int type;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String organizationId;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }

    public String getRealm() {
        return realm;
    }

    public void setRealm(String realm) {
        this.realm = realm;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String organizationId) {
        this.organizationId = organizationId;
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class GroupRoleMappingEntity {

    private String group;
    private String roleId;

    public String getGroup() {
        return group;
    }

    public void setGroup(String group) {
        this.group = group;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package Shop;

public class ProtocolMapperEntity {

    private String id;
    private String name;
    private String protocol;
    private String protocolMapper;
    private String client;
    private String clientScope;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public String getProtocolMapper() {
        return protocolMapper;
    }

    public void setProtocolMapper(String protocolMapper) {
        this.protocolMapper = protocolMapper;
    }

    public String getClient() {
        return client;
    }

    public void setClient(String client) {
        this.client = client;
    }

    public String getClientScope() {
        return clientScope;
    }

    public void setClientScope(String clientScope) {
        this.clientScope = clientScope;
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package Shop;

public class RoleAttributeEntity {

    private String id;
    private String role;
    private String name;
    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRole() {
        return role;
    }

    public void setRole(String role) {
        this.role = role;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package Shop;

public class RoleEntity {

    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    public boolean isClientRole() {
        return clientRole;
    }

    public void setClientRole(boolean clientRole) {
        this.clientRole = clientRole;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String clientRealmConstraint) {
        this.clientRealmConstraint = clientRealmConstraint;
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package Shop;

public class UserAttributeEntity {

    private String id;
    private String user;
    private String name;
    private String value;
    private byte[] longValueHash;
    private byte[] longValueHashLowerCase;
    private String longValue;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public byte[] getLongValueHash() {
        return longValueHash;
    }

    public void setLongValueHash(byte[] longValueHash) {
        this.longValueHash = longValueHash;
    }

    public byte[] getLongValueHashLowerCase() {
        return longValueHashLowerCase;
    }

    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) {
        this.longValueHashLowerCase = longValueHashLowerCase;
    }

    public String getLongValue() {
        return longValue;
    }

    public void setLongValue(String longValue) {
        this.longValue = longValue;
    }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package Shop;

public class UserConsentClientScopeEntity {

    private String userConsent;
    private String scopeId;
    private String parameter;

    public String getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(String userConsent) {
        this.userConsent = userConsent;
    }

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String scopeId) {
        this.scopeId = scopeId;
    }

    public String getParameter() {
        return parameter;
    }

    public void setParameter(String parameter) {
        this.parameter = parameter;
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package Shop;

public class UserConsentEntity {

    private String id;
    private String user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public String getClientStorageProvider() {
        return clientStorageProvider;
    }

    public void setClientStorageProvider(String clientStorageProvider) {
        this.clientStorageProvider = clientStorageProvider;
    }

    public String getExternalClientId() {
        return externalClientId;
    }

    public void setExternalClientId(String externalClientId) {
        this.externalClientId = externalClientId;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
    }

    public Long getLastUpdatedDate() {
        return lastUpdatedDate;
    }

    public void setLastUpdatedDate(Long lastUpdatedDate) {
        this.lastUpdatedDate = lastUpdatedDate;
    }
}
```

FILE: UserEntity.java | JavaEntity
```java
package Shop;

public class UserEntity {

    private String id;
    private String username;
    private String firstName;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String lastName;
    private String email;
    private boolean enabled;
    private boolean emailVerified;
    private String emailConstraint;
    private String realmId;
    private String federationLink;
    private String serviceAccountClientLink;
    private int notBefore;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean emailVerified) {
        this.emailVerified = emailVerified;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String emailConstraint) {
        this.emailConstraint = emailConstraint;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getFederationLink() {
        return federationLink;
    }

    public void setFederationLink(String federationLink) {
        this.federationLink = federationLink;
    }

    public String getServiceAccountClientLink() {
        return serviceAccountClientLink;
    }

    public void setServiceAccountClientLink(String serviceAccountClientLink) {
        this.serviceAccountClientLink = serviceAccountClientLink;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int notBefore) {
        this.notBefore = notBefore;
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package Shop;

public class UserGroupMembershipEntity {

    private String user;
    private String groupId;
    private String membershipType;

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String groupId) {
        this.groupId = groupId;
    }

    public String getMembershipType() {
        return membershipType;
    }

    public void setMembershipType(String membershipType) {
        this.membershipType = membershipType;
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package Shop;

public class UserRequiredActionEntity {

    private String user;
    private String action;

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getAction() {
        return action;
    }

    public void setAction(String action) {
        this.action = action;
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class UserRoleMappingEntity {

    private String user;
    private String roleId;

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }
}
```

FILE: ClientEntityGetClientByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityGetClientByIdMapper">
    <select id="getClientById" resultType="Shop.ClientEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, CLIENT_ID AS clientId,
               ENABLED AS enabled, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole,
               SECRET AS secret, REGISTRATION_TOKEN AS registrationToken,
               CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore,
               PUBLIC_CLIENT AS publicClient, PROTOCOL AS protocol,
               FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed,
               REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp,
               LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl,
               BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly,
               CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled,
               IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
               DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
               SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
               NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM {{schema}}.CLIENT
        WHERE ID = #{id} AND REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientEntityGetClientByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ClientEntityGetClientByIdMapper {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: ClientEntityGetAlwaysDisplayInConsoleClientsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityGetAlwaysDisplayInConsoleClientsMapper">
    <select id="getAlwaysDisplayInConsoleClients" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.CLIENT
        WHERE ALWAYS_DISPLAY_IN_CONSOLE = 1 AND REALM_ID = #{realm}
        ORDER BY CLIENT_ID
    </select>
</mapper>
```

FILE: ClientEntityGetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientEntityGetAlwaysDisplayInConsoleClientsMapper {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: ClientEntityFindClientIdByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityFindClientIdByClientIdMapper">
    <select id="findClientIdByClientId" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.CLIENT
        WHERE CLIENT_ID = #{clientId} AND REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientEntityFindClientIdByClientIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientEntityFindClientIdByClientIdMapper {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientEntityFindClientByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityFindClientByClientIdMapper">
    <select id="findClientByClientId" resultType="Shop.ClientEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, CLIENT_ID AS clientId,
               ENABLED AS enabled, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole,
               SECRET AS secret, REGISTRATION_TOKEN AS registrationToken,
               CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore,
               PUBLIC_CLIENT AS publicClient, PROTOCOL AS protocol,
               FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed,
               REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp,
               LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl,
               BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly,
               CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled,
               IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
               DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
               SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
               NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM {{schema}}.CLIENT
        WHERE CLIENT_ID = #{clientId} AND REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientEntityFindClientByClientIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ClientEntityFindClientByClientIdMapper {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeEntityGetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntityGetClientScopeIdsMapper">
    <select id="getClientScopeIds" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.CLIENT_SCOPE
        WHERE REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientScopeEntityGetClientScopeIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntityGetClientScopeIdsMapper {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: ClientScopeEntityGetClientScopesByProtocolMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntityGetClientScopesByProtocolMapper">
    <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description,
               REALM_ID AS realmId, PROTOCOL AS protocol
        FROM {{schema}}.CLIENT_SCOPE
        WHERE REALM_ID = #{realm} AND PROTOCOL = #{protocol}
    </select>
</mapper>
```

FILE: ClientScopeEntityGetClientScopesByProtocolMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntityGetClientScopesByProtocolMapper {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: ClientScopeClientMappingEntityClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingEntityClientScopeClientMappingIdsByClientMapper">
    <select id="clientScopeClientMappingIdsByClient" resultType="map">
        SELECT SCOPE_ID AS clientScopeId
        FROM {{schema}}.CLIENT_SCOPE_CLIENT
        WHERE CLIENT_ID = #{clientId} AND DEFAULT_SCOPE = #{defaultScope}
    </select>
</mapper>
```

FILE: ClientScopeClientMappingEntityClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingEntityClientScopeClientMappingIdsByClientMapper {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: CredentialEntityCredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialEntityCredentialByUserMapper">
    <select id="credentialByUser" resultType="Shop.CredentialEntity">
        SELECT C.ID AS id, C.TYPE AS type, C.USER_LABEL AS userLabel, C.CREATED_DATE AS createdDate,
               C.USER_ID AS [user], C.SECRET_DATA AS secretData, C.CREDENTIAL_DATA AS credentialData,
               C.PRIORITY AS priority, C.SALT AS salt, C.VERSION AS version
        FROM {{schema}}.CREDENTIAL C
        WHERE EXISTS (
            SELECT 1 FROM {{schema}}.USER_ENTITY U
            WHERE U.ID = C.USER_ID AND U.ID = #{userId}
        )
        ORDER BY C.PRIORITY
    </select>
</mapper>
```

FILE: CredentialEntityCredentialByUserMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CredentialEntityCredentialByUserMapper {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntityFindFederatedIdentityByUserMapper">
    <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
        SELECT USER_ID AS [user], REALM_ID AS realmId, IDENTITY_PROVIDER AS identityProvider,
               FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN AS token
        FROM {{schema}}.FEDERATED_IDENTITY
        WHERE USER_ID = #{userId}
    </select>
</mapper>
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUserMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntityFindFederatedIdentityByUserMapper {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUserAndProviderMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntityFindFederatedIdentityByUserAndProviderMapper">
    <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
        SELECT USER_ID AS [user], REALM_ID AS realmId, IDENTITY_PROVIDER AS identityProvider,
               FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN AS token
        FROM {{schema}}.FEDERATED_IDENTITY
        WHERE USER_ID = #{userId} AND IDENTITY_PROVIDER = #{identityProvider}
    </select>
</mapper>
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntityFindFederatedIdentityByUserAndProviderMapper {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FederatedIdentityEntityFindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntityFindUserByFederatedIdentityAndRealmMapper">
    <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        WHERE EXISTS (
            SELECT 1 FROM {{schema}}.FEDERATED_IDENTITY FI
            WHERE FI.USER_ID = U.ID
              AND FI.REALM_ID = #{realmId}
              AND FI.IDENTITY_PROVIDER = #{identityProvider}
              AND FI.FEDERATED_USER_ID = #{userId}
        )
    </select>
</mapper>
```

FILE: FederatedIdentityEntityFindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntityFindUserByFederatedIdentityAndRealmMapper {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GroupAttributeEntityGetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupAttributeEntityGetGroupAttributesByNameAndValueMapper">
    <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
        SELECT ID AS id, GROUP_ID AS [group], NAME AS name, VALUE AS value
        FROM {{schema}}.GROUP_ATTRIBUTE
        WHERE NAME = #{name} AND VALUE = #{value}
    </select>
</mapper>
```

FILE: GroupAttributeEntityGetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupAttributeEntityGetGroupAttributesByNameAndValueMapper {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GroupEntityGetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupEntityGetGroupIdsByParentMapper">
    <select id="getGroupIdsByParent" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_GROUP
        WHERE REALM_ID = #{realm} AND TYPE = 0 AND PARENT_GROUP = #{parent}
        ORDER BY NAME ASC
    </select>
</mapper>
```

FILE: GroupEntityGetGroupIdsByParentMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupEntityGetGroupIdsByParentMapper {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GroupEntityGetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupEntityGetChildGroupIdsByParentIdsMapper">
    <select id="getChildGroupIdsByParentIds" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_GROUP
        WHERE REALM_ID = #{realm} AND TYPE = 0
        AND PARENT_GROUP IN
        <foreach item="parentId" collection="parentIds" open="(" separator="," close=")">
            #{parentId}
        </foreach>
    </select>
</mapper>
```

FILE: GroupEntityGetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupEntityGetChildGroupIdsByParentIdsMapper {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupRoleMappingEntityGroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntityGroupHasRoleMapper">
    <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
        SELECT GROUP_ID AS [group], ROLE_ID AS roleId
        FROM {{schema}}.GROUP_ROLE_MAPPING
        WHERE GROUP_ID = #{groupId} AND ROLE_ID = #{roleId}
    </select>
</mapper>
```

FILE: GroupRoleMappingEntityGroupHasRoleMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntityGroupHasRoleMapper {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingEntityGroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntityGroupRoleMappingsMapper">
    <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
        SELECT GROUP_ID AS [group], ROLE_ID AS roleId
        FROM {{schema}}.GROUP_ROLE_MAPPING
        WHERE GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingEntityGroupRoleMappingsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntityGroupRoleMappingsMapper {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingEntityGroupRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntityGroupRoleMappingIdsMapper">
    <select id="groupRoleMappingIds" resultType="map">
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.GROUP_ROLE_MAPPING
        WHERE GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingEntityGroupRoleMappingIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntityGroupRoleMappingIdsMapper {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: RoleEntityGetClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRolesMapper">
    <select id="getClientRoles" resultType="Shop.RoleEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId,
               CLIENT_ROLE AS clientRole, CLIENT AS clientId,
               CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT = #{client}
        ORDER BY NAME
    </select>
</mapper>
```

FILE: RoleEntityGetClientRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRolesMapper {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: RoleEntityGetClientRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoleIdsMapper">
    <select id="getClientRoleIds" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT = #{client}
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoleIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoleIdsMapper {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: RoleEntityGetClientRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoleByNameMapper">
    <select id="getClientRoleByName" resultType="Shop.RoleEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId,
               CLIENT_ROLE AS clientRole, CLIENT AS clientId,
               CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE NAME = #{name} AND CLIENT = #{client}
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoleByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoleByNameMapper {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: RoleEntityGetClientRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoleIdByNameMapper">
    <select id="getClientRoleIdByName" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE NAME = #{name} AND CLIENT = #{client}
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoleIdByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoleIdByNameMapper {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: RoleEntitySearchForClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntitySearchForClientRolesMapper">
    <select id="searchForClientRoles" resultType="Shop.RoleEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId,
               CLIENT_ROLE AS clientRole, CLIENT AS clientId,
               CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT = #{client}
          AND (LOWER(NAME) LIKE #{search} OR LOWER(DESCRIPTION) LIKE #{search})
        ORDER BY NAME
    </select>
</mapper>
```

FILE: RoleEntitySearchForClientRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntitySearchForClientRolesMapper {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: RoleEntityGetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRolesMapper">
    <select id="getRealmRoles" resultType="Shop.RoleEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId,
               CLIENT_ROLE AS clientRole, CLIENT AS clientId,
               CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
        ORDER BY NAME
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRolesMapper {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: RoleEntityGetRealmRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoleIdsMapper">
    <select id="getRealmRoleIds" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoleIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoleIdsMapper {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: RoleEntityGetRealmRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoleByNameMapper">
    <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId,
               CLIENT_ROLE AS clientRole, CLIENT AS clientId,
               CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND NAME = #{name} AND REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoleByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoleByNameMapper {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: RoleEntityGetRealmRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoleIdByNameMapper">
    <select id="getRealmRoleIdByName" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND NAME = #{name} AND REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoleIdByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoleIdByNameMapper {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: RoleEntitySearchForRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntitySearchForRealmRolesMapper">
    <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId,
               CLIENT_ROLE AS clientRole, CLIENT AS clientId,
               CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
          AND (LOWER(NAME) LIKE #{search} OR LOWER(DESCRIPTION) LIKE #{search})
        ORDER BY NAME
    </select>
</mapper>
```

FILE: RoleEntitySearchForRealmRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntitySearchForRealmRolesMapper {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: RoleEntityGetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRoleIdsFromIdListMapper">
    <select id="getRoleIdsFromIdList" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE REALM_ID = #{realm}
        AND ID IN
        <foreach item="roleId" collection="ids" open="(" separator="," close=")">
            #{roleId}
        </foreach>
        ORDER BY NAME ASC
    </select>
</mapper>
```

FILE: RoleEntityGetRoleIdsFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRoleIdsFromIdListMapper {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: RoleEntityGetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRoleIdsByNameContainingFromIdListMapper">
    <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE REALM_ID = #{realm}
          AND LOWER(NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
        AND ID IN
        <foreach item="roleId" collection="ids" open="(" separator="," close=")">
            #{roleId}
        </foreach>
        ORDER BY NAME ASC
    </select>
</mapper>
```

FILE: RoleEntityGetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRoleIdsByNameContainingFromIdListMapper {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: RoleEntityGetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetChildRolesMapper">
    <select id="getChildRoles" resultType="Shop.RoleEntity">
        SELECT R.ID AS id, R.NAME AS name, R.DESCRIPTION AS description, R.REALM_ID AS realmId,
               R.CLIENT_ROLE AS clientRole, R.CLIENT AS clientId,
               R.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE R
        INNER JOIN {{schema}}.COMPOSITE_ROLE CR ON CR.CHILD_ROLE = R.ID
        WHERE CR.COMPOSITE = #{parentRoleId}
    </select>
</mapper>
```

FILE: RoleEntityGetChildRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetChildRolesMapper {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: RoleEntityGetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetChildRolesFromParentIdsMapper">
    <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
        SELECT DISTINCT R.ID AS id, R.NAME AS name, R.DESCRIPTION AS description, R.REALM_ID AS realmId,
               R.CLIENT_ROLE AS clientRole, R.CLIENT AS clientId,
               R.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE R
        INNER JOIN {{schema}}.COMPOSITE_ROLE CR ON CR.CHILD_ROLE = R.ID
        WHERE CR.COMPOSITE IN
        <foreach item="parentRoleId" collection="parentRoleIds" open="(" separator="," close=")">
            #{parentRoleId}
        </foreach>
    </select>
</mapper>
```

FILE: RoleEntityGetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetChildRolesFromParentIdsMapper {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserEntityGetRealmUserByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByUsernameMapper">
    <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        WHERE U.USERNAME = #{username} AND U.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByUsernameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByUsernameMapper {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByEmailMapper">
    <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        WHERE U.EMAIL = #{email} AND U.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByEmailMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByEmailMapper {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByLastNameMapper">
    <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        WHERE U.LAST_NAME = #{lastName} AND U.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByLastNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByLastNameMapper {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByFirstLastNameMapper">
    <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        WHERE U.FIRST_NAME = #{first} AND U.LAST_NAME = #{last} AND U.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByFirstLastNameMapper {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByServiceAccountMapper">
    <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        WHERE U.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND U.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByServiceAccountMapper {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUsersByAttributeNameAndValueMapper">
    <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        INNER JOIN {{schema}}.USER_ATTRIBUTE UA ON UA.USER_ID = U.ID
        WHERE U.REALM_ID = #{realmId} AND UA.NAME = #{name} AND UA.VALUE = #{value}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUsersByAttributeNameAndValueMapper {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: UserEntityGetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUsersByAttributeNameAndLongValueMapper">
    <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
        SELECT U.ID AS id, U.USERNAME AS username, U.FIRST_NAME AS firstName,
               U.CREATED_TIMESTAMP AS createdTimestamp, U.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               U.LAST_NAME AS lastName, U.EMAIL AS email, U.ENABLED AS enabled,
               U.EMAIL_VERIFIED AS emailVerified, U.EMAIL_CONSTRAINT AS emailConstraint,
               U.REALM_ID AS realmId, U.FEDERATION_LINK AS federationLink,
               U.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, U.NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY U
        INNER JOIN {{schema}}.USER_ATTRIBUTE UA ON UA.USER_ID = U.ID
        WHERE U.REALM_ID = #{realmId} AND UA.NAME = #{name} AND UA.LONG_VALUE_HASH = #{longValueHash}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUsersByAttributeNameAndLongValueMapper {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserConsentEntityUserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntityUserConsentByUserAndClientMapper">
    <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
        SELECT UC.ID AS id, UC.USER_ID AS [user], UC.CLIENT_ID AS clientId,
               UC.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
               UC.EXTERNAL_CLIENT_ID AS externalClientId, UC.CREATED_DATE AS createdDate,
               UC.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM {{schema}}.USER_CONSENT UC
        WHERE UC.USER_ID = #{userId} AND UC.CLIENT_ID = #{clientId}
    </select>
</mapper>
```

FILE: UserConsentEntityUserConsentByUserAndClientMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentEntityUserConsentByUserAndClientMapper {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentEntityUserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntityUserConsentByUserAndExternalClientMapper">
    <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
        SELECT UC.ID AS id, UC.USER_ID AS [user], UC.CLIENT_ID AS clientId,
               UC.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
               UC.EXTERNAL_CLIENT_ID AS externalClientId, UC.CREATED_DATE AS createdDate,
               UC.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM {{schema}}.USER_CONSENT UC
        WHERE UC.USER_ID = #{userId}
          AND UC.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider}
          AND UC.EXTERNAL_CLIENT_ID = #{externalClientId}
    </select>
</mapper>
```

FILE: UserConsentEntityUserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentEntityUserConsentByUserAndExternalClientMapper {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentEntityUserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntityUserConsentsByUserMapper">
    <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
        SELECT UC.ID AS id, UC.USER_ID AS [user], UC.CLIENT_ID AS clientId,
               UC.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
               UC.EXTERNAL_CLIENT_ID AS externalClientId, UC.CREATED_DATE AS createdDate,
               UC.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM {{schema}}.USER_CONSENT UC
        WHERE UC.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserConsentEntityUserConsentsByUserMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentEntityUserConsentsByUserMapper {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipEntityUserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntityUserMemberOfMapper">
    <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
        SELECT UGM.USER_ID AS [user], UGM.GROUP_ID AS groupId, UGM.MEMBERSHIP_TYPE AS membershipType
        FROM {{schema}}.USER_GROUP_MEMBERSHIP UGM
        WHERE UGM.USER_ID = #{userId} AND UGM.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: UserGroupMembershipEntityUserMemberOfMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntityUserMemberOfMapper {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipEntityUserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntityUserGroupMembershipMapper">
    <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
        SELECT UGM.USER_ID AS [user], UGM.GROUP_ID AS groupId, UGM.MEMBERSHIP_TYPE AS membershipType
        FROM {{schema}}.USER_GROUP_MEMBERSHIP UGM
        WHERE UGM.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserGroupMembershipEntityUserGroupMembershipMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntityUserGroupMembershipMapper {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipEntityUserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntityUserCountInGroupsMapper">
    <select id="userCountInGroups" resultType="map">
        SELECT COUNT(UGM.USER_ID) AS [count]
        FROM {{schema}}.USER_GROUP_MEMBERSHIP UGM
        INNER JOIN {{schema}}.USER_ENTITY U ON U.ID = UGM.USER_ID
        WHERE U.REALM_ID = #{realmId}
        AND UGM.GROUP_ID IN
        <foreach item="groupId" collection="groupIds" open="(" separator="," close=")">
            #{groupId}
        </foreach>
    </select>
</mapper>
```

FILE: UserGroupMembershipEntityUserCountInGroupsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntityUserCountInGroupsMapper {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserRoleMappingEntityUserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntityUserHasRoleMapper">
    <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
        SELECT URM.USER_ID AS [user], URM.ROLE_ID AS roleId
        FROM {{schema}}.USER_ROLE_MAPPING URM
        WHERE URM.USER_ID = #{userId} AND URM.ROLE_ID = #{roleId}
    </select>
</mapper>
```

FILE: UserRoleMappingEntityUserHasRoleMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntityUserHasRoleMapper {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingEntityUserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntityUserRoleMappingsMapper">
    <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
        SELECT URM.USER_ID AS [user], URM.ROLE_ID AS roleId
        FROM {{schema}}.USER_ROLE_MAPPING URM
        WHERE URM.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingEntityUserRoleMappingsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntityUserRoleMappingsMapper {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingEntityUserRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntityUserRoleMappingIdsMapper">
    <select id="userRoleMappingIds" resultType="map">
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.USER_ROLE_MAPPING
        WHERE USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingEntityUserRoleMappingIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntityUserRoleMappingIdsMapper {
    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are placed in package Shop, as the task requires, replacing the input package org.keycloak.models.jpa.entities; the XML namespace and every resultType therefore use the Shop prefix.",
    "Each named query became its own mapper document and its own mapper interface (one <select> per document, one method per interface). Because every namespace must be unique, mapper names are <EntityName><QueryName>Mapper; the <select id> keeps the query name exactly and the parameters keep the source parameter names (@Param(\"id\"), @Param(\"realm\"), @Param(\"client\"), @Param(\"search\"), @Param(\"ids\"), @Param(\"parentIds\"), @Param(\"parentRoleIds\"), @Param(\"groupIds\"), etc.).",
    "@ManyToOne associations are not columns of the table, so they were translated into a single String field that keeps the input property name (client, clientScope, role, parentRole, childRole, user, group, userConsent) and holds the foreign-key column value (CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_ID, GROUP_ID, USER_CONSENT_ID, CLIENT_SCOPE_ID). The SQL aliases the foreign-key column to that property name; where the name is a T-SQL reserved word (user, group) the alias is bracketed, e.g. USER_ID AS [user].",
    "Collection-valued associations (@OneToMany and @ElementCollection: attributes, protocolMappers, grantedClientScopes, requiredActions, credentials, federatedIdentities, webOrigins, redirectUris, scopeMappingIds) live in other tables (CLIENT_ATTRIBUTES, PROTOCOL_MAPPER, USER_CONSENT_CLIENT_SCOPE, USER_REQUIRED_ACTION, CREDENTIAL, FEDERATED_IDENTITY, GROUP_ATTRIBUTE, WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING). They are not columns of the entity table, so they were left out of the domain classes; the input classes that own no column-mapped scalar property beyond their relations still appear as domain classes for completeness.",
    "Because mapUnderscoreToCamelCase is false, every multi-word column is aliased to the Java property name (for example NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout, CLIENT_ROLE AS clientRole, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp).",
    "Queries that return a whole entity use resultType with the full domain class name. Queries that project a single column (id lists, scope-id lists, role-id lists) or a count use resultType=\"map\" with an explicit column alias (id, roleId, clientScopeId, count) and the interface returns List<Map<String, Object>>.",
    "HQL boolean literals were translated to T-SQL bit literals: 'alwaysDisplayInConsole = true' became ALWAYS_DISPLAY_IN_CONSOLE = 1 and 'clientRole = false' became CLIENT_ROLE = 0; a boolean parameter (defaultScope) is passed straight through as #{defaultScope}.",
    "HQL paths that traverse an association were translated to T-SQL joins: 'u.attributes attr' and 'm.user.realmId' became INNER JOINs (USER_ENTITY/USER_ATTRIBUTE, USER_GROUP_MEMBERSHIP/USER_ENTITY), and 'join CompositeRoleEntity c on r.id = c.childRole.id' became INNER JOIN COMPOSITE_ROLE CR ON CR.CHILD_ROLE = R.ID with CR.COMPOSITE = #{parentRoleId} / CR.COMPOSITE IN (...).",
    "The 'exists (select u from UserEntity u where cred.user = u and u.id = :userId)' subquery became an EXISTS with a correlated subquery selecting a constant, keeping the same row set; likewise 'findUserByFederatedIdentityAndRealm' uses EXISTS over FEDERATED_IDENTITY.",
    "'select distinct r' was kept as SELECT DISTINCT over the selected role columns (equivalent to HQL entity de-duplication because ID is the primary key of the joined row).",
    "Every table is prefixed with {{schema}} ({{schema}}.CLIENT, {{schema}}.KEYCLOAK_ROLE, ...); nothing is created, altered or dropped.",
    "Non-data-access logic of the input was dropped: equals/hashCode, the Key inner classes, the constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM), the @PrePersist/@PreUpdate timestamp callbacks, the value/longValue hashing in UserAttributeEntity (JpaHashUtils is not on the class path), the Optional/NOT_AVAILABLE_PARAM handling in UserConsentClientScopeEntity.getParameter, the MembershipType enum conversion in UserGroupMembershipEntity, the emailConstraint generation in UserEntity.setEmail, and the cascading/lazy-fetch/optimistic-lock annotations. Plain getters and setters were generated for every remaining property; bit columns map to primitive boolean, CREATED_TIMESTAMP/LAST_MODIFIED_TIMESTAMP/CREATED_DATE/LAST_UPDATED_DATE to Long, SALT and LONG_VALUE_HASH to byte[], NOT_BEFORE/PRIORITY/TYPE/VERSION/NODE_REREG_TIMEOUT to int.",
    "No <resultMap>, <sql> fragment, cache or configuration element is used: every statement is a single <select> with inline SQL and an aliased column list, so each mapper document stands alone under the MyBatis DTD."
  ]
}
```