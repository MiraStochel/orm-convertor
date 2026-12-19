FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

public class ClientScopeEntity {

    private String id;
    private String name;
    private String realmId;
    private String description;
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

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

public class UserEntity {

    private String id;
    private String username;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String firstName;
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

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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

FILE: GetClientByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdQuery">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp],
           c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
           c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl], c.[MANAGEMENT_URL] AS [managementUrl],
           c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
           c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled], c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ID] = #{id} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetClientByIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientByIdQuery {

    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsQuery">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND c.[REALM_ID] = #{realm}
    ORDER BY c.[CLIENT_ID]
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsQuery {

    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: FindClientIdByClientIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdQuery">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: FindClientIdByClientIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdQuery {

    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientByClientIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdQuery">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp],
           c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
           c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl], c.[MANAGEMENT_URL] AS [managementUrl],
           c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
           c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled], c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: FindClientByClientIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdQuery {

    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientQuery">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.[SCOPE_ID] AS [clientScopeId]
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
    WHERE m.[CLIENT_ID] = #{clientId} AND m.[DEFAULT_SCOPE] = #{defaultScope}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientQuery {

    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: GetClientScopeIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsQuery">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS [id]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetClientScopeIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsQuery {

    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: GetClientScopesByProtocolQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolQuery">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT s.[ID] AS [id], s.[NAME] AS [name], s.[REALM_ID] AS [realmId], s.[DESCRIPTION] AS [description],
           s.[PROTOCOL] AS [protocol]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm} AND s.[PROTOCOL] = #{protocol}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolQuery {

    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: CredentialByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserQuery">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT cred.[ID] AS [id], cred.[TYPE] AS [type], cred.[USER_LABEL] AS [userLabel],
           cred.[CREATED_DATE] AS [createdDate], cred.[USER_ID] AS [user], cred.[SECRET_DATA] AS [secretData],
           cred.[CREDENTIAL_DATA] AS [credentialData], cred.[PRIORITY] AS [priority], cred.[SALT] AS [salt],
           cred.[VERSION] AS [version]
    FROM [{{schema}}].[CREDENTIAL] cred
    WHERE EXISTS (
        SELECT 1 FROM [{{schema}}].[USER_ENTITY] u
        WHERE cred.[USER_ID] = u.[ID] AND u.[ID] = #{userId}
    )
    ORDER BY cred.[PRIORITY]
  </select>
</mapper>
```

FILE: CredentialByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialByUserQuery {

    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserQuery">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT f.[USER_ID] AS [user], f.[REALM_ID] AS [realmId], f.[IDENTITY_PROVIDER] AS [identityProvider],
           f.[FEDERATED_USER_ID] AS [userId], f.[FEDERATED_USERNAME] AS [userName], f.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] f
    WHERE f.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserQuery {

    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderQuery">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT f.[USER_ID] AS [user], f.[REALM_ID] AS [realmId], f.[IDENTITY_PROVIDER] AS [identityProvider],
           f.[FEDERATED_USER_ID] AS [userId], f.[FEDERATED_USERNAME] AS [userName], f.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] f
    WHERE f.[USER_ID] = #{userId} AND f.[IDENTITY_PROVIDER] = #{identityProvider}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderQuery {

    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmQuery">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE EXISTS (
        SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] link
        WHERE link.[USER_ID] = u.[ID]
          AND link.[REALM_ID] = #{realmId}
          AND link.[IDENTITY_PROVIDER] = #{identityProvider}
          AND link.[FEDERATED_USER_ID] = #{userId}
    )
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmQuery {

    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GetGroupAttributesByNameAndValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueQuery">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT attr.[ID] AS [id], attr.[GROUP_ID] AS [group], attr.[NAME] AS [name], attr.[VALUE] AS [value]
    FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
    WHERE attr.[NAME] = #{name} AND attr.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueQuery {

    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupIdsByParentQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentQuery">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] u
    WHERE u.[REALM_ID] = #{realm} AND u.[TYPE] = 0 AND u.[PARENT_GROUP] = #{parent}
    ORDER BY u.[NAME] ASC
  </select>
</mapper>
```

