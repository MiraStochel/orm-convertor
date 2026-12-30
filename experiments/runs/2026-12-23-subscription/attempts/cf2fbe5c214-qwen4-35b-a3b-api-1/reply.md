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

import java.util.Collection;
import java.util.Set;

public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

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

    private Set<String> webOrigins;

    private Set<String> redirectUris;

    private Collection<ClientAttributeEntity> attributes;

    private Collection<ProtocolMapperEntity> protocolMappers;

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

    private Set<String> scopeMappingIds;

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

    public Set<String> getWebOrigins() {
        return webOrigins;
    }

    public void setWebOrigins(Set<String> webOrigins) {
        this.webOrigins = webOrigins;
    }

    public Set<String> getRedirectUris() {
        return redirectUris;
    }

    public void setRedirectUris(Set<String> redirectUris) {
        this.redirectUris = redirectUris;
    }

    public Collection<ClientAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<ClientAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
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

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMapping(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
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

import java.util.Collection;
import java.util.Set;

public class ClientScopeEntity {

    private String id;

    private String name;

    private String description;

    private Collection<ProtocolMapperEntity> protocolMappers;

    private String realmId;

    private String protocol;

    private Collection<ClientScopeAttributeEntity> attributes;

    private Set<String> scopeMappingIds;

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

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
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

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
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

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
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

    public String getGroup() {
        return group;
    }

    public void setGroup(String group) {
        this.group = group;
    }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

public class GroupEntity {

    public static String TOP_PARENT_ID = " ";

    private String id;

    private String name;

    private String description;

    private String parentId;

    private String realm;

    private int type;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private String organizationId;

    private Collection<GroupAttributeEntity> attributes;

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

    public String getRealm() {
        return realm;
    }

    public void setRealm(String realm) {
        this.realm = realm;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String organizationId) {
        this.organizationId = organizationId;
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

    public Collection<GroupAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<GroupAttributeEntity> attributes) {
        this.attributes = attributes;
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

    public String getRole() {
        return role;
    }

    public void setRole(String role) {
        this.role = role;
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

public class RoleEntity {

    private String id;

    private String name;

    private String description;

    private String realmId;

    private boolean clientRole;

    private String clientId;

    private String clientRealmConstraint;

    private List<RoleAttributeEntity> attributes;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public List<RoleAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> attributes) {
        this.attributes = attributes;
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

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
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

    public static String NOT_AVAILABLE_PARAM = "#N A#";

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

import java.util.Collection;

public class UserConsentEntity {

    private String id;

    private String user;

    private String clientId;

    private String clientStorageProvider;

    private String externalClientId;

    private Collection<UserConsentClientScopeEntity> grantedClientScopes;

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

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        return grantedClientScopes;
    }

    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) {
        this.grantedClientScopes = grantedClientScopes;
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
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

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

    private Collection<UserAttributeEntity> attributes;

    private Collection<UserRequiredActionEntity> requiredActions;

    private Collection<CredentialEntity> credentials;

    private Collection<FederatedIdentityEntity> federatedIdentities;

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

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String emailConstraint) {
        this.emailConstraint = emailConstraint;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean emailVerified) {
        this.emailVerified = emailVerified;
    }

    public Collection<UserAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<UserAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        return requiredActions;
    }

    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) {
        this.requiredActions = requiredActions;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public Collection<CredentialEntity> getCredentials() {
        return credentials;
    }

    public void setCredentials(Collection<CredentialEntity> credentials) {
        this.credentials = credentials;
    }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        return federatedIdentities;
    }

    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) {
        this.federatedIdentities = federatedIdentities;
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

    public String getAction() {
        return action;
    }

    public void setAction(String action) {
        this.action = action;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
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

FILE: GetClientByIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientByIdMapper {

    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetClientByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdMapper">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT client.ID, client.NAME, client.DESCRIPTION, client.CLIENT_ID AS clientId, client.ENABLED,
           client.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, client.SECRET,
           client.REGISTRATION_TOKEN AS registrationToken,
           client.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, client.NOT_BEFORE AS notBefore,
           client.PUBLIC_CLIENT AS publicClient, client.PROTOCOL,
           client.FRONTCHANNEL_LOGOUT AS frontchannelLogout, client.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
           client.REALM_ID AS realmId, client.CREATED_TIMESTAMP AS createdTimestamp,
           client.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           client.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, client.ROOT_URL AS rootUrl,
           client.BASE_URL AS baseUrl, client.MANAGEMENT_URL AS managementUrl,
           client.BEARER_ONLY AS bearerOnly, client.CONSENT_REQUIRED AS consentRequired,
           client.STANDARD_FLOW_ENABLED AS standardFlowEnabled,
           client.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
           client.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
           client.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
           client.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM {{schema}}.CLIENT AS client
    WHERE client.ID = #{id} AND client.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsMapper {

    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT client.ID AS id
    FROM {{schema}}.CLIENT AS client
    WHERE client.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND client.REALM_ID = #{realm}
    ORDER BY client.CLIENT_ID
  </select>
</mapper>
```

FILE: FindClientIdByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdMapper {

    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientIdByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    SELECT client.ID AS id
    FROM {{schema}}.CLIENT AS client
    WHERE client.CLIENT_ID = #{clientId} AND client.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: FindClientByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdMapper {

    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT client.ID, client.NAME, client.DESCRIPTION, client.CLIENT_ID AS clientId, client.ENABLED,
           client.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, client.SECRET,
           client.REGISTRATION_TOKEN AS registrationToken,
           client.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, client.NOT_BEFORE AS notBefore,
           client.PUBLIC_CLIENT AS publicClient, client.PROTOCOL,
           client.FRONTCHANNEL_LOGOUT AS frontchannelLogout, client.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
           client.REALM_ID AS realmId, client.CREATED_TIMESTAMP AS createdTimestamp,
           client.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           client.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, client.ROOT_URL AS rootUrl,
           client.BASE_URL AS baseUrl, client.MANAGEMENT_URL AS managementUrl,
           client.BEARER_ONLY AS bearerOnly, client.CONSENT_REQUIRED AS consentRequired,
           client.STANDARD_FLOW_ENABLED AS standardFlowEnabled,
           client.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
           client.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
           client.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
           client.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM {{schema}}.CLIENT AS client
    WHERE client.CLIENT_ID = #{clientId} AND client.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {

    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.SCOPE_ID AS clientScopeId
    FROM {{schema}}.CLIENT_SCOPE_CLIENT AS m
    WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
  </select>
</mapper>
```

FILE: GetClientScopeIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsMapper {

    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT scope.ID AS id
    FROM {{schema}}.CLIENT_SCOPE AS scope
    WHERE scope.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolMapper {

    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: GetClientScopesByProtocolMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT S.ID, S.NAME, S.DESCRIPTION, S.REALM_ID AS realmId, S.PROTOCOL
    FROM {{schema}}.CLIENT_SCOPE AS S
    WHERE S.REALM_ID = #{realm} AND S.PROTOCOL = #{protocol}
  </select>
</mapper>
```

FILE: CredentialByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CredentialByUserMapper {

    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserMapper">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT cred.ID, cred.TYPE, cred.USER_LABEL AS userLabel, cred.CREATED_DATE AS createdDate,
           cred.USER_ID AS [user], cred.SECRET_DATA AS secretData, cred.CREDENTIAL_DATA AS credentialData,
           cred.PRIORITY AS priority, cred.SALT, cred.VERSION
    FROM {{schema}}.CREDENTIAL AS cred
    WHERE EXISTS (SELECT u.ID FROM {{schema}}.USER_ENTITY AS u WHERE u.ID = cred.USER_ID AND u.ID = #{userId})
    ORDER BY cred.PRIORITY
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT link.USER_ID AS [user], link.REALM_ID AS realmId, link.IDENTITY_PROVIDER AS identityProvider,
           link.FEDERATED_USER_ID AS userId, link.FEDERATED_USERNAME AS userName, link.TOKEN
    FROM {{schema}}.FEDERATED_IDENTITY AS link
    WHERE link.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindFederatedIdentityByUserAndProviderMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT link.USER_ID AS [user], link.REALM_ID AS realmId, link.IDENTITY_PROVIDER AS identityProvider,
           link.FEDERATED_USER_ID AS userId, link.FEDERATED_USERNAME AS userName, link.TOKEN
    FROM {{schema}}.FEDERATED_IDENTITY AS link
    WHERE link.USER_ID = #{userId} AND link.IDENTITY_PROVIDER = #{identityProvider}
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmMapper {

    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    WHERE EXISTS (SELECT link.IDENTITY_PROVIDER FROM {{schema}}.FEDERATED_IDENTITY AS link
                  WHERE link.USER_ID = u.ID AND link.REALM_ID = #{realmId}
                    AND link.IDENTITY_PROVIDER = #{identityProvider} AND link.FEDERATED_USER_ID = #{userId})
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueMapper {

    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT attr.ID, attr.NAME, attr.VALUE, attr.GROUP_ID AS [group]
    FROM {{schema}}.GROUP_ATTRIBUTE AS attr
    WHERE attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetGroupIdsByParentMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentMapper {

    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.ID AS id
    FROM {{schema}}.KEYCLOAK_GROUP AS u
    WHERE u.REALM_ID = #{realm} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent}
    ORDER BY u.NAME ASC
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {

    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") Collection<String> parentIds);
}
```

FILE: GetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.ID AS id
    FROM {{schema}}.KEYCLOAK_GROUP AS g
    WHERE g.REALM_ID = #{realm} AND g.TYPE = 0 AND g.PARENT_GROUP IN
    <foreach item="item" collection="parentIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: GroupHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleMapper {

    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.GROUP_ID AS [group], m.ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING AS m
    WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: GroupRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsMapper {

    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.GROUP_ID AS [group], m.ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING AS m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsMapper {

    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING AS m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GetClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRolesMapper {

    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesMapper">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT role.ID, role.NAME, role.DESCRIPTION, role.REALM_ID AS realmId, role.CLIENT_ROLE AS clientRole,
           role.CLIENT AS clientId, role.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT = #{client}
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetClientRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsMapper {

    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: GetClientRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT role.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameMapper {

    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT role.ID, role.NAME, role.DESCRIPTION, role.REALM_ID AS realmId, role.CLIENT_ROLE AS clientRole,
           role.CLIENT AS clientId, role.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.NAME = #{name} AND role.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameMapper {

    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT role.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.NAME = #{name} AND role.CLIENT = #{client}
  </select>
</mapper>
```

FILE: SearchForClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesMapper {

    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: SearchForClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT role.ID, role.NAME, role.DESCRIPTION, role.REALM_ID AS realmId, role.CLIENT_ROLE AS clientRole,
           role.CLIENT AS clientId, role.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT = #{client}
      AND (LOWER(role.NAME) LIKE #{search} OR LOWER(role.DESCRIPTION) LIKE #{search})
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesMapper {

    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT role.ID, role.NAME, role.DESCRIPTION, role.REALM_ID AS realmId, role.CLIENT_ROLE AS clientRole,
           role.CLIENT AS clientId, role.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetRealmRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsMapper {

    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    SELECT role.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameMapper {

    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT role.ID, role.NAME, role.DESCRIPTION, role.REALM_ID AS realmId, role.CLIENT_ROLE AS clientRole,
           role.CLIENT AS clientId, role.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.NAME = #{name} AND role.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameMapper {

    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT role.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.NAME = #{name} AND role.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: SearchForRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesMapper {

    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: SearchForRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT role.ID, role.NAME, role.DESCRIPTION, role.REALM_ID AS realmId, role.CLIENT_ROLE AS clientRole,
           role.CLIENT AS clientId, role.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
      AND (LOWER(role.NAME) LIKE #{search} OR LOWER(role.DESCRIPTION) LIKE #{search})
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {

    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") Collection<String> ids);
}
```

FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT role.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.REALM_ID = #{realm} AND role.ID IN
    <foreach item="item" collection="ids" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY role.NAME ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {

    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") Collection<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT role.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.REALM_ID = #{realm}
      AND LOWER(role.NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
      AND role.ID IN
    <foreach item="item" collection="ids" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY role.NAME ASC
  </select>
</mapper>
```

FILE: GetChildRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesMapper {

    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesMapper">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS r
    INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE = #{parentRoleId}
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") Collection<String> parentRoleIds);
}
```

FILE: GetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE AS r
    INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE IN
    <foreach item="item" collection="parentRoleIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientMapper {

    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT consent.ID, consent.USER_ID AS [user], consent.CLIENT_ID AS clientId,
           consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
           consent.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT AS consent
    WHERE consent.USER_ID = #{userId} AND consent.CLIENT_ID = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientMapper {

    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT consent.ID, consent.USER_ID AS [user], consent.CLIENT_ID AS clientId,
           consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
           consent.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT AS consent
    WHERE consent.USER_ID = #{userId}
      AND consent.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider}
      AND consent.EXTERNAL_CLIENT_ID = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentsByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserMapper {

    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: UserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT consent.ID, consent.USER_ID AS [user], consent.CLIENT_ID AS clientId,
           consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
           consent.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT AS consent
    WHERE consent.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameMapper {

    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailMapper {

    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameMapper {

    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameMapper {

    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountMapper {

    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    INNER JOIN {{schema}}.USER_ATTRIBUTE AS attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED,
           u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
           u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY AS u
    INNER JOIN {{schema}}.USER_ATTRIBUTE AS attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
  </select>
</mapper>
```

FILE: UserMemberOfMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserMemberOfMapper {

    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfMapper">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.USER_ID AS [user], m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
    FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
    WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: UserGroupMembershipMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipMapper {

    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.USER_ID AS [user], m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
    FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {

    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") Collection<String> groupIds);
}
```

FILE: UserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.USER_ID) AS userCount
    FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
    INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
    WHERE u.REALM_ID = #{realmId} AND m.GROUP_ID IN
    <foreach item="item" collection="groupIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: UserHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserHasRoleMapper {

    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleMapper">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.USER_ID AS [user], m.ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING AS m
    WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: UserRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsMapper {

    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.USER_ID AS [user], m.ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING AS m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIdsMapper {

    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING AS m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Anthropic Claude (the exact model name/version string is not disclosed to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input has a package (org.keycloak.models.jpa.entities), so every translated class, mapper interface and mapper namespace uses it, as the rule 'the namespace of the input where it has one' asks.",
    "The input holds no separate query class; the queries are the @NamedQueries spread over the entities. Each named query became one mapper interface and one mapper document, named after the query (method getClientById -> GetClientByIdMapper.java / .xml), the method keeping the named-query name and its parameters keeping the HQL parameter names (:id -> id, :realm -> realm, :first -> first, :clientInternalId -> clientInternalId, and so on). All 47 named-query names are distinct, so no name had to be changed.",
    "Because resultType-only mapping is required (no <resultMap> is allowed), the @ManyToOne association fields could not stay entity-typed: they were flattened to their foreign-key column, keeping the input's property name (ClientAttributeEntity.client -> CLIENT_ID, CredentialEntity.user -> USER_ID, CompositeRoleEntity.parentRole -> COMPOSITE, childRole -> CHILD_ROLE, GroupRoleMappingEntity.group -> GROUP_ID, and so on). The selects that return those entities alias the FK column to that property name, bracketed where the label is a T-SQL reserved word ([user], [group]).",
    "The @OneToMany collections (attributes, protocolMappers, requiredActions, credentials, federatedIdentities, grantedClientScopes) and the @ElementCollection sets (webOrigins, redirectUris, scopeMappingIds) were kept as plain fields with getter and setter, exactly as the input declares them, but no query in this translation populates them; they live in other tables and were not part of any named query.",
    "Every column that does not already match its property name case-insensitively is aliased in the SQL (CLIENT_ID AS clientId, REALM_ID AS realmId, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout, ...), because mapUnderscoreToCamelCase is false and no result maps may be used.",
    "Setters were written for every field, including those the input only read (ClientEntity.createdTimestamp, lastModifiedTimestamp), since MyBatis needs a setter to map a column.",
    "Behaviour that depends on classes outside the input, or that is JPA lifecycle behaviour, was dropped in favour of plain getters and setters: KeycloakModelUtils.generateId() initialisers, JpaHashUtils hashing in UserAttributeEntity.setValue, the value/longValue fallback in UserAttributeEntity.getValue, Optional in UserConsentClientScopeEntity.getParameter, the MembershipType conversion in UserGroupMembershipEntity, the side effects in RoleEntity.setRealmId/setClientId, the two-argument setEmail, @PrePersist/@PreUpdate, equals/hashCode, the nested Key classes and the extra constructors. The public constants ID_MAX_LENGTH, TOP_PARENT_ID and NOT_AVAILABLE_PARAM were kept.",
    "Queries whose HQL selects a scalar (an id or a count) are projections, so they use resultType=\"map\" with the selected column aliased after the property it came from (id, clientScopeId, roleId). The count in userCountInGroups has no name in the source; it is aliased userCount.",
    "HQL 'in :param' became a <foreach> over the parameter, one element per #{item}; the mapper method takes java.util.Collection<String> for those parameters (parentIds, ids, parentRoleIds, groupIds).",
    "Boolean literals on bit columns were rendered as T-SQL 1 and 0 (= true -> = 1, clientRole = false -> CLIENT_ROLE = 0); the :defaultScope parameter is bound as a boolean.",
    "Path expressions through an association became explicit INNER JOINs on the foreign key: cred.user = u and consent.user.id = :userId resolve against USER_ENTITY.ID, m.user.realmId joins USER_GROUP_MEMBERSHIP to USER_ENTITY, and 'join u.attributes attr' joins USER_ATTRIBUTE on attr.USER_ID = u.ID. The EXISTS sub-queries keep the same predicates as the HQL, so the outer rows returned are unchanged; getRealmUsersByAttributeNameAndValue keeps the plain inner join, so it can still return one row per matching attribute, as the source query does."
  ]
}
```