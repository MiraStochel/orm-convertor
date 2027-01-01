FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity Client { get; set; } = null!;
    public virtual string Name { get; set; } = null!;
    public virtual string? Value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientAttributeEntity other) return false;
        return Client?.Id == other.Client?.Id && Name == other.Name;
    }

    public override int GetHashCode() => HashCode.Combine(Client?.Id, Name);
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string Id { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual string? ClientId { get; set; }
    public virtual bool Enabled { get; set; }
    public virtual bool AlwaysDisplayInConsole { get; set; }
    public virtual string? Secret { get; set; }
    public virtual string? RegistrationToken { get; set; }
    public virtual string? ClientAuthenticatorType { get; set; }
    public virtual int NotBefore { get; set; }
    public virtual bool PublicClient { get; set; }
    public virtual string? Protocol { get; set; }
    public virtual bool FrontchannelLogout { get; set; }
    public virtual bool FullScopeAllowed { get; set; }
    public virtual string? RealmId { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual ISet<string> WebOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> RedirectUris { get; set; } = new HashSet<string>();
    public virtual ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual bool SurrogateAuthRequired { get; set; }
    public virtual string? RootUrl { get; set; }
    public virtual string? BaseUrl { get; set; }
    public virtual string? ManagementUrl { get; set; }
    public virtual bool BearerOnly { get; set; }
    public virtual bool ConsentRequired { get; set; }
    public virtual bool StandardFlowEnabled { get; set; }
    public virtual bool ImplicitFlowEnabled { get; set; }
    public virtual bool DirectAccessGrantsEnabled { get; set; }
    public virtual bool ServiceAccountsEnabled { get; set; }
    public virtual int NodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> ScopeMappingIds { get; set; } = new HashSet<string>();

    // Former @PrePersist callback; it is not invoked by NHibernate and must be called by the caller.
    public virtual void UpdateTimestampsOnCreate()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        CreatedTimestamp ??= now;
        LastModifiedTimestamp ??= CreatedTimestamp;
    }

    // Former @PreUpdate callback; it is not invoked by NHibernate and must be called by the caller.
    public virtual void UpdateLastModifiedTimestamp()
    {
        LastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual string Name { get; set; } = null!;
    public virtual string Protocol { get; set; } = null!;
    public virtual string ProtocolMapper { get; set; } = null!;
    public virtual ClientEntity? Client { get; set; }
    public virtual ClientScopeEntity? ClientScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? RealmId { get; set; }
    public virtual string? Protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> ScopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; } = null!;
    public virtual string Name { get; set; } = null!;
    public virtual string? Value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeAttributeEntity other) return false;
        return ClientScope?.Id == other.ClientScope?.Id && Name == other.Name;
    }

    public override int GetHashCode() => HashCode.Combine(ClientScope?.Id, Name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string ClientScopeId { get; set; } = null!;
    public virtual string ClientId { get; set; } = null!;
    public virtual bool DefaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeClientMappingEntity other) return false;
        return ClientScopeId == other.ClientScopeId && ClientId == other.ClientId;
    }

    public override int GetHashCode() => HashCode.Combine(ClientScopeId, ClientId);
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; } = null!;
    public virtual RoleEntity Role { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeRoleMappingEntity other) return false;
        return ClientScope?.Id == other.ClientScope?.Id && Role?.Id == other.Role?.Id;
    }

    public override int GetHashCode() => HashCode.Combine(ClientScope?.Id, Role?.Id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity ParentRole { get; set; } = null!;
    public virtual RoleEntity ChildRole { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not CompositeRoleEntity other) return false;
        return ParentRole?.Id == other.ParentRole?.Id && ChildRole?.Id == other.ChildRole?.Id;
    }

    public override int GetHashCode() => HashCode.Combine(ChildRole?.Id, ParentRole?.Id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual string? Type { get; set; }
    public virtual string? UserLabel { get; set; }
    public virtual long? CreatedDate { get; set; }
    public virtual UserEntity? User { get; set; }
    public virtual string? SecretData { get; set; }
    public virtual string? CredentialData { get; set; }
    public virtual int Priority { get; set; }
    public virtual byte[]? Salt { get; set; }
    public virtual int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity User { get; set; } = null!;
    public virtual string IdentityProvider { get; set; } = null!;
    public virtual string? RealmId { get; set; }
    public virtual string? UserId { get; set; }
    public virtual string? UserName { get; set; }
    public virtual string? Token { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not FederatedIdentityEntity other) return false;
        return User?.Id == other.User?.Id && IdentityProvider == other.IdentityProvider;
    }

    public override int GetHashCode() => HashCode.Combine(User?.Id, IdentityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual GroupEntity? Group { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    /// <summary>ID set in the PARENT column to mark the group as top level.</summary>
    public static string TOP_PARENT_ID = " ";

    public virtual string Id { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual string? ParentId { get; set; }
    public virtual string? Realm { get; set; }
    public virtual int Type { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual string? OrganizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity Group { get; set; } = null!;
    public virtual string RoleId { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupRoleMappingEntity other) return false;
        return Group?.Id == other.Group?.Id && RoleId == other.RoleId;
    }

    public override int GetHashCode() => HashCode.Combine(Group?.Id, RoleId);
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual RoleEntity? Role { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual string? RealmId { get; set; }
    public virtual bool ClientRole { get; set; }
    public virtual string? ClientId { get; set; }
    public virtual string? ClientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();

    // Former setter with side effect; the mapped property RealmId itself is a plain property.
    public virtual void SetRealmId(string? realmId)
    {
        RealmId = realmId;
        ClientRealmConstraint = realmId;
    }

    // Former setter with side effect; the mapped property ClientId itself is a plain property.
    public virtual void SetClientId(string? clientId)
    {
        ClientId = clientId;
        ClientRealmConstraint = clientId;
    }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System;
using System.Security.Cryptography;
using System.Text;

namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual UserEntity? User { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }
    public virtual byte[]? LongValueHash { get; set; }
    public virtual byte[]? LongValueHashLowerCase { get; set; }
    public virtual string? LongValue { get; set; }

    public virtual string? GetValue()
    {
        if (Value != null && LongValue != null)
        {
            throw new InvalidOperationException($"User with id {User?.Id} should not have set both `value` and `longValue` for attribute {Name}.");
        }
        return Value ?? LongValue;
    }

    public virtual void SetValue(string? value)
    {
        if (value == null)
        {
            Value = null;
            LongValue = null;
            LongValueHash = null;
            LongValueHashLowerCase = null;
        }
        else if (value.Length > 255)
        {
            Value = null;
            LongValue = value;
            LongValueHash = Hash(value);
            LongValueHashLowerCase = Hash(value.ToLowerInvariant());
        }
        else
        {
            Value = value;
            LongValue = null;
            LongValueHash = null;
            LongValueHashLowerCase = null;
        }
    }

    private static byte[] Hash(string value) => SHA512.HashData(Encoding.UTF8.GetBytes(value));
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity UserConsent { get; set; } = null!;
    public virtual string ScopeId { get; set; } = null!;
    public virtual string Parameter { get; set; } = null!;

    public virtual string? GetParameter() => NOT_AVAILABLE_PARAM == Parameter ? null : Parameter;

    public virtual void SetParameter(string? parameter) => Parameter = parameter ?? NOT_AVAILABLE_PARAM;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentClientScopeEntity other) return false;
        return UserConsent?.Id == other.UserConsent?.Id && ScopeId == other.ScopeId && Parameter == other.Parameter;
    }

    public override int GetHashCode() => HashCode.Combine(UserConsent?.Id, ScopeId, Parameter);
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual UserEntity? User { get; set; }
    public virtual string? ClientId { get; set; }
    public virtual string? ClientStorageProvider { get; set; }
    public virtual string? ExternalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? CreatedDate { get; set; }
    public virtual long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string Id { get; set; } = null!;
    public virtual string? Username { get; set; }
    public virtual string? FirstName { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual string? LastName { get; set; }
    public virtual string? Email { get; set; }
    public virtual bool Enabled { get; set; }
    public virtual bool EmailVerified { get; set; }
    public virtual string? EmailConstraint { get; set; } = Guid.NewGuid().ToString();
    public virtual string? RealmId { get; set; }
    public virtual ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();
    public virtual ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? FederationLink { get; set; }
    public virtual string? ServiceAccountClientLink { get; set; }
    public virtual int NotBefore { get; set; }

    // Former setter with side effect.
    public virtual void SetEmail(string? email, bool allowDuplicate)
    {
        Email = email;
        EmailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity User { get; set; } = null!;
    public virtual string GroupId { get; set; } = null!;
    public virtual string? MembershipType { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserGroupMembershipEntity other) return false;
        return User?.Id == other.User?.Id && GroupId == other.GroupId;
    }

    public override int GetHashCode() => HashCode.Combine(User?.Id, GroupId);
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity User { get; set; } = null!;
    public virtual string Action { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRequiredActionEntity other) return false;
        return User?.Id == other.User?.Id && Action == other.Action;
    }

    public override int GetHashCode() => HashCode.Combine(User?.Id, Action);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity User { get; set; } = null!;
    public virtual string RoleId { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRoleMappingEntity other) return false;
        return User?.Id == other.User?.Id && RoleId == other.RoleId;
    }

    public override int GetHashCode() => HashCode.Combine(User?.Id, RoleId);
}
```

FILE: KeycloakEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="org.keycloak.models.jpa.entities.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCRIPTION" />
    <property name="ClientId" column="CLIENT_ID" />
    <property name="Enabled" column="ENABLED" />
    <property name="AlwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="Secret" column="SECRET" />
    <property name="RegistrationToken" column="REGISTRATION_TOKEN" />
    <property name="ClientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" />
    <property name="NotBefore" column="NOT_BEFORE" />
    <property name="PublicClient" column="PUBLIC_CLIENT" />
    <property name="Protocol" column="PROTOCOL" />
    <property name="FrontchannelLogout" column="FRONTCHANNEL_LOGOUT" />
    <property name="FullScopeAllowed" column="FULL_SCOPE_ALLOWED" />
    <property name="RealmId" column="REALM_ID" />
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" />
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="SurrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" />
    <property name="RootUrl" column="ROOT_URL" />
    <property name="BaseUrl" column="BASE_URL" />
    <property name="ManagementUrl" column="MANAGEMENT_URL" />
    <property name="BearerOnly" column="BEARER_ONLY" />
    <property name="ConsentRequired" column="CONSENT_REQUIRED" />
    <property name="StandardFlowEnabled" column="STANDARD_FLOW_ENABLED" />
    <property name="ImplicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" />
    <property name="DirectAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="ServiceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="NodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="WebOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <set name="RedirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <set name="ScopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
    <bag name="Attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientAttributeEntity" />
    </bag>
    <bag name="ProtocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="Client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity" />
      <key-property name="Name" column="NAME" />
    </composite-id>
    <property name="Value" column="VALUE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Protocol" column="PROTOCOL" />
    <property name="ProtocolMapper" column="PROTOCOL_MAPPER_NAME" />
    <many-to-one name="Client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity" />
    <many-to-one name="ClientScope" column="CLIENT_SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCRIPTION" />
    <property name="RealmId" column="REALM_ID" />
    <property name="Protocol" column="PROTOCOL" />
    <set name="ScopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
    <bag name="ProtocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
    <bag name="Attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="ClientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
      <key-property name="Name" column="NAME" />
    </composite-id>
    <property name="Value" column="VALUE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ClientScopeId" column="SCOPE_ID" />
      <key-property name="ClientId" column="CLIENT_ID" />
    </composite-id>
    <property name="DefaultScope" column="DEFAULT_SCOPE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="ClientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
      <key-many-to-one name="Role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="ParentRole" column="COMPOSITE" class="org.keycloak.models.jpa.entities.RoleEntity" />
      <key-many-to-one name="ChildRole" column="CHILD_ROLE" class="org.keycloak.models.jpa.entities.RoleEntity" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <version name="Version" column="VERSION" />
    <property name="Type" column="TYPE" />
    <property name="UserLabel" column="USER_LABEL" />
    <property name="CreatedDate" column="CREATED_DATE" />
    <many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="SecretData" column="SECRET_DATA" />
    <property name="CredentialData" column="CREDENTIAL_DATA" />
    <property name="Priority" column="PRIORITY" />
    <property name="Salt" column="SALT" />
  </class>

  <class name="org.keycloak.models.jpa.entities.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="IdentityProvider" column="IDENTITY_PROVIDER" />
    </composite-id>
    <property name="RealmId" column="REALM_ID" />
    <property name="UserId" column="FEDERATED_USER_ID" />
    <property name="UserName" column="FEDERATED_USERNAME" />
    <property name="Token" column="TOKEN" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCRIPTION" />
    <property name="ParentId" column="PARENT_GROUP" />
    <property name="Realm" column="REALM_ID" />
    <property name="Type" column="TYPE" />
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" />
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="OrganizationId" column="ORG_ID" />
    <bag name="Attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.GroupAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="Group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity" />
    <property name="Name" column="NAME" />
    <property name="Value" column="VALUE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="Group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity" />
      <key-property name="RoleId" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCRIPTION" />
    <property name="RealmId" column="REALM_ID" />
    <property name="ClientRole" column="CLIENT_ROLE" />
    <property name="ClientId" column="CLIENT" />
    <property name="ClientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" />
    <bag name="Attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.RoleAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="Role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity" />
    <property name="Name" column="NAME" />
    <property name="Value" column="VALUE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Username" column="USERNAME" />
    <property name="FirstName" column="FIRST_NAME" />
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" />
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="LastName" column="LAST_NAME" />
    <property name="Email" column="EMAIL" />
    <property name="Enabled" column="ENABLED" />
    <property name="EmailVerified" column="EMAIL_VERIFIED" />
    <property name="EmailConstraint" column="EMAIL_CONSTRAINT" />
    <property name="RealmId" column="REALM_ID" />
    <property name="FederationLink" column="FEDERATION_LINK" />
    <property name="ServiceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" />
    <property name="NotBefore" column="NOT_BEFORE" />
    <bag name="Attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserAttributeEntity" />
    </bag>
    <bag name="RequiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserRequiredActionEntity" />
    </bag>
    <bag name="Credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.CredentialEntity" />
    </bag>
    <bag name="FederatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.FederatedIdentityEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="Name" column="NAME" />
    <property name="Value" column="VALUE" />
    <property name="LongValueHash" column="LONG_VALUE_HASH" />
    <property name="LongValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="LongValue" column="LONG_VALUE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="Id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="ClientId" column="CLIENT_ID" />
    <property name="ClientStorageProvider" column="CLIENT_STORAGE_PROVIDER" />
    <property name="ExternalClientId" column="EXTERNAL_CLIENT_ID" />
    <property name="CreatedDate" column="CREATED_DATE" />
    <property name="LastUpdatedDate" column="LAST_UPDATED_DATE" />
    <bag name="GrantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="UserConsent" column="USER_CONSENT_ID" class="org.keycloak.models.jpa.entities.UserConsentEntity" />
      <key-property name="ScopeId" column="SCOPE_ID" />
      <key-property name="Parameter" column="PARAMETER" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="GroupId" column="GROUP_ID" />
    </composite-id>
    <property name="MembershipType" column="MEMBERSHIP_TYPE" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="Action" column="REQUIRED_ACTION" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="RoleId" column="ROLE_ID" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    private const string hql = "select client from ClientEntity client where client.Id = :id and client.RealmId = :realm";

    public static IQuery getClientById(ISession session, string id, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```text
