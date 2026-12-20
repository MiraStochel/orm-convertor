# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- The notes that name the project, the commit and the path of every file, say whether it was changed, and mark each changed place are in *Changes in the files* at the end of this document; the files hold none of them, so a prompt shows the code alone. A changed file of a project under the Apache License 2.0 keeps one line saying that it was modified from its original.
- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `entities/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.

---

## Keycloak: users, roles, groups, clients

- **Project:** [keycloak/keycloak](https://github.com/keycloak/keycloak), an identity and access
  management server; JPA entities on Hibernate, `jakarta.persistence` annotations.
- **Commit:** `5cbbdebe021e67ca834ed074dc59e13b3c224cfa` (2026-10-13).
- **Licence:** Apache License 2.0, [`LICENSE.txt`](LICENSE.txt); the project has no NOTICE file.
- **Taken from:** `model/jpa/src/main/java/org/keycloak/models/jpa/entities/`, 22 of the 47
  entity classes there - the user, its attributes, credentials, federated identities, consents and
  required actions; roles with their attributes and composites; groups with their attributes and
  role mappings; clients and client scopes with their attributes, mappings and protocol mappers.

### Schema

`schema.sql` is the schema of the 22 tables the entities map and of the three collection tables
the entities name (`REDIRECT_URIS`, `WEB_ORIGINS`, `SCOPE_MAPPING`), transcribed into T-SQL from
the project's Liquibase changelogs at the same commit (`model/jpa/src/main/resources/META-INF/`),
replayed in the order of `jpa-changelog-master.xml` for the target `mssql` - Keycloak publishes no
DDL script. Types are those Liquibase renders for SQL Server, constraint names the changelogs'
own; the two foreign keys that lead out of the excerpt (`KEYCLOAK_ROLE.REALM`,
`KEYCLOAK_GROUP.ORG_ID`) and the indexes are left out. The default
`'sybase-needs-something-here'` on two key columns and the missing foreign keys from the mapping
tables to `KEYCLOAK_ROLE` are the project's schema as it stands.

### What was changed

Keycloak keeps its queries in `@NamedQuery` annotations on the entities and runs them with
`em.createNamedQuery`; the tool reads a named query where it is defined, so the queries stay in
the annotations. Every change is marked in the file where it stands, with a note above the
query, and the opening note of each file counts the changes it carries.

1. **The 51 named queries that delete, update or insert are left out**, each with a note in
   place of its annotation: the tool translates read-only queries.
2. **Thirteen of the 48 read-only queries are rewritten**, each with a note and its original
   text above it:
   - a comparison with a whole entity (`m.user = :user`) compares the key column with the key
     (`m.USER_ID = :userId`) - the tool does not read an entity as a parameter;
   - the projection of an association (`select link.user from FederatedIdentityEntity link ...`)
     selects the user and asks for the link through a correlated `exists` - the tool does not
     read a reference as a projection;
   - `count(m.user)` counts the key column `m.USER_ID` - the tool does not read an association
     as the argument of an aggregate.

   The queries with a path through an association (`consent.user.id = :userId`,
   `m.user.realmId = :realmId`, the `c.childRole.id` of
   `select r from RoleEntity r join CompositeRoleEntity c on ...`) and the two that join the
   attribute collection and project the user (`select u from UserEntity u join u.attributes attr ...`)
   stand as the project wrote them: the tool reads a path through an association as the foreign
   key column or as an implicit join, and the projection of one side of a join.
3. **One query is left out:** `getAllRedirectUrisOfEnabledClients` joins the element collection
   `client.redirectUris` and builds a `map`, neither of which the tool reads.
4. **Three element collections of maps are left out** with their accessors, each with a note in
   its place: `authFlowBindings` and `registeredNodes` of `ClientEntity` and `config` of
   `ProtocolMapperEntity` (`@ElementCollection Map<String, …>` over a collection table). A
   collection table is not a column of the entity's table and the tool does not translate it,
   while the property itself went into the generated classes with a Java type (`Map<,>`,
   `Integer`) that no .NET target compiles - the first check of the experiment run found the
   NHibernate and Dapper translations of the excerpt not compilable for it (2026-10-24).
5. **One association to an entity outside the excerpt is rewritten as its column**, with the
   original text above it: `GroupEntity.organization` (`@ManyToOne` over `ORG_ID` to
   `OrganizationEntity`) became `@Column(name = "ORG_ID") String organizationId`. The same
   check found the generated classes naming `OrganizationEntity`, a type nobody declares;
   taking the entity in would have pulled in its domains, identity providers and realm.
   `ProtocolMapperEntity`, the other type the check named, is taken in instead (change 4),
   because it refers to nothing outside the excerpt.

Apart from these notes the entities are the project's text. Where Keycloak puts `@Id` on a `@ManyToOne` (JPA derived
identity, for example `@Id @ManyToOne @JoinColumn(name = "USER_ID") UserEntity user` in
`UserRoleMappingEntity`), the tool reads the join column as a key part named after the column, so
a rewritten query that compares the key names that column (`m.USER_ID = :userId`).

---

## Changes in the files

The notes below stood as comments in the files until 2026-12-20 and were moved here, so that a prompt holds the code without them. Each note is kept as it was written; "the tool" in them is the program the excerpt was first prepared for. A changed file keeps one line saying that it was modified from its original, as section 4(b) of the Apache License 2.0 asks.

### `ClientAttributeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ClientAttributeEntity.java.
    Unchanged apart from this note.

