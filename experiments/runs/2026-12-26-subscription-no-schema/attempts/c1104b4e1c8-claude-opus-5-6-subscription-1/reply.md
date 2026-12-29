FILE: ClientAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Table(name = "CLIENT_ATTRIBUTES", schema = "{{schema}}")
@Entity
@IdClass(ClientAttributeEntity.Key.class)
public class ClientAttributeEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    protected ClientEntity client;

    @Id
    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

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

    public static class Key implements Serializable {

        // the primary key of the referenced ClientEntity
        protected String client;

        protected String name;

        public Key() {
        }

        public Key(String client, String name) {
            this.client = client;
            this.name = name;
        }

        public String getClient() {
            return client;
        }

        public String getName() {
            return name;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (client != null ? !client.equals(key.client) : key.client != null) return false;
            if (name != null ? !name.equals(key.name) : key.name != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = client != null ? client.hashCode() : 0;
            result = 31 * result + (name != null ? name.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;

        ClientAttributeEntity key = (ClientAttributeEntity) o;

        if (client != null ? !client.getId().equals(key.client != null ? key.client.getId() : null) : key.client != null) return false;
        if (name != null ? !name.equals(key.name) : key.name != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = client != null ? client.getId().hashCode() : 0;
        result = 31 * result + (name != null ? name.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PrePersist;
import jakarta.persistence.PreUpdate;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "CLIENT", schema = "{{schema}}", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "CLIENT_ID"})})
public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

    @Id
    @Column(name = "ID", length = ID_MAX_LENGTH)
    private String id;
    @Column(name = "NAME")
    private String name;
    @Column(name = "DESCRIPTION")
    private String description;
    @Column(name = "CLIENT_ID")
    private String clientId;
    @Column(name = "ENABLED")
    private boolean enabled;
    @Column(name = "ALWAYS_DISPLAY_IN_CONSOLE")
    private boolean alwaysDisplayInConsole;
    @Column(name = "SECRET")
    private String secret;
    @Column(name = "REGISTRATION_TOKEN")
    private String registrationToken;
    @Column(name = "CLIENT_AUTHENTICATOR_TYPE")
    private String clientAuthenticatorType;
    @Column(name = "NOT_BEFORE")
    private int notBefore;
    @Column(name = "PUBLIC_CLIENT")
    private boolean publicClient;
    @Column(name = "PROTOCOL")
    private String protocol;
    @Column(name = "FRONTCHANNEL_LOGOUT")
    private boolean frontchannelLogout;
    @Column(name = "FULL_SCOPE_ALLOWED")
    private boolean fullScopeAllowed;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    @ElementCollection
    @Column(name = "VALUE")
    @CollectionTable(name = "WEB_ORIGINS", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "CLIENT_ID")})
    protected Set<String> webOrigins;

    @ElementCollection
    @Column(name = "VALUE")
    @CollectionTable(name = "REDIRECT_URIS", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "CLIENT_ID")})
    protected Set<String> redirectUris;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    protected Collection<ClientAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "SURROGATE_AUTH_REQUIRED")
    private boolean surrogateAuthRequired;

    @Column(name = "ROOT_URL")
    private String rootUrl;

    @Column(name = "BASE_URL")
    private String baseUrl;

    @Column(name = "MANAGEMENT_URL")
    private String managementUrl;

    @Column(name = "BEARER_ONLY")
    private boolean bearerOnly;

    @Column(name = "CONSENT_REQUIRED")
    private boolean consentRequired;

    @Column(name = "STANDARD_FLOW_ENABLED")
    private boolean standardFlowEnabled;

    @Column(name = "IMPLICIT_FLOW_ENABLED")
    private boolean implicitFlowEnabled;

    @Column(name = "DIRECT_ACCESS_GRANTS_ENABLED")
    private boolean directAccessGrantsEnabled;

    @Column(name = "SERVICE_ACCOUNTS_ENABLED")
    private boolean serviceAccountsEnabled;

    @Column(name = "NODE_REREG_TIMEOUT")
    private int nodeReRegistrationTimeout;

    @ElementCollection
    @Column(name = "ROLE_ID")
    @CollectionTable(name = "SCOPE_MAPPING", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "CLIENT_ID")})
    private Set<String> scopeMappingIds;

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

    @PrePersist
    public void updateTimestampsOnCreate() {
        long now = System.currentTimeMillis();
        if (createdTimestamp == null) {
            createdTimestamp = now;
        }
        if (lastModifiedTimestamp == null) {
            lastModifiedTimestamp = createdTimestamp;
        }
    }

    @PreUpdate
    public void updateLastModifiedTimestamp() {
        lastModifiedTimestamp = System.currentTimeMillis();
    }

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

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public Set<String> getWebOrigins() {
        if (webOrigins == null) {
            webOrigins = new HashSet<>();
        }
        return webOrigins;
    }

    public void setWebOrigins(Set<String> webOrigins) {
        this.webOrigins = webOrigins;
    }

    public Set<String> getRedirectUris() {
        if (redirectUris == null) {
            redirectUris = new HashSet<>();
        }
        return redirectUris;
    }

    public void setRedirectUris(Set<String> redirectUris) {
        this.redirectUris = redirectUris;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String clientAuthenticatorType) {
        this.clientAuthenticatorType = clientAuthenticatorType;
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

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean fullScopeAllowed) {
        this.fullScopeAllowed = fullScopeAllowed;
    }

    public Collection<ClientAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<ClientAttributeEntity> attributes) {
        this.attributes = attributes;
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

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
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
        if (scopeMappingIds == null) {
            scopeMappingIds = new HashSet<>();
        }
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    public void setScopeMapping(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ClientEntity)) return false;

        ClientEntity that = (ClientEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Table(name = "CLIENT_SCOPE_ATTRIBUTES", schema = "{{schema}}")
@Entity
@IdClass(ClientScopeAttributeEntity.Key.class)
public class ClientScopeAttributeEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", length = 2048)
    protected String value;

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

    public static class Key implements Serializable {

        // the primary key of the referenced ClientScopeEntity
        protected String clientScope;

        protected String name;

        public Key() {
        }

        public Key(String clientScope, String name) {
            this.clientScope = clientScope;
            this.name = name;
        }

        public String getClientScope() {
            return clientScope;
        }

        public String getName() {
            return name;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (clientScope != null ? !clientScope.equals(key.clientScope) : key.clientScope != null) return false;
            if (name != null ? !name.equals(key.name) : key.name != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScope != null ? clientScope.hashCode() : 0;
            result = 31 * result + (name != null ? name.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;

        ClientScopeAttributeEntity key = (ClientScopeAttributeEntity) o;

        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        if (name != null ? !name.equals(key.name) : key.name != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        result = 31 * result + (name != null ? name.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

/**
 * Binding between client and clientScope
 *
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Entity
@Table(name = "CLIENT_SCOPE_CLIENT", schema = "{{schema}}")
@IdClass(ClientScopeClientMappingEntity.Key.class)
public class ClientScopeClientMappingEntity {

    @Id
    @Column(name = "SCOPE_ID")
    protected String clientScopeId;

    @Id
    @Column(name = "CLIENT_ID")
    protected String clientId;

    @Column(name = "DEFAULT_SCOPE")
    protected boolean defaultScope;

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

    public static class Key implements Serializable {

        protected String clientScopeId;

        protected String clientId;

        public Key() {
        }

        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public String getClientScopeId() {
            return clientScopeId;
        }

        public String getClientId() {
            return clientId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (clientScopeId != null ? !clientScopeId.equals(key.getClientScopeId()) : key.getClientScopeId() != null) return false;
            if (clientId != null ? !clientId.equals(key.getClientId()) : key.getClientId() != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
            result = 31 * result + (clientId != null ? clientId.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;

        ClientScopeClientMappingEntity key = (ClientScopeClientMappingEntity) o;

        if (clientScopeId != null ? !clientScopeId.equals(key.getClientScopeId()) : key.getClientScopeId() != null) return false;
        if (clientId != null ? !clientId.equals(key.getClientId()) : key.getClientId() != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
        result = 31 * result + (clientId != null ? clientId.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "CLIENT_SCOPE", schema = "{{schema}}", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "NAME"})})
public class ClientScopeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;
    @Column(name = "NAME")
    private String name;
    @Column(name = "DESCRIPTION")
    private String description;
    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "PROTOCOL")
    private String protocol;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    protected Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();

    @ElementCollection
    @Column(name = "ROLE_ID")
    @CollectionTable(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "SCOPE_ID")})
    private Set<String> scopeMappingIds = new HashSet<>();

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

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
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ClientScopeEntity)) return false;

        ClientScopeEntity that = (ClientScopeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}")
@Entity
@IdClass(ClientScopeRoleMappingEntity.Key.class)
public class ClientScopeRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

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

    public static class Key implements Serializable {

        // the primary key of the referenced ClientScopeEntity
        protected String clientScope;

        // the primary key of the referenced RoleEntity
        protected String role;

        public Key() {
        }

        public Key(String clientScope, String role) {
            this.clientScope = clientScope;
            this.role = role;
        }

        public String getClientScope() {
            return clientScope;
        }

        public String getRole() {
            return role;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (clientScope != null ? !clientScope.equals(key.clientScope) : key.clientScope != null) return false;
            if (role != null ? !role.equals(key.role) : key.role != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScope != null ? clientScope.hashCode() : 0;
            result = 31 * result + (role != null ? role.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;

        ClientScopeRoleMappingEntity key = (ClientScopeRoleMappingEntity) o;

        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        if (role != null ? !role.getId().equals(key.role != null ? key.role.getId() : null) : key.role != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        result = 31 * result + (role != null ? role.getId().hashCode() : 0);
        return result;
    }

}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
/*
 * Copyright 2026 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * Manage composite role relations.
 * This used to be a @ManyToMany relation in RoleEntity, and before that there was a native query which lead to stale entities.
 * After those attempts, this is now a separate table that avoids iterating over a lot of parents their entries by applying a simple JPA deletion.
 */
@Entity
@Table(name = "COMPOSITE_ROLE", schema = "{{schema}}")
@IdClass(CompositeRoleEntity.Key.class)
public class CompositeRoleEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "COMPOSITE")
    private RoleEntity parentRole;

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CHILD_ROLE")
    private RoleEntity childRole;

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof CompositeRoleEntity that)) return false;

        return parentRole.equals(that.parentRole) && childRole.equals(that.childRole);
    }

    @Override
    public int hashCode() {
        return Objects.hash(childRole, parentRole);
    }

    public static class Key implements Serializable {

        // the primary keys of the referenced RoleEntity instances
        private String childRole;
        private String parentRole;

        public Key() {
        }

        public Key(String parentRole, String childRole) {
            this.childRole = childRole;
            this.parentRole = parentRole;
        }

        public String getChildRole() {
            return childRole;
        }

        public void setChildRole(String childRole) {
            this.childRole = childRole;
        }

        public String getParentRole() {
            return parentRole;
        }

        public void setParentRole(String parentRole) {
            this.parentRole = parentRole;
        }

        @Override
        public boolean equals(Object o) {
            if (!(o instanceof Key key)) return false;
            return Objects.equals(childRole, key.childRole) && Objects.equals(parentRole, key.parentRole);
        }

        @Override
        public int hashCode() {
            return Objects.hash(childRole, parentRole);
        }
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Version;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "CREDENTIAL", schema = "{{schema}}")
@Entity
public class CredentialEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "TYPE")
    protected String type;

    @Column(name = "USER_LABEL")
    protected String userLabel;

    @Column(name = "CREATED_DATE")
    protected Long createdDate;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "SECRET_DATA")
    protected String secretData;

    @Column(name = "CREDENTIAL_DATA")
    protected String credentialData;

    @Column(name = "PRIORITY")
    protected int priority;

    @Deprecated // Needed just for backwards compatibility when migrating old credentials
    @Column(name = "SALT")
    protected byte[] salt;

    @Version
    @Column(name = "VERSION")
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

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    @Deprecated
    public byte[] getSalt() {
        return salt;
    }

    @Deprecated
    public void setSalt(byte[] salt) {
        this.salt = salt;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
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

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof CredentialEntity)) return false;

        CredentialEntity that = (CredentialEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "FEDERATED_IDENTITY", schema = "{{schema}}")
