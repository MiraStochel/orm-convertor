FILE: ClientEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public virtual string id { get; set; }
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
    public virtual ISet<string> webOrigins { get; set; }
    public virtual ISet<string> redirectUris { get; set; }
    public virtual IList<ClientAttributeEntity> attributes { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; }

    public override bool Equals(object? obj) => obj is ClientEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) => obj is ClientAttributeEntity other
        && string.Equals(client?.id, other.client?.id, StringComparison.Ordinal)
        && string.Equals(name, other.name, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; }
    public virtual string name { get; set; }
    public virtual string protocol { get; set; }
    public virtual string protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj) => obj is ProtocolMapperEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; }
    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; }

    public override bool Equals(object? obj) => obj is ClientScopeEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) => obj is ClientScopeAttributeEntity other
        && string.Equals(clientScope?.id, other.clientScope?.id, StringComparison.Ordinal)
        && string.Equals(name, other.name, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; }
    public virtual string clientId { get; set; }
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj) => obj is ClientScopeClientMappingEntity other
        && string.Equals(clientScopeId, other.clientScopeId, StringComparison.Ordinal)
        && string.Equals(clientId, other.clientId, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; }
    public virtual RoleEntity role { get; set; }

    public override bool Equals(object? obj) => obj is ClientScopeRoleMappingEntity other
        && string.Equals(clientScope?.id, other.clientScope?.id, StringComparison.Ordinal)
        && string.Equals(role?.id, other.role?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity parentRole { get; set; }
    public virtual RoleEntity childRole { get; set; }

    public override bool Equals(object? obj) => obj is CompositeRoleEntity other
        && string.Equals(parentRole?.id, other.parentRole?.id, StringComparison.Ordinal)
        && string.Equals(childRole?.id, other.childRole?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(childRole?.id, parentRole?.id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; }
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }

    public override bool Equals(object? obj) => obj is CredentialEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; }
    public virtual string identityProvider { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj) => obj is FederatedIdentityEntity other
        && string.Equals(identityProvider, other.identityProvider, StringComparison.Ordinal)
        && string.Equals(user?.id, other.user?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; }
    public virtual GroupEntity group { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) => obj is GroupAttributeEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public virtual string id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string parentId { get; set; }
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual IList<GroupAttributeEntity> attributes { get; set; }

    public override bool Equals(object? obj) => obj is GroupEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; }
    public virtual string roleId { get; set; }

    public override bool Equals(object? obj) => obj is GroupRoleMappingEntity other
        && string.Equals(roleId, other.roleId, StringComparison.Ordinal)
        && string.Equals(group?.id, other.group?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; }

    public override bool Equals(object? obj) => obj is RoleEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; }
    public virtual RoleEntity role { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) => obj is RoleAttributeEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; }
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    public virtual string? emailConstraint { get; set; }
    public virtual string? realmId { get; set; }
    public virtual IList<UserAttributeEntity> attributes { get; set; }
    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; }
    public virtual IList<CredentialEntity> credentials { get; set; }
    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; }
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }

    public override bool Equals(object? obj) => obj is UserEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; }
    public virtual UserEntity user { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }

    public override bool Equals(object? obj) => obj is UserAttributeEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; }
    public virtual string action { get; set; }

    public override bool Equals(object? obj) => obj is UserRequiredActionEntity other
        && string.Equals(action, other.action, StringComparison.Ordinal)
        && string.Equals(user?.id, other.user?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```

FILE: CredentialEntity2.cs | CSharpEntity
```csharp
// placeholder removed
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; }
    public virtual UserEntity user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj) => obj is UserConsentEntity other && string.Equals(id, other.id, StringComparison.Ordinal);

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity userConsent { get; set; }
    public virtual string scopeId { get; set; }
    public virtual string parameter { get; set; }

    public override bool Equals(object? obj) => obj is UserConsentClientScopeEntity other
        && string.Equals(userConsent?.id, other.userConsent?.id, StringComparison.Ordinal)
        && string.Equals(scopeId, other.scopeId, StringComparison.Ordinal)
        && string.Equals(parameter, other.parameter, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; }
    public virtual string groupId { get; set; }
    public virtual string membershipType { get; set; }

    public override bool Equals(object? obj) => obj is UserGroupMembershipEntity other
        && string.Equals(groupId, other.groupId, StringComparison.Ordinal)
        && string.Equals(user?.id, other.user?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; }
    public virtual string roleId { get; set; }

    public override bool Equals(object? obj) => obj is UserRoleMappingEntity other
        && string.Equals(roleId, other.roleId, StringComparison.Ordinal)
        && string.Equals(user?.id, other.user?.id, StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```

FILE: KeycloakEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" not-null="true" />
    <property name="secret" column="SECRET" type="AnsiString" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" not-null="true" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" not-null="true" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" not-null="true" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" not-null="true" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" not-null="true" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" not-null="true" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" not-null="true" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" />
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
  </class>

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" not-null="true" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" not-null="true" />
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="true" />
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="true" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" />
    </set>
    <bag name="protocolMappers" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <bag name="attributes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" not-null="true" />
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="type" column="TYPE" type="AnsiString" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" type="Binary" length="16" />
    <version name="version" column="VERSION" type="Int32" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="true" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" />
    <property name="token" column="TOKEN" type="AnsiString" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" not-null="true" />
    <property name="realm" column="REALM_ID" type="AnsiString" />
    <property name="type" column="TYPE" type="Int32" not-null="true" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" not-null="true" />
    <property name="value" column="VALUE" type="String" />
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="true" not-null="true" />
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" not-null="true" />
    <property name="clientId" column="CLIENT" type="AnsiString" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" not-null="true" />
    <property name="value" column="VALUE" type="String" />
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="true" not-null="true" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" />
    <property name="firstName" column="FIRST_NAME" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" />
    <property name="email" column="EMAIL" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" not-null="true" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" not-null="true" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true" batch-size="20" fetch="join">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" not-null="true" />
    <property name="value" column="VALUE" type="String" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" length="64" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64" />
    <property name="longValue" column="LONG_VALUE" type="String" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="true" not-null="true" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="true" not-null="true" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" not-null="true" />
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery GetClientById(ISession session, string id, string realm)
    {
        return session.CreateQuery(
            "select client from ClientEntity client where client.id = :id and client.realmId = :realm")
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: GetClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery GetAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        return session.CreateQuery(
            "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId")
            .SetParameter("realm", realm);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery FindClientIdByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(
            "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: FindClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQuery FindClientByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(
            "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: FindClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        return session.CreateQuery(
            "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery GetClientScopeIds(ISession session, string realm)
    {
        return session.CreateQuery(
            "select scope.id from ClientScopeEntity scope where scope.realmId = :realm")
            .SetParameter("realm", realm);
    }
}
```

FILE: GetClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery GetClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        return session.CreateQuery(
            "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol")
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: GetClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQuery CredentialByUser(ISession session, string userId)
    {
        return session.CreateQuery(
            "select cred from CredentialEntity cred where exists (select u from UserEntity u where u.id = :userId and cred.user.id = u.id) order by cred.priority")
            .SetParameter("userId", userId);
    }
}
```

FILE: CredentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists (select u from UserEntity u where u.id = :userId and cred.user.id = u.id) order by cred.priority
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery FindFederatedIdentityByUser(ISession session, string userId)
    {
        return session.CreateQuery(
            "select link from FederatedIdentityEntity link where link.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: FindFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        return session.CreateQuery(
            "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider")
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery(
            "select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)")
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery GetGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        return session.CreateQuery(
            "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value")
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: GetGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery GetGroupIdsByParent(ISession session, string realm, string parent)
    {
        return session.CreateQuery(
            "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC")
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: GetGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery GetChildGroupIdsByParentIds(ISession session, string realm, ICollection<string> parentIds)
    {
        return session.CreateQuery(
            "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)")
            .SetParameter("realm", realm)
            .SetParameter("parentIds", parentIds);
    }
}
```

