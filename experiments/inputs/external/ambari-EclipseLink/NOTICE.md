# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- Every file opens, after the project's own licence header where it has one, with a note that names the project, the commit and the path of the file, and says whether the file was changed. A changed place inside a file has a note of its own. A note begins with `Excerpt note:`.
- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `entities/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.

---

## Apache Ambari: alerts

- **Project:** [apache/ambari](https://github.com/apache/ambari), a manager of Hadoop clusters;
  JPA entities on EclipseLink 4.0.2, `jakarta.persistence` annotations.
- **Commit:** `a01b6745cf618b20accde2e670b7c78115c21367` (2026-09-23).
- **Licence:** Apache License 2.0, [`LICENSE.txt`](LICENSE.txt) and the project's `NOTICE` file, reproduced at the end of this document.
  The project's own `LICENSE.txt` appends the licences of subcomponents it bundles; none of them
  is part of this excerpt, so the copy here stops at the end of the Apache License.
- **Taken from:** `ambari-server/src/main/java/org/apache/ambari/server/orm/entities/`, the six
  alert entities of its 98 - definitions, groups, targets, the current alert, its history and
  the notices sent for it, with two many-to-many relations through join tables.

### Schema

`schema.sql` is the project's `ambari-server/src/main/resources/Ambari-DDL-SQLServer-CREATE.sql`
at the same commit, cut down to the six alert tables, the two join tables (`alert_grouping`,
`alert_group_target`), `alert_target_states` and `ambari_sequences`, which the `@TableGenerator`
of every entity names; the foreign keys to `clusters`, the indexes and the inserted data are left
out, and every table is qualified with `{{schema}}`.

### What was changed

Ambari keeps its queries in `@NamedQuery` annotations on the entities and runs them with
`createNamedQuery`; the tool reads a named query where it is defined, so the queries stay in the
annotations. Every change is marked in the file where it stands, with a note above the query,
and the opening note of each file counts the changes it carries.

1. **The six named queries that delete are left out**, each with a note in place of its
   annotation: the tool translates read-only queries.
2. **Two queries are left out**, each with a note in place of its annotation:
   `AlertDefinitionEntity.findByServiceMaster` names an enum constant by its Java path
   (`ad.sourceType <> org.apache.ambari.server.state.alert.SourceType.AGGREGATE`), which the tool
   does not read as a value;
   `AlertGroupEntity.findByAssociatedDefinition` asks `MEMBER OF` a many-to-many with the whole
   entity as the parameter.
3. **The six enum-typed columns are rewritten as `String`**, with their accessors and with the
   original text above each: `scope` and `sourceType` of `AlertDefinitionEntity`,
   `maintenanceState` and `firmness` of `AlertCurrentEntity`, `alertState` of
   `AlertHistoryEntity` and `notifyState` of `AlertNoticeEntity`. Every one of them is
   `@Enumerated(EnumType.STRING)`, so the column holds the constant's name and a `String` reads
   the same rows. The enums (`Scope`, `SourceType`, `MaintenanceState`, `AlertFirmness`,
   `AlertState`, `NotificationState`) live outside the excerpt and the tool reads no enum, so
   their names went into the generated classes as types nobody declares: the first check of
   the experiment run found the Dapper, EF Core and NHibernate translations of the excerpt not
   compilable for it (2026-10-24). With the columns as `String`, the four queries that compare
   them with a parameter (`AlertCurrentEntity.findByService`,
   `AlertDefinitionEntity.findBySourceType`, `AlertHistoryEntity.findAllInClusterWithState`,
   `AlertNoticeEntity.findByState`) are back as the project wrote them.
4. **One association to an entity outside the excerpt is left out** with its accessors, with a
   note in its place: `AlertDefinitionEntity.clusterEntity`, a read-only `@ManyToOne` over
   `cluster_id` (`insertable = false, updatable = false`) to `ClusterEntity`, which the same check
   found in the generated classes as a type nobody declares. The column stays as the project's
   `clusterId` beside it; `ClusterEntity` itself refers to most of Ambari's model.
5. **One element collection is left out** with its accessors, with a note in its place:
   `AlertTargetEntity.alertStates` (`@ElementCollection Set<AlertState>` over
   `alert_target_states`). A collection table is not a column of the entity's table and the tool
   does not translate it, and its element is the enum of change 3.
6. **No read-only query is rewritten.** The eight queries of `AlertCurrentEntity` with a path
   through an association in a condition (`alert.alertHistory.clusterId = :clusterId`,
   `alert.alertHistory.alertDefinition.definitionName = :definitionName`) stand as the project
   wrote them: the tool reads a path to the referenced key as the foreign key column and every
   other path as an implicit join.
7. **The query hints stand as the project wrote them** (`eclipselink.query-results-cache` on
   `AlertDefinitionEntity.findByName`); the tool reports each as a dropped hint.

---

## The NOTICE file of the project

```text
Apache Ambari
Copyright 2011-2013 The Apache Software Foundation

This product includes software developed at The Apache Software
Foundation (http://www.apache.org/).

Resource management library derived from Kokki, which is under following copyright:
 
Copyright (c) 2009 Samuel Stauffer <samuel@descolada.com>
All rights reserved.

Jinja2 and MarkupSafe, used by the resource management library:

Copyright 2007 Pallets
Copyright 2010 Pallets
```
