# Planted findings: cw-test-csharp

73 findings were put in this repo on purpose. CodeWatch should report every one of them. Same data for scripts: `expected-findings.json`.

| Type | Planted |
|---|---|
| SAST | 9 |
| SCA | 4 |
| CBOM | 15 |
| AI-BOM | 18 |
| IaC | 16 |
| Secrets | 11 |

## SAST: flaws in the code

| # | CWE | Finding | Location |
|---|---|---|---|
| sast-01 | CWE-489 | Debug page enabled in production | `src/Program.cs:4` |
| sast-02 | CWE-89 | SQL injection | `src/VulnerableController.cs:19` |
| sast-03 | CWE-78 | OS command injection | `src/VulnerableController.cs:35` |
| sast-04 | CWE-22 | Path traversal | `src/VulnerableController.cs:41` |
| sast-05 | CWE-79 | Reflected XSS | `src/VulnerableController.cs:47` |
| sast-06 | CWE-502 | Unsafe deserialization | `src/VulnerableController.cs:53` |
| sast-07 | CWE-611 | XML external entities | `src/VulnerableController.cs:60` |
| sast-08 | CWE-601 | Open redirect | `src/VulnerableController.cs:68` |
| sast-09 | CWE-330 | Predictable random token | `src/VulnerableController.cs:74` |

## SCA: vulnerable dependencies

| # | Package | CVE | Location |
|---|---|---|---|
| sca-01 | Newtonsoft.Json 12.0.1 | CVE-2024-21907 | `packages.lock.json` |
| sca-02 | log4net 2.0.8 | CVE-2018-1285 | `packages.lock.json` |
| sca-03 | SharpZipLib 1.3.2 | CVE-2021-32840 | `packages.lock.json` |
| sca-04 | System.Drawing.Common 4.7.0 | CVE-2021-24112 | `packages.lock.json` |

## CBOM: cryptography in use

| # | Asset | Location |
|---|---|---|
| cbom-01 | AES-256-GCM | `src/CryptoUse.cs:10` |
| cbom-02 | RSA-3072 | `src/CryptoUse.cs:11` |
| cbom-03 | AES-128-ECB | `src/CryptoUse.cs:16` |
| cbom-04 | 3DES-CBC | `src/CryptoUse.cs:19` |
| cbom-05 | MD5 | `src/CryptoUse.cs:20` |
| cbom-06 | SHA-1 | `src/CryptoUse.cs:21` |
| cbom-07 | RSA-1024 | `src/CryptoUse.cs:22` |
| cbom-08 | ECDSA-P-256 | `src/CryptoUse.cs:27` |
| cbom-09 | HMAC-SHA-256 | `src/CryptoUse.cs:28` |
| cbom-10 | PBKDF2-SHA-256 | `src/CryptoUse.cs:29` |
| cbom-11 | RSA-2048 certificate | `qa-fixtures/crypto/certs/server.crt` |
| cbom-12 | RSA-1024 certificate signed with SHA-1 | `qa-fixtures/crypto/certs/weak.crt` |
| cbom-13 | RSA-2048 private key | `qa-fixtures/crypto/certs/server.key` |
| cbom-14 | RSA-1024 private key | `qa-fixtures/crypto/certs/weak.key` |
| cbom-15 | EC-P-256 private key | `qa-fixtures/crypto/certs/ec.key` |

## AI-BOM: AI in use

| # | Kind | Asset | Location |
|---|---|---|---|
| aibom-01 | Model | gpt-4o-mini | `qa-fixtures/ai/AiUse.cs:20` |
| aibom-02 | Model | text-embedding-3-small | `qa-fixtures/ai/AiUse.cs:23` |
| aibom-03 | Model | gpt-4.1 | `qa-fixtures/ai/AiUse.cs:27` |
| aibom-04 | Model | llama3.1:8b | `qa-fixtures/ai/AiUse.cs:32` |
| aibom-05 | Model | claude-sonnet-4-5 | `qa-fixtures/ai/AiUse.cs:34` |
| aibom-06 | Model | tiny-qa.gguf | `qa-fixtures/ai/models/tiny-qa.gguf` |
| aibom-07 | AI service | Anthropic API | `qa-fixtures/ai/AiUse.cs:5` |
| aibom-08 | AI service | Azure OpenAI | `qa-fixtures/ai/AiUse.cs:7` |
| aibom-09 | AI service | Ollama | `qa-fixtures/ai/AiUse.cs:9` |
| aibom-10 | AI service | OpenAI API | `qa-fixtures/ai/AiUse.cs:10` |
| aibom-11 | AI service | Mistral AI API | `qa-fixtures/ai/AiUse.cs:36` |
| aibom-12 | Library | Anthropic 10.1.0 | `qa-fixtures/ai/AiUse.cs:5` |
| aibom-13 | Library | Azure.AI.OpenAI 2.1.0 | `qa-fixtures/ai/AiUse.cs:7` |
| aibom-14 | Library | Microsoft.SemanticKernel 1.66.0 | `qa-fixtures/ai/AiUse.cs:8` |
| aibom-15 | Library | OllamaSharp 5.4.8 | `qa-fixtures/ai/AiUse.cs:9` |
| aibom-16 | Library | OpenAI 2.5.0 | `qa-fixtures/ai/AiUse.cs:10` |
| aibom-17 | MCP server | @modelcontextprotocol/server-github | `qa-fixtures/ai/.mcp.json:3` |
| aibom-18 | MCP server | docs | `qa-fixtures/ai/.mcp.json:8` |

