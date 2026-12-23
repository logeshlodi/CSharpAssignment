# Security policy

This is a learning repository; it runs only against public practice sites.

## Reporting a problem
If you find a secret, personal data or a vulnerable dependency in this repository, please use
GitHub's **Report a vulnerability** button on the Security tab (private advisory) rather than a
public issue.

## Practices followed here
- No credentials in code or config: use environment variables or a git-ignored `appsettings.local.json`.
- NuGet audit fails the build on vulnerable packages; Dependabot proposes updates weekly.
- CI runs with read-only repository permissions.
- Tests use obviously fake data and throwaway accounts.