@Entity
@IdClass(FederatedIdentityEntity.Key.class)
public class FederatedIdentityEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    private UserEntity user;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Id
    @Column(name = "IDENTITY_PROVIDER")
    protected String identityProvider;
    @Column(name = "FEDERATED_USER_ID")
    protected String userId;
    @Column(name = "FEDERATED_USERNAME")
    protected String userName;

    @Column(name = "TOKEN")
    protected String token;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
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

    public void setToken(String token) {
        this.token = token;
    }

    public String getToken() {
        return token;
    }

    public static class Key implements Serializable {

        // the primary key of the referenced UserEntity
        protected String user;

        protected String identityProvider;

        public Key() {
        }

        public Key(String user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public String getUser() {
            return user;
        }

        public String getIdentityProvider() {
            return identityProvider;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null)
                return false;
            if (user != null ? !user.equals(key.user) : key.user != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user != null ? user.hashCode() : 0;
            result = 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
            return result;
        }

        @Override
        public String toString() {
            return "FederatedIdentityEntity.Key [user=" + user + ", identityProvider=" + identityProvider + "]";
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof FederatedIdentityEntity)) return false;

        FederatedIdentityEntity key = (FederatedIdentityEntity) o;

        if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null)
            return false;
        if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        result = 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
        return result;
    }

}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "GROUP_ATTRIBUTE", schema = "{{schema}}")
@Entity
public class GroupAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Column(name = "NAME")
    protected String name;
    @Column(name = "VALUE")
    protected String value;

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

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
        this.group = group;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupAttributeEntity)) return false;

        GroupAttributeEntity that = (GroupAttributeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: GroupEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "KEYCLOAK_GROUP", schema = "{{schema}}",
        uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "PARENT_GROUP", "NAME"})}
)
public class GroupEntity {

