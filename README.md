# Year Progress Bar

Um experimento que calcula o progresso do ano corrente em UTC e atualiza um README com uma barra de 30 caracteres. A mesma ideia foi implementada de forma independente em C#, JavaScript, Python e Go.

## Implementações

- [C#](csharp/README.md)
- [JavaScript](js/README.md)
- [Python](python/README.md)
- [Go](go/README.md)

## Resumo

| Linguagem | Execução local |
| --- | --- |
| C# | `docker compose run --rm --user "$(id -u):$(id -g)" csharp` |
| JavaScript | `docker compose run --rm --user "$(id -u):$(id -g)" js` |
| Python | `docker compose run --rm --user "$(id -u):$(id -g)" python` |
| Go | `docker compose run --rm --user "$(id -u):$(id -g)" go` |

## Como executar

```bash
docker compose run --rm --user "$(id -u):$(id -g)" csharp
docker compose run --rm --user "$(id -u):$(id -g)" js
docker compose run --rm --user "$(id -u):$(id -g)" python
docker compose run --rm --user "$(id -u):$(id -g)" go
```

Cada container grava somente o README da própria linguagem no volume `/workspace`; nenhum container recebe credenciais ou executa `git push`. Em Linux, use `--user "$(id -u):$(id -g)"` para evitar arquivos criados como `root`.