### `ClientEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ClientEntity.java.
    Changed: of its 5 named queries, 1 the tool reads in no form is left out, each with a note above it; the rest stand as the project wrote them.
    The two element collections of maps (authFlowBindings, registeredNodes) are left out with their accessors, each with a note in its place. See README.md.
    Excerpt note: "getAllRedirectUrisOfEnabledClients" is left out: it joins the element collection client.redirectUris and builds a map, neither of which the tool reads.
    Excerpt note: the element collection "authFlowBindings" (@ElementCollection Map<String, String> over CLIENT_AUTH_FLOW_BINDINGS) is left out: a collection table is not a column of this entity's table and the tool does not translate it; its Java type has no counterpart in the targets.
    Excerpt note: the element collection "registeredNodes" (@ElementCollection Map<String, Integer> over CLIENT_NODE_REGISTRATIONS) is left out: a collection table is not a column of this entity's table and the tool does not translate it; its Java type has no counterpart in the targets.
    Excerpt note: getAuthFlowBindings and setAuthFlowBindings are left out with the element collection they access.
    Excerpt note: getRegisteredNodes and setRegisteredNodes are left out with the element collection they access.

### `ClientScopeAttributeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ClientScopeAttributeEntity.java.
    Unchanged apart from this note.

### `ClientScopeClientMappingEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ClientScopeClientMappingEntity.java.
    Changed: of its 5 named queries, 4 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteClientScopeClientMapping" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteClientScopeClientMappingByClient" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteClientScopeClientMappingByClientScope" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "addClientScopeToAllClients" is left out: it is a bulk insert statement, which changes the rows other queries read; the tool translates read-only queries.

### `ClientScopeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ClientScopeEntity.java.
    Unchanged apart from this note.

### `ClientScopeRoleMappingEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ClientScopeRoleMappingEntity.java.
    Changed: of its 2 named queries, 2 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteClientScopeRoleMappingByRole" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteClientScopeRoleMappingByClientScope" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `CompositeRoleEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/CompositeRoleEntity.java.
    Changed: of its 2 named queries, 2 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteRoleFromComposites" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteSingleCompositeFromRole" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `CredentialEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/CredentialEntity.java.
    Changed: of its 3 named queries, 2 that write are left out and 1 is rewritten, each with a note and, where rewritten, the original text above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: rewritten - asks for the user through a correlated exists that compares the association with the user row, instead of a path through the association; the parameter is the user's id.
      was: select cred from CredentialEntity cred where cred.user = :user order by cred.priority
    Excerpt note: "deleteCredentialsByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteCredentialsByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `FederatedIdentityEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/FederatedIdentityEntity.java.
    Changed: of its 7 named queries, 4 that write are left out and 3 are rewritten, each with a note and, where rewritten, the original text above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select link from FederatedIdentityEntity link where link.user = :user
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select link from FederatedIdentityEntity link where link.user = :user and link.identityProvider = :identityProvider
    Excerpt note: rewritten - selects the user and asks for the link through a correlated exists, instead of projecting the association of the link.
      was: select link.user from FederatedIdentityEntity link where link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId
    Excerpt note: "deleteFederatedIdentityByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteFederatedIdentityByProvider" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteFederatedIdentityByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteFederatedIdentityByUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `GroupAttributeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/GroupAttributeEntity.java.
    Changed: of its 2 named queries, 1 that write is left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteGroupAttributesByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `GroupEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/GroupEntity.java.
    Changed: of its 3 named queries, 1 that write is left out, each with a note above it; the rest stand as the project wrote them.
    The association "organization" to OrganizationEntity, which is outside the excerpt, is rewritten as the column it stands on, with the original text above it. See README.md.
    Excerpt note: "deleteGroupsByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: rewritten. OrganizationEntity is not part of the excerpt, so the association is read as the column it stands on; the project wrote:
        @ManyToOne(fetch = FetchType.LAZY)
        @JoinColumn(name = "ORG_ID")
        private OrganizationEntity organization;
    Excerpt note: rewritten with the association above; the project wrote getOrganization and setOrganization over OrganizationEntity.

### `GroupRoleMappingEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/GroupRoleMappingEntity.java.
    Changed: of its 6 named queries, 3 that write are left out and 3 are rewritten, each with a note and, where rewritten, the original text above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m from GroupRoleMappingEntity m where m.group = :group and m.roleId = :roleId
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m from GroupRoleMappingEntity m where m.group = :group
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m.roleId from GroupRoleMappingEntity m where m.group = :group
    Excerpt note: "deleteGroupRoleMappingsByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteGroupRoleMappingsByRole" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteGroupRoleMappingsByGroup" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `ProtocolMapperEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/ProtocolMapperEntity.java.
    Changed: the element collection of a map (config) is left out with its accessors, each with a note in its place; it has no named queries. See README.md.
    Excerpt note: the element collection "config" (@ElementCollection Map<String, String> over PROTOCOL_MAPPER_CONFIG) is left out: a collection table is not a column of this entity's table and the tool does not translate it; its Java type has no counterpart in the targets.
    Excerpt note: getConfig and setConfig are left out with the element collection they access.

### `RoleAttributeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/RoleAttributeEntity.java.
    Changed: of its 1 named queries, 1 that write is left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteRoleAttributesByNameAndUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `RoleEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/RoleEntity.java.
    Unchanged apart from this note.

### `UserAttributeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserAttributeEntity.java.
    Changed: of its 4 named queries, 4 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteUserAttributesByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserAttributesByNameAndUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserAttributesByNameAndUserOtherThan" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserAttributesByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `UserConsentClientScopeEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserConsentClientScopeEntity.java.
    Changed: of its 7 named queries, 7 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteUserConsentClientScopesByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentClientScopesByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentClientScopesByUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentClientScopesByClientScope" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentClientScopesByClient" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentClientScopesByExternalClient" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentClientScopesByClientStorageProvider" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `UserConsentEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserConsentEntity.java.
    Changed: of its 9 named queries, 6 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteUserConsentsByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentsByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentsByUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentsByClient" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentsByExternalClient" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserConsentsByClientStorageProvider" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `UserEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserEntity.java.
    Changed: of its 10 named queries, 3 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteUsersByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUsersByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "unlinkUsers" is left out: it is a bulk update statement, which changes the rows other queries read; the tool translates read-only queries.

