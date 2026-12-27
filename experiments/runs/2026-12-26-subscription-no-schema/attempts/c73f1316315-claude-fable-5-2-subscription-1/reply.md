FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientAttributeEntity {

    private ClientEntity client;
    private String name;
    private String value;

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity client) {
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
import java.util.LinkedList;
import java.util.Set;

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
    private Set<String> webOrigins;
    private Set<String> redirectUris;
    private Collection<ClientAttributeEntity> attributes = new LinkedList<>();
    private Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();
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

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity {

    private ClientScopeEntity clientScope;
    private String name;
    private String value;

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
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
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

public class ClientScopeEntity {

    private String id;
    private String name;
    private String description;
    private Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();
    private String realmId;
    private String protocol;
    private Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();
    private Set<String> scopeMappingIds = new HashSet<>();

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

    private ClientScopeEntity clientScope;
    private RoleEntity role;

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CompositeRoleEntity {

    private RoleEntity parentRole;
    private RoleEntity childRole;

    public RoleEntity getParentRole() {
        return parentRole;
    }

    public void setParentRole(RoleEntity parentRole) {
        this.parentRole = parentRole;
    }

    public RoleEntity getChildRole() {
        return childRole;
    }

    public void setChildRole(RoleEntity childRole) {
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
    private UserEntity user;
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

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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

    private UserEntity user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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
    private GroupEntity group;
    private String name;
    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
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

import java.util.Collection;
import java.util.LinkedList;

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
    private Collection<GroupAttributeEntity> attributes = new LinkedList<>();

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

    private GroupEntity group;
    private String roleId;

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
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
    private ClientEntity client;
    private ClientScopeEntity clientScope;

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

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity client) {
        this.client = client;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class RoleAttributeEntity {

    private String id;
    private RoleEntity role;
    private String name;
    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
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

import java.util.LinkedList;
import java.util.List;

public class RoleEntity {

    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;
    private List<RoleAttributeEntity> attributes = new LinkedList<>();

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

    public List<RoleAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> attributes) {
        this.attributes = attributes;
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserAttributeEntity {

    private String id;
    private UserEntity user;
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

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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

    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(UserConsentEntity userConsent) {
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
import java.util.LinkedList;

public class UserConsentEntity {

    private String id;
    private UserEntity user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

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
    private Collection<UserAttributeEntity> attributes = new LinkedList<>();
    private Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();
    private Collection<CredentialEntity> credentials = new LinkedList<>();
    private Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();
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

    private UserEntity user;
    private String groupId;
    private String membershipType;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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

    private UserEntity user;
    private String action;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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

    private UserEntity user;
    private String roleId;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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

FILE: GetClientByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdMapper">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    select c.ID AS [id], c.NAME AS [name], c.DESCRIPTION AS [description], c.CLIENT_ID AS [clientId],
           c.ENABLED AS [enabled], c.ALWAYS_DISPLAY_IN_CONSOLE AS [alwaysDisplayInConsole], c.SECRET AS [secret],
           c.REGISTRATION_TOKEN AS [registrationToken], c.CLIENT_AUTHENTICATOR_TYPE AS [clientAuthenticatorType],
           c.NOT_BEFORE AS [notBefore], c.PUBLIC_CLIENT AS [publicClient], c.PROTOCOL AS [protocol],
           c.FRONTCHANNEL_LOGOUT AS [frontchannelLogout], c.FULL_SCOPE_ALLOWED AS [fullScopeAllowed],
           c.REALM_ID AS [realmId], c.CREATED_TIMESTAMP AS [createdTimestamp],
           c.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], c.SURROGATE_AUTH_REQUIRED AS [surrogateAuthRequired],
           c.ROOT_URL AS [rootUrl], c.BASE_URL AS [baseUrl], c.MANAGEMENT_URL AS [managementUrl],
           c.BEARER_ONLY AS [bearerOnly], c.CONSENT_REQUIRED AS [consentRequired],
           c.STANDARD_FLOW_ENABLED AS [standardFlowEnabled], c.IMPLICIT_FLOW_ENABLED AS [implicitFlowEnabled],
           c.DIRECT_ACCESS_GRANTS_ENABLED AS [directAccessGrantsEnabled],
           c.SERVICE_ACCOUNTS_ENABLED AS [serviceAccountsEnabled], c.NODE_REREG_TIMEOUT AS [nodeReRegistrationTimeout]
    from {{schema}}.CLIENT c
    where c.ID = #{id,jdbcType=VARCHAR}
      and c.REALM_ID = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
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

FILE: GetAlwaysDisplayInConsoleClientsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    select c.ID AS [id]
    from {{schema}}.CLIENT c
    where c.ALWAYS_DISPLAY_IN_CONSOLE = 1
      and c.REALM_ID = #{realm,jdbcType=VARCHAR}
    order by c.CLIENT_ID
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

FILE: FindClientIdByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    select c.ID AS [id]
    from {{schema}}.CLIENT c
    where c.CLIENT_ID = #{clientId,jdbcType=VARCHAR}
      and c.REALM_ID = #{realm,jdbcType=VARCHAR}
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

FILE: FindClientByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    select c.ID AS [id], c.NAME AS [name], c.DESCRIPTION AS [description], c.CLIENT_ID AS [clientId],
           c.ENABLED AS [enabled], c.ALWAYS_DISPLAY_IN_CONSOLE AS [alwaysDisplayInConsole], c.SECRET AS [secret],
           c.REGISTRATION_TOKEN AS [registrationToken], c.CLIENT_AUTHENTICATOR_TYPE AS [clientAuthenticatorType],
           c.NOT_BEFORE AS [notBefore], c.PUBLIC_CLIENT AS [publicClient], c.PROTOCOL AS [protocol],
           c.FRONTCHANNEL_LOGOUT AS [frontchannelLogout], c.FULL_SCOPE_ALLOWED AS [fullScopeAllowed],
           c.REALM_ID AS [realmId], c.CREATED_TIMESTAMP AS [createdTimestamp],
           c.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], c.SURROGATE_AUTH_REQUIRED AS [surrogateAuthRequired],
           c.ROOT_URL AS [rootUrl], c.BASE_URL AS [baseUrl], c.MANAGEMENT_URL AS [managementUrl],
           c.BEARER_ONLY AS [bearerOnly], c.CONSENT_REQUIRED AS [consentRequired],
           c.STANDARD_FLOW_ENABLED AS [standardFlowEnabled], c.IMPLICIT_FLOW_ENABLED AS [implicitFlowEnabled],
           c.DIRECT_ACCESS_GRANTS_ENABLED AS [directAccessGrantsEnabled],
           c.SERVICE_ACCOUNTS_ENABLED AS [serviceAccountsEnabled], c.NODE_REREG_TIMEOUT AS [nodeReRegistrationTimeout]
    from {{schema}}.CLIENT c
    where c.CLIENT_ID = #{clientId,jdbcType=VARCHAR}
      and c.REALM_ID = #{realm,jdbcType=VARCHAR}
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

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    select m.SCOPE_ID AS [clientScopeId]
    from {{schema}}.CLIENT_SCOPE_CLIENT m
    where m.CLIENT_ID = #{clientId,jdbcType=VARCHAR}
      and m.DEFAULT_SCOPE = #{defaultScope,jdbcType=BIT}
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

FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    select s.ID AS [id]
    from {{schema}}.CLIENT_SCOPE s
    where s.REALM_ID = #{realm,jdbcType=VARCHAR}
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

FILE: GetClientScopesByProtocolMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    select s.ID AS [id], s.NAME AS [name], s.DESCRIPTION AS [description], s.REALM_ID AS [realmId],
           s.PROTOCOL AS [protocol]
    from {{schema}}.CLIENT_SCOPE s
    where s.REALM_ID = #{realm,jdbcType=VARCHAR}
      and s.PROTOCOL = #{protocol,jdbcType=VARCHAR}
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

FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserMapper">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    select c.ID AS [id], c.TYPE AS [type], c.USER_LABEL AS [userLabel], c.CREATED_DATE AS [createdDate],
           c.USER_ID AS [user.id], c.SECRET_DATA AS [secretData], c.CREDENTIAL_DATA AS [credentialData],
           c.PRIORITY AS [priority], c.SALT AS [salt], c.VERSION AS [version]
    from {{schema}}.CREDENTIAL c
    where exists (
            select 1
            from {{schema}}.USER_ENTITY u
            where c.USER_ID = u.ID
              and u.ID = #{userId,jdbcType=VARCHAR})
    order by c.PRIORITY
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

FILE: FindFederatedIdentityByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    select l.USER_ID AS [user.id], l.REALM_ID AS [realmId], l.IDENTITY_PROVIDER AS [identityProvider],
           l.FEDERATED_USER_ID AS [userId], l.FEDERATED_USERNAME AS [userName], l.TOKEN AS [token]
    from {{schema}}.FEDERATED_IDENTITY l
    where l.USER_ID = #{userId,jdbcType=VARCHAR}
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

FILE: FindFederatedIdentityByUserAndProviderMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    select l.USER_ID AS [user.id], l.REALM_ID AS [realmId], l.IDENTITY_PROVIDER AS [identityProvider],
           l.FEDERATED_USER_ID AS [userId], l.FEDERATED_USERNAME AS [userName], l.TOKEN AS [token]
    from {{schema}}.FEDERATED_IDENTITY l
    where l.USER_ID = #{userId,jdbcType=VARCHAR}
      and l.IDENTITY_PROVIDER = #{identityProvider,jdbcType=VARCHAR}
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

FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where exists (
            select 1
            from {{schema}}.FEDERATED_IDENTITY l
            where l.USER_ID = u.ID
              and l.REALM_ID = #{realmId,jdbcType=VARCHAR}
              and l.IDENTITY_PROVIDER = #{identityProvider,jdbcType=VARCHAR}
              and l.FEDERATED_USER_ID = #{userId,jdbcType=VARCHAR})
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

FILE: GetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    select a.ID AS [id], a.GROUP_ID AS [group.id], a.NAME AS [name], a.VALUE AS [value]
    from {{schema}}.GROUP_ATTRIBUTE a
    where a.NAME = #{name,jdbcType=VARCHAR}
      and a.VALUE = #{value,jdbcType=VARCHAR}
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

FILE: GetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    select g.ID AS [id]
    from {{schema}}.KEYCLOAK_GROUP g
    where g.REALM_ID = #{realm,jdbcType=VARCHAR}
      and g.TYPE = 0
      and g.PARENT_GROUP = #{parent,jdbcType=VARCHAR}
    order by g.NAME asc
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

FILE: GetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    select g.ID AS [id]
    from {{schema}}.KEYCLOAK_GROUP g
    where g.REALM_ID = #{realm,jdbcType=VARCHAR}
      and g.TYPE = 0
      and g.PARENT_GROUP in (NULL<foreach collection="parentIds" item="item">, #{item,jdbcType=VARCHAR}</foreach>)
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

FILE: GroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    select m.GROUP_ID AS [group.id], m.ROLE_ID AS [roleId]
    from {{schema}}.GROUP_ROLE_MAPPING m
    where m.GROUP_ID = #{groupId,jdbcType=VARCHAR}
      and m.ROLE_ID = #{roleId,jdbcType=VARCHAR}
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

FILE: GroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    select m.GROUP_ID AS [group.id], m.ROLE_ID AS [roleId]
    from {{schema}}.GROUP_ROLE_MAPPING m
    where m.GROUP_ID = #{groupId,jdbcType=VARCHAR}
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

FILE: GroupRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    select m.ROLE_ID AS [roleId]
    from {{schema}}.GROUP_ROLE_MAPPING m
    where m.GROUP_ID = #{groupId,jdbcType=VARCHAR}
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

FILE: GetClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesMapper">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT = #{client,jdbcType=VARCHAR}
    order by r.NAME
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

FILE: GetClientRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    select r.ID AS [id]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT = #{client,jdbcType=VARCHAR}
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

FILE: GetClientRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.NAME = #{name,jdbcType=VARCHAR}
      and r.CLIENT = #{client,jdbcType=VARCHAR}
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

FILE: GetClientRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    select r.ID AS [id]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.NAME = #{name,jdbcType=VARCHAR}
      and r.CLIENT = #{client,jdbcType=VARCHAR}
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

FILE: SearchForClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT = #{client,jdbcType=VARCHAR}
      and (lower(r.NAME) like #{search,jdbcType=VARCHAR}
           or lower(r.DESCRIPTION) like #{search,jdbcType=VARCHAR})
    order by r.NAME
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

FILE: GetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT_ROLE = 0
      and r.REALM_ID = #{realm,jdbcType=VARCHAR}
    order by r.NAME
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

FILE: GetRealmRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    select r.ID AS [id]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT_ROLE = 0
      and r.REALM_ID = #{realm,jdbcType=VARCHAR}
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

FILE: GetRealmRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT_ROLE = 0
      and r.NAME = #{name,jdbcType=VARCHAR}
      and r.REALM_ID = #{realm,jdbcType=VARCHAR}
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

FILE: GetRealmRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    select r.ID AS [id]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT_ROLE = 0
      and r.NAME = #{name,jdbcType=VARCHAR}
      and r.REALM_ID = #{realm,jdbcType=VARCHAR}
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

FILE: SearchForRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.CLIENT_ROLE = 0
      and r.REALM_ID = #{realm,jdbcType=VARCHAR}
      and (lower(r.NAME) like #{search,jdbcType=VARCHAR}
           or lower(r.DESCRIPTION) like #{search,jdbcType=VARCHAR})
    order by r.NAME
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

FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    select r.ID AS [id]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.REALM_ID = #{realm,jdbcType=VARCHAR}
      and r.ID in (NULL<foreach collection="ids" item="item">, #{item,jdbcType=VARCHAR}</foreach>)
    order by r.NAME asc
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

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    select r.ID AS [id]
    from {{schema}}.KEYCLOAK_ROLE r
    where r.REALM_ID = #{realm,jdbcType=VARCHAR}
      and lower(r.NAME) like lower(('%' + #{search,jdbcType=VARCHAR} + '%'))
      and r.ID in (NULL<foreach collection="ids" item="item">, #{item,jdbcType=VARCHAR}</foreach>)
    order by r.NAME asc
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

FILE: GetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesMapper">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    where exists (
            select 1
            from {{schema}}.COMPOSITE_ROLE c
            where r.ID = c.CHILD_ROLE
              and c.COMPOSITE = #{parentRoleId,jdbcType=VARCHAR})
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

FILE: GetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    select distinct r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
           r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    from {{schema}}.KEYCLOAK_ROLE r
    join {{schema}}.COMPOSITE_ROLE c on r.ID = c.CHILD_ROLE
    where c.COMPOSITE in (NULL<foreach collection="parentRoleIds" item="item">, #{item,jdbcType=VARCHAR}</foreach>)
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

FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    select c.ID AS [id], c.USER_ID AS [user.id], c.CLIENT_ID AS [clientId],
           c.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], c.EXTERNAL_CLIENT_ID AS [externalClientId],
           c.CREATED_DATE AS [createdDate], c.LAST_UPDATED_DATE AS [lastUpdatedDate]
    from {{schema}}.USER_CONSENT c
    where c.USER_ID = #{userId,jdbcType=VARCHAR}
      and c.CLIENT_ID = #{clientId,jdbcType=VARCHAR}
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

FILE: UserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    select c.ID AS [id], c.USER_ID AS [user.id], c.CLIENT_ID AS [clientId],
           c.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], c.EXTERNAL_CLIENT_ID AS [externalClientId],
           c.CREATED_DATE AS [createdDate], c.LAST_UPDATED_DATE AS [lastUpdatedDate]
    from {{schema}}.USER_CONSENT c
    where c.USER_ID = #{userId,jdbcType=VARCHAR}
      and c.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider,jdbcType=VARCHAR}
      and c.EXTERNAL_CLIENT_ID = #{externalClientId,jdbcType=VARCHAR}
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

FILE: UserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    select c.ID AS [id], c.USER_ID AS [user.id], c.CLIENT_ID AS [clientId],
           c.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], c.EXTERNAL_CLIENT_ID AS [externalClientId],
           c.CREATED_DATE AS [createdDate], c.LAST_UPDATED_DATE AS [lastUpdatedDate]
    from {{schema}}.USER_CONSENT c
    where c.USER_ID = #{userId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.USERNAME = #{username,jdbcType=VARCHAR}
      and u.REALM_ID = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.EMAIL = #{email,jdbcType=VARCHAR}
      and u.REALM_ID = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.LAST_NAME = #{lastName,jdbcType=VARCHAR}
      and u.REALM_ID = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.FIRST_NAME = #{first,jdbcType=VARCHAR}
      and u.LAST_NAME = #{last,jdbcType=VARCHAR}
      and u.REALM_ID = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId,jdbcType=VARCHAR}
      and u.REALM_ID = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.REALM_ID = #{realmId,jdbcType=VARCHAR}
      and exists (
            select 1
            from {{schema}}.USER_ATTRIBUTE a
            where a.USER_ID = u.ID
              and a.NAME = #{name,jdbcType=VARCHAR}
              and a.VALUE = #{value,jdbcType=VARCHAR})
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

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    select u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
           u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
           u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
           u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
           u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
           u.NOT_BEFORE AS [notBefore]
    from {{schema}}.USER_ENTITY u
    where u.REALM_ID = #{realmId,jdbcType=VARCHAR}
      and exists (
            select 1
            from {{schema}}.USER_ATTRIBUTE a
            where a.USER_ID = u.ID
              and a.NAME = #{name,jdbcType=VARCHAR}
              and a.LONG_VALUE_HASH = #{longValueHash,jdbcType=VARBINARY})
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

FILE: UserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfMapper">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    select m.USER_ID AS [user.id], m.GROUP_ID AS [groupId], m.MEMBERSHIP_TYPE AS [membershipType]
    from {{schema}}.USER_GROUP_MEMBERSHIP m
    where m.USER_ID = #{userId,jdbcType=VARCHAR}
      and m.GROUP_ID = #{groupId,jdbcType=VARCHAR}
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

FILE: UserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    select m.USER_ID AS [user.id], m.GROUP_ID AS [groupId], m.MEMBERSHIP_TYPE AS [membershipType]
    from {{schema}}.USER_GROUP_MEMBERSHIP m
    where m.USER_ID = #{userId,jdbcType=VARCHAR}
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

FILE: UserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    select count_big(m.USER_ID) AS [count]
    from {{schema}}.USER_GROUP_MEMBERSHIP m
    join {{schema}}.USER_ENTITY u on u.ID = m.USER_ID
    where u.REALM_ID = #{realmId,jdbcType=VARCHAR}
      and m.GROUP_ID in (NULL<foreach collection="groupIds" item="item">, #{item,jdbcType=VARCHAR}</foreach>)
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

FILE: UserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleMapper">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    select m.USER_ID AS [user.id], m.ROLE_ID AS [roleId]
    from {{schema}}.USER_ROLE_MAPPING m
    where m.USER_ID = #{userId,jdbcType=VARCHAR}
      and m.ROLE_ID = #{roleId,jdbcType=VARCHAR}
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

FILE: UserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    select m.USER_ID AS [user.id], m.ROLE_ID AS [roleId]
    from {{schema}}.USER_ROLE_MAPPING m
    where m.USER_ID = #{userId,jdbcType=VARCHAR}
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

FILE: UserRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    select m.ROLE_ID AS [roleId]
    from {{schema}}.USER_ROLE_MAPPING m
    where m.USER_ID = #{userId,jdbcType=VARCHAR}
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

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note with the user's account e-mail address; ignored and not used in the translation.",
    "An interface-supplied environment description (working directory, platform, shell, OS version, current date, model identity); ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and MyBatis 3.5 only.",
    "All classes and mapper interfaces are in the package of the input, org.keycloak.models.jpa.entities.",
    "Each query gets the mapper <QueryName with capital first letter>Mapper, with one method named exactly as the query; method parameters follow the order of first appearance in the HQL text.",
    "The paths link.USER_ID, m.GROUP_ID and m.USER_ID are not mapped attributes of their entities; Hibernate would probably reject them. They were read as the join columns USER_ID / GROUP_ID of the entity's own table, and count(m.USER_ID) as a count over that column.",
    "Many-to-one associations keep their property name and type. The foreign-key column is loaded into the nested object's id through a dotted column alias such as [user.id], which MyBatis auto-mapping resolves; the nested object is created only when the foreign key is not NULL and carries only its id. Collection properties are kept but never loaded, as in the lazy source.",
    "Domain classes are plain POJOs: annotations, IdClass Key classes, equals/hashCode, lifecycle callbacks, static constants and side effects in accessors are dropped, and every field has a plain getter and setter. This includes setters the source lacks (ClientEntity timestamps and scopeMappingIds, CredentialEntity.version, the UserAttributeEntity hash and long-value fields) and a one-argument UserEntity.setEmail.",
    "UserAttributeEntity.value holds the raw VALUE column; UserGroupMembershipEntity.membershipType is the raw String of MEMBERSHIP_TYPE (the MembershipType enum is not on the class path); UserConsentClientScopeEntity.parameter is the raw String of PARAMETER, not an Optional.",
    "Scalar projections use resultType=\"map\" with one column aliased to the selected property name (id, clientScopeId, roleId); the count is aliased [count] and uses count_big so the value is a Long, as Hibernate renders count on SQL Server.",
    "Hibernate 6+/7 removes duplicate root entities in memory when an entity query has a collection join or an entity join. So getRealmUsersByAttributeNameAndValue, getRealmUsersByAttributeNameAndLongValue and getChildRoles are written as EXISTS semi-joins; getChildRolesFromParentIds keeps select distinct with the join.",
    "Collection parameters are typed java.util.Collection<String> and rendered as in (NULL, ?, ?, ...). The leading NULL never matches, so an empty collection returns no rows (a count of 0 for userCountInGroups), like Hibernate's empty in-list predicate; a null collection is not supported.",
    "concat('%', :search, '%') is rendered with the + operator, as Hibernate does on SQL Server, so a NULL search yields no rows; the T-SQL CONCAT function would treat NULL as an empty string.",
    "Boolean literals are rendered as 1/0 against bit columns; the defaultScope parameter is a primitive boolean.",
    "Every parameter carries an explicit jdbcType (VARCHAR, BIT, VARBINARY) so that null values bind without relying on jdbcTypeForNull=OTHER; non-null strings are still sent as Unicode, as Hibernate sends them with the driver default.",
    "Implicit paths over an association id (consent.user.id, c.childRole.id, c.parentRole.id) use the foreign-key column without a join, as Hibernate does; m.user.realmId becomes an inner join to USER_ENTITY.",
    "Queries without ORDER BY return rows in no defined order, and ties under ORDER BY are in no defined order, as in the source.",
    "The Apache 2.0 licence headers of the input files are not repeated in the translated files."
  ]
}
```