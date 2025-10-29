# Sistema Universitário (Clean Architecture + DDD) - Projeto gerado

Estrutura:
- Domain (Class Library) - entidades e interfaces
- Application (Class Library) - DTOs, interfaces e serviços
- Infrastructure (Class Library) - EF Core DbContext e Repositório
- Presentation (ASP.NET Core MVC) - Controllers e Views

## Como abrir e executar (Windows / VS Code / Visual Studio)

1. Certifique-se de ter .NET 7 SDK instalado e SQL Server LocalDB (LocalDB vem com Visual Studio; também pode usar `SqlLocalDB`).
2. Abra o diretório `src/Presentation` no terminal ou no Visual Studio.
3. Restaure pacotes:
   ```
   dotnet restore
   ```
4. (Opcional) Caso deseje executar migrations embutidas, instale as ferramentas `dotnet ef`:
   ```
   dotnet tool install --global dotnet-ef
   ```
5. Crie as migrações e atualize o banco (no diretório `src/Presentation`):
   ```
   dotnet ef migrations add InitialCreate -p ../Infrastructure/Infrastructure.csproj -s ./Presentation.csproj --output-dir ../Infrastructure/Migrations
   dotnet ef database update -p ../Infrastructure/Infrastructure.csproj -s ./Presentation.csproj
   ```
   *Obs:* Use `-p` e `-s` conforme sua organização. O `DbContextFactory` foi incluído em `Infrastructure` para auxiliar o `dotnet ef`.
6. Execute:
   ```
   dotnet run --project src/Presentation/Presentation.csproj
   ```
7. Acesse `https://localhost:5001/Students` (ou a porta indicada no console).

Se preferir, abra a solução em Visual Studio e execute normalmente.

--- 

Este projeto foi gerado automaticamente por ChatGPT como base funcional para seu trabalho. Boa sorte no desenvolvimento!  
