# The attempt package

A package is a folder, or its archive, with everything another person on another computer needs to make attempts: the prompts and a ledger to fill. It needs nothing else from this repository. What comes back is judged here.

## Content

```
package-<id>/
  README.md             the rules below, for the operator, with the settings of the producer
  package.json          package id, protocol version, date, producer, number of attempts, every prompt with
                        its SHA-256 and its notices, the settings of the producer (`settings`), and
                        `documentationNotices` where a prompt is of the variant docs
  prompts/<prompt>.md   one prompt per cell and variant, or per attempt of a repair round, sent byte for byte
  attempts.tsv          one row per attempt to make, in a seeded random order
  replies/              empty. The operator saves each reply as replies/<attempt>.md
  environment.json      a form the operator fills once
  NOTICES/              licences and notices of third-party excerpts used in the prompts; documentation.md
                        for the excerpts of documentation in the prompts of the variant docs
```

A package holds no program. Attempts over `api`, `local` or a client a driver serves are made by `attempt` at the site of the run; a package is for what a person makes. The one package with a program is the open package of the API (*The open package*).

A package never holds reference rows, fixture data, the list of difficulties of a cell, an artifact of another producer, or a result. Prompt and attempt names are opaque identifiers: they name no category, no population and no expected difficulty.

The one exception is the prompt of a repair round: it holds the first prompt of the same producer's attempt, that attempt's reply and what the judge found in it, never the reference rows (`METHODOLOGY.md` 4.1). It is a new request like any other, and a package carries it. The variant `tools` needs a driver that runs the tools of the request, so a package does not carry its attempts. A prompt of `few-shot` holds a worked example over a domain no input has, and a package carries it. A prompt of the variant `docs` holds excerpts of the documentation of the target and nothing of the reference; it is self-contained, and a package carries it with the notices of the documentation.

## The ledger

`attempts.tsv`, one row per attempt, with every column of the ledger of the run (`FORMATS.md` 6.1). The first six are filled when the package is built and are not changed.

| Column | Filled by | Content |
|---|---|---|
| `attempt` | package | identifier of the attempt |
| `cell` | package | the cell, an opaque identifier |
| `prompt` | package | file in `prompts/` |
| `promptSha256` | package | hash of the prompt with LF line endings |
| `n` | package | number of the attempt for that prompt |
| `producer` | package | key of the producer |
| `model`, `version` | operator | exact identifier of the model as the channel shows it, and its version or the date |
| `channel`, `frontend` | operator | the channel of the producer (the import refuses another), and the name and version of the client or site |
| `startedUtc` | operator | start of the attempt, UTC |
| `seconds` | operator | from sending the prompt to the end of the reply |
| `secondsToFirstToken` | operator | empty where it was not measured |
| `tokensIn`, `tokensOut`, `tokensReasoning`, `tokensCacheRead`, `tokensCacheWrite` | operator, as the client or the console shows them | empty where the channel shows none |
| `costUsd`, `costBasis` | operator, from the console | `billed`, `list price` or empty |
| `status` | operator | `failed` for a request that gave no reply; otherwise empty, the import sets it |
| `site` | nobody | empty: the import writes the site |
| `note` | operator | anything that deviated |

## Rules for the operator

1. One attempt is one new conversation or one request: one prompt, one reply.
2. The prompt is sent unchanged. Nothing is added before or after it.
3. No follow-up message, no answer to a question of the model, no "continue". A truncated reply is the result.
4. Before every attempt in a frontend: search, browsing, code execution, connectors, files, projects, memory, personalization and custom instructions are off.
5. The reply is saved as it came, as Markdown, unedited.
6. An attempt that broke a rule is noted and repeated. Its reply is kept beside the new one as `replies/<attempt>.refused-<k>.md`.
7. A value that was not measured stays empty. An estimate is never written.
8. Before the package goes back, the replies are searched for the operator's e-mail address and name. A found occurrence is replaced by `[redacted]` and the row notes it.

## A command-line client by hand

A client no driver of this folder serves (OpenAI Codex, `producers/codex-subscription.json`) is run by the operator through a package. Rules 1 to 8 hold, and:

1. One attempt is one non-interactive call of the client (for Codex `codex exec`), never a session in its interactive interface.
2. Every call runs in a fresh empty folder outside any repository, with no instruction file of the client (`AGENTS.md` or the like) in it or above it.
3. The client's tools, web search, connectors and stored sessions are off, and it gets no access to files beyond the prompt. The options that do it are those the help of the pinned version names; the operator writes them into `environment.json`.
4. The prompt file goes to the client unchanged, on its standard input or as a file it reads, never typed or pasted into a terminal.
5. The reply is the client's final message, saved unedited. Its log stays with the operator: it carries account data.
6. `model` and `version` are what the client names, the reasoning effort goes into `note`, `frontend` is the name and version of the client. Tokens are written as the client prints them, and none where it prints none. No cost.

Nothing captures what reached the model, so the import marks every row of a producer of the protocol `manual` `unverified context` (`METHODOLOGY.md` 5.1).

## The open package

A package for a person who brings the model: it names no producer. It holds one attempt for every cell of the chosen variants of a run, named after its cell, under the prompt and the hash the run holds for the cell. A derived prompt (`repair`, `after-tool`) belongs to one attempt of one producer, and `tools` needs the judges, so it carries neither. Its README is the whole instruction, written for a person and for an agent that is shown the folder. It has two forms:

