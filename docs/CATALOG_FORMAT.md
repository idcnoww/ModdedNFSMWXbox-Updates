# Update catalog format (draft)

The catalog is a UTF-8 JSON document. This document is a design contract, not a production-ready catalog.

## Required top-level fields

- `schema`: integer, currently `2`.
- `components`: array of component records.
- `signature`: signature metadata containing `algorithm` (`Ed25519`), `keyId`, and `value`.

## Component record

Each component record identifies a stable `id`, a semantic `version`, and one or more payload files. Each payload file must declare a safe relative package path, byte size, and SHA-256 digest.

## Security requirements

1. The app must verify the Ed25519 signature over a precisely canonicalized catalog representation using a public key pinned in the installed app.
2. Reject unknown schema versions, duplicate component IDs, duplicate paths, absolute paths, traversal segments, backslashes, malformed hashes, and size-limit violations.
3. Resolve installation destinations from an app-side allowlist. Never accept arbitrary destination paths from the catalog.
4. Verify every downloaded payload's exact byte size and SHA-256 before installation.
5. Install each component through staging and a transaction journal, with rollback on failure.
6. Do not mark a component supported until its runtime consumer exists and is validated.

## Current implementation status

The private app branch contains a schema-2 parser and signature-metadata parsing. Cryptographic Ed25519 verification, production canonicalization, the universal transactional installer, and installed-version tracking are not yet complete. Therefore, this repository intentionally contains no production catalog.