    /**
     * ID set in the PARENT column to mark the group as top level.
     */
    public static String TOP_PARENT_ID = " ";

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "DESCRIPTION")
    protected String description;

    @Column(name = "PARENT_GROUP")
    private String parentId;

    @Column(name = "REALM_ID")
    private String realm;

    @Column(name = "TYPE")
    private int type;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    /**
     * In case of a group of the type ORGANIZATION,
     * this points to the Organization that owns this group
     */
    @Column(name = "ORG_ID")
    private String organizationId;

    @OneToMany(
            cascade = CascadeType.REMOVE,
            orphanRemoval = true, mappedBy = "group")
    protected Collection<GroupAttributeEntity> attributes = new LinkedList<>();

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Collection<GroupAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<GroupAttributeEntity> attributes) {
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupEntity)) return false;

        GroupEntity that = (GroupEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "GROUP_ROLE_MAPPING", schema = "{{schema}}")
@Entity
@IdClass(GroupRoleMappingEntity.Key.class)
public class GroupRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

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

    public static class Key implements Serializable {

        // the primary key of the referenced GroupEntity
        protected String group;

        protected String roleId;

        public Key() {
        }

        public Key(String group, String roleId) {
            this.group = group;
            this.roleId = roleId;
        }

        public String getGroup() {
            return group;
        }

        public String getRoleId() {
            return roleId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (!roleId.equals(key.roleId)) return false;
            if (!group.equals(key.group)) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = group.hashCode();
            result = 31 * result + roleId.hashCode();
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupRoleMappingEntity)) return false;

        GroupRoleMappingEntity key = (GroupRoleMappingEntity) o;

        if (!roleId.equals(key.roleId)) return false;
        if (!group.equals(key.group)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = group.hashCode();
        result = 31 * result + roleId.hashCode();
        return result;
    }

}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "PROTOCOL_MAPPER", schema = "{{schema}}")
public class ProtocolMapperEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "PROTOCOL")
    protected String protocol;
    @Column(name = "PROTOCOL_MAPPER_NAME")
    protected String protocolMapper;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    private ClientEntity client;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_SCOPE_ID")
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ProtocolMapperEntity)) return false;

        ProtocolMapperEntity that = (ProtocolMapperEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2018 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:leon.graser@bosch-si.com">Leon Graser</a>
 */
@Table(name = "ROLE_ATTRIBUTE", schema = "{{schema}}")
@Entity
public class RoleAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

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

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
    }

    @Override
    public boolean equals(Object o) {
        boolean result = false;

        if (o instanceof RoleAttributeEntity) {
            RoleAttributeEntity otherRole = (RoleAttributeEntity) o;
            result = id.equals(otherRole.id);
        }

        return result;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.util.LinkedList;
import java.util.List;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.eclipse.persistence.annotations.BatchFetch;
import org.eclipse.persistence.annotations.BatchFetchType;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "KEYCLOAK_ROLE", schema = "{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"NAME", "CLIENT_REALM_CONSTRAINT"})
})
public class RoleEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME")
    private String name;
    @Column(name = "DESCRIPTION")
    private String description;

    // hax! couldn't get constraint to work properly
    @Column(name = "REALM_ID")
    private String realmId;

    @Column(name = "CLIENT_ROLE")
    private boolean clientRole;

    @Column(name = "CLIENT")
    private String clientId;

    // Hack to ensure that either name+client or name+realm are unique. Needed due to MS-SQL as it don't allow multiple NULL values in the column, which is part of constraint
    @Column(name = "CLIENT_REALM_CONSTRAINT", length = 36)
    private String clientRealmConstraint;

    // Explicitly not using orphanRemoval: the removal is handled manually, while elements
    // are still removed from the entity's collection in a manual way.
    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy = "role")
    @BatchFetch(value = BatchFetchType.IN, size = 20)
    protected List<RoleAttributeEntity> attributes = new LinkedList<>();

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
        this.clientRealmConstraint = realmId;
    }

    public List<RoleAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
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
        this.clientRealmConstraint = clientId;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String clientRealmConstraint) {
        this.clientRealmConstraint = clientRealmConstraint;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof RoleEntity)) return false;

        RoleEntity that = (RoleEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "USER_ATTRIBUTE", schema = "{{schema}}")
