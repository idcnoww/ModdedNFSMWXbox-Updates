# Catalog

The public catalog is `catalog.json`. It is signed with Ed25519 using key ID `xuen-update-2026`; the matching public key is pinned in the Android app.

The initial catalog is intentionally empty and signed. This lets installed builds verify the update channel before any component packages are released. It does not advertise fake versions or packages.

A component may be added only after its consumer and fixed installer destination are implemented in the app. Every release asset must match the catalog's declared size and SHA-256 digest.
