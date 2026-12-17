# Producers

One file per producer: `producers/<key>.json`. The file fixes the settings of the producer before the first attempt ([`METHODOLOGY.md`](../METHODOLOGY.md), 9). The ledger names a producer by its key, and the driver [`attempt`](../drivers/Attempt/README.md) reads the file.

- The name of the file is the key with `.json`.
- A key is never in the file. The file names the environment variable that holds it. The driver refuses a file with a field named `apiKey`, `token`, `password` or the like, or with a value that looks like a key.
- A field that does not apply is left out.
- A price list is part of the file: prices per million tokens, the date, and the address they were read from.
- [`examples/`](examples/) holds one file per protocol with placeholder values. An example is no producer of a run.

## Fields of every protocol

| Field | Meaning |
|---|---|
| `key` | the key. Equal to the file name |
| `kind` | `model` or `tool` |
| `channel` | `api`, `local`, `subscription`, `web` or `tool`. Written into the ledger |
| `protocol` | `openai`, `anthropic`, `client`, `orm-convertor-http`, or `manual` for attempts a person makes |
| `model` | exact identifier of the model. The ledger records the identifier the channel reports |
| `version` | version or date of the model. For the tool: its released version |
| `prices` | `date`, `source`, `usdPerMillionIn`, `usdPerMillionOut` |
| `machine` | `watts`, `usdPerKwh`: power draw of the site's machine and its price of electricity |
| `extra` | settings of the protocol, below |

## `openai`

| Field | Meaning |
|---|---|
| `url` | base address of the endpoint, up to and without `/chat/completions`: `https://…/v1`, `http://127.0.0.1:8080/v1` |
| `apiKeyVariable` | environment variable with the key. Left out for a local server without one |
| `temperature`, `maxTokens`, `seed`, `effort` | sent as `temperature`, `max_tokens`, `seed`, `reasoning_effort` where set |
| `prices` | channel `api`: the cost is tokens × prices |
| `machine` | channel `local`: the cost is machine time × machine rate |
| `extra.<field>` | any other field is merged into the request body: `"cache_prompt": false` |
| `extra.reasoningTokensInOutput` | `false` where the endpoint reports reasoning tokens outside its output tokens. Default `true` |
| `extra.timeoutSeconds` | per request. Default 3600 |
| `extra.headers` | further request headers. No credentials |
| `extra.maxToolCalls` | the bound of tool calls of one attempt of the variant `tools`, 0 to 1000. Default 10. Not sent |

## `anthropic`

| Field | Meaning |
|---|---|
| `url` | default `https://api.anthropic.com` |
| `apiKeyVariable` | environment variable with the key. Required |
| `model`, `maxTokens` | required. `maxTokens` is `max_tokens`: the maximum of the model |
| `effort` | sent as `output_config.effort` |
| `temperature` | sent where set. API version `2026-10-21` rejects it: leave it out and record the temperature as the default |
| `extra.anthropicVersion` | header `anthropic-version`. Default `2026-10-21` |
| `extra.anthropicBeta` | header `anthropic-beta`: a string or an array |
| `extra.<field>` | any other field is merged into the request body: `"thinking": { "type": "adaptive" }` |
| `extra.reasoningTokensInOutput`, `extra.timeoutSeconds`, `extra.headers`, `extra.maxToolCalls` | as for `openai` |

No `cache_control`, `tools`, `system` and `fallbacks` in `extra`: the driver refuses the file. The tools of the variant `tools` are the driver's, declared by it alone.

## `client`

| Field | Meaning |
|---|---|
| `model`, `effort`, `maxTokens` | fill `{model}`, `{effort}`, `{maxTokens}` in `args` and `environment` |
| `prices` | used only where the client reports no cost |
| `extra.command` | the executable |
| `extra.args` | arguments of every call |
| `extra.versionArgs` | arguments that print the version. Default `["--version"]` |
| `extra.workingDirectory` | an empty folder outside any repository, with no instruction file in it or above it |
| `extra.instructionFiles` | further file names the check of the working directory refuses |
| `extra.environment` | variables to set |
| `extra.unsetEnvironment` | names to remove, `*` as a wildcard |
| `extra.keepEnvironment` | names that stay although a pattern matches |
| `extra.timeoutSeconds` | default 7200 |
| `extra.capture` | `true`: every request passes the capture proxy and is checked |
| `extra.upstream` | where the proxy forwards to. Default `https://api.anthropic.com` |
| `extra.baseUrlVariable` | default `ANTHROPIC_BASE_URL` |
| `extra.measuredContext` | hashes of the context blocks an accepted request may carry, printed by `attempt make … --measure-context` |
| `extra.volatilePatterns` | regular expressions of further volatile parts of the context |
| `extra.stopAfterAttempts`, `extra.pauseSecondsBetweenAttempts`, `extra.stopAtUtilization` | bounds for a usage window |

`measuredContext` holds for one version of the client at one site. A new version of the client is measured again. A client does not serve the variant `tools`: the call stops before it sends anything.

## `orm-convertor-http`

| Field | Meaning |
|---|---|
| `url` | instance for the variants `schema`, `tools` and `docs` (the tool takes a cell of either as one of `schema`), with the path base: `http://localhost:5072/orm` |
| `version` | released version of the tool. The driver refuses an instance that reports another |
| `machine` | the cost of a conversion is its time × the machine rate |
| `extra.urlNoSchema` | instance for the variant `no-schema`, started without a catalog connection |
| `extra.catalogConnection` | ADO.NET connection string of the database the first instance reads its catalog from. It names the database. The driver drops and creates tables in it. The driver refuses a string with a password |
| `extra.catalogConnectionVariable` | instead: the environment variable that holds the connection string, for a server that needs a password |
| `extra.catalogSchema` | default `exp`. A plain identifier that no input uses as a schema name |
| `extra.warmRepeats` | default: until at least 3 requests and 1 s |
| `extra.stopCommand`, `extra.startCommand`, `extra.readyUrl` | for `--cold`, instance of `url` |
| `extra.stopCommandNoSchema`, `extra.startCommandNoSchema`, `extra.readyUrlNoSchema` | for `--cold`, instance of `urlNoSchema` |
| `extra.commandTimeoutSeconds` | for `--cold`: the longest a stop command may run. Default 120 |
| `extra.readyTimeoutSeconds` | for `--cold`: the longest the instance may take after its start command to answer the ready address. Default 120 |
| `extra.timeoutSeconds` | per request. Default 600 |

**The build of the instances.** The tool reports in `toolVersion` its version number alone (`2.4.2`), not the commit it was built from, so the driver cannot tell a build of the release tag from a build of a later tree that carries the same number. A run measures a released version ([`METHODOLOGY.md`](../METHODOLOGY.md), 9 and 10), so before the first attempt the operator:

1. checks out the tag the producer file names (`git worktree add <folder> <version>`) and publishes the application from that checkout (`dotnet publish <folder>/ORMConvertor/ORMConvertorAPI/ORMConvertorAPI.csproj -c Release -o <publish folder>`);
2. starts both instances from that publish folder, the one of `url` with the catalog connection and the one of `urlNoSchema` without it;
3. reads the informational version of the published `ORMConvertorAPI.dll`, which carries `+<commit>` after the number (PowerShell: `(Get-Item <publish folder>/ORMConvertorAPI.dll).VersionInfo.ProductVersion`), and checks that the commit is the one the tag names (`git rev-list -n 1 <version>`);
4. writes that commit into `sites` of `run.json`, beside the site.

An instance started from the working tree, or with `dotnet run`, is no measured version, whatever it reports.