@Entity
public class UserAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "NAME")
    protected String name;
    @Column(name = "VALUE")
    protected String value;

    @Column(name = "LONG_VALUE_HASH")
    private byte[] longValueHash;
    @Column(name = "LONG_VALUE_HASH_LOWER_CASE")
    private byte[] longValueHashLowerCase;
    @Column(name = "LONG_VALUE")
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
        if (value != null && longValue != null) {
            throw new IllegalStateException(String.format("User with id %s should not have set both `value` and `longValue` for attribute %s.", user.getId(), name));
        }
        return value != null ? value : longValue;
    }

    public void setValue(String value) {
        if (value == null) {
            this.value = null;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        } else if (value.length() > 255) {
            this.value = null;
            this.longValue = value;
            this.longValueHash = sha512(value);
            this.longValueHashLowerCase = sha512(value.toLowerCase());
        } else {
            this.value = value;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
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

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    // stands in for org.keycloak.storage.jpa.JpaHashUtils, which is not on the class path
    private static byte[] sha512(String text) {
        try {
            return MessageDigest.getInstance("SHA-512").digest(text.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserAttributeEntity)) return false;

        UserAttributeEntity that = (UserAttributeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Entity
@Table(name = "USER_CONSENT_CLIENT_SCOPE", schema = "{{schema}}")
@IdClass(UserConsentClientScopeEntity.Key.class)
public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_CONSENT_ID")
    protected UserConsentEntity userConsent;

    @Id
    @Column(name = "SCOPE_ID")
    protected String scopeId;

    @Id
    @Column(name = "PARAMETER")
    protected String parameter;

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

    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter)
                ? null
                : parameter);
    }

    public void setParameter(String parameter) {
        this.parameter = parameter == null
                ? NOT_AVAILABLE_PARAM
                : parameter;
    }

    private Key toKey() {
        return new Key(userConsent != null ? userConsent.getId() : null, scopeId, parameter);
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserConsentClientScopeEntity)) return false;

        UserConsentClientScopeEntity that = (UserConsentClientScopeEntity) o;
        return toKey().equals(that.toKey());
    }

    @Override
    public int hashCode() {
        return toKey().hashCode();
    }

    public static class Key implements Serializable {

        // the primary key of the referenced UserConsentEntity
        protected String userConsent;

        protected String scopeId;

        protected String parameter;

        public Key() {
        }

        public Key(String userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public String getUserConsent() {
            return userConsent;
        }

        public String getScopeId() {
            return scopeId;
        }

        public String getParameter() {
            return parameter;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (userConsent != null ? !userConsent.equals(key.userConsent) : key.userConsent != null) return false;
            if (scopeId != null ? !scopeId.equals(key.scopeId) : key.scopeId != null) return false;
            if (parameter != null ? !parameter.equals(key.parameter) : key.parameter != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = userConsent != null ? userConsent.hashCode() : 0;
            result = 31 * result + (scopeId != null ? scopeId.hashCode() : 0);
            result = 31 * result + (parameter != null ? parameter.hashCode() : 0);
            return result;
        }
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Entity
@Table(name = "USER_CONSENT", schema = "{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"USER_ID", "CLIENT_ID"})
})
public class UserConsentEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "CLIENT_ID")
    protected String clientId;

    @Column(name = "CLIENT_STORAGE_PROVIDER")
    protected String clientStorageProvider;

    @Column(name = "EXTERNAL_CLIENT_ID")
    protected String externalClientId;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "userConsent")
    Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();

    @Column(name = "CREATED_DATE")
    private Long createdDate;

    @Column(name = "LAST_UPDATED_DATE")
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

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        if (grantedClientScopes == null) {
            grantedClientScopes = new LinkedList<>();
        }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserConsentEntity)) return false;

        UserConsentEntity that = (UserConsentEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;
import java.util.UUID;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.eclipse.persistence.annotations.BatchFetch;
import org.eclipse.persistence.annotations.BatchFetchType;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "USER_ENTITY", schema = "{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"REALM_ID", "USERNAME"}),
        @UniqueConstraint(columnNames = {"REALM_ID", "EMAIL_CONSTRAINT"})
})
public class UserEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "USERNAME")
    protected String username;
    @Column(name = "FIRST_NAME")
    protected String firstName;
    @Column(name = "CREATED_TIMESTAMP")
    protected Long createdTimestamp;
    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    protected Long lastModifiedTimestamp;
    @Column(name = "LAST_NAME")
    protected String lastName;
    @Column(name = "EMAIL")
    protected String email;
    @Column(name = "ENABLED")
    protected boolean enabled;
    @Column(name = "EMAIL_VERIFIED")
    protected boolean emailVerified;

    // This is necessary to be able to dynamically switch unique email constraints on and off in the realm settings
    @Column(name = "EMAIL_CONSTRAINT")
    protected String emailConstraint = UUID.randomUUID().toString();

    @Column(name = "REALM_ID")
    protected String realmId;

    // Explicitly not using orphanRemoval: the removal is handled manually, while elements
    // are still removed from the entity's collection in a manual way.
    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy = "user")
    @BatchFetch(value = BatchFetchType.IN, size = 20)
    protected Collection<UserAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    @BatchFetch(value = BatchFetchType.IN, size = 20)
    protected Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    @BatchFetch(value = BatchFetchType.IN, size = 20)
    protected Collection<CredentialEntity> credentials = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    @BatchFetch(value = BatchFetchType.IN, size = 20)
    protected Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();

    @Column(name = "FEDERATION_LINK")
    protected String federationLink;

    @Column(name = "SERVICE_ACCOUNT_CLIENT_LINK")
    protected String serviceAccountClientLink;

    @Column(name = "NOT_BEFORE")
    protected int notBefore;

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

    public void setCreatedTimestamp(Long timestamp) {
        createdTimestamp = timestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long timestamp) {
        lastModifiedTimestamp = timestamp;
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

    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? UUID.randomUUID().toString() : email;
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
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<UserAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        if (requiredActions == null) {
            requiredActions = new LinkedList<>();
        }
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
        if (credentials == null) {
            credentials = new LinkedList<>();
        }
        return credentials;
    }

    public void setCredentials(Collection<CredentialEntity> credentials) {
        this.credentials = credentials;
    }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        if (federatedIdentities == null) {
            federatedIdentities = new LinkedList<>();
        }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserEntity)) return false;

        UserEntity that = (UserEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "USER_GROUP_MEMBERSHIP", schema = "{{schema}}")