FILE: GetChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQuery GroupHasRole(ISession session, string groupId, string roleId)
    {
        return session.CreateQuery(
            "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId")
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: GroupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery GroupRoleMappings(ISession session, string groupId)
    {
        return session.CreateQuery(
            "select m from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId);
    }
}
```

FILE: GroupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery GroupRoleMappingIds(ISession session, string groupId)
    {
        return session.CreateQuery(
            "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId);
    }
}
```

FILE: GroupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQuery GetClientRoles(ISession session, string client)
    {
        return session.CreateQuery(
            "select role from RoleEntity role where role.clientId = :client order by role.name")
            .SetParameter("client", client);
    }
}
```

FILE: GetClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery GetClientRoleIds(ISession session, string client)
    {
        return session.CreateQuery(
            "select role.id from RoleEntity role where role.clientId = :client")
            .SetParameter("client", client);
    }
}
```

FILE: GetClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery GetClientRoleByName(ISession session, string name, string client)
    {
        return session.CreateQuery(
            "select role from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: GetClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery GetClientRoleIdByName(ISession session, string name, string client)
    {
        return session.CreateQuery(
            "select role.id from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: GetClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQuery SearchForClientRoles(ISession session, string client, string search)
    {
        return session.CreateQuery(
            "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name")
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: SearchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery GetRealmRoles(ISession session, string realm)
    {
        return session.CreateQuery(
            "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name")
            .SetParameter("realm", realm);
    }
}
```

FILE: GetRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery GetRealmRoleIds(ISession session, string realm)
    {
        return session.CreateQuery(
            "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm")
            .SetParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery GetRealmRoleByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(
            "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery GetRealmRoleIdByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(
            "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery SearchForRealmRoles(ISession session, string realm, string search)
    {
        return session.CreateQuery(
            "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name")
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: SearchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery GetRoleIdsFromIdList(ISession session, string realm, ICollection<string> ids)
    {
        return session.CreateQuery(
            "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC")
            .SetParameter("realm", realm)
            .SetParameter("ids", ids);
    }
}
```

FILE: GetRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, ICollection<string> ids)
    {
        return session.CreateQuery(
            "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name ASC")
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameter("ids", ids);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name ASC
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQuery GetChildRoles(ISession session, string parentRoleId)
    {
        return session.CreateQuery(
            "select r from RoleEntity r where exists (select c from CompositeRoleEntity c where c.childRole.id = r.id and c.parentRole.id = :parentRoleId)")
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: GetChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r where exists (select c from CompositeRoleEntity c where c.childRole.id = r.id and c.parentRole.id = :parentRoleId)
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery GetChildRolesFromParentIds(ISession session, ICollection<string> parentRoleIds)
    {
        return session.CreateQuery(
            "select distinct r from RoleEntity r where exists (select c from CompositeRoleEntity c where c.childRole.id = r.id and c.parentRole.id in (:parentRoleIds))")
            .SetParameter("parentRoleIds", parentRoleIds);
    }
}
```

FILE: GetChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r where exists (select c from CompositeRoleEntity c where c.childRole.id = r.id and c.parentRole.id in (:parentRoleIds))
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery UserConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        return session.CreateQuery(
            "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId")
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: UserConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        return session.CreateQuery(
            "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId")
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: UserConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery UserConsentsByUser(ISession session, string userId)
    {
        return session.CreateQuery(
            "select consent from UserConsentEntity consent where consent.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: UserConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery GetRealmUserByUsername(ISession session, string username, string realmId)
    {
        return session.CreateQuery(
            "select u from UserEntity u where u.username = :username and u.realmId = :realmId")
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery GetRealmUserByEmail(ISession session, string email, string realmId)
    {
        return session.CreateQuery(
            "select u from UserEntity u where u.email = :email and u.realmId = :realmId")
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery GetRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        return session.CreateQuery(
            "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId")
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        return session.CreateQuery(
            "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId")
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        return session.CreateQuery(
            "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId")
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        return session.CreateQuery(
            "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value")
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        return session.CreateQuery(
            "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash")
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQuery UserMemberOf(ISession session, string userId, string groupId)
    {
        return session.CreateQuery(
            "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId")
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: UserMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery UserGroupMembership(ISession session, string userId)
    {
        return session.CreateQuery(
            "select m from UserGroupMembershipEntity m where m.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: UserGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery UserCountInGroups(ISession session, string realmId, ICollection<string> groupIds)
    {
        return session.CreateQuery(
            "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)")
            .SetParameter("realmId", realmId)
            .SetParameter("groupIds", groupIds);
    }
}
```

FILE: UserCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery UserHasRole(ISession session, string userId, string roleId)
    {
        return session.CreateQuery(
            "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId")
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: UserHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery UserRoleMappings(ISession session, string userId)
    {
        return session.CreateQuery(
            "select m from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: UserRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery UserRoleMappingIds(ISession session, string userId)
    {
        return session.CreateQuery(
            "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: UserRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "A stray placeholder file 'CredentialEntity2.cs' was written in error and holds no code; it must be discarded, CredentialEntity.cs is the real translation of CredentialEntity.java.",
    "Namespace: the Java package 'org.keycloak.models.jpa.entities' is kept verbatim as the C# file-scoped namespace and as the namespace of the hbm.xml root element.",
    "Property names: the Java field names are kept exactly as they are (camelCase, e.g. realmId, clientId, protocolMapper), because NHibernate does not require PascalCase; the HQL therefore reads almost verbatim like the source.",
    "The @NamedQuery annotations are treated as the queries of the input: each one became one CSharpQuery file plus one HqlQuery file. The holder class is named '<QueryName>Query' and the method '<QueryName>' with a capital first letter (e.g. getClientById -> GetClientByIdQuery.GetClientById), the query names and parameter names being unchanged.",
    "Hibernate 6 path expressions that address a joined column by its column name (link.USER_ID, m.USER_ID, m.GROUP_ID, m.groupId on an association) are not expressible in NHibernate HQL, so they were rewritten as the identifier of the association: link.user.id, m.user.id, m.group.id. The generated SQL compares the same foreign-key column, so the same rows come back.",
    "NHibernate HQL has no ad hoc join of an unrelated entity ('join CompositeRoleEntity c on ...'), so getChildRoles and getChildRolesFromParentIds were rewritten as correlated EXISTS subqueries over CompositeRoleEntity. For getChildRolesFromParentIds the source already used distinct; for a fixed parent (getChildRoles) the primary key (COMPOSITE, CHILD_ROLE) makes duplicates impossible, so both forms return the same rows.",
    "In credentialByUser the association comparison 'cred.user = u' was rewritten as 'cred.user.id = u.id' inside the same EXISTS, which is equivalent while the foreign key is enforced.",
    "'in :param' (Hibernate 6 syntax) was written as 'in (:param)', which NHibernate requires.",
    "lower(concat('%', :search, '%')) was kept as it is; T-SQL CONCAT accepts three arguments, so the pattern is built the same way as in the source.",
    "Types: @Nationalized and nvarchar columns are mapped as NHibernate 'String', plain varchar columns as 'AnsiString', bit as 'Boolean', int as 'Int32', bigint as 'Int64', byte[] as 'Binary'. Lengths are given where the source states a numeric length; they are omitted for varchar(MAX)/nvarchar(MAX) columns because NHibernate has no max-length literal - this does not change the generated SELECT.",
    "Composite identifiers that contain an association are mapped with <key-many-to-one> inside <composite-id>; the associations themselves are lazy, so the foreign-key column alone supplies the identifier of the associated entity.",
    "Java 'Collection<T>' (Hibernate bag) became IList<T> mapped as <bag ... inverse=\"true\">; Java 'Set<String>' element collections became ISet<string> mapped as <set> with <element>.",
    "Cascade mapping: CascadeType.REMOVE + orphanRemoval became cascade=\"delete-orphan\"; CascadeType.REMOVE with orphanRemoval = false became cascade=\"delete\". @BatchSize(size = 20) became batch-size=\"20\"; @Fetch(FetchMode.SELECT) is NHibernate's default for lazy collections and needed no attribute.",
    "Not translated, because they are not data access: the @PrePersist/@PreUpdate timestamp callbacks, the constant fields (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM), the Optional-returning getParameter(), the two-argument setEmail() and the value/longValue switching logic of UserAttributeEntity.getValue()/setValue(). The mapped columns behind them are all present.",
    "Equals/GetHashCode were carried over from the Java implementations, comparing identifiers null-safely with ordinal string comparison (the Java code compares with Object.equals, which is ordinal for String).",
    "@Access(AccessType.PROPERTY) and the @IdClass key classes have no NHibernate counterpart and were dropped, as in the worked example.",
    "Nullable reference annotations follow the database columns: NOT NULL columns are non-nullable members, nullable ones are nullable members; primitive Java types (int, boolean) stay non-nullable value types even where the column allows NULL, matching the source."
  ]
}
```