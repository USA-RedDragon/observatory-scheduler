Observatory Scheduler 5.8.2.244: targets next to the Moon are framed without a plate solve.

- **Moon within 4°**: the plan slews to the target and turns the rotator to the target angle by its synced offset, instead of a Center that cannot solve a moonlit frame.

Includes everything in 5.8.2.243. No database changes. Requires NINA 3.1.2.9001 or later and an astro-stacker that publishes expected scores per target. Install with install-plugin.ps1 and warm-camera.ps1 from this folder.
