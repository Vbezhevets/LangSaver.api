# API tests

Prerequisites: .NET 8 SDK and Docker running. The first run may need to download the PostgreSQL image.

From the repository root:

```bash
dotnet test tests/LangSaver.Tests/LangSaver.Tests.csproj
```

The tests start the API in memory and use a temporary PostgreSQL container and automatically registered test users. The container is removed after the tests.

Coverage: access without a token, word creation/retrieval/deletion with a manual translation, and four same-language validation cases. See `BUG_REPORT.md` for the reported regression.
