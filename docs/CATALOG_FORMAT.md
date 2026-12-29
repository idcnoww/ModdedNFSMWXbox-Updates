# Update catalog format

The catalog is a UTF-8 JSON document. Schema 2 is implemented by the Android Update Center. Only the fixed data destinations listed below are currently installable.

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

The Android app branch verifies Ed25519 signatures against the pinned key, parses schema-2 catalogs, tracks per-component versions and managed-file hashes, and installs only allowlisted Unlimiter-data and texture-overlay files transactionally. The currently published catalog is signed but empty; no component payloads are released yet.

## Canonical signing payload

The Ed25519 signature covers the UTF-8 JSON object with the top-level `signature` property removed. Canonical serialization rules:

1. Sort object keys lexicographically by Unicode code point.
2. Preserve array order.
3. Emit no insignificant whitespace.
4. Encode strings as JSON strings; emit booleans and null as JSON literals.
5. Emit integer values in base-10 notation.

The app pins key ID `xuen-update-2026` and the following raw Ed25519 public key:

```
W4uMVprN8qRg71LOESeVzQVJcdTcUDwsv/WUTPE7wIU=
```

The corresponding private key is not stored in either repository. Keep it offline and do not commit or upload it. A new signing key requires a planned app update that pins the new public key before switching catalog signatures.
