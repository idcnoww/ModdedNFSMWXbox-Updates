# ModdedNFSMWXbox Updates

Public distribution repository for data-only updates consumed by the ModdedNFSMWXbox Android app.

## Scope

This repository is intended for versioned, non-executable data payloads and a signed component catalog. It must not contain application source code, native libraries, credentials, proprietary tools, or copyrighted game assets without the necessary rights.

## Current status

The Update Center integration is still under development. Do not treat this repository as a production update source until the app verifies the catalog's Ed25519 signature, validates payload hashes, and installs components transactionally.

## Planned layout

- `catalog/` — signed catalog and schema documentation.
- `packages/` — versioned data-only component packages.
- `docs/` — publishing and format documentation.

A signed schema-2 catalog is published at `catalog/catalog.json`. It is intentionally empty; no component packages have been released yet.
