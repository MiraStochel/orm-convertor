FILE: ClientAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ClientAttributeEntity {
    private ClientEntity client;
    private String name;
    private String value;

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public boolean equals(Object o) {
        return this == o || o instanceof ClientAttributeEntity a
                && Objects.equals(client, a.client) && Objects.equals(name, a.name);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(client) + Objects.hashCode(name);
    }

    public static class Key implements Serializable {
        private ClientEntity client;
        private String name;

        public Key() {}
        public Key(ClientEntity client, String name) {
            this.client = client;
            this.name = name;
        }

        public ClientEntity getClient() { return client; }
        public void setClient(ClientEntity client) { this.client = client; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(client, k.client) && Objects.equals(name, k.name);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(client) + Objects.hashCode(name);
        }
    }
}
```
FILE: ClientEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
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
    private Integer notBefore;
    private boolean publicClient;
    private String protocol;
    private boolean frontchannelLogout;
    private boolean fullScopeAllowed;
    private String realmId;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private Set<String> webOrigins = new HashSet<>();
    private Set<String> redirectUris = new HashSet<>();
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
    private Integer nodeReRegistrationTimeout;
    private Set<String> scopeMappingIds = new HashSet<>();

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isAlwaysDisplayInConsole() { return alwaysDisplayInConsole; }
    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) {
        this.alwaysDisplayInConsole = alwaysDisplayInConsole;
    }
    public String getSecret() { return secret; }
    public void setSecret(String secret) { this.secret = secret; }
    public String getRegistrationToken() { return registrationToken; }
    public void setRegistrationToken(String registrationToken) {
        this.registrationToken = registrationToken;
    }
    public String getClientAuthenticatorType() { return clientAuthenticatorType; }
    public void setClientAuthenticatorType(String clientAuthenticatorType) {
        this.clientAuthenticatorType = clientAuthenticatorType;
    }
    public Integer getNotBefore() { return notBefore; }
    public void setNotBefore(Integer notBefore) { this.notBefore = notBefore; }
    public boolean isPublicClient() { return publicClient; }
    public void setPublicClient(boolean publicClient) { this.publicClient = publicClient; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public boolean isFrontchannelLogout() { return frontchannelLogout; }
    public void setFrontchannelLogout(boolean frontchannelLogout) {
        this.frontchannelLogout = frontchannelLogout;
    }
    public boolean isFullScopeAllowed() { return fullScopeAllowed; }
    public void setFullScopeAllowed(boolean fullScopeAllowed) {
        this.fullScopeAllowed = fullScopeAllowed;
    }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }
    public Set<String> getWebOrigins() { return webOrigins; }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }
    public Set<String> getRedirectUris() { return redirectUris; }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }
    public Collection<ClientAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) {
        this.attributes = attributes;
    }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
    }
    public boolean isSurrogateAuthRequired() { return surrogateAuthRequired; }
    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) {
        this.surrogateAuthRequired = surrogateAuthRequired;
    }
    public String getRootUrl() { return rootUrl; }
    public void setRootUrl(String rootUrl) { this.rootUrl = rootUrl; }
    public String getBaseUrl() { return baseUrl; }
    public void setBaseUrl(String baseUrl) { this.baseUrl = baseUrl; }
    public String getManagementUrl() { return managementUrl; }
    public void setManagementUrl(String managementUrl) { this.managementUrl = managementUrl; }
    public boolean isBearerOnly() { return bearerOnly; }
    public void setBearerOnly(boolean bearerOnly) { this.bearerOnly = bearerOnly; }
    public boolean isConsentRequired() { return consentRequired; }
    public void setConsentRequired(boolean consentRequired) {
        this.consentRequired = consentRequired;
    }
    public boolean isStandardFlowEnabled() { return standardFlowEnabled; }
    public void setStandardFlowEnabled(boolean standardFlowEnabled) {
        this.standardFlowEnabled = standardFlowEnabled;
    }
    public boolean isImplicitFlowEnabled() { return implicitFlowEnabled; }
    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) {
        this.implicitFlowEnabled = implicitFlowEnabled;
    }
    public boolean isDirectAccessGrantsEnabled() { return directAccessGrantsEnabled; }
    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) {
        this.directAccessGrantsEnabled = directAccessGrantsEnabled;
    }
    public boolean isServiceAccountsEnabled() { return serviceAccountsEnabled; }
    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) {
        this.serviceAccountsEnabled = serviceAccountsEnabled;
    }
    public Integer getNodeReRegistrationTimeout() { return nodeReRegistrationTimeout; }
    public void setNodeReRegistrationTimeout(Integer nodeReRegistrationTimeout) {
        this.nodeReRegistrationTimeout = nodeReRegistrationTimeout;
    }
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }
    public void setScopeMapping(Set<String> scopeMappingIds) {
        setScopeMappingIds(scopeMappingIds);
    }

    public void updateTimestampsOnCreate() {
        if (createdTimestamp == null) createdTimestamp = System.currentTimeMillis();
        if (lastModifiedTimestamp == null) lastModifiedTimestamp = createdTimestamp;
    }

    public void updateLastModifiedTimestamp() {
        lastModifiedTimestamp = System.currentTimeMillis();
    }

    public boolean equals(Object o) {
        return this == o || o instanceof ClientEntity c && id != null && id.equals(c.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ClientScopeAttributeEntity {
    private ClientScopeEntity clientScope;
    private String name;
    private String value;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public boolean equals(Object o) {
        return this == o || o instanceof ClientScopeAttributeEntity a
                && Objects.equals(clientScope, a.clientScope) && Objects.equals(name, a.name);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(clientScope) + Objects.hashCode(name);
    }

    public static class Key implements Serializable {
        private ClientScopeEntity clientScope;
        private String name;

        public Key() {}
        public Key(ClientScopeEntity clientScope, String name) {
            this.clientScope = clientScope;
            this.name = name;
        }

        public ClientScopeEntity getClientScope() { return clientScope; }
        public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(clientScope, k.clientScope) && Objects.equals(name, k.name);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(clientScope) + Objects.hashCode(name);
        }
    }
}
```
FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ClientScopeClientMappingEntity {
    private String clientScopeId;
    private String clientId;
    private boolean defaultScope;

    public String getClientScopeId() { return clientScopeId; }
    public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isDefaultScope() { return defaultScope; }
    public void setDefaultScope(boolean defaultScope) { this.defaultScope = defaultScope; }

    public boolean equals(Object o) {
        return this == o || o instanceof ClientScopeClientMappingEntity m
                && Objects.equals(clientScopeId, m.clientScopeId)
                && Objects.equals(clientId, m.clientId);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(clientScopeId) + Objects.hashCode(clientId);
    }

    public static class Key implements Serializable {
        private String clientScopeId;
        private String clientId;

        public Key() {}
        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public String getClientScopeId() { return clientScopeId; }
        public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
        public String getClientId() { return clientId; }
        public void setClientId(String clientId) { this.clientId = clientId; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(clientScopeId, k.clientScopeId)
                    && Objects.equals(clientId, k.clientId);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(clientScopeId) + Objects.hashCode(clientId);
        }
    }
}
```
FILE: ClientScopeEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
    }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public Collection<ClientScopeAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) {
        this.attributes = attributes;
    }
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    public boolean equals(Object o) {
        return this == o || o instanceof ClientScopeEntity s && id != null && id.equals(s.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ClientScopeRoleMappingEntity {
    private ClientScopeEntity clientScope;
    private RoleEntity role;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    public boolean equals(Object o) {
        return this == o || o instanceof ClientScopeRoleMappingEntity m
                && Objects.equals(clientScope, m.clientScope) && Objects.equals(role, m.role);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(clientScope) + Objects.hashCode(role);
    }

    public static class Key implements Serializable {
        private ClientScopeEntity clientScope;
        private RoleEntity role;

        public Key() {}
        public Key(ClientScopeEntity clientScope, RoleEntity role) {
            this.clientScope = clientScope;
            this.role = role;
        }

        public ClientScopeEntity getClientScope() { return clientScope; }
        public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
        public RoleEntity getRole() { return role; }
        public void setRole(RoleEntity role) { this.role = role; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(clientScope, k.clientScope) && Objects.equals(role, k.role);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(clientScope) + Objects.hashCode(role);
        }
    }
}
```
FILE: CompositeRoleEntity.java | JavaEntity
```java
/*
 * Copyright 2026 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class CompositeRoleEntity {
    private RoleEntity parentRole;
    private RoleEntity childRole;

    public CompositeRoleEntity() {}
    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }

    public boolean equals(Object o) {
        return this == o || o instanceof CompositeRoleEntity c
                && Objects.equals(parentRole, c.parentRole) && Objects.equals(childRole, c.childRole);
    }

    public int hashCode() { return Objects.hash(childRole, parentRole); }

    public static class Key implements Serializable {
        private RoleEntity parentRole;
        private RoleEntity childRole;

        public Key() {}
        public Key(RoleEntity parentRole, RoleEntity childRole) {
            this.parentRole = parentRole;
            this.childRole = childRole;
        }

        public RoleEntity getParentRole() { return parentRole; }
        public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
        public RoleEntity getChildRole() { return childRole; }
        public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(parentRole, k.parentRole) && Objects.equals(childRole, k.childRole);
        }

        public int hashCode() { return Objects.hash(childRole, parentRole); }
    }
}
```
FILE: CredentialEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

