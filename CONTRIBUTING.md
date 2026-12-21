# Contributing to OTAI Desk

Thank you for your interest in contributing to OTAI Desk!

## License

OTAI Desk is licensed under the [GNU Lesser General Public License v2.1](LICENSE) (LGPL-2.1-or-later).

By contributing, you agree that your contributions will be licensed under the same license.

## Developer Certificate of Origin (DCO)

All contributions must include a DCO sign-off. This certifies that you wrote or have the right to submit the code under the project's open-source license.

### How to sign off

Add a `Signed-off-by` line to every commit message:

```
Signed-off-by: Your Name <your.email@example.com>
```

You can do this automatically with:

```bash
git commit -s -m "your commit message"
```

The `-s` flag appends the sign-off using your configured `user.name` and `user.email`.

### What the DCO means

Read the full [Developer Certificate of Origin](DCO) text. In short, you certify that:

- You wrote the contribution (or have the right to submit it).
- You are allowed to submit it under the LGPL-2.1-or-later license.
- You understand the contribution is public and permanently recorded.

## Submitting Changes

1. Fork the repository and create a feature branch.
2. Make your changes, keeping commits focused and reviewable.
3. Ensure all commits are signed off (`git commit -s`).
4. Open a pull request with a clear description of the change.

## Building the static assets

`src/wwwroot/otai-lit-ui.js` and `src/wwwroot/site.css` are committed, so a normal build and the Docker image do not need npm. Only regenerate them when you change a `.razor` page, a stylesheet, or a design-system element.

The design system lives in the OTAI monorepo, so `npm run lit-ui` from `src/` expects a sibling `otai-lit-ui/` checkout and does not run from this repository alone. `npm run css` works anywhere.

```powershell
cd src
npm install
npm run assets
```

A contribution that only needs a different control should say so in the pull request instead of hand-editing the bundled file.

## Code of Conduct

Be respectful, constructive, and collaborative. We are building software for real IT teams -- keep that audience in mind.