@Entity
@IdClass(UserGroupMembershipEntity.Key.class)
public class UserGroupMembershipEntity {

    /**
     * Stands in for org.keycloak.representations.idm.MembershipType, which is not on the class path.
     */
    public enum MembershipType {
        UNMANAGED,
        MANAGED
    }

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "GROUP_ID")
    protected String groupId;

    @Column(name = "MEMBERSHIP_TYPE")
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

    public MembershipType getMembershipType() {
        return MembershipType.valueOf(membershipType);
    }

    public void setMembershipType(MembershipType membershipType) {
        this.membershipType = membershipType.toString();
    }

    public static class Key implements Serializable {

        // the primary key of the referenced UserEntity
        protected String user;

        protected String groupId;

        public Key() {
        }

        public Key(String user, String groupId) {
            this.user = user;
            this.groupId = groupId;
        }

        public String getUser() {
            return user;
        }

        public String getGroupId() {
            return groupId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (!groupId.equals(key.groupId)) return false;
            if (!user.equals(key.user)) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user.hashCode();
            result = 31 * result + groupId.hashCode();
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserGroupMembershipEntity)) return false;

        UserGroupMembershipEntity key = (UserGroupMembershipEntity) o;

        if (!groupId.equals(key.groupId)) return false;
        if (!user.equals(key.user)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        result = 31 * result + groupId.hashCode();
        return result;
    }

}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name = "USER_REQUIRED_ACTION", schema = "{{schema}}")
@IdClass(UserRequiredActionEntity.Key.class)
public class UserRequiredActionEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "REQUIRED_ACTION")
    protected String action;

    public String getAction() {
        return action;
    }

    public void setAction(String action) {
        this.action = action;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public static class Key implements Serializable {

        // the primary key of the referenced UserEntity
        protected String user;

        protected String action;

        public Key() {
        }

        public Key(String user, String action) {
            this.user = user;
            this.action = action;
        }

        public String getUser() {
            return user;
        }

        public String getAction() {
            return action;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (action != key.action) return false;
            if (user != null ? !user.equals(key.user) : key.user != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user != null ? user.hashCode() : 0;
            result = 31 * result + (action != null ? action.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserRequiredActionEntity)) return false;

        UserRequiredActionEntity key = (UserRequiredActionEntity) o;

        if (action != key.action) return false;
        if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        result = 31 * result + (action != null ? action.hashCode() : 0);
        return result;
    }

}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 * Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 * This file was modified from its original: mapped for EclipseLink.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name = "USER_ROLE_MAPPING", schema = "{{schema}}")
@Entity
@IdClass(UserRoleMappingEntity.Key.class)
public class UserRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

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

    public static class Key implements Serializable {

        // the primary key of the referenced UserEntity
        protected String user;

        protected String roleId;

        public Key() {
        }

        public Key(String user, String roleId) {
            this.user = user;
            this.roleId = roleId;
        }

        public String getUser() {
            return user;
        }

        public String getRoleId() {
            return roleId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (!roleId.equals(key.roleId)) return false;
            if (!user.equals(key.user)) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user.hashCode();
            result = 31 * result + roleId.hashCode();
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserRoleMappingEntity)) return false;

        UserRoleMappingEntity key = (UserRoleMappingEntity) o;

        if (!roleId.equals(key.roleId)) return false;
        if (!user.equals(key.user)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        result = 31 * result + roleId.hashCode();
        return result;
    }

}
```

FILE: GetClientById.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientById {

    public static TypedQuery<ClientEntity> getClientById(EntityManager em, String id, String realm) {
        String jpql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        return em.createQuery(jpql, ClientEntity.class)
                .setParameter("id", id)
                .setParameter("realm", realm);
    }
}
```