public class CredentialEntity {
    private String id;
    private String type;
    private String userLabel;
    private Long createdDate;
    private UserEntity user;
    private String secretData;
    private String credentialData;
    private Integer priority;
    private byte[] salt;
    private Integer version;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public String getUserLabel() { return userLabel; }
    public void setUserLabel(String userLabel) { this.userLabel = userLabel; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getSecretData() { return secretData; }
    public void setSecretData(String secretData) { this.secretData = secretData; }
    public String getCredentialData() { return credentialData; }
    public void setCredentialData(String credentialData) { this.credentialData = credentialData; }
    public Integer getPriority() { return priority; }
    public void setPriority(Integer priority) { this.priority = priority; }
    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }
    public Integer getVersion() { return version; }
    public void setVersion(Integer version) { this.version = version; }

    public boolean equals(Object o) {
        return this == o || o instanceof CredentialEntity c && id != null && id.equals(c.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: FederatedIdentityEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class FederatedIdentityEntity {
    private UserEntity user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) {
        this.identityProvider = identityProvider;
    }
    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }

    public boolean equals(Object o) {
        return this == o || o instanceof FederatedIdentityEntity f
                && Objects.equals(user, f.user) && Objects.equals(identityProvider, f.identityProvider);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(user) + Objects.hashCode(identityProvider);
    }

    public static class Key implements Serializable {
        private UserEntity user;
        private String identityProvider;

        public Key() {}
        public Key(UserEntity user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getIdentityProvider() { return identityProvider; }
        public void setIdentityProvider(String identityProvider) {
            this.identityProvider = identityProvider;
        }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(user, k.user) && Objects.equals(identityProvider, k.identityProvider);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(user) + Objects.hashCode(identityProvider);
        }

        public String toString() {
            return "FederatedIdentityEntity.Key [user=" + (user == null ? null : user.getId())
                    + ", identityProvider=" + identityProvider + "]";
        }
    }
}
```
FILE: GroupAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

public class GroupAttributeEntity {
    private String id;
    private GroupEntity group;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public boolean equals(Object o) {
        return this == o || o instanceof GroupAttributeEntity a && id != null && id.equals(a.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: GroupEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.util.Collection;
import java.util.LinkedList;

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
    private Collection<GroupAttributeEntity> attributes = new LinkedList<>();

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getParentId() { return parentId; }
    public void setParentId(String parentId) { this.parentId = parentId; }
    public String getRealm() { return realm; }
    public void setRealm(String realm) { this.realm = realm; }
    public int getType() { return type; }
    public void setType(int type) { this.type = type; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }
    public String getOrganizationId() { return organizationId; }
    public void setOrganizationId(String organizationId) { this.organizationId = organizationId; }
    public Collection<GroupAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<GroupAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public boolean equals(Object o) {
        return this == o || o instanceof GroupEntity g && id != null && id.equals(g.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: GroupRoleMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class GroupRoleMappingEntity {
    private GroupEntity group;
    private String roleId;

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public boolean equals(Object o) {
        return this == o || o instanceof GroupRoleMappingEntity m
                && Objects.equals(group, m.group) && Objects.equals(roleId, m.roleId);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(group) + Objects.hashCode(roleId);
    }

    public static class Key implements Serializable {
        private GroupEntity group;
        private String roleId;

        public Key() {}
        public Key(GroupEntity group, String roleId) {
            this.group = group;
            this.roleId = roleId;
        }

        public GroupEntity getGroup() { return group; }
        public void setGroup(GroupEntity group) { this.group = group; }
        public String getRoleId() { return roleId; }
        public void setRoleId(String roleId) { this.roleId = roleId; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(group, k.group) && Objects.equals(roleId, k.roleId);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(group) + Objects.hashCode(roleId);
        }
    }
}
```
FILE: ProtocolMapperEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

public class ProtocolMapperEntity {
    private String id;
    private String name;
    private String protocol;
    private String protocolMapper;
    private ClientEntity client;
    private ClientScopeEntity clientScope;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public String getProtocolMapper() { return protocolMapper; }
    public void setProtocolMapper(String protocolMapper) { this.protocolMapper = protocolMapper; }
    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }

    public boolean equals(Object o) {
        return this == o || o instanceof ProtocolMapperEntity p && id != null && id.equals(p.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: RoleAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2018 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

public class RoleAttributeEntity {
    private String id;
    private RoleEntity role;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public boolean equals(Object o) {
        return this == o || o instanceof RoleAttributeEntity a && id != null && id.equals(a.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: RoleEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }
    public boolean isClientRole() { return clientRole; }
    public void setClientRole(boolean clientRole) { this.clientRole = clientRole; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }
    public String getClientRealmConstraint() { return clientRealmConstraint; }
    public void setClientRealmConstraint(String clientRealmConstraint) {
        this.clientRealmConstraint = clientRealmConstraint;
    }
    public List<RoleAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }

    public boolean equals(Object o) {
        return this == o || o instanceof RoleEntity r && id != null && id.equals(r.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: UserAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Locale;

public class UserAttributeEntity {
    private String id;
    private UserEntity user;
    private String name;
    private String value;
    private byte[] longValueHash;
    private byte[] longValueHashLowerCase;
    private String longValue;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() {
        if (value != null && longValue != null) {
            throw new IllegalStateException("Both value and longValue are set for attribute " + name);
        }
        return value != null ? value : longValue;
    }

    public void setValue(String value) {
        if (value != null && value.length() > 255) {
            this.value = null;
            longValue = value;
            longValueHash = hash(value);
            longValueHashLowerCase = hash(value.toLowerCase(Locale.ROOT));
        } else {
            this.value = value;
            longValue = null;
            longValueHash = null;
            longValueHashLowerCase = null;
        }
    }

    private static byte[] hash(String text) {
        try {
            return MessageDigest.getInstance("SHA-512").digest(text.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    public byte[] getLongValueHash() { return longValueHash; }
    public void setLongValueHash(byte[] longValueHash) { this.longValueHash = longValueHash; }
    public byte[] getLongValueHashLowerCase() { return longValueHashLowerCase; }
    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) {
        this.longValueHashLowerCase = longValueHashLowerCase;
    }
    public String getLongValue() { return longValue; }
    public void setLongValue(String longValue) { this.longValue = longValue; }

    public boolean equals(Object o) {
        return this == o || o instanceof UserAttributeEntity a && id != null && id.equals(a.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;
import java.util.Optional;

public class UserConsentClientScopeEntity {
    public static String NOT_AVAILABLE_PARAM = "#N A#";

    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() { return userConsent; }
    public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }
    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter) ? null : parameter);
    }
    public void setParameter(String parameter) {
        this.parameter = parameter == null ? NOT_AVAILABLE_PARAM : parameter;
    }

    public boolean equals(Object o) {
        return this == o || o instanceof UserConsentClientScopeEntity s
                && Objects.equals(userConsent, s.userConsent)
                && Objects.equals(scopeId, s.scopeId) && Objects.equals(parameter, s.parameter);
    }

    public int hashCode() {
        return 31 * (31 * Objects.hashCode(userConsent) + Objects.hashCode(scopeId))
                + Objects.hashCode(parameter);
    }

    public static class Key implements Serializable {
        private UserConsentEntity userConsent;
        private String scopeId;
        private String parameter;

        public Key() {}
        public Key(UserConsentEntity userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public UserConsentEntity getUserConsent() { return userConsent; }
        public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
        public String getScopeId() { return scopeId; }
        public void setScopeId(String scopeId) { this.scopeId = scopeId; }
        public String getParameter() { return parameter; }
        public void setParameter(String parameter) { this.parameter = parameter; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(userConsent, k.userConsent)
                    && Objects.equals(scopeId, k.scopeId) && Objects.equals(parameter, k.parameter);
        }

        public int hashCode() {
            return 31 * (31 * Objects.hashCode(userConsent) + Objects.hashCode(scopeId))
                    + Objects.hashCode(parameter);
        }
    }
}
```
FILE: UserConsentEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) {
        this.clientStorageProvider = clientStorageProvider;
    }
    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) {
        this.externalClientId = externalClientId;
    }
    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        return grantedClientScopes;
    }
    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) {
        this.grantedClientScopes = grantedClientScopes;
    }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }

    public boolean equals(Object o) {
        return this == o || o instanceof UserConsentEntity c && id != null && id.equals(c.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: UserEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.util.Collection;
import java.util.LinkedList;
import java.util.UUID;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? UUID.randomUUID().toString() : email;
    }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }
    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public Collection<UserAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<UserAttributeEntity> attributes) {
        this.attributes = attributes;
    }
    public Collection<UserRequiredActionEntity> getRequiredActions() { return requiredActions; }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) {
        this.requiredActions = requiredActions;
    }
    public Collection<CredentialEntity> getCredentials() { return credentials; }
    public void setCredentials(Collection<CredentialEntity> credentials) {
        this.credentials = credentials;
    }
    public Collection<FederatedIdentityEntity> getFederatedIdentities() { return federatedIdentities; }
    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) {
        this.federatedIdentities = federatedIdentities;
    }
    public String getFederationLink() { return federationLink; }
    public void setFederationLink(String federationLink) { this.federationLink = federationLink; }
    public String getServiceAccountClientLink() { return serviceAccountClientLink; }
    public void setServiceAccountClientLink(String serviceAccountClientLink) {
        this.serviceAccountClientLink = serviceAccountClientLink;
    }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }

    public boolean equals(Object o) {
        return this == o || o instanceof UserEntity u && id != null && id.equals(u.getId());
    }

    public int hashCode() { return id == null ? 0 : id.hashCode(); }
}
```
FILE: UserGroupMembershipEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class UserGroupMembershipEntity {
    private UserEntity user;
    private String groupId;
    private String membershipType;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getGroupId() { return groupId; }
    public void setGroupId(String groupId) { this.groupId = groupId; }
    public String getMembershipType() { return membershipType; }
    public void setMembershipType(String membershipType) { this.membershipType = membershipType; }

    public boolean equals(Object o) {
        return this == o || o instanceof UserGroupMembershipEntity m
                && Objects.equals(user, m.user) && Objects.equals(groupId, m.groupId);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(user) + Objects.hashCode(groupId);
    }

    public static class Key implements Serializable {
        private UserEntity user;
        private String groupId;

        public Key() {}
        public Key(UserEntity user, String groupId) {
            this.user = user;
            this.groupId = groupId;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getGroupId() { return groupId; }
        public void setGroupId(String groupId) { this.groupId = groupId; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(user, k.user) && Objects.equals(groupId, k.groupId);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(user) + Objects.hashCode(groupId);
        }
    }
}
```
FILE: UserRequiredActionEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class UserRequiredActionEntity {
    private UserEntity user;
    private String action;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }

    public boolean equals(Object o) {
        return this == o || o instanceof UserRequiredActionEntity a
                && action == a.action && Objects.equals(user, a.user);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(user) + Objects.hashCode(action);
    }

    public static class Key implements Serializable {
        private UserEntity user;
        private String action;

        public Key() {}
        public Key(UserEntity user, String action) {
            this.user = user;
            this.action = action;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getAction() { return action; }
        public void setAction(String action) { this.action = action; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && action == k.action && Objects.equals(user, k.user);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(user) + Objects.hashCode(action);
        }
    }
}
```
FILE: UserRoleMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for MyBatis.
 */
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class UserRoleMappingEntity {
    private UserEntity user;
    private String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public boolean equals(Object o) {
        return this == o || o instanceof UserRoleMappingEntity m
                && Objects.equals(user, m.user) && Objects.equals(roleId, m.roleId);
    }

    public int hashCode() {
        return 31 * Objects.hashCode(user) + Objects.hashCode(roleId);
    }

    public static class Key implements Serializable {
        private UserEntity user;
        private String roleId;

        public Key() {}
        public Key(UserEntity user, String roleId) {
            this.user = user;
            this.roleId = roleId;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getRoleId() { return roleId; }
        public void setRoleId(String roleId) { this.roleId = roleId; }

        public boolean equals(Object o) {
            return this == o || o instanceof Key k
                    && Objects.equals(user, k.user) && Objects.equals(roleId, k.roleId);
        }

        public int hashCode() {
            return 31 * Objects.hashCode(user) + Objects.hashCode(roleId);
        }
    }
}
```
FILE: GetClientByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientByIdMapper">
  <sql id="clientColumns">
    c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description],
    c.[CLIENT_ID] AS [clientId], c.[ENABLED] AS [enabled],
    c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole],
    c.[SECRET] AS [secret], c.[REGISTRATION_TOKEN] AS [registrationToken],
    c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
    c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient],
    c.[PROTOCOL] AS [protocol], c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout],
    c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed], c.[REALM_ID] AS [realmId],
    c.[CREATED_TIMESTAMP] AS [createdTimestamp],
    c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
    c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
    c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl],
    c.[MANAGEMENT_URL] AS [managementUrl], c.[BEARER_ONLY] AS [bearerOnly],
    c.[CONSENT_REQUIRED] AS [consentRequired],
    c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled],
    c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
    c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
    c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled],
    c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
  </sql>
  <select id="getClientById" resultType="Shop.ClientEntity">
    SELECT <include refid="clientColumns"/>
    FROM [{{schema}}].[CLIENT] AS c
    WHERE c.[ID] = #{id} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: GetClientByIdMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] AS c
    WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND c.[REALM_ID] = #{realm}
    ORDER BY c.[CLIENT_ID]
  </select>
</mapper>
```
FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] AS c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: FindClientIdByClientIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdMapper {
    List<Map<String, Object>> findClientIdByClientId(
            @Param("clientId") String clientId, @Param("realm") String realm);
}
```
FILE: FindClientByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="Shop.ClientEntity">
    SELECT <include refid="Shop.GetClientByIdMapper.clientColumns"/>
    FROM [{{schema}}].[CLIENT] AS c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: FindClientByClientIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdMapper {
    List<ClientEntity> findClientByClientId(
            @Param("clientId") String clientId, @Param("realm") String realm);
}
```
FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.[SCOPE_ID] AS [clientScopeId]
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] AS m
    WHERE m.[CLIENT_ID] = #{clientId} AND m.[DEFAULT_SCOPE] = #{defaultScope}
  </select>
</mapper>
```
FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(
            @Param("clientId") String clientId, @Param("defaultScope") Boolean defaultScope);
}
```
FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS [id]
    FROM [{{schema}}].[CLIENT_SCOPE] AS s
    WHERE s.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: GetClientScopeIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
    SELECT s.[ID] AS [id], s.[NAME] AS [name], s.[DESCRIPTION] AS [description],
           s.[REALM_ID] AS [realmId], s.[PROTOCOL] AS [protocol]
    FROM [{{schema}}].[CLIENT_SCOPE] AS s
    WHERE s.[REALM_ID] = #{realm} AND s.[PROTOCOL] = #{protocol}
  </select>
</mapper>
```
FILE: GetClientScopesByProtocolMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolMapper {
    List<ClientScopeEntity> getClientScopesByProtocol(
            @Param("realm") String realm, @Param("protocol") String protocol);
}
```
FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialByUserMapper">
  <select id="credentialByUser" resultType="Shop.CredentialEntity">
    SELECT c.[ID] AS [id], c.[TYPE] AS [type], c.[USER_LABEL] AS [userLabel],
           c.[CREATED_DATE] AS [createdDate], c.[USER_ID] AS [user.id],
           c.[SECRET_DATA] AS [secretData], c.[CREDENTIAL_DATA] AS [credentialData],
           c.[PRIORITY] AS [priority], c.[SALT] AS [salt], c.[VERSION] AS [version]
    FROM [{{schema}}].[CREDENTIAL] AS c
    WHERE EXISTS (
      SELECT 1 FROM [{{schema}}].[USER_ENTITY] AS u
      WHERE c.[USER_ID] = u.[ID] AND u.[ID] = #{userId}
    )
    ORDER BY c.[PRIORITY]
  </select>
</mapper>
```
FILE: CredentialByUserMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindFederatedIdentityByUserMapper">
  <sql id="identityColumns">
    f.[USER_ID] AS [user.id], f.[REALM_ID] AS [realmId],
    f.[IDENTITY_PROVIDER] AS [identityProvider], f.[FEDERATED_USER_ID] AS [userId],
    f.[FEDERATED_USERNAME] AS [userName], f.[TOKEN] AS [token]
  </sql>
  <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
    SELECT <include refid="identityColumns"/>
    FROM [{{schema}}].[FEDERATED_IDENTITY] AS f
    WHERE f.[USER_ID] = #{userId}
  </select>
</mapper>
```
FILE: FindFederatedIdentityByUserMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
    SELECT <include refid="Shop.FindFederatedIdentityByUserMapper.identityColumns"/>
    FROM [{{schema}}].[FEDERATED_IDENTITY] AS f
    WHERE f.[USER_ID] = #{userId} AND f.[IDENTITY_PROVIDER] = #{identityProvider}
  </select>
</mapper>
```
FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderMapper {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(
            @Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```
FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE EXISTS (
      SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] AS f
      WHERE f.[USER_ID] = u.[ID] AND f.[REALM_ID] = #{realmId}
        AND f.[IDENTITY_PROVIDER] = #{identityProvider}
        AND f.[FEDERATED_USER_ID] = #{userId}
    )
  </select>
</mapper>
```
FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmMapper {
    List<UserEntity> findUserByFederatedIdentityAndRealm(
            @Param("realmId") String realmId,
            @Param("identityProvider") String identityProvider,
            @Param("userId") String userId);
}
```
FILE: GetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
    SELECT a.[ID] AS [id], a.[GROUP_ID] AS [group.id],
           a.[NAME] AS [name], a.[VALUE] AS [value]
    FROM [{{schema}}].[GROUP_ATTRIBUTE] AS a
    WHERE a.[NAME] = #{name} AND a.[VALUE] = #{value}
  </select>
</mapper>
```
FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueMapper {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(
            @Param("name") String name, @Param("value") String value);
}
```
FILE: GetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] AS g
    WHERE g.[REALM_ID] = #{realm} AND g.[TYPE] = 0 AND g.[PARENT_GROUP] = #{parent}
    ORDER BY g.[NAME] ASC
  </select>
</mapper>
```
FILE: GetGroupIdsByParentMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentMapper {
    List<Map<String, Object>> getGroupIdsByParent(
            @Param("realm") String realm, @Param("parent") String parent);
}
```
FILE: GetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] AS g
    WHERE g.[REALM_ID] = #{realm} AND g.[TYPE] = 0
    <choose>
      <when test="parentIds != null and !parentIds.isEmpty()">
        AND g.[PARENT_GROUP] IN
        <foreach collection="parentIds" item="parentId" open="(" separator="," close=")">
          #{parentId}
        </foreach>
      </when>
      <otherwise>AND 1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```
FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {
    List<Map<String, Object>> getChildGroupIdsByParentIds(
            @Param("realm") String realm, @Param("parentIds") Collection<String> parentIds);
}
```
FILE: GroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
    WHERE m.[GROUP_ID] = #{groupId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```
FILE: GroupHasRoleMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleMapper {
    List<GroupRoleMappingEntity> groupHasRole(
            @Param("groupId") String groupId, @Param("roleId") String roleId);
}
```
FILE: GroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```
FILE: GroupRoleMappingsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```
FILE: GroupRoleMappingIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRolesMapper">
  <sql id="roleColumns">
    r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description],
    r.[REALM_ID] AS [realmId], r.[CLIENT_ROLE] AS [clientRole],
    r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
  </sql>
  <select id="getClientRoles" resultType="Shop.RoleEntity">
    SELECT <include refid="roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT] = #{client}
    ORDER BY r.[NAME]
  </select>
</mapper>
```
FILE: GetClientRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT] = #{client}
  </select>
</mapper>
```
FILE: GetClientRoleIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="Shop.RoleEntity">
    SELECT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```
FILE: GetClientRoleByNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```
FILE: GetClientRoleIdByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameMapper {
    List<Map<String, Object>> getClientRoleIdByName(
            @Param("name") String name, @Param("client") String client);
}
```
FILE: SearchForClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="Shop.RoleEntity">
    SELECT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT] = #{client}
      AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```
FILE: SearchForClientRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesMapper {
    List<RoleEntity> searchForClientRoles(
            @Param("client") String client, @Param("search") String search);
}
```
FILE: GetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="Shop.RoleEntity">
    SELECT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
    ORDER BY r.[NAME]
  </select>
</mapper>
```
FILE: GetRealmRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: GetRealmRoleIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
    SELECT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: GetRealmRoleByNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```
FILE: GetRealmRoleIdByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameMapper {
    List<Map<String, Object>> getRealmRoleIdByName(
            @Param("name") String name, @Param("realm") String realm);
}
```
FILE: SearchForRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
    SELECT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
      AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```
FILE: SearchForRealmRolesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesMapper {
    List<RoleEntity> searchForRealmRoles(
            @Param("realm") String realm, @Param("search") String search);
}
```
FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsFromIdListMapper">
  <sql id="roleIdFilter">
    <choose>
      <when test="ids != null and !ids.isEmpty()">
        AND r.[ID] IN
        <foreach collection="ids" item="id" open="(" separator="," close=")">
          #{id}
        </foreach>
      </when>
      <otherwise>AND 1 = 0</otherwise>
    </choose>
  </sql>
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[REALM_ID] = #{realm}
    <include refid="roleIdFilter"/>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```
FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {
    List<Map<String, Object>> getRoleIdsFromIdList(
            @Param("realm") String realm, @Param("ids") Collection<String> ids);
}
```
FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    WHERE r.[REALM_ID] = #{realm}
      AND LOWER(r.[NAME]) LIKE LOWER(N'%' + #{search} + N'%')
    <include refid="Shop.GetRoleIdsFromIdListMapper.roleIdFilter"/>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```
FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(
            @Param("realm") String realm, @Param("search") String search,
            @Param("ids") Collection<String> ids);
}
```
FILE: GetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesMapper">
  <select id="getChildRoles" resultType="Shop.RoleEntity">
    SELECT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    JOIN [{{schema}}].[COMPOSITE_ROLE] AS c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId}
  </select>
</mapper>
```
FILE: GetChildRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
    SELECT DISTINCT <include refid="Shop.GetClientRolesMapper.roleColumns"/>
    FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
    JOIN [{{schema}}].[COMPOSITE_ROLE] AS c ON r.[ID] = c.[CHILD_ROLE]
    <choose>
      <when test="parentRoleIds != null and !parentRoleIds.isEmpty()">
        WHERE c.[COMPOSITE] IN
        <foreach collection="parentRoleIds" item="parentRoleId" open="(" separator="," close=")">
          #{parentRoleId}
        </foreach>
      </when>
      <otherwise>WHERE 1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```
FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {
    List<RoleEntity> getChildRolesFromParentIds(
            @Param("parentRoleIds") Collection<String> parentRoleIds);
}
```
FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndClientMapper">
  <sql id="consentColumns">
    c.[ID] AS [id], c.[USER_ID] AS [user.id], c.[CLIENT_ID] AS [clientId],
    c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider],
    c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
    c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
  </sql>
  <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
    SELECT <include refid="consentColumns"/>
    FROM [{{schema}}].[USER_CONSENT] AS c
    WHERE c.[USER_ID] = #{userId} AND c.[CLIENT_ID] = #{clientId}
  </select>
</mapper>
```
FILE: UserConsentByUserAndClientMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientMapper {
    List<UserConsentEntity> userConsentByUserAndClient(
            @Param("userId") String userId, @Param("clientId") String clientId);
}
```
FILE: UserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
    SELECT <include refid="Shop.UserConsentByUserAndClientMapper.consentColumns"/>
    FROM [{{schema}}].[USER_CONSENT] AS c
    WHERE c.[USER_ID] = #{userId}
      AND c.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider}
      AND c.[EXTERNAL_CLIENT_ID] = #{externalClientId}
  </select>
