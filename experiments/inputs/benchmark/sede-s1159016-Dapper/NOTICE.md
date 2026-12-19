# Notice

A query of the SEDE data set (M. Hazoom, V. Malik, B. Bogin, Text-to-SQL in the Wild: A Naturally-Occurring Dataset Based on Stack Exchange Data, NLP4Prog 2021; https://github.com/hirupert/sede at commit 2bf2612, Apache-2.0, the text in LICENSE.txt, for the selection of the queries). The title and the text of the query are content of a user of the Stack Exchange Data Explorer under CC BY-SA, in the version this notice names, and the address below names the author. The text is the author's, adapted: the placeholders of the Data Explorer became parameters and the tables are written with a schema. The data are the public data dump of dba.stackexchange.com.

- The query: Returns, for each user, the total amount of reputation offered as bounty, the number of bounties offered, and current reputation, ordered by the total reputation offered. (CC BY-SA 4.0, https://data.stackexchange.com/stackoverflow/query/1159016).
- `files/Sede1159016.sql` and `reference/Sede1159016.sql` hold the same text. The other files under `files/` are the entity classes of the tables the query reads.
- `schema.sql` states those tables as the loaded data set `dba.stackexchange.com-2024-04-06` has them. The fixture holds no rows: it names the tables of the data set, which is not in the repository (`datasets/README.md`).
