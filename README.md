# ModdedNFSMWXbox Updates

Public distribution repository for launcher APK releases and signed data-only updates consumed by the ModdedNFSMWXbox Android app.

## Scope

This repository is intended for versioned, non-executable data payloads and a signed component catalog. It must not contain application source code, native libraries, credentials, proprietary tools, or copyrighted game assets without the necessary rights.

## Current status

The Android app on `main` verifies the Ed25519-signed catalog, validates payload hashes, and installs only allowlisted data components transactionally. This repository currently publishes a signed empty catalog; it does not yet publish component packages. A manual workflow is available to validate raw payloads, publish a GitHub Release, and then publish the signed catalog.

## Planned layout

- `catalog/` — signed catalog and schema documentation.
- GitHub Releases — immutable, versioned data-only payload assets referenced by the signed catalog.
- `packages/release-assets/` — raw data files staged for the manual publishing workflow; the app downloads published assets from GitHub Releases, not from this directory.
- `docs/` — publishing and format documentation.

A signed schema-2 catalog is published at `catalog/catalog.json`. It is intentionally empty; no component packages have been released yet.
\n\nSee [docs/PUBLISHING.md](docs/PUBLISHING.md) for the exact payload layout and manual release procedure.\n

## Launcher APK channel

The private `idcnoww/ModdedNFSMWXbox` Build workflow can publish sideloadable launcher APKs here using immutable `launcher-v*` release tags. The Android app checks only these launcher releases for APK updates. Enable publishing by configuring `UPDATES_REPO_TOKEN` in the private repository's Actions secrets; without it, builds remain available only as workflow artifacts. See [docs/PUBLISHING.md](docs/PUBLISHING.md).
