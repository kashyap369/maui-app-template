# Contributing

Thanks for helping improve AppTemplate.

## Before you start

- Read [docs/rules.md](docs/rules.md) and [docs/atomic-design.md](docs/atomic-design.md). They hold the rules every change follows.
- For anything bigger than a small fix, open an issue first so we can agree on the approach.

## Making a change

1. Fork the repo and create a branch from `main` (`feature/<short-name>` or `fix/<short-name>`).
2. Use the scaffolding scripts for new pieces:
   - Components: `./scripts/new-component.ps1 -Level <Atom|Molecule|Organism> -Category <Folder> -Name <Name> [-Xaml]`
   - Features: `./scripts/new-feature.ps1 -Name <Feature> [-Item <Row>]`
3. New components must appear in the matching Gallery page with every variant and state.
4. Colors and sizes come from tokens only. No hex values in components or pages.

## Before you open a pull request

All of these must pass with **0 warnings**:

```powershell
dotnet build src/AppTemplate/AppTemplate.csproj -f net10.0-windows10.0.19041.0
dotnet build src/AppTemplate/AppTemplate.csproj -f net10.0-android
dotnet test tests/AppTemplate.Core.Tests
dotnet test tests/AppTemplate.Tests
```

Add an entry under **Unreleased** in [CHANGELOG.md](CHANGELOG.md) for anything users would notice.

## License

By contributing, you agree that your contributions are licensed under the [MIT License](LICENSE).
