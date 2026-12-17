# The attempt package

A package is a folder, or its archive, with everything another person on another computer needs to make attempts: the prompts and a ledger to fill. It needs nothing else from this repository. What comes back is judged here.

## Content

```
package-<id>/
  README.md             the rules below, for the operator
  package.json          package id, protocol version, date, number of attempts, SHA-256 of every prompt
  prompts/<prompt>.md   one prompt per cell and variant, or per attempt of a repair round, sent byte for byte
  attempts.tsv          one row per attempt to make
  replies/              empty. The operator saves each reply as replies/<attempt>.md
  environment.json      a form the operator fills once
  NOTICES/              licences and notices of third-party excerpts used in the prompts; documentation.md
                        for the excerpts of documentation in the prompts of the variant docs
  driver/               optional: the script that makes the attempts for the channels api, local and subscription
```

A package never holds reference rows, fixture data, the list of difficulties of a cell, an artifact of another producer, or a result. Prompt and attempt names are opaque identifiers: they name no category, no population and no expected difficulty.

The one exception is the prompt of a repair round: it holds the first prompt of the same producer's attempt, that attempt's reply and what the judge found in it, never the reference rows (`METHODOLOGY.md` 4.1). It is a new request like any other, and a package carries it. The variant `tools` needs a driver that runs the tools of the request, so a package does not carry its attempts. A prompt of the variant `docs` holds excerpts of the documentation of the target and nothing of the reference; it is self-contained, and a package carries it with the notices of the documentation.

## The ledger

`attempts.tsv`, one row per attempt. The first four columns are filled when the package is built.

| Column | Filled by | Content |
|---|---|---|
| `attempt` | package | identifier of the attempt |
| `prompt` | package | file in `prompts/` |
| `promptSha256` | package | hash of the prompt with LF line endings |
| `n` | package | number of the attempt for that prompt |
| `model`, `version` | operator | exact identifier of the model, and its version or the date |
| `channel`, `frontend` | operator | `api`, `local`, `subscription` or `web`, and the name and version of the client or site |
| `startedUtc` | operator or driver | start of the attempt |
| `seconds` | operator or driver | from sending the prompt to the end of the reply |
| `tokensIn`, `tokensOut`, `tokensReasoning` | driver, or the console | empty where the channel shows none |
| `costUsd`, `costBasis` | driver | `billed`, `list price` or empty |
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

## What comes back

`attempts.tsv` filled, `replies/`, `environment.json` (machine, operating system, client and its version, plan or kind of account, network, the dates of the attempts). The import checks every hash, refuses a reply whose prompt changed, and writes the attempts into the ledger of the run with the site named.

## Pitfalls

| Pitfall | Consequence and rule |
|---|---|
| The operator's time is measured at another site. | It is compared only with times of the same package. It is never set against the time of the tool measured elsewhere (`METHODOLOGY.md`, 5.4). |
| Nothing proves the rules were kept in the channel `web`. | Rows are marked `unverified context`. They support correctness, not time or cost. |
| The frontend serves another model than its label, or changes it between days. | The operator records the identifier the frontend shows and the date. The row is tied to that date. |
| Rendering and the clipboard change the prompt or the reply. | Prompts are plain files with a hash. The driver sends the file. By hand, the operator pastes the raw text and saves the reply with the frontend's copy function. |
| Line endings and encoding differ between systems. | Hashes are computed over UTF-8 with LF. An archive is unpacked without conversion. |
| The operator has seen references or results. | A person who knows the reference rows of the cells does not make attempts in the channel `web`. |
| Replies carry account data. | Rule 8. Raw client transcripts are not returned. |
| The attempts cost the operator money or subscription quota. | The package states the number of attempts and an estimate of tokens beforehand. |
| The package leaks before its inputs are public. | A package with inputs that are not yet public is handed over privately and its recipient is named in `packages/`. |
| Third-party excerpts are redistributed. | `NOTICES/` travels with the package. |
| The operator's subscription terms limit automated use. | The operator checks them before using the driver with the channel `subscription`. |
