# ModdedNFSMWXbox Updates

Public distribution repository for data-only updates consumed by the ModdedNFSMWXbox Android app.

## Scope

This repository is intended for versioned, non-executable data payloads and a signed component catalog. It must not contain application source code, native libraries, credentials, proprietary tools, or copyrighted game assets without the necessary rights.

## Current status

The Android app branch now verifies the Ed25519-signed catalog, validates payload hashes, and installs only allowlisted data components transactionally. This repository currently publishes a signed empty catalog; it does not yet publish component packages.

## Planned layout

- `catalog/` — signed catalog and schema documentation.
- GitHub Releases — immutable, versioned data-only payload assets referenced by the signed catalog.
- `packages/` — reserved for future package metadata; the app does not fetch payloads from this directory.
- `docs/` — publishing and format documentation.

A signed schema-2 catalog is published at `catalog/catalog.json`. It is intentionally empty; no component packages have been released yet.
