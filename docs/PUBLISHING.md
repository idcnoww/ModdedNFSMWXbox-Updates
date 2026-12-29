# Manual publishing process

Publishing is intentionally manual. Do not add automatic `push`, `pull_request`, or scheduled publishing triggers. Any future GitHub Actions workflow must use `workflow_dispatch` only, and must not be run without explicit authorization.

## Before publishing

1. Confirm the target component is supported by an implemented runtime consumer in the Android app.
2. Build a data-only package. Do not include DEX/JAR code, APKs, native libraries, executable scripts, credentials, proprietary tools, or game assets unless distribution rights are established.
3. Record the exact package byte size and SHA-256 digest.
4. Prepare the catalog using the documented schema and the app's pinned signing key.
5. Verify the Ed25519 signature independently and test catalog rejection for tampering.
6. Test download, hash validation, installation, interruption recovery, and rollback on a device before publishing.

## Release

Publish immutable, versioned payloads as assets on a GitHub Release. The app resolves each catalog `asset` name from the latest release, so retain the complete set of assets referenced by the current catalog on every new latest release. Then publish the signed catalog under `catalog/` only after all checks pass. Never publish a catalog that advertises an unsupported component.

## Current status

The app pins the `xuen-update-2026` Ed25519 public key and a signed empty catalog is published. No component packages have been released yet.
