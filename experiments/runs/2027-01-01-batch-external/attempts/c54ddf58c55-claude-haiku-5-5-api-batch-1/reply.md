FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string? id { get; set; }
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();
    public virtual string? realmId { get; set; }
    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string? id { get; set; }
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
}
```

FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public class Key
    {
        public virtual ClientEntity? client { get; set; }
        public virtual string? name { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(client?.id, other.client?.id) && name == other.name;

        public override int GetHashCode() => HashCode.Combine(client?.id, name);
    }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public class Key
    {
        public virtual ClientScopeEntity? clientScope { get; set; }
        public virtual string? name { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(clientScope?.id, other.clientScope?.id) && name == other.name;

        public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
    }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string? clientScopeId { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool defaultScope { get; set; }

    public class Key
    {
        public virtual string? clientScopeId { get; set; }
        public virtual string? clientId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && clientScopeId == other.clientScopeId && clientId == other.clientId;

        public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
    }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }

    public class Key
    {
        public virtual ClientScopeEntity? clientScope { get; set; }
        public virtual RoleEntity? role { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(clientScope?.id, other.clientScope?.id) && string.Equals(role?.id, other.role?.id);

        public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
    }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }

    public class Key
    {
        public virtual RoleEntity? childRole { get; set; }
        public virtual RoleEntity? parentRole { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(childRole?.id, other.childRole?.id) && string.Equals(parentRole?.id, other.parentRole?.id);

        public override int GetHashCode() => HashCode.Combine(childRole?.id, parentRole?.id);
    }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string? id { get; set; }
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? identityProvider { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public class Key
    {
        public virtual UserEntity? user { get; set; }
        public virtual string? identityProvider { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(user?.id, other.user?.id) && identityProvider == other.identityProvider;

        public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
    }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? parentId { get; set; }
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string? roleId { get; set; }

    public class Key
    {
        public virtual GroupEntity? group { get; set; }
        public virtual string? roleId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(group?.id, other.group?.id) && roleId == other.roleId;

        public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
    }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string? scopeId { get; set; }
    public virtual string? parameter { get; set; }

    public class Key
    {
        public virtual UserConsentEntity? userConsent { get; set; }
        public virtual string? scopeId { get; set; }
        public virtual string? parameter { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(userConsent?.id, other.userConsent?.id)
            && scopeId == other.scopeId && parameter == other.parameter;

        public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
    }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? groupId { get; set; }
    public virtual string? membershipType { get; set; }

    public class Key
    {
        public virtual UserEntity? user { get; set; }
        public virtual string? groupId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(user?.id, other.user?.id) && groupId == other.groupId;

        public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
    }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? action { get; set; }

    public class Key
    {
        public virtual UserEntity? user { get; set; }
        public virtual string? action { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(user?.id, other.user?.id) && action == other.action;

        public override int GetHashCode() => HashCode.Combine(user?.id, action);
    }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? roleId { get; set; }

    public class Key
    {
        public virtual UserEntity? user { get; set; }
        public virtual string? roleId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && string.Equals(user?.id, other.user?.id) && roleId == other.roleId;

        public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
    }
}
```

