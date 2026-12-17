# Attempt package {{PACKAGE}}

Protocol version {{PROTOCOL}}, built {{DATE}}.

This folder holds everything needed to make {{ATTEMPTS}} attempts over {{PROMPTS}} prompts. An attempt is one prompt sent once to the model named below, and the reply saved. Nothing else is needed and nothing else is to be used.

Size beforehand: {{ATTEMPTS}} requests, about {{TOKENS}} tokens of input in all (characters of the prompts divided by four, an estimate). The output is not estimated.

## The model

The attempts are made with this producer and these settings, where the channel lets them be set:

```json
{{PRODUCER}}
```

## Content

| Path | Content |
|---|---|
| `package.json` | package id, protocol version, date, number of attempts, SHA-256 of every prompt |
| `prompts/<prompt>.md` | one prompt per file, sent byte for byte |
| `attempts.tsv` | one row per attempt to make, tab-separated |
| `replies/` | empty. Each reply is saved as `replies/<attempt>.md` |
| `environment.json` | a form, filled once |
| `NOTICES/` | licences and notices of third-party code and documentation quoted in the prompts |

## Rules

1. One attempt is one new conversation or one request: one prompt, one reply.
2. The prompt is sent unchanged. Nothing is added before or after it.
3. No follow-up message, no answer to a question of the model, no "continue". A truncated reply is the result.
4. Before every attempt in a frontend: search, browsing, code execution, connectors, files, projects, memory, personalization and custom instructions are off.
5. The reply is saved as it came, as Markdown, unedited. In a frontend it is taken with the copy function of the frontend.
6. An attempt that broke a rule is noted and repeated. Its reply is kept beside the new one as `replies/<attempt>.refused-<k>.md`.
7. A value that was not measured stays empty. An estimate is never written.
8. Before the package goes back, the replies are searched for the operator's e-mail address and name. A found occurrence is replaced by `[redacted]` and the row notes it.

With a command-line client made by hand: one non-interactive call per attempt, never its interactive interface; every call in a fresh empty folder outside any repository, with no instruction file of the client in it or above it; its tools, web search, connectors and stored sessions off; the prompt file given to it unchanged, on its standard input or as a file it reads; its final message saved as the reply. The options used go into `environment.json`. `model`, `version` and `frontend` are what the client names, the reasoning effort goes into `note`, and tokens are written as the client prints them.

A prompt is a plain UTF-8 file with LF line endings. Its SHA-256 over those bytes is in `attempts.tsv` and in `package.json`. An archive is unpacked without conversion of line endings. By hand, the raw text of the file is pasted, not a rendered view of it.

## The ledger

`attempts.tsv` has one row per attempt. The columns `attempt`, `cell`, `prompt`, `promptSha256`, `n` and `producer` are filled. They are not changed.

| Column | Filled by | Content |
|---|---|---|
| `model`, `version` | operator | exact identifier of the model as the channel shows it, and its version or the date |
| `channel`, `frontend` | operator | the channel of the producer above (a row that names another is not imported), and the name and version of the client or site |
| `startedUtc` | operator or driver | start of the attempt, UTC, as `2026-01-31T14:05:00Z` |
| `seconds` | operator or driver | from sending the prompt to the end of the reply |
| `secondsToFirstToken` | driver | empty where it was not measured |
| `tokensIn`, `tokensOut`, `tokensReasoning`, `tokensCacheRead`, `tokensCacheWrite` | driver, or the console | empty where the channel shows none |
| `costUsd`, `costBasis` | driver | `billed`, `list price`, `machine` or empty |
| `status` | driver | `failed` for a request that gave no reply. Otherwise empty: the import sets it |
| `note` | operator | anything that deviated |

The column `site` stays empty.

## What comes back

The whole folder, or an archive of it: `attempts.tsv` filled, `replies/`, `environment.json`. The prompts are checked by their hashes on import, and a reply whose prompt changed is refused.

`environment.json` names the machine, the operating system, the client and its version, the plan or kind of account, the network and the dates of the attempts, and in `trainingCutoff` the training cutoff its vendor states for the model the frontend or the client named (a month `2026-06` or a day), empty where none is stated. It holds no account name, no e-mail address and no key.

Not returned: transcripts of a client, captured requests, anything that carries account data.

## Limits to know

- The time measured here is compared only with times of this package.
- In the channel `web`, and with a client made by hand, nothing proves that the rules were kept. Those rows support correctness, not time or cost.
- A prompt is never shortened or split. A frontend that refuses a prompt for its length gives no reply: the row is `failed`, with the reason in `note`.
- The attempts cost money or subscription quota. Under a subscription, check that the terms of the plan allow the way the attempts are made.
- A person who has seen reference results of these tasks does not make attempts in the channel `web`.
