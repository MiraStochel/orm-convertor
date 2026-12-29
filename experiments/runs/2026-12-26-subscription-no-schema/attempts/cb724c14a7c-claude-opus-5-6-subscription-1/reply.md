FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = default!;

    public virtual string name { get; set; } = default!;

    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientAttributeEntity key && client?.id == key.client?.id && name == key.name);

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string id { get; set; } = default!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? clientId { get; set; }

    public virtual bool enabled { get; set; }

    public virtual bool alwaysDisplayInConsole { get; set; }

    public virtual string? secret { get; set; }

    public virtual string? registrationToken { get; set; }

    public virtual string? clientAuthenticatorType { get; set; }

    public virtual int notBefore { get; set; }

    public virtual bool publicClient { get; set; }

    public virtual string? protocol { get; set; }

    public virtual bool frontchannelLogout { get; set; }

    public virtual bool fullScopeAllowed { get; set; }

    public virtual string? realmId { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();

    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();

    public virtual ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual bool surrogateAuthRequired { get; set; }

    public virtual string? rootUrl { get; set; }

    public virtual string? baseUrl { get; set; }

    public virtual string? managementUrl { get; set; }

    public virtual bool bearerOnly { get; set; }

    public virtual bool consentRequired { get; set; }

    public virtual bool standardFlowEnabled { get; set; }

    public virtual bool implicitFlowEnabled { get; set; }

    public virtual bool directAccessGrantsEnabled { get; set; }

    public virtual bool serviceAccountsEnabled { get; set; }

    public virtual int nodeReRegistrationTimeout { get; set; }

    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    // @PrePersist in the source; NHibernate does not call it by itself.
    public virtual void updateTimestampsOnCreate()
    {
        createdTimestamp ??= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        lastModifiedTimestamp ??= createdTimestamp;
    }

    // @PreUpdate in the source; NHibernate does not call it by itself.
    public virtual void updateLastModifiedTimestamp()
    {
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is ClientEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = default!;

    public virtual string name { get; set; } = default!;

    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientScopeAttributeEntity key && clientScope?.id == key.clientScope?.id && name == key.name);

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

/// <summary>Binding between client and clientScope.</summary>
public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = default!;

    public virtual string clientId { get; set; } = default!;

    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientScopeClientMappingEntity key
            && clientScopeId == key.clientScopeId
            && clientId == key.clientId);

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; } = default!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual string? realmId { get; set; }

    public virtual string? protocol { get; set; }

    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is ClientScopeEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = default!;

    public virtual RoleEntity role { get; set; } = default!;

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientScopeRoleMappingEntity key
            && clientScope?.id == key.clientScope?.id
            && role?.id == key.role?.id);

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

