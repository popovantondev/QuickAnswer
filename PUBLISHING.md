# Publication and maintenance

Target repository: https://github.com/popovantondev/QuickAnswer

Before publishing, review every source file, image and packaged archive. Run all scripts in `.github/workflows/validate.yml`, including `scripts/audit-public.mjs`. Never upload installed profiles, backups, settings, pairing tokens, real questions or diagnostics. Pattern scanning does not replace visual review.

Publish the browser extension (1.8.4, Edge + Chrome) and Quick Answer Desktop 0.2.0 as two releases: `v1.8.4` (`scripts/package-public.py` builds `QuickAnswer-Extension-<version>.zip` and `SHA256SUMS.txt`) and `desktop-v0.2.0` (`scripts/package-desktop.py <exe>` builds `QuickAnswerDesktop-<version>-windows.zip` and `QuickAnswerDesktop-SHA256SUMS.txt`; build the EXE with `desktop/build.cmd`). The old PowerShell Desktop 0.1 preview stays in release `v1.7.8-desktop-0.1-preview`. The Desktop EXE is not code-signed. Keep license status explicit: no original-code license has been selected. Do not copy another project's license.

Pages serves `main/docs`. Verify all three languages after deployment. Release notes must contain changes, compatibility, installation, limitations and checksums. Use exact release links. Download published archives back and compare SHA-256. Other repositories are not touched; the profile catalog (popovantondev/popovantondev) is updated as a separate step.