select client from ClientEntity client where client.Id = :id and client.RealmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    private const string hql = "select client.Id from ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId";

    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```text
select client.Id from ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    private const string hql = "select client.Id from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";

    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```text
select client.Id from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    private const string hql = "select client from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";

    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```text
select client from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    private const string hql = "select m.ClientScopeId from ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope";

    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```text
select m.ClientScopeId from ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    private const string hql = "select scope.Id from ClientScopeEntity scope where scope.RealmId = :realm";

    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```text
select scope.Id from ClientScopeEntity scope where scope.RealmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    private const string hql = "select S from ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol";

    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```text
select S from ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    private const string hql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.User = u and u.Id = :userId) order by cred.Priority";

    public static IQuery credentialByUser(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```text
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.User = u and u.Id = :userId) order by cred.Priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    private const string hql = "select link from FederatedIdentityEntity link where link.User.Id = :userId";

    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```text
select link from FederatedIdentityEntity link where link.User.Id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    private const string hql = "select link from FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider";

    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```text
select link from FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    private const string hql = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)";

    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```text
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    private const string hql = "select attr from GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value";

    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```text
select attr from GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    private const string hql = "select u.Id from GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC";

    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```text
select u.Id from GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    private const string hql = "select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in (:parentIds)";

    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```text
select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    private const string hql = "select m from GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId";

    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```text
select m from GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    private const string hql = "select m from GroupRoleMappingEntity m where m.Group.Id = :groupId";

    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```text
select m from GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    private const string hql = "select m.RoleId from GroupRoleMappingEntity m where m.Group.Id = :groupId";

    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```text
select m.RoleId from GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.ClientId = :client order by role.Name";

    public static IQuery getClientRoles(ISession session, string client)
    {
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.ClientId = :client order by role.Name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    private const string hql = "select role.Id from RoleEntity role where role.ClientId = :client";

    public static IQuery getClientRoleIds(ISession session, string client)
    {
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```text
select role.Id from RoleEntity role where role.ClientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    private const string hql = "select role from RoleEntity role where role.Name = :name and role.ClientId = :client";

    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```text
select role from RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    private const string hql = "select role.Id from RoleEntity role where role.Name = :name and role.ClientId = :client";

    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```text
select role.Id from RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.ClientId = :client and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name";

    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.ClientId = :client and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name";

    public static IQuery getRealmRoles(ISession session, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    private const string hql = "select role.Id from RoleEntity role where role.ClientRole = false and role.RealmId = :realm";

    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```text
select role.Id from RoleEntity role where role.ClientRole = false and role.RealmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    private const string hql = "select role from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";

    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```text
select role from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    private const string hql = "select role.Id from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";

    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```text
select role.Id from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name";

    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    private const string hql = "select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in (:ids) order by role.Name ASC";

    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```text
select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in (:ids) order by role.Name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    private const string hql = "select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%',:search,'%')) and role.Id in (:ids) order by role.Name ASC";

    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```text
select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%',:search,'%')) and role.Id in (:ids) order by role.Name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    private const string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId";

    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        return session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```text
select r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    private const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in (:parentRoleIds)";

    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```text
select distinct r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId";

    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId";

    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.User.Id = :userId";

    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.User.Id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    private const string hql = "select u from UserEntity u where u.Username = :username and u.RealmId = :realmId";

    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```text
select u from UserEntity u where u.Username = :username and u.RealmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    private const string hql = "select u from UserEntity u where u.Email = :email and u.RealmId = :realmId";

    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        return session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```text
select u from UserEntity u where u.Email = :email and u.RealmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    private const string hql = "select u from UserEntity u where u.LastName = :lastName and u.RealmId = :realmId";

    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        return session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```text
select u from UserEntity u where u.LastName = :lastName and u.RealmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    private const string hql = "select u from UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId";

    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        return session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```text
select u from UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    private const string hql = "select u from UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId";

    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```text
select u from UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    private const string hql = "select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value";

    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```text
select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    private const string hql = "select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash";

    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```text
select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    private const string hql = "select m from UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId";

    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```text
select m from UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    private const string hql = "select m from UserGroupMembershipEntity m where m.User.Id = :userId";

    public static IQuery userGroupMembership(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```text
select m from UserGroupMembershipEntity m where m.User.Id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    private const string hql = "select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in (:groupIds)";

    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```text
select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    private const string hql = "select m from UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId";

    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```text
select m from UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    private const string hql = "select m from UserRoleMappingEntity m where m.User.Id = :userId";

    public static IQuery userRoleMappings(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```text
select m from UserRoleMappingEntity m where m.User.Id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    private const string hql = "select m.RoleId from UserRoleMappingEntity m where m.User.Id = :userId";

    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```text
select m.RoleId from UserRoleMappingEntity m where m.User.Id = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.keycloak.models.jpa.entities is kept as the dotted C# namespace of all files; mapping class names are fully qualified with it, and no assembly attribute is written on the root element.",
    "Schema: every class and collection mapping carries schema=\"{{schema}}\"; no SQL text is used, so no SqlQuery file is produced.",
    "Composite keys: every Java @IdClass is mapped as <composite-id mapped=\"true\"> on the entity itself, with key-many-to-one for entity references; the Java nested Key classes are not translated as separate types. Those entities implement Equals and GetHashCode over their key properties.",
    "Single-id entities: the Java equals/hashCode overrides were not carried over; identity inside a session is left to NHibernate.",
    "Java setters with side effects were kept as separate methods (RoleEntity.SetRealmId/SetClientId, UserEntity.SetEmail, UserAttributeEntity.GetValue/SetValue, UserConsentClientScopeEntity.GetParameter/SetParameter), while the mapped properties stay plain, so that hydration does not alter stored values.",
    "Lifecycle callbacks (@PrePersist/@PreUpdate of ClientEntity) became methods UpdateTimestampsOnCreate and UpdateLastModifiedTimestamp; NHibernate does not call them, so the caller must invoke them.",
    "Java constructors with arguments (CompositeRoleEntity, Key classes) were not carried over; the parameterless constructors are implicit.",
    "External helpers were replaced: KeycloakModelUtils.generateId() by Guid.NewGuid().ToString(); JpaHashUtils by SHA-512 over the UTF-8 bytes of the value, and for the lower-case hash over the value lowered with ToLowerInvariant (the actual Keycloak algorithm was not available to me, so the hash values may differ from the original); the 64-byte binary columns fit SHA-512 output.",
    "MembershipType (an external enum) is kept as the string column value in UserGroupMembershipEntity.MembershipType.",
    "Java queries that reference USER_ID or GROUP_ID (which are not properties of the Java entities and would not resolve in Hibernate) were translated to the intended association paths: m.User.Id, link.User.Id, m.Group.Id.",
    "HQL adjustments: the Java 'in :param' form became 'in (:param)'; 'join CompositeRoleEntity c on ...' became the equivalent theta join in the from clause; property names are PascalCase, which corresponds to the Java getter names.",
    "Query files: each query has its own static class named <queryName>Query and a method named as the query; the HQL text appears both in the .hql file and as a private const in the .cs file, because the .cs file must compile on its own; the two copies must be kept equal.",
    "Query parameters are set with SetParameter, collection parameters with SetParameterList; parameter types follow the Java types (bool, byte[], IEnumerable<string>).",
    "Entity files carry their own using directives (System, System.Collections.Generic, System.Security.Cryptography, System.Text) because the entity shape names no implicit usings.",
    "Collection mappings: Java Set becomes <set> with ISet<T>, Java Collection and List become <bag> with ICollection<T> or IList<T>; inverse one-to-many bags carry cascade delete (delete-orphan where Java orphanRemoval is true); fetch=\"select\" and batch-size=\"20\" are carried over where Java had @Fetch(SELECT) and @BatchSize(20).",
    "CredentialEntity.Version is mapped as <version>, the Java @Version field.",
    "The Java @Nationalized annotations were ignored; NHibernate binds strings as nvarchar by default.",
    "The unique constraints and the Java length attributes were not mapped, since the tables already exist and NHibernate creates nothing.",
    "No tools, searches, files or external sources were used, and no context beyond this message was used."
  ]
}
```