/// <summary>Manages composite role relations.</summary>
public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public virtual RoleEntity parentRole { get; set; } = default!;

    public virtual RoleEntity childRole { get; set; } = default!;

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is CompositeRoleEntity that
            && parentRole?.id == that.parentRole?.id
            && childRole?.id == that.childRole?.id);

    public override int GetHashCode() => HashCode.Combine(childRole?.id, parentRole?.id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; } = default!;

    public virtual string? type { get; set; }

    public virtual string? userLabel { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual string? secretData { get; set; }

    public virtual string? credentialData { get; set; }

    public virtual int priority { get; set; }

    // Deprecated in the source: needed just for backwards compatibility when migrating old credentials.
    public virtual byte[]? salt { get; set; }

    public virtual int version { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is CredentialEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = default!;

    public virtual string? realmId { get; set; }

    public virtual string identityProvider { get; set; } = default!;

    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is FederatedIdentityEntity key
            && identityProvider == key.identityProvider
            && user?.id == key.user?.id);

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = default!;

    public virtual GroupEntity? group { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is GroupAttributeEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    /// <summary>ID set in the PARENT column to mark the group as top level.</summary>
    public const string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = default!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? parentId { get; set; }

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    /// <summary>For a group of the type ORGANIZATION, the organization that owns the group.</summary>
    public virtual string? organizationId { get; set; }

    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is GroupEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = default!;

    public virtual string roleId { get; set; } = default!;

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is GroupRoleMappingEntity key && roleId == key.roleId && group?.id == key.group?.id);

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = default!;

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is ProtocolMapperEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = default!;

    public virtual RoleEntity? role { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is RoleAttributeEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string id { get; set; } = default!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId { get; set; }

    public virtual bool clientRole { get; set; }

    public virtual string? clientId { get; set; }

    // Ensures that either name+client or name+realm are unique.
    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    // The setter of the source: it also sets the constraint column.
    public virtual void setRealmId(string? realmId)
    {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    // The setter of the source: it also sets the constraint column.
    public virtual void setClientId(string? clientId)
    {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is RoleEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
using System.Security.Cryptography;
using System.Text;

namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; } = default!;

    public virtual UserEntity? user { get; set; }

    public virtual string? name { get; set; }

    // The content of the column VALUE alone; getValue() also considers longValue.
    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    // The getter of the source.
    public virtual string? getValue()
    {
        if (value != null && longValue != null)
        {
            throw new InvalidOperationException(
                $"User with id {user?.id} should not have set both `value` and `longValue` for attribute {name}.");
        }

        return value ?? longValue;
    }

    // The setter of the source: values over 255 characters go to the long columns.
    public virtual void setValue(string? value)
    {
        if (value != null && value.Length > 255)
        {
            this.value = null;
            this.longValue = value;
            this.longValueHash = Hash(value);
            this.longValueHashLowerCase = Hash(value.ToLowerInvariant());
        }
        else
        {
            this.value = value;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
    }

    private static byte[] Hash(string text) => SHA512.HashData(Encoding.UTF8.GetBytes(text));

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is UserAttributeEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity userConsent { get; set; } = default!;

    public virtual string scopeId { get; set; } = default!;

    // The content of the column PARAMETER; getParameter() translates the placeholder to null.
    public virtual string parameter { get; set; } = default!;

    // The getter of the source; null stands for the empty Optional.
    public virtual string? getParameter() => parameter == NOT_AVAILABLE_PARAM ? null : parameter;

    // The setter of the source.
    public virtual void setParameter(string? parameter)
    {
        this.parameter = parameter ?? NOT_AVAILABLE_PARAM;
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserConsentClientScopeEntity that
            && userConsent?.id == that.userConsent?.id
            && scopeId == that.scopeId
            && parameter == that.parameter);

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; } = default!;

    public virtual UserEntity? user { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientStorageProvider { get; set; }

    public virtual string? externalClientId { get; set; }

    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    public virtual long? createdDate { get; set; }

    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is UserConsentEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; } = default!;

    public virtual string? username { get; set; }

    public virtual string? firstName { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? lastName { get; set; }

    public virtual string? email { get; set; }

    public virtual bool enabled { get; set; }

    public virtual bool emailVerified { get; set; }

    // Makes it possible to switch unique email constraints on and off in the realm settings.
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    public virtual string? realmId { get; set; }

    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    public virtual string? federationLink { get; set; }

    public virtual string? serviceAccountClientLink { get; set; }

    public virtual int notBefore { get; set; }

    // The setter of the source: it also sets the constraint column.
    public virtual void setEmail(string? email, bool allowDuplicate)
    {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is UserEntity that && id == that.id);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = default!;

    public virtual string groupId { get; set; } = default!;

    // The name of the membership type, as the column stores it.
    public virtual string? membershipType { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserGroupMembershipEntity key && groupId == key.groupId && user?.id == key.user?.id);

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = default!;

    public virtual string action { get; set; } = default!;

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserRequiredActionEntity key && action == key.action && user?.id == key.user?.id);

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
// Derived from Keycloak. Copyright Red Hat, Inc. and/or its affiliates. Apache License, Version 2.0.
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = default!;

    public virtual string roleId { get; set; } = default!;

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserRoleMappingEntity key && roleId == key.roleId && user?.id == key.user?.id);

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
      <key-property name="name" column="NAME" />
    </composite-id>
    <property name="value" column="VALUE" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="clientId" column="CLIENT_ID" />
    <property name="enabled" column="ENABLED" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="secret" column="SECRET" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" />
    <property name="notBefore" column="NOT_BEFORE" />
    <property name="publicClient" column="PUBLIC_CLIENT" />
    <property name="protocol" column="PROTOCOL" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" />
    <property name="realmId" column="REALM_ID" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="String" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="String" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" />
    <property name="rootUrl" column="ROOT_URL" />
    <property name="baseUrl" column="BASE_URL" />
    <property name="managementUrl" column="MANAGEMENT_URL" />
    <property name="bearerOnly" column="BEARER_ONLY" />
    <property name="consentRequired" column="CONSENT_REQUIRED" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="String" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-property name="name" column="NAME" />
    </composite-id>
    <property name="value" column="VALUE" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" />
      <key-property name="clientId" column="CLIENT_ID" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" />
    <property name="protocol" column="PROTOCOL" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="String" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-many-to-one name="role" column="ROLE_ID" class="RoleEntity" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" column="COMPOSITE" class="RoleEntity" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="RoleEntity" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" />
    <property name="userLabel" column="USER_LABEL" />
    <property name="createdDate" column="CREATED_DATE" />
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="secretData" column="SECRET_DATA" />
    <property name="credentialData" column="CREDENTIAL_DATA" />
    <property name="priority" column="PRIORITY" />
    <property name="salt" column="SALT" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" />
    </composite-id>
    <property name="realmId" column="REALM_ID" />
    <property name="userId" column="FEDERATED_USER_ID" />
    <property name="userName" column="FEDERATED_USERNAME" />
    <property name="token" column="TOKEN" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" class="GroupEntity" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="parentId" column="PARENT_GROUP" />
    <property name="realm" column="REALM_ID" />
    <property name="type" column="TYPE" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" column="ORG_ID" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" column="GROUP_ID" class="GroupEntity" />
      <key-property name="roleId" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="protocol" column="PROTOCOL" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" />
    <many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="ClientScopeEntity" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" class="RoleEntity" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="realmId" column="REALM_ID" />
    <property name="clientRole" column="CLIENT_ROLE" />
    <property name="clientId" column="CLIENT" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" length="36" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
    <property name="longValueHash" column="LONG_VALUE_HASH" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="longValue" column="LONG_VALUE" type="StringClob" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="UserConsentEntity" />
      <key-property name="scopeId" column="SCOPE_ID" />
      <key-property name="parameter" column="PARAMETER" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="clientId" column="CLIENT_ID" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" />
    <property name="firstName" column="FIRST_NAME" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" column="LAST_NAME" />
    <property name="email" column="EMAIL" />
    <property name="enabled" column="ENABLED" />
    <property name="emailVerified" column="EMAIL_VERIFIED" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" />
    <property name="realmId" column="REALM_ID" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" />
    <property name="notBefore" column="NOT_BEFORE" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="groupId" column="GROUP_ID" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="action" column="REQUIRED_ACTION" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="roleId" column="ROLE_ID" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("id", id)
            .SetString("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetString("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetString("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetBoolean("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        const string hql = "select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        const string hql = "select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("identityProvider", identityProvider)
            .SetString("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)";

        // An empty list becomes "in (null)", which matches no row.
        List<string?> values = [.. parentIds];
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetParameterList("parentIds", values, NHibernateUtil.String);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetString("groupId", groupId)
            .SetString("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetString("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetString("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return session.CreateQuery(hql)
            .SetString("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        const string hql = "select role.id from RoleEntity role where role.clientId = :client";
        return session.CreateQuery(hql)
            .SetString("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";
        return session.CreateQuery(hql)
            .SetString("client", client)
            .SetString("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC";

        // An empty list becomes "in (null)", which matches no row.
        List<string?> values = [.. ids];
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetParameterList("ids", values, NHibernateUtil.String);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name ASC";

        // An empty list becomes "in (null)", which matches no row.
        List<string?> values = [.. ids];
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("search", search)
            .SetParameterList("ids", values, NHibernateUtil.String);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        const string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";
        return session.CreateQuery(hql)
            .SetString("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)";

        // An empty list becomes "in (null)", which matches no row.
        List<string?> values = [.. parentRoleIds];
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", values, NHibernateUtil.String);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("clientStorageProvider", clientStorageProvider)
            .SetString("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("email", email)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("lastName", lastName)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("first", first)
            .SetString("last", last)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("clientInternalId", clientInternalId)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("name", name)
            .SetString("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("name", name)
            .SetBinary("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        const string hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)";

        // An empty list becomes "in (null)", which matches no row.
        List<string?> values = [.. groupIds];
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetParameterList("groupIds", values, NHibernateUtil.String);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored and is not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, date, model name) and general instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The names of properties, queries and parameters keep the camelCase spelling of the input, and the C# namespace is the Java package name. Each query class is named after its query with the suffix Query, because a C# class cannot share its name with its method.",
    "The input queries use m.USER_ID, link.USER_ID and m.GROUP_ID, which are column names and not mapped attributes. They are read as the foreign key column of the association and written as m.user.id, link.user.id and m.group.id, which NHibernate resolves to that column without a join.",
    "The property name group is also an HQL keyword; NHibernate's parser is expected to accept it after a dot, so the property was not renamed.",
    "The two entity joins of RoleEntity with CompositeRoleEntity (join ... on) are written as theta joins with the join condition in the where clause; for an inner join the rows are the same.",
    "The exists subqueries select a single scalar column instead of an entity, because an entity with a composite key could render as a column tuple there. The result of exists does not depend on the selected column.",
    "List parameters are written as in (:list). For an empty list the method binds one null, so the predicate matches no row, as the empty list does in the source. Lists that exceed the SQL Server limit of 2100 parameters are not split.",
    "The nested Key classes of the @IdClass entities are omitted: NHibernate maps the key properties directly on the entity with an embedded composite-id, and the entity overrides Equals and GetHashCode. Equality compares the ids of the associated entities, so no proxy is initialized.",
    "Strings use the NHibernate type String (nvarchar parameters) for nationalized and other columns alike. The Microsoft JDBC driver sends string parameters as Unicode by default, so comparisons follow the same collation rules as in the source.",
    "LONG_VALUE is mapped as StringClob so that values over 4000 characters can be written. The other string columns carry no such type, because the input gives no length for them; writing a value over 4000 characters to them would need a larger mapped length.",
    "Mapped properties hold the raw column values, as the field access of Hibernate does. Accessors with extra logic in the input are kept as separate unmapped methods: getValue and setValue in UserAttributeEntity, getParameter and setParameter in UserConsentClientScopeEntity, setRealmId and setClientId in RoleEntity, setEmail in UserEntity.",
    "JpaHashUtils is not part of the input; setValue in UserAttributeEntity assumes SHA-512 over the UTF-8 bytes of the value, and of its lower-cased form for the second hash. KeycloakModelUtils.generateId is assumed to return a random UUID string. No query depends on either.",
    "The enum MembershipType is not part of the input, so membershipType is exposed as the string the column stores, without conversion.",
    "The @PrePersist and @PreUpdate callbacks of ClientEntity are kept as ordinary methods. NHibernate calls such code only through event listeners or interceptors, which the caller does not register, so writing code has to call them itself.",
    "The orphanRemoval and REMOVE cascades are mapped as cascade delete,delete-orphan, or delete alone where orphanRemoval is false. Java collections without an order column are mapped as bags and sets of strings as sets.",
    "Unique constraints are not mapped, because they affect only schema generation. No column or table name in the input is a reserved word of T-SQL, so none is quoted.",
    "Columns mapped to primitive Java types (int, boolean) are assumed to hold no NULL, since Hibernate would fail to load such a row.",
    "The Java license headers were shortened to a one-line attribution in each entity file."
  ]
}
```