FILE: Keycloak.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="org.keycloak.models.jpa.entities.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.ClientAttributeEntity+Key" mapped="true">
      <key-many-to-one name="client" class="org.keycloak.models.jpa.entities.ClientEntity" column="CLIENT_ID" />
      <key-property name="name" column="NAME" type="string" />
    </composite-id>
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="clientId" column="CLIENT_ID" type="string" />
    <property name="enabled" column="ENABLED" type="boolean" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="boolean" />
    <property name="secret" column="SECRET" type="string" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="string" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="string" />
    <property name="notBefore" column="NOT_BEFORE" type="int" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="boolean" />
    <property name="protocol" column="PROTOCOL" type="string" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="boolean" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="boolean" />
    <property name="realmId" column="REALM_ID" type="string" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="boolean" />
    <property name="rootUrl" column="ROOT_URL" type="string" />
    <property name="baseUrl" column="BASE_URL" type="string" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="string" />
    <property name="bearerOnly" column="BEARER_ONLY" type="boolean" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="boolean" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="boolean" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="boolean" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="boolean" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="boolean" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="int" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <bag name="attributes" inverse="true" cascade="all-delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="all-delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity+Key" mapped="true">
      <key-many-to-one name="clientScope" class="org.keycloak.models.jpa.entities.ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" column="NAME" type="string" />
    </composite-id>
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity+Key" mapped="true">
      <key-property name="clientScopeId" column="SCOPE_ID" type="string" />
      <key-property name="clientId" column="CLIENT_ID" type="string" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="boolean" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="realmId" column="REALM_ID" type="string" />
    <property name="protocol" column="PROTOCOL" type="string" />
    <bag name="protocolMappers" inverse="true" cascade="all-delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
    <bag name="attributes" inverse="true" cascade="all-delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity+Key" mapped="true">
      <key-many-to-one name="clientScope" class="org.keycloak.models.jpa.entities.ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="org.keycloak.models.jpa.entities.RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.CompositeRoleEntity+Key" mapped="true">
      <key-many-to-one name="parentRole" class="org.keycloak.models.jpa.entities.RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="org.keycloak.models.jpa.entities.RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="int" />
    <property name="type" column="TYPE" type="string" />
    <property name="userLabel" column="USER_LABEL" type="string" />
    <property name="createdDate" column="CREATED_DATE" type="long" />
    <many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
    <property name="secretData" column="SECRET_DATA" type="string" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="string" />
    <property name="priority" column="PRIORITY" type="int" />
    <property name="salt" column="SALT" type="binary" />
  </class>

  <class name="org.keycloak.models.jpa.entities.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.FederatedIdentityEntity+Key" mapped="true">
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="string" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="string" />
    <property name="userId" column="FEDERATED_USER_ID" type="string" />
    <property name="userName" column="FEDERATED_USERNAME" type="string" />
    <property name="token" column="TOKEN" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" class="org.keycloak.models.jpa.entities.GroupEntity" column="GROUP_ID" />
    <property name="name" column="NAME" type="string" />
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="parentId" column="PARENT_GROUP" type="string" />
    <property name="realm" column="REALM_ID" type="string" />
    <property name="type" column="TYPE" type="int" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="organizationId" column="ORG_ID" type="string" />
    <bag name="attributes" inverse="true" cascade="all-delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.GroupAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.GroupRoleMappingEntity+Key" mapped="true">
      <key-many-to-one name="group" class="org.keycloak.models.jpa.entities.GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" type="string" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="protocol" column="PROTOCOL" type="string" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="string" />
    <many-to-one name="client" class="org.keycloak.models.jpa.entities.ClientEntity" column="CLIENT_ID" />
    <many-to-one name="clientScope" class="org.keycloak.models.jpa.entities.ClientScopeEntity" column="CLIENT_SCOPE_ID" />
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" class="org.keycloak.models.jpa.entities.RoleEntity" column="ROLE_ID" />
    <property name="name" column="NAME" type="string" />
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="realmId" column="REALM_ID" type="string" />
    <property name="clientRole" column="CLIENT_ROLE" type="boolean" />
    <property name="clientId" column="CLIENT" type="string" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="string" />
    <bag name="attributes" inverse="true" cascade="delete" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.RoleAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
    <property name="name" column="NAME" type="string" />
    <property name="value" column="VALUE" type="string" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="binary" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="binary" />
    <property name="longValue" column="LONG_VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity+Key" mapped="true">
      <key-many-to-one name="userConsent" class="org.keycloak.models.jpa.entities.UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" type="string" />
      <key-property name="parameter" column="PARAMETER" type="string" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
    <property name="clientId" column="CLIENT_ID" type="string" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="string" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="string" />
    <property name="createdDate" column="CREATED_DATE" type="long" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="long" />
    <bag name="grantedClientScopes" inverse="true" cascade="all-delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="string" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="string" />
    <property name="firstName" column="FIRST_NAME" type="string" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="lastName" column="LAST_NAME" type="string" />
    <property name="email" column="EMAIL" type="string" />
    <property name="enabled" column="ENABLED" type="boolean" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="boolean" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="string" />
    <property name="realmId" column="REALM_ID" type="string" />
    <property name="federationLink" column="FEDERATION_LINK" type="string" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="string" />
    <property name="notBefore" column="NOT_BEFORE" type="int" />
    <bag name="attributes" inverse="true" cascade="delete" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="all-delete-orphan" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="all-delete-orphan" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="all-delete-orphan" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.FederatedIdentityEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.UserGroupMembershipEntity+Key" mapped="true">
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" type="string" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.UserRequiredActionEntity+Key" mapped="true">
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" type="string" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id class="org.keycloak.models.jpa.entities.UserRoleMappingEntity+Key" mapped="true">
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" type="string" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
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

