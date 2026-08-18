# Reserva de Equipamentos

Aplicação .NET 9 para controlar o cadastro e a reserva de equipamentos audiovisuais. A solução contém uma API REST e uma interface Blazor Server que usam o mesmo banco SQL Server.

## Principais recursos

- Cadastro, edição e remoção protegida de equipamentos.
- Criação e cancelamento de reservas.
- Equipamento bloqueado automaticamente enquanto possui reserva ativa e liberado no cancelamento.
- Validação no formulário, na API e na camada de serviço.
- API documentada com Swagger no ambiente de desenvolvimento.

## Estrutura

| Projeto | Responsabilidade |
| --- | --- |
| `Reserva.Domain` | Entidades e validações de entrada. |
| `Reserva.Infrastructure` | Entity Framework Core e regras de negócio. |
| `Reserva.Api` | API REST em `/api/reservas` e `/api/equipamentos`. |
| `Reserva.Web` | Interface Blazor Server. |

## Executar localmente

1. Instale o [.NET SDK 9](https://dotnet.microsoft.com/download/dotnet/9.0).
2. Para desenvolvimento, copie `appsettings.Development.example.json` para `appsettings.Development.json` dentro de `Reserva.Web` e `Reserva.Api`. A configuração padrão usa SQLite e cria a base local automaticamente, sem exigir instalação de banco.
3. Inicie a interface:

   ```powershell
   dotnet run --project Reserva.Web
   ```

4. Opcionalmente, inicie a API em outro terminal:

   ```powershell
   dotnet run --project Reserva.Api
   ```

No ambiente de desenvolvimento, o Swagger fica disponível em `/swagger` na porta exibida pelo projeto da API.

## Usar SQL Server

Para um ambiente compartilhado ou de produção, defina `Database:Provider` como `SqlServer` e configure uma connection string SQL Server via User Secrets ou variável de ambiente. Depois aplique as migrations:

   ```powershell
   dotnet tool install --global dotnet-ef --version 9.0.4
   $env:RESERVA_CONNECTION_STRING = "Server=localhost\\SQLEXPRESS;Database=ReservaDb;Trusted_Connection=True;TrustServerCertificate=True"
   dotnet ef database update --project Reserva.Infrastructure --startup-project Reserva.Web
   ```

## Verificação

```powershell
dotnet restore Reserva.sln
dotnet build Reserva.sln --no-restore
```

## Configuração segura

Não há connection string versionada. Em vez de criar `appsettings.Development.json`, você pode definir `Database__Provider` e `ConnectionStrings__DefaultConnection` no ambiente ou usar User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sua connection string>" --project Reserva.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sua connection string>" --project Reserva.Api
```