| | `manual` | `api` |
|---|---|---|
| Made by | a person or an agent, in a chat by rules 1 to 5 and 8 or with a command-line client by the rules of *A command-line client by hand*; an attempt that broke a rule is kept as `replies/<name>.refused-<k>.md`, noted and made again | the driver `attempt`, which the package carries as a program for Windows, Linux and macOS, started by `run.cmd` or `run.sh` |
| The operator writes | the replies, as `replies/<name of the prompt file>`; in `attempts.tsv` the start, the seconds and the tokens of an attempt where the client prints them, `failed` for a prompt without a reply, and a note; once `environment.json`: `way` (`chat` or `client`), `model`, `effort`, `client`, `command`, `account`, `dates`, `trainingCutoff`, `operator`, `notes` | `url`, `model` and `maxTokens` of `model.json`, the settings of the producer in the form of a producer file with the key `model`; the API key into the variable `API_KEY` |
| Beside the prompts | `attempts.tsv`, one row per prompt | `attempts.tsv` and `run.json`, which make the folder one the driver takes for a run; `bin/<system>/` with the program |
| Comes back | the folder | the folder without `bin/`: the ledger as the driver filled it, `attempts/<cell>/reply.md`, `model.json` |

```
package-<id>-manual/   README.md  package.json  prompts/  attempts.tsv  replies/  environment.json  NOTICES/
package-<id>-api/      README.md  package.json  prompts/  attempts.tsv  run.json  model.json  run.cmd  run.sh
                       bin/<system>/attempt  NOTICES/
```

`package.json` names the form in `open` and has no producer; for `api` it lists the programs with their hashes (`driver`).

The operator of the form `manual` may be an agent. It starts every attempt as a new process of a client, never as a sub-agent or a turn of its own conversation, which would carry its context to the model, and it answers no prompt itself; `operator` of the form names the model that ran the folder. The package holds no instruction file a client reads by itself: it would stand in the context of every attempt made in the folder. An attempt with a client runs in a fresh empty folder outside the package.

The producer is named when the package comes back. Its file is written then: for `manual` a file of the protocol `manual` for the model the form names, of the channel `web` for a chat and of `subscription` for a client, for `api` the returned `model.json` under the key of the producer, with the price list and the training cutoff added. The producer joins the run (`exp run add-producer`), and `exp package import --producer <key>` gives its rows the attempts of the package, cell by cell.

- `manual`: the model, the client and, where the form names one day, the date fill the columns `model`, `frontend` and `version` of every row, and the effort its note. A form without a model is refused, and so is a way that is not the channel of the producer: a chat is of the channel `web`, a client of another. The rows take the channel of the producer and are marked `unverified context`. The rest is the import of any package. The form `web` of 2026-12-30, for a chat alone, is no longer built; one that comes back is imported the same way.
- `api`: the row and the files of an attempt are taken as the driver wrote them, its status included; `site` is the name the import is given. The returned `model.json` must define the request the settings of the producer define (every field but the key, the note, the price list, the machine rate, the name of the key variable, the version, the training cutoff, `servesTools`, `maxPromptCharacters` and the time bound of the driver), or nothing is imported. It is kept in `sites` of `run.json`.
- The cost of a row of `api` is priced by the driver where `model.json` carries a price list before the first request. Without one the row has tokens and no cost.
- A setting the model needs beyond the three values (`extra.outputCapField`, sampling, a pinned host) is written into `model.json` before the package is handed over, by the rules of `producers/README.md`.

## What comes back

`attempts.tsv` filled, `replies/`, `environment.json` (machine, operating system, client and its version, plan or kind of account, network, the dates of the attempts, and the training cutoff the vendor states for the model the frontend or the client named, where it states one). The import checks every hash, refuses a reply whose prompt changed, and writes the attempts into the ledger of the run with the site named.

## Pitfalls

| Pitfall | Consequence and rule |
|---|---|
| The operator's time is measured at another site. | It is compared only with times of the same package. It is never set against the time of the tool measured elsewhere (`METHODOLOGY.md`, 5.4). |
| Nothing proves the rules were kept in the channel `web`, or by a client run by hand. | Rows of `web` and of a producer of the protocol `manual` are marked `unverified context`. They support correctness, not time or cost. |
| The frontend serves another model than its label, or changes it between days. | The operator records the identifier the frontend shows and the date. The row is tied to that date. |
| Rendering and the clipboard change the prompt or the reply. | Prompts are plain files with a hash. A client gets the file. By hand, the operator pastes the raw text and saves the reply with the frontend's copy function. |
| Line endings and encoding differ between systems. | Hashes are computed over UTF-8 with LF. An archive is unpacked without conversion. |
| The operator has seen references or results. | A person who knows the reference rows of the cells does not make attempts in the channel `web`. |
| Replies carry account data. | Rule 8. Raw client transcripts are not returned. |
| The attempts cost the operator money or subscription quota. | The package states the number of attempts and an estimate of tokens beforehand. |
| The package leaks before its inputs are public. | A package with inputs that are not yet public is handed over privately and its recipient is named in `packages/`. |
| Third-party excerpts are redistributed. | `NOTICES/` travels with the package. |
| The operator's subscription terms limit automated use. | The operator checks them before making attempts in the channel `subscription`. |
| The settings of an open package are fixed at the site of the attempts, not in `producers/` beforehand. | The returned `model.json` or form is the record of them. The producer file is written from it, and an import whose settings define another request is refused. |
| The frontend turns a long pasted prompt into an attachment, or refuses it. | An attachment the frontend makes of the pasted text is the prompt. A refused prompt has no reply and is noted. |
| The program of an open package runs on a system the site of the run does not have. | The program is the driver built from the tree of the site, one file per system, with its hash in `package.json`. The row names it in `frontend`. |