## IaC: misconfigurations

| # | CodeWatch rule | Finding | Location |
|---|---|---|---|
| iac-01 | CW-IAC-AWS-24 | SSH open to the internet | `qa-fixtures/iac/main.tf:2` |
| iac-02 | CW-IAC-AWS-20 | Public S3 bucket | `qa-fixtures/iac/main.tf:12` |
| iac-03 | CW-IAC-AWS-17 | Publicly accessible database | `qa-fixtures/iac/main.tf:21` |
| iac-04 | CW-IAC-AWS-16 | Unencrypted database | `qa-fixtures/iac/main.tf:21` |
| iac-05 | CW-IAC-AWS-3 | Unencrypted volume | `qa-fixtures/iac/main.tf:29` |
| iac-06 | CW-IAC-AWS-62 | IAM policy allows everything | `qa-fixtures/iac/main.tf:35` |
| iac-07 | CW-IAC-K8S-16 | Privileged container | `qa-fixtures/iac/deployment.yaml:2` |
| iac-08 | CW-IAC-K8S-17 | Shares the host PID namespace | `qa-fixtures/iac/deployment.yaml:2` |
| iac-09 | CW-IAC-K8S-19 | Shares the host network | `qa-fixtures/iac/deployment.yaml:2` |
| iac-10 | CW-IAC-K8S-20 | Privilege escalation allowed | `qa-fixtures/iac/deployment.yaml:2` |
| iac-11 | CW-IAC-K8S-23 | Container runs as root | `qa-fixtures/iac/deployment.yaml:2` |
| iac-12 | CW-IAC-K8S-14 | Image uses the latest tag | `qa-fixtures/iac/deployment.yaml:2` |
| iac-13 | CW-IAC-DOCKER-7 | Base image uses the latest tag | `qa-fixtures/iac/Dockerfile:2` |
| iac-14 | CW-IAC-DOCKER-4 | ADD instead of COPY | `qa-fixtures/iac/Dockerfile:3` |
| iac-15 | CW-IAC-DOCKER-1 | SSH port exposed | `qa-fixtures/iac/Dockerfile:4` |
| iac-16 | CW-IAC-DOCKER-3 | Image runs as root | `qa-fixtures/iac/Dockerfile:1` |

## Secrets (all fake)

| # | Finding | Where | Location |
|---|---|---|---|
| secrets-01 | AWS access key ID | Current files | `qa-fixtures/secrets/app.env:2` |
| secrets-02 | AWS secret access key | Current files | `qa-fixtures/secrets/app.env:3` |
| secrets-03 | GitHub token | Current files | `qa-fixtures/secrets/app.env:4` |
| secrets-04 | Stripe key | Current files | `qa-fixtures/secrets/app.env:5` |
| secrets-05 | Slack webhook | Current files | `qa-fixtures/secrets/settings.yaml:2` |
| secrets-06 | Generic API key | Current files | `qa-fixtures/secrets/settings.yaml:3` |
| secrets-07 | Database password in a connection URL | Current files | `qa-fixtures/secrets/settings.yaml:4` |
| secrets-08 | Private key file | Current files | `qa-fixtures/crypto/certs/server.key:1` |
| secrets-09 | Private key file | Current files | `qa-fixtures/crypto/certs/weak.key:1` |
| secrets-10 | Private key file | Current files | `qa-fixtures/crypto/certs/ec.key:1` |
| secrets-11 | GitLab token, deleted but still in Git history | Git history only | `qa-fixtures/secrets/old-deploy.env:1` |

## Must not be reported

Safe code next to the flaws. A finding here is a false positive.

- `src/VulnerableController.cs:27`: Parameterized query (not CWE-89)
- `qa-fixtures/secrets/app.env:6`: Placeholder, not a secret
- `qa-fixtures/ai/AiUse.cs:17`: Model name in a comment (not AI)
- `qa-fixtures/ai/AiUse.cs:18`: A printer model, not an AI model (not AI)

## What else a scan shows

- One planted file can trigger more than one rule. The IaC files, for example, also trigger best-practice checks that are not listed here.
- A vulnerable package usually has more CVEs than the one listed.