FILE: GetGroupIdsByParentQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentQuery {

    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GetChildGroupIdsByParentIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsQuery">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm} AND g.[TYPE] = 0
    <choose>
      <when test="parentIds == null or parentIds.size() == 0">AND 1 = 0</when>
      <otherwise>
        AND g.[PARENT_GROUP] IN
        <foreach collection="parentIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsQuery {

    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupHasRoleQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleQuery">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```

FILE: GroupHasRoleQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleQuery {

    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsQuery">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsQuery {

    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsQuery">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsQuery {

    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: GetClientRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesQuery">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetClientRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRolesQuery {

    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRoleIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsQuery">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsQuery {

    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: GetClientRoleByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameQuery">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameQuery {

    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameQuery">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameQuery {

    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: SearchForClientRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesQuery">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client}
      AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: SearchForClientRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesQuery {

    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: GetRealmRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesQuery">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetRealmRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesQuery {

    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsQuery">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsQuery {

    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: GetRealmRoleByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameQuery">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameQuery {

    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameQuery">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameQuery {

    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: SearchForRealmRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesQuery">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
      AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: SearchForRealmRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesQuery {

    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: GetRoleIdsFromIdListQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListQuery">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm}
    <choose>
      <when test="ids == null or ids.size() == 0">AND 1 = 0</when>
      <otherwise>
        AND r.[ID] IN
        <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
      </otherwise>
    </choose>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListQuery {

    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListQuery">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm}
      AND LOWER(r.[NAME]) LIKE LOWER(CONCAT('%', #{search}, '%'))
    <choose>
      <when test="ids == null or ids.size() == 0">AND 1 = 0</when>
      <otherwise>
        AND r.[ID] IN
        <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
      </otherwise>
    </choose>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListQuery {

    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: GetChildRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesQuery">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId}
  </select>
</mapper>
```

FILE: GetChildRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesQuery {

    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesFromParentIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsQuery">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    <choose>
      <when test="parentRoleIds == null or parentRoleIds.size() == 0">WHERE 1 = 0</when>
      <otherwise>
        WHERE c.[COMPOSITE] IN
        <foreach collection="parentRoleIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsQuery {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserConsentByUserAndClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientQuery">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS [id], c.[USER_ID] AS [user], c.[CLIENT_ID] AS [clientId],
           c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId} AND c.[CLIENT_ID] = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientQuery {

    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndExternalClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientQuery">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS [id], c.[USER_ID] AS [user], c.[CLIENT_ID] AS [clientId],
           c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId}
      AND c.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider}
      AND c.[EXTERNAL_CLIENT_ID] = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientQuery {

    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentsByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserQuery">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS [id], c.[USER_ID] AS [user], c.[CLIENT_ID] AS [clientId],
           c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: UserConsentsByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserQuery {

    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: GetRealmUserByUsernameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameQuery">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[USERNAME] = #{username} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameQuery {

    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailQuery">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[EMAIL] = #{email} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailQuery {

    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameQuery">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[LAST_NAME] = #{lastName} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameQuery {

    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameQuery">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[FIRST_NAME] = #{first} AND u.[LAST_NAME] = #{last} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameQuery {

    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountQuery">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountQuery {

    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueQuery">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId} AND attr.[NAME] = #{name} AND attr.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueQuery {

    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueQuery">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[FIRST_NAME] AS [firstName],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId} AND attr.[NAME] = #{name} AND attr.[LONG_VALUE_HASH] = #{longValueHash}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueQuery {

    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserMemberOfQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfQuery">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId} AND m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: UserMemberOfQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserMemberOfQuery {

    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipQuery">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: UserGroupMembershipQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipQuery {

    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserCountInGroupsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsQuery">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.[USER_ID]) AS [userCount]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId}
    <choose>
      <when test="groupIds == null or groupIds.size() == 0">AND 1 = 0</when>
      <otherwise>
        AND m.[GROUP_ID] IN
        <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: UserCountInGroupsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsQuery {

    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserHasRoleQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleQuery">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```

FILE: UserHasRoleQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserHasRoleQuery {

    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsQuery">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsQuery {

    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsQuery">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIdsQuery {

    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input's namespace org.keycloak.models.jpa.entities is used for all classes, mapper namespaces and interfaces, since the input has one; the Shop example was read as a form, not as the package name.",
    "Entities: one plain public class per input entity file (22 files), named as the input class; only column-backed fields are kept, with the Java property names of the input.",
    "Many-to-one associations (client, clientScope, role, group, user, userConsent, parentRole, childRole) are kept as a String property of the same name that holds the join column value, because resultType cannot nest the referenced entity; FederatedIdentityEntity.user holds USER_ID and its userId keeps FEDERATED_USER_ID.",
    "Collection properties (attributes, protocolMappers, webOrigins, redirectUris, scopeMappingIds, requiredActions, credentials, federatedIdentities, grantedClientScopes, element collections) are not translated: they are not columns of the entity's table.",
    "The nested Key classes of the IdClass entities, equals/hashCode, default initialisers, validation logic in setters, the MembershipType enum (membershipType is a String), and the keycloak helper calls are not translated; they carry no table data.",
    "No annotations are used anywhere: all column mapping is done by aliasing each selected column to its property name, so MyBatis auto-mapping with resultType matches without mapUnderscoreToCamelCase or a resultMap.",
    "Each named query is one mapper document with one select whose id is the query name; each mapper interface is named <QueryNameCapitalised>Query so that the names are unique, and its method keeps the query name.",
    "Entity-returning queries use resultType of the domain class; projection queries (select of one or more single columns, and the count) use resultType map, and the count is aliased userCount.",
    "Identifiers are bracketed and every table is written as [{{schema}}].[TABLE], including in EXISTS and JOIN subqueries.",
    "Boolean JPQL literals and boolean columns are compared to bit values 0 and 1; boolean parameters are passed as boolean.",
    "Implicit path joins are written as explicit joins: m.user.realmId becomes INNER JOIN USER_ENTITY; join u.attributes becomes INNER JOIN USER_ATTRIBUTE on USER_ID, without DISTINCT, as the JPQL has none; duplicates therefore follow the SQL join.",
    "Paths to foreign-key columns (c.childRole.id, c.parentRole.id, cred.user = u, link.user = u) are compared on the join column directly.",
    "The rewritten queries of the input are translated in their rewritten form, as the input gives them.",
    "IN lists are written with foreach; an empty or null list yields a false condition (1 = 0), as Hibernate renders an empty in-list.",
    "Whether the boolean-to-bit mapping of null values matters: NULL in int columns (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT) is left unset by MyBatis for a primitive property, so the Java value stays 0.",
    "Ordering clauses of the input are kept; ties are ordered as SQL Server chooses, as with the input.",
    "T-SQL features used: CONCAT and LOWER for the name search, EXISTS subqueries, INNER JOIN, DISTINCT and ORDER BY; no TOP or paging.",
    "The mapper DTD public identifier of MyBatis 3 is used in every mapper document; no mybatis-config.xml is supplied, as the rules require.",
    "Queries that only write were already left out in the input and are not translated; no query of the input was added or dropped.",
    "Columns not mapped by any input entity (for example KEYCLOAK_ROLE.REALM) are not read."
  ]
}
```