### `UserGroupMembershipEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserGroupMembershipEntity.java.
    Changed: of its 7 named queries, 4 that write are left out and 3 are rewritten, each with a note and, where rewritten, the original text above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m from UserGroupMembershipEntity m where m.user = :user and m.groupId = :groupId
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m from UserGroupMembershipEntity m where m.user = :user
    Excerpt note: "deleteUserGroupMembershipByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserGroupMembershipsByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserGroupMembershipsByGroup" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserGroupMembershipsByUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: rewritten - counts the key column USER_ID instead of the association the project counts; the tool does not read an association as the argument of an aggregate. The path through the association in the condition stands as the project wrote it.
      was: select count(m.user) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds

### `UserRequiredActionEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserRequiredActionEntity.java.
    Changed: of its 2 named queries, 2 that write are left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "deleteUserRequiredActionsByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserRequiredActionsByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.

### `UserRoleMappingEntity.java`

    Excerpt note: taken from keycloak/keycloak at 5cbbdeb, model/jpa/src/main/java/org/keycloak/models/jpa/entities/UserRoleMappingEntity.java.
    Changed: of its 8 named queries, 5 that write are left out and 3 are rewritten, each with a note and, where rewritten, the original text above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m from UserRoleMappingEntity m where m.user = :user and m.roleId = :roleId
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m from UserRoleMappingEntity m where m.user = :user
    Excerpt note: rewritten - compares the key column, and takes the key as the parameter, instead of the whole entity.
      was: select m.roleId from UserRoleMappingEntity m where m.user = :user
    Excerpt note: "deleteUserRoleMappingsByRealm" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserRoleMappingsByRealmAndLink" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserRoleMappingsByRole" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "deleteUserRoleMappingsByUser" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "grantRoleToAllUsers" is left out: it is a bulk insert statement, which changes the rows other queries read; the tool translates read-only queries.

### `schema.sql` and `fixture.sql`

The note that opened both scripts until 2026-12-20, when it was moved here because the DDL of `schema.sql` is the database section of a prompt of the variant `schema`:

    Excerpt note: this file is not part of keycloak/keycloak; it is the schema of the excerpt's
    22 entities and 3 collection tables, transcribed into T-SQL from the project's Liquibase
    changelogs at 5cbbdeb (model/jpa/src/main/resources/META-INF/jpa-changelog-*.xml), replayed
    in the order of jpa-changelog-master.xml for the target "mssql": every createTable,
    addColumn, dropColumn, renameColumn, modifyDataType, add/dropNotNullConstraint,
    add/dropDefaultValue, add/dropPrimaryKey, add/dropUniqueConstraint and
    add/dropForeignKeyConstraint that touches these tables, with the changeSets other databases
    run skipped by their dbms attribute or precondition. Keycloak publishes no DDL script, and
    its customChange classes carry data, not structure.
    
    Types as Liquibase renders them for SQL Server: VARCHAR(n) -> varchar(n), NVARCHAR(n) ->
    nvarchar(n), BOOLEAN -> bit, INT -> int, BIGINT -> bigint, CLOB/TEXT -> varchar(MAX), NCLOB ->
    nvarchar(MAX), BINARY(n) -> binary(n), TINYBLOB(n) -> varbinary(n). Constraint names are the
    changelogs' own. Two foreign keys lead out of the excerpt and are left out: KEYCLOAK_ROLE.REALM
    -> REALM.ID (FK_6VYQFE4CN4WLQ8R6KT5VDSJ5C) and KEYCLOAK_GROUP.ORG_ID -> ORG.ID
    (FK_GROUP_ORGANIZATION); indexes are left out, the catalog reads none. The default
    'sybase-needs-something-here' on two key columns is the project's (changelog 1.4.0).
    
    {{schema}} is the schema the caller creates; the test suites put these tables, empty, into a
    schema of their own as the catalog of the excerpt.