FILE: GetClientById.jpql | JpqlQuery
```sql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAlwaysDisplayInConsoleClients {

    public static Query getAlwaysDisplayInConsoleClients(EntityManager em, String realm) {
        String jpql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return em.createQuery(jpql)
                .setParameter("realm", realm);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.jpql | JpqlQuery
```sql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindClientIdByClientId {

    public static Query findClientIdByClientId(EntityManager em, String clientId, String realm) {
        String jpql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("clientId", clientId)
                .setParameter("realm", realm);
    }
}
```

FILE: FindClientIdByClientId.jpql | JpqlQuery
```sql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindClientByClientId {

    public static TypedQuery<ClientEntity> findClientByClientId(EntityManager em, String clientId, String realm) {
        String jpql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return em.createQuery(jpql, ClientEntity.class)
                .setParameter("clientId", clientId)
                .setParameter("realm", realm);
    }
}
```

FILE: FindClientByClientId.jpql | JpqlQuery
```sql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ClientScopeClientMappingIdsByClient {

    public static Query clientScopeClientMappingIdsByClient(EntityManager em, String clientId, Boolean defaultScope) {
        String jpql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return em.createQuery(jpql)
                .setParameter("clientId", clientId)
                .setParameter("defaultScope", defaultScope);
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.jpql | JpqlQuery
```sql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientScopeIds {

    public static Query getClientScopeIds(EntityManager em, String realm) {
        String jpql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("realm", realm);
    }
}
```

FILE: GetClientScopeIds.jpql | JpqlQuery
```sql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocol.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientScopesByProtocol {

    public static TypedQuery<ClientScopeEntity> getClientScopesByProtocol(EntityManager em, String realm, String protocol) {
        String jpql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return em.createQuery(jpql, ClientScopeEntity.class)
                .setParameter("realm", realm)
                .setParameter("protocol", protocol);
    }
}
```

FILE: GetClientScopesByProtocol.jpql | JpqlQuery
```sql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CredentialByUser {

    public static TypedQuery<CredentialEntity> credentialByUser(EntityManager em, String userId) {
        String jpql = "select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        return em.createQuery(jpql, CredentialEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: CredentialByUser.jpql | JpqlQuery
```sql
select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: FindFederatedIdentityByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindFederatedIdentityByUser {

    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUser(EntityManager em, String userId) {
        String jpql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        return em.createQuery(jpql, FederatedIdentityEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: FindFederatedIdentityByUser.jpql | JpqlQuery
```sql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindFederatedIdentityByUserAndProvider {

    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(EntityManager em, String userId, String identityProvider) {
        String jpql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return em.createQuery(jpql, FederatedIdentityEntity.class)
                .setParameter("userId", userId)
                .setParameter("identityProvider", identityProvider);
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.jpql | JpqlQuery
```sql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindUserByFederatedIdentityAndRealm {

    public static TypedQuery<UserEntity> findUserByFederatedIdentityAndRealm(EntityManager em, String realmId, String identityProvider, String userId) {
        String jpql = "select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user = u and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("identityProvider", identityProvider)
                .setParameter("userId", userId);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.jpql | JpqlQuery
```sql
select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user = u and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetGroupAttributesByNameAndValue {

    public static TypedQuery<GroupAttributeEntity> getGroupAttributesByNameAndValue(EntityManager em, String name, String value) {
        String jpql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return em.createQuery(jpql, GroupAttributeEntity.class)
                .setParameter("name", name)
                .setParameter("value", value);
    }
}
```

FILE: GetGroupAttributesByNameAndValue.jpql | JpqlQuery
```sql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParent.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetGroupIdsByParent {

    public static Query getGroupIdsByParent(EntityManager em, String realm, String parent) {
        String jpql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("parent", parent);
    }
}
```

FILE: GetGroupIdsByParent.jpql | JpqlQuery
```sql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: GetChildGroupIdsByParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetChildGroupIdsByParentIds {

    // Bound in place of an empty collection, for which EclipseLink would write "IN ()".
    // It is longer than the 36 characters of the column, so it matches no row.
    private static final List<String> NO_MATCH = List.of("no-identifier-of-this-value-exists-in-any-table");

    public static Query getChildGroupIdsByParentIds(EntityManager em, String realm, Collection<String> parentIds) {
        String jpql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("parentIds", parentIds.isEmpty() ? NO_MATCH : parentIds);
    }
}
```

FILE: GetChildGroupIdsByParentIds.jpql | JpqlQuery
```sql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
```

FILE: GroupHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GroupHasRole {

    public static TypedQuery<GroupRoleMappingEntity> groupHasRole(EntityManager em, String groupId, String roleId) {
        String jpql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return em.createQuery(jpql, GroupRoleMappingEntity.class)
                .setParameter("groupId", groupId)
                .setParameter("roleId", roleId);
    }
}
```

FILE: GroupHasRole.jpql | JpqlQuery
```sql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GroupRoleMappings {

    public static TypedQuery<GroupRoleMappingEntity> groupRoleMappings(EntityManager em, String groupId) {
        String jpql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return em.createQuery(jpql, GroupRoleMappingEntity.class)
                .setParameter("groupId", groupId);
    }
}
```

FILE: GroupRoleMappings.jpql | JpqlQuery
```sql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GroupRoleMappingIds {

    public static Query groupRoleMappingIds(EntityManager em, String groupId) {
        String jpql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return em.createQuery(jpql)
                .setParameter("groupId", groupId);
    }
}
```

FILE: GroupRoleMappingIds.jpql | JpqlQuery
```sql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoles {

    public static TypedQuery<RoleEntity> getClientRoles(EntityManager em, String client) {
        String jpql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoles.jpql | JpqlQuery
```sql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientRoleIds {

    public static Query getClientRoleIds(EntityManager em, String client) {
        String jpql = "select role.id from RoleEntity role where role.clientId = :client";
        return em.createQuery(jpql)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoleIds.jpql | JpqlQuery
```sql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoleByName {

    public static TypedQuery<RoleEntity> getClientRoleByName(EntityManager em, String name, String client) {
        String jpql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("name", name)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoleByName.jpql | JpqlQuery
```sql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientRoleIdByName {

    public static Query getClientRoleIdByName(EntityManager em, String name, String client) {
        String jpql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return em.createQuery(jpql)
                .setParameter("name", name)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoleIdByName.jpql | JpqlQuery
```sql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchForClientRoles {

    public static TypedQuery<RoleEntity> searchForClientRoles(EntityManager em, String client, String search) {
        String jpql = "select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("client", client)
                .setParameter("search", search);
    }
}
```

FILE: SearchForClientRoles.jpql | JpqlQuery
```sql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: GetRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmRoles {

    public static TypedQuery<RoleEntity> getRealmRoles(EntityManager em, String realm) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoles.jpql | JpqlQuery
```sql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRealmRoleIds {

    public static Query getRealmRoleIds(EntityManager em, String realm) {
        String jpql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleIds.jpql | JpqlQuery
```sql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmRoleByName {

    public static TypedQuery<RoleEntity> getRealmRoleByName(EntityManager em, String name, String realm) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("name", name)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleByName.jpql | JpqlQuery
```sql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRealmRoleIdByName {

    public static Query getRealmRoleIdByName(EntityManager em, String name, String realm) {
        String jpql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("name", name)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleIdByName.jpql | JpqlQuery
```sql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchForRealmRoles {

    public static TypedQuery<RoleEntity> searchForRealmRoles(EntityManager em, String realm, String search) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("realm", realm)
                .setParameter("search", search);
    }
}
```

FILE: SearchForRealmRoles.jpql | JpqlQuery
```sql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: GetRoleIdsFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsFromIdList {

    // Bound in place of an empty collection, for which EclipseLink would write "IN ()".
    // It is longer than the 36 characters of the column, so it matches no row.
    private static final List<String> NO_MATCH = List.of("no-identifier-of-this-value-exists-in-any-table");

    public static Query getRoleIdsFromIdList(EntityManager em, String realm, Collection<String> ids) {
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("ids", ids.isEmpty() ? NO_MATCH : ids);
    }
}
```

FILE: GetRoleIdsFromIdList.jpql | JpqlQuery
```sql
select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
```

FILE: GetRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsByNameContainingFromIdList {

    // Bound in place of an empty collection, for which EclipseLink would write "IN ()".
    // It is longer than the 36 characters of the column, so it matches no row.
    private static final List<String> NO_MATCH = List.of("no-identifier-of-this-value-exists-in-any-table");

    public static Query getRoleIdsByNameContainingFromIdList(EntityManager em, String realm, String search, Collection<String> ids) {
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in :ids order by role.name ASC";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("search", search)
                .setParameter("ids", ids.isEmpty() ? NO_MATCH : ids);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.jpql | JpqlQuery
```sql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in :ids order by role.name ASC
```

FILE: GetChildRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRoles {

    public static TypedQuery<RoleEntity> getChildRoles(EntityManager em, String parentRoleId) {
        String jpql = "select r from CompositeRoleEntity c join c.childRole r where c.parentRole.id = :parentRoleId";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: GetChildRoles.jpql | JpqlQuery
```sql
select r from CompositeRoleEntity c join c.childRole r where c.parentRole.id = :parentRoleId
```

FILE: GetChildRolesFromParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRolesFromParentIds {

    // Bound in place of an empty collection, for which EclipseLink would write "IN ()".
    // It is longer than the 36 characters of the column, so it matches no row.
    private static final List<String> NO_MATCH = List.of("no-identifier-of-this-value-exists-in-any-table");

    public static TypedQuery<RoleEntity> getChildRolesFromParentIds(EntityManager em, Collection<String> parentRoleIds) {
        String jpql = "select distinct r from CompositeRoleEntity c join c.childRole r where c.parentRole.id in :parentRoleIds";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("parentRoleIds", parentRoleIds.isEmpty() ? NO_MATCH : parentRoleIds);
    }
}
```

FILE: GetChildRolesFromParentIds.jpql | JpqlQuery
```sql
select distinct r from CompositeRoleEntity c join c.childRole r where c.parentRole.id in :parentRoleIds
```

FILE: UserConsentByUserAndClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentByUserAndClient {

    public static TypedQuery<UserConsentEntity> userConsentByUserAndClient(EntityManager em, String userId, String clientId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return em.createQuery(jpql, UserConsentEntity.class)
                .setParameter("userId", userId)
                .setParameter("clientId", clientId);
    }
}
```

FILE: UserConsentByUserAndClient.jpql | JpqlQuery
```sql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentByUserAndExternalClient {

    public static TypedQuery<UserConsentEntity> userConsentByUserAndExternalClient(EntityManager em, String userId, String clientStorageProvider, String externalClientId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        return em.createQuery(jpql, UserConsentEntity.class)
                .setParameter("userId", userId)
                .setParameter("clientStorageProvider", clientStorageProvider)
                .setParameter("externalClientId", externalClientId);
    }
}
```

FILE: UserConsentByUserAndExternalClient.jpql | JpqlQuery
```sql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentsByUser {

    public static TypedQuery<UserConsentEntity> userConsentsByUser(EntityManager em, String userId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return em.createQuery(jpql, UserConsentEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: UserConsentsByUser.jpql | JpqlQuery
```sql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: GetRealmUserByUsername.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByUsername {

    public static TypedQuery<UserEntity> getRealmUserByUsername(EntityManager em, String username, String realmId) {
        String jpql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("username", username)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByUsername.jpql | JpqlQuery
```sql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmail.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByEmail {

    public static TypedQuery<UserEntity> getRealmUserByEmail(EntityManager em, String email, String realmId) {
        String jpql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("email", email)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByEmail.jpql | JpqlQuery
```sql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByLastName {

    public static TypedQuery<UserEntity> getRealmUserByLastName(EntityManager em, String lastName, String realmId) {
        String jpql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("lastName", lastName)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByLastName.jpql | JpqlQuery
```sql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByFirstLastName {

    public static TypedQuery<UserEntity> getRealmUserByFirstLastName(EntityManager em, String first, String last, String realmId) {
        String jpql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("first", first)
                .setParameter("last", last)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByFirstLastName.jpql | JpqlQuery
```sql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccount.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByServiceAccount {

    public static TypedQuery<UserEntity> getRealmUserByServiceAccount(EntityManager em, String clientInternalId, String realmId) {
        String jpql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("clientInternalId", clientInternalId)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByServiceAccount.jpql | JpqlQuery
```sql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUsersByAttributeNameAndValue {

    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndValue(EntityManager em, String realmId, String name, String value) {
        String jpql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("name", name)
                .setParameter("value", value);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.jpql | JpqlQuery
```sql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUsersByAttributeNameAndLongValue {

    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndLongValue(EntityManager em, String realmId, String name, byte[] longValueHash) {
        String jpql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("name", name)
                .setParameter("longValueHash", longValueHash);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.jpql | JpqlQuery
```sql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserMemberOf.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserMemberOf {

    public static TypedQuery<UserGroupMembershipEntity> userMemberOf(EntityManager em, String userId, String groupId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return em.createQuery(jpql, UserGroupMembershipEntity.class)
                .setParameter("userId", userId)
                .setParameter("groupId", groupId);
    }
}
```

FILE: UserMemberOf.jpql | JpqlQuery
```sql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembership.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserGroupMembership {

    public static TypedQuery<UserGroupMembershipEntity> userGroupMembership(EntityManager em, String userId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return em.createQuery(jpql, UserGroupMembershipEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: UserGroupMembership.jpql | JpqlQuery
```sql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroups.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class UserCountInGroups {

    // Bound in place of an empty collection, for which EclipseLink would write "IN ()".
    // It is longer than the 36 characters of the column, so it matches no row.
    private static final List<String> NO_MATCH = List.of("no-identifier-of-this-value-exists-in-any-table");

    public static Query userCountInGroups(EntityManager em, String realmId, Collection<String> groupIds) {
        String jpql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds";
        return em.createQuery(jpql)
                .setParameter("realmId", realmId)
                .setParameter("groupIds", groupIds.isEmpty() ? NO_MATCH : groupIds);
    }
}
```

FILE: UserCountInGroups.jpql | JpqlQuery
```sql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
```

FILE: UserHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserHasRole {

    public static TypedQuery<UserRoleMappingEntity> userHasRole(EntityManager em, String userId, String roleId) {
        String jpql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        return em.createQuery(jpql, UserRoleMappingEntity.class)
                .setParameter("userId", userId)
                .setParameter("roleId", roleId);
    }
}
```

FILE: UserHasRole.jpql | JpqlQuery
```sql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserRoleMappings {

    public static TypedQuery<UserRoleMappingEntity> userRoleMappings(EntityManager em, String userId) {
        String jpql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return em.createQuery(jpql, UserRoleMappingEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: UserRoleMappings.jpql | JpqlQuery
```sql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class UserRoleMappingIds {

    public static Query userRoleMappingIds(EntityManager em, String userId) {
        String jpql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: UserRoleMappingIds.jpql | JpqlQuery
```sql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general agent instructions, including one on how to state time estimates; not used for the translation",
    "Environment description supplied by the interface: working directory, operating system, shell, current date, model name; only the model name was used, for this report",
    "The user's e-mail address, supplied by the interface as a reminder; ignored and not reproduced here"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and Jakarta Persistence only.",
    "The paths USER_ID and GROUP_ID in the source queries (link.USER_ID, m.USER_ID, m.GROUP_ID) name no mapped property. They are read as the foreign key column of the association 'user' or 'group' and written as user.id and group.id; their parameters are Strings.",
    "In findUserByFederatedIdentityAndRealm the condition link.USER_ID = u.id is written as link.user = u, and the EXISTS subquery selects link.identityProvider instead of the entity with its composite key; EXISTS is not affected by the selected item.",
    "getChildRoles and getChildRolesFromParentIds join an unrelated entity with ON in the source. They are written as a join over the association CompositeRoleEntity.childRole, which gives the same rows with the same multiplicity.",
    "The IdClass types (Key) hold the primary key of the referenced entity (String) instead of the entity, because Jakarta Persistence and EclipseLink require that for an @Id @ManyToOne. The names of the Key properties are unchanged; the types of their constructor parameters and getters changed accordingly.",
    "@NamedQueries were removed from the entities: every named query is now a query class whose method has the name of the source query, and whose class and file have that name with an upper-case first letter.",
    "@Access(AccessType.PROPERTY) on the id fields was removed. It only avoided loading a Hibernate proxy; all entities use field access throughout.",
    "@Nationalized was removed: the driver sends every String parameter as Unicode by default and reads nvarchar columns as String.",
    "@Fetch(FetchMode.SELECT) with @BatchSize(size = 20) became @BatchFetch(value = BatchFetchType.IN, size = 20). This concerns the loading of the collections only, not the rows of the queries.",
    "FetchType.LAZY is kept on the @ManyToOne associations, but with weaving off EclipseLink loads them eagerly with additional SELECT statements. The query results do not change. The rows referenced by foreign keys are assumed to exist.",
    "Keycloak classes outside the input are not on the class path and were replaced: Time.currentTimeMillis() by System.currentTimeMillis() (without Keycloak's adjustable offset), KeycloakModelUtils.generateId() by UUID.randomUUID().toString(), JpaHashUtils by SHA-512 over the UTF-8 bytes of the value or of its lower-case form, and MembershipType by a nested enum with the constants UNMANAGED and MANAGED. The hash algorithm and the enum constants come from memory of Keycloak.",
    "Accessors were added where a mapped field had none: ClientEntity.setCreatedTimestamp, setLastModifiedTimestamp and setScopeMappingIds; CredentialEntity.getVersion and setVersion; UserAttributeEntity getters and setters for longValue, longValueHash and longValueHashLowerCase; UserEntity.setEmail(String), which sets only the e-mail. The accessors of the source with special behaviour are kept (getValue, getParameter returning Optional, getMembershipType).",
    "Collection parameters (parentIds, ids, parentRoleIds, groupIds) are typed Collection<String>. For an empty collection EclipseLink is expected to write IN (), which SQL Server rejects, whereas Hibernate returns no match; the methods therefore bind one value longer than 36 characters, on the assumption that the compared identifier columns hold at most 36 characters.",
    "defaultScope is typed Boolean, longValueHash is typed byte[], all other scalar parameters are typed String. The parameters of each method stand in the order of their first appearance in the source query.",
    "Queries that select a single attribute or a count are treated as projections and return Query; their results are String values, and a Long for userCountInGroups.",
    "The uniqueConstraints of the @Table annotations are kept as documentation; they take effect only in schema generation, which the caller does not use.",
    "The licence headers were shortened to the copyright line, the licence reference and a notice of modification.",
    "The fences of the .jpql files carry the label sql only for display; their content is JPQL."
  ]
}
```