public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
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

public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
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

public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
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

public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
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

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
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

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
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

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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

public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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

public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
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

public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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

public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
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

public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        const string hql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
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

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        const string hql = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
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

public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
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

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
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

public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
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

public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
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

public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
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

public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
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

public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        const string hql = "select role.id from RoleEntity role where role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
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

public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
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

public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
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

public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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

public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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

public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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

public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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

public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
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

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        const string hql = "select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId";
        return session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        const string hql = "select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in (:parentRoleIds)";
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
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

public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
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

public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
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

public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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

public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        const string hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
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

public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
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

public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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

public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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
  "model": "Claude (Anthropic); exact version not confirmed by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is org.keycloak.models.jpa.entities, the Java package of the input; all classes are in one namespace for entities, keys and queries.",
    "Mapped property names keep the Java field names (lowercase, e.g. id, realmId), as rule 5 asks; no PascalCase renaming.",
    "Each named query becomes one C# file with a static class named <QueryName>Query and a method named <QueryName>; the HQL text is also embedded as a const string, identical to the .hql file.",
    "Queries referencing USER_ID or GROUP_ID (FederatedIdentityEntity, GroupRoleMappingEntity, UserGroupMembershipEntity, UserRoleMappingEntity) were invalid against the Java model, since those names are not attributes; they are translated to the association path .user.id or .group.id, which is the column the name denotes.",
    "Composite keys (@IdClass) are mapped with composite-id mapped=\"true\" and a nested public class Key in each entity file; the mapping names it as Outer+Key.",
    "Unqualified entity names in HQL rely on the default auto-import=true of the mapping root.",
    "The ad-hoc entity join with an on clause in getChildRoles and getChildRolesFromParentIds is assumed to be supported by NHibernate 5.7.",
    "In HQL, the property name group after a dot is assumed to be parsed as an identifier, not as the group keyword.",
    "IN-list parameters are written as in (:name) and bound with SetParameterList.",
    "Nationalized columns and varchar(MAX) columns are mapped as string without sql-type; NHibernate binds string parameters as nvarchar; assumed to return the same rows under the given collation.",
    "Java primitive int and boolean properties are kept non-nullable as in the input, so NULL in NOT NULL-style columns behaves as before.",
    "Cascade: REMOVE becomes delete; REMOVE with orphanRemoval becomes all-delete-orphan; batch sizes from @BatchSize are kept as batch-size.",
    "Collections use interface types (ICollection, IList, ISet) as NHibernate requires for persistent collections.",
    "Java behaviour is omitted: getter/setter logic, equals/hashCode of entities, lifecycle callbacks (@PrePersist/@PreUpdate), Optional and enum accessors, the UserAttributeEntity long-value split, and the emailConstraint generation is replaced by Guid.NewGuid().",
    "CREDENTIAL.VERSION is mapped as the NHibernate version property; the column is nullable in SQL but int in Java, kept as in the input.",
    "Two mappings cover CLIENT_SCOPE_ROLE_MAPPING (ClientScopeEntity element set and ClientScopeRoleMappingEntity), and read-only use is assumed.",
    "The Java default values of DB columns are not mapped; the tables are not created.",
    "The mapping file has no assembly attribute on the root, as the rules require."
  ]
}
```