# Journey-Rocketseat-TripUsecase
Api de viagens criada na jornada de c# no evento da Rocketseat

## Como rodar

Precisa do .NET 10. O banco SQLite não fica no repositório; a migração o recria.

```bash
cd WebApi
dotnet tool restore
dotnet ef database update
export Auth__Username="..." Auth__Password="..."   # sem isso o login fica desligado
export Jwt__Key="..."                              # opcional, 32 caracteres ou mais
dotnet run
```

Criar, alterar e apagar pedem o token de `POST /api/v1/auth`. Para liberar um site em outra origem, use `Cors__Origins__0`.

Testes: `dotnet test TestProject1`.

## Sobre o projeto

Feito em 2024, na jornada de C# da Rocketseat, e atualizado em 2026 para o .NET 10. Na revisão usei IA (Claude Code) como apoio para conferir segurança e testes.