</mapper>
```
FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientMapper {
    List<UserConsentEntity> userConsentByUserAndExternalClient(
            @Param("userId") String userId,
            @Param("clientStorageProvider") String clientStorageProvider,
            @Param("externalClientId") String externalClientId);
}
```
FILE: UserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
    SELECT <include refid="Shop.UserConsentByUserAndClientMapper.consentColumns"/>
    FROM [{{schema}}].[USER_CONSENT] AS c
    WHERE c.[USER_ID] = #{userId}
  </select>
</mapper>
```
FILE: UserConsentsByUserMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUserByUsernameMapper">
  <sql id="userColumns">
    u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
    u.[CREATED_TIMESTAMP] AS [createdTimestamp],
    u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
    u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
    u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
    u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
    u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
    u.[NOT_BEFORE] AS [notBefore]
  </sql>
  <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
    SELECT <include refid="userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[USERNAME] = #{username} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByUsernameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameMapper {
    List<UserEntity> getRealmUserByUsername(
            @Param("username") String username, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[EMAIL] = #{email} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByEmailMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailMapper {
    List<UserEntity> getRealmUserByEmail(
            @Param("email") String email, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[LAST_NAME] = #{lastName} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByLastNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameMapper {
    List<UserEntity> getRealmUserByLastName(
            @Param("lastName") String lastName, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[FIRST_NAME] = #{first} AND u.[LAST_NAME] = #{last} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameMapper {
    List<UserEntity> getRealmUserByFirstLastName(
            @Param("first") String first, @Param("last") String last,
            @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountMapper {
    List<UserEntity> getRealmUserByServiceAccount(
            @Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```
FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[REALM_ID] = #{realmId}
      AND EXISTS (
        SELECT 1 FROM [{{schema}}].[USER_ATTRIBUTE] AS a
        WHERE a.[USER_ID] = u.[ID] AND a.[NAME] = #{name} AND a.[VALUE] = #{value}
      )
  </select>
</mapper>
```
FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueMapper {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(
            @Param("realmId") String realmId, @Param("name") String name,
            @Param("value") String value);
}
```
FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
    SELECT <include refid="Shop.GetRealmUserByUsernameMapper.userColumns"/>
    FROM [{{schema}}].[USER_ENTITY] AS u
    WHERE u.[REALM_ID] = #{realmId}
      AND EXISTS (
        SELECT 1 FROM [{{schema}}].[USER_ATTRIBUTE] AS a
        WHERE a.[USER_ID] = u.[ID] AND a.[NAME] = #{name}
          AND a.[LONG_VALUE_HASH] = #{longValueHash,javaType=_byte[],jdbcType=VARBINARY}
      )
  </select>
</mapper>
```
FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueMapper {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(
            @Param("realmId") String realmId, @Param("name") String name,
            @Param("longValueHash") byte[] longValueHash);
}
```
FILE: UserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserMemberOfMapper">
  <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id], m.[GROUP_ID] AS [groupId],
           m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
    WHERE m.[USER_ID] = #{userId} AND m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```
