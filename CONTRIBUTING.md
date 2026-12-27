# Contributing

Thanks for helping keep these examples useful.

1. Fork and create a branch.
2. Keep the learning flow: small, readable examples; explain *why* in a comment when you change an approach.
3. Use practice sites made for automation (DEMOQA, the-internet, Tricentis Demo Web Shop), never real production sites.
4. Run `dotnet build learn-selenium-csharp.slnx -warnaserror` and the tests you touched (`HEADLESS=true` works for browser tests).
5. Don't commit secrets, personal data or generated files.
6. Open a pull request using the template; CI must be green.

Code style follows `.editorconfig`. Add new package versions to `Directory.Packages.props`, not to a `.csproj`.
