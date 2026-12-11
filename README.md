# Todo.Core

Библиотека на .NET 8.0 для управления списком задач (`TodoItem`, `TodoList`) с настроенным CI/CD (сборка, тестирование xUnit и публикация NuGet-пакета в GitHub Packages).

## Подключение пакета из GitHub Packages

### В Visual Studio
1. Откройте **Tools → Options → NuGet Package Manager → Package Sources**.
2. Добавьте новый источник пакетов:
   - **Name:** `GitHubPackages`
   - **Source:** `https://nuget.pkg.github.com/Mashaxa/index.json`
3. При установке пакета для приватного репозитория укажите:
   - **Username:** `Mashaxa`
   - **Password:** Personal Access Token (PAT) с правом `read:packages`
4. Откройте **Manage NuGet Packages → Browse**, выберите источник `GitHubPackages` и установите пакет **`Todo.Core`**.

### Через .NET CLI
```bash
dotnet nuget add source "[https://nuget.pkg.github.com/Mashaxa/index.json](https://nuget.pkg.github.com/Mashaxa/index.json)" --name "GitHubPackages" --username "Mashaxa" --password "<YOUR_GITHUB_PAT>" --store-password-in-clear-text
dotnet add package Todo.Core --version 0.1.0