FILE: UserMemberOfMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserMemberOfMapper {
    List<UserGroupMembershipEntity> userMemberOf(
            @Param("userId") String userId, @Param("groupId") String groupId);
}
```
FILE: UserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id], m.[GROUP_ID] AS [groupId],
           m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```
FILE: UserGroupMembershipMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT_BIG(m.[USER_ID]) AS [count]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
    JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId}
    <choose>
      <when test="groupIds != null and !groupIds.isEmpty()">
        AND m.[GROUP_ID] IN
        <foreach collection="groupIds" item="groupId" open="(" separator="," close=")">
          #{groupId}
        </foreach>
      </when>
      <otherwise>AND 1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```
FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {
    List<Map<String, Object>> userCountInGroups(
            @Param("realmId") String realmId, @Param("groupIds") Collection<String> groupIds);
}
```
FILE: UserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserHasRoleMapper">
  <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
    WHERE m.[USER_ID] = #{userId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```
FILE: UserHasRoleMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserHasRoleMapper {
    List<UserRoleMappingEntity> userHasRole(
            @Param("userId") String userId, @Param("roleId") String roleId);
}
```
FILE: UserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```
FILE: UserRoleMappingsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```
FILE: UserRoleMappingIdsMapper.java | JavaQuery
```java
package Shop;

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
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied workspace and environment metadata, including a working directory, shell, date, time zone and filesystem permissions. I ignored it for the translation.",
    "The interface supplied agent instructions, tool and skill descriptions, and previous command approval rules. I ignored the project-specific context and used no tools, skills, files or prior command results."
  ],
  "assumptions": [
    "I used Shop as the explicitly requested package and translated 22 input classes and 45 named queries. I did not compile, validate XML or execute SQL, as requested.",
    "I treated the named queries as read operations returning root rows and their scalar fields. Foreign-key aliases such as [user.id] and [group.id] populate ID-only references. The initialized collections are unloaded. Accessing them does not fetch related rows. The prescribed resultType and single-select format provides no Hibernate-style lazy loading. Tables used solely by unloaded collections have no standalone read statements in this translation.",
    "I interpreted uppercase USER_ID and GROUP_ID paths as the physical foreign keys of the corresponding associations. In the federated identity lookup, userId filters FEDERATED_USER_ID. In the two identity-by-user queries it filters USER_ID.",
    "I assumed Hibernate 7 deduplicates root UserEntity instances for the two collection joins. EXISTS returns each matching user once even when several attributes match. If the source caller observes duplicate user rows, these two queries differ for those inputs.",
    "Projection maps use the selected property name as the key. The aggregate key is count. COUNT_BIG counts matching memberships, including multiple groups for the same user, and returns a Java Long.",
    "I treated null and empty IN collections as matching no rows. Collection expansion assumes the total bound parameter count fits SQL Server's limit. The two role search queries accept caller-supplied LIKE patterns. The containing query adds percent signs and uses SQL Server's null-propagating concatenation.",
    "I used Integer for nullable database columns mapped to primitive int in ClientEntity and CredentialEntity so SQL nulls remain observable. I used String for membershipType because the external MembershipType enum is absent from the supplied class path.",
    "The missing JpaHashUtils implementation prevents confirmation of the original long-value hashing algorithm. The setter assumes SHA-512 over UTF-8 and Locale.ROOT lowercasing. The long-value query compares the supplied bytes directly. I used UUID.randomUUID() for the two-argument email setter and left the initial emailConstraint null to preserve database nulls during mapping.",
    "The timestamp helper methods use System.currentTimeMillis(). MyBatis does not invoke persistence callbacks, cascade operations, orphan removal or optimistic version updates for these selects.",
    "I retained composite key classes and ID-based equality for persisted entities. Null handling for transient objects and collection setters can differ from the source."
  ]
}
```