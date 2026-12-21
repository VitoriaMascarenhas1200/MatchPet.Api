# MatchPet — API REST

> ## Acesse o front-end
> **Site publicado:** [`PREENCHER` — clique para abrir o MatchPet](https://SEU-FRONT.onrender.com)
> **Código do front-end:** [github.com/VitoriaMascarenhas1200/MatchPet](https://github.com/VitoriaMascarenhas1200/MatchPet)
>
> Este repositório é o **back-end** (API). O front-end consome esta API.

| O quê | Endereço |
|---|---|
| API publicada | `PREENCHER` (ex.: https://matchpet-api.onrender.com) |

*Trabalho do **Desafio Sprint 04 — Implantação e Documentação de Sistemas**.*

## Problema que a aplicação resolve

Muitos animais resgatados por ONGs de proteção animal esperam por um lar, enquanto muitas pessoas que querem adotar não sabem onde procurar. As informações ficam espalhadas em redes sociais e grupos de mensagem, sem filtros, sem um lugar único para consultar e sem um caminho claro para falar com quem cuida do animal. Do lado das ONGs, divulgar cada pet e organizar os interessados toma tempo que poderia ser dedicado aos cuidados.

O **MatchPet** aproxima as duas pontas: a pessoa encontra pets disponíveis em um só lugar, filtra por espécie, porte, idade, sexo e cidade, dá "match" nos que mais gostou, acompanha o andamento e fala **diretamente com a ONG** pelo WhatsApp. A adoção em si continua sendo conduzida pela ONG, fora do sistema.

**O que a API faz:** cadastro e login de usuários (JWT), catálogo de pets com filtros, matches (criar, listar, alterar status e desfazer), contato com a ONG e gerenciamento da própria conta (editar dados, trocar a senha e excluir a conta).

## Tecnologias utilizadas

| Camada | Tecnologia |
|---|---|
| Linguagem e framework | C# · ASP.NET Core 10 (Web API com Controllers) |
| Acesso a dados (ORM) | Entity Framework Core 9 + Pomelo.EntityFrameworkCore.MySql 9 |
| Banco de dados | MySQL 8 |
| Autenticação | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`) |
| Senhas | BCrypt.Net-Next (hash com salt) |
| Documentação | Swagger / Swashbuckle (com botão **Authorize** para o token) |
| Conexão direta | MySqlConnector (verificação de saúde do banco) |
| Deploy | Docker + Render |
| Versionamento | Git e GitHub |
| Front-end | Angular 20 (repositório separado, linkado no topo) |

## Como rodar a aplicação

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- MySQL 8 em execução, com um usuário que possa criar banco e tabelas

### Passo a passo

**1. Clonar o repositório**

```bash
git clone https://github.com/VitoriaMascarenhas1200/MatchPet-Api.git
cd MatchPet-Api
```

Entre na pasta que contém o arquivo `MatchPet.Api.csproj`. Os comandos abaixo são executados nela.

**2. Configurar a conexão com o MySQL**

No `appsettings.json`, ajuste servidor, porta, banco e usuário:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=matchpet;Password=COLOQUE SUA SENHA AQUI;User=root;AllowPublicKeyRetrieval=True;"
}
```

O banco `matchpet` **não precisa existir**: a API o cria (se o usuário tiver permissão). Para criá-lo manualmente:

```sql
CREATE DATABASE matchpet CHARACTER SET utf8mb4;
```

**3. Informar os segredos (senha do banco e chave do JWT)**

Com o **User Secrets** do .NET, a partir da pasta do projeto:

```bash
dotnet user-secrets set "Db:Password" "SENHA_DO_SEU_MYSQL"
dotnet user-secrets set "Jwt:Key" "uma-chave-secreta-com-no-minimo-32-caracteres"
```

- `Db:Password`: senha do usuário do MySQL. Se ele não tem senha, pule esta linha.
- `Jwt:Key`: qualquer texto com **32 caracteres ou mais**. Sem ela, a API não inicia.

*Alternativa:* colocar `Password=...;` na connection string e acrescentar `"Jwt": { "Key": "..." }` no `appsettings.json`.

**4. Executar**

```bash
dotnet run --launch-profile http
```

A API sobe em **http://localhost:5024**. Quando o terminal mostrar `Now listening on: http://localhost:5024`, **abra no navegador http://localhost:5024/swagger** para ver a documentação e testar os endpoints (o `dotnet run` não abre o navegador sozinho). Na primeira execução ela cria as tabelas e carrega 24 pets e 4 ONGs. Não é preciso rodar script SQL nem migration.

**5. Verificar**

| Endereço | Resposta esperada |
|---|---|
| http://localhost:5024/api/health | `{"status":"ok"}` |
| http://localhost:5024/api/health/banco | `{"status":"ok","banco":"conectado"}` |
| http://localhost:5024/api/pets/cidades | `["Camaçari","Lauro de Freitas","Salvador"]` |

**6. Rodar o front-end (opcional)**

Siga o README do [repositório do front-end](https://github.com/VitoriaMascarenhas1200/MatchPet). Com a API em `localhost:5024`, o front em `http://localhost:4200` já se conecta.

### Configuração

Cada valor pode vir do `appsettings.json`, do User Secrets ou de **variável de ambiente** (use `__` no lugar de `:`). A variável de ambiente tem prioridade.

| Configuração | Variável de ambiente | Obrigatória | Descrição |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | Sim | Servidor, porta, banco e usuário do MySQL |
| `Db:Password` | `Db__Password` | Se o banco tiver senha | Senha do MySQL (substitui a da connection string) |
| `Jwt:Key` | `Jwt__Key` | Sim | Chave de assinatura do JWT (mínimo 32 caracteres) |
| `Cors:Origins` | `Cors__Origins` | Em produção | Endereços do front liberados, separados por vírgula. Padrão: `http://localhost:4200` |

### Como testar

**Pelo Swagger**

1. Abra `/swagger`.
2. Em `POST /api/auth/cadastro`, clique em **Try it out**, preencha dados reais (e-mail válido, senha de 8+ caracteres) e execute. Copie o `token` da resposta.
3. Clique em **Authorize** (cadeado), cole **somente o token** (sem escrever `Bearer`) e confirme.
4. Em `GET /api/pets`, execute e anote o `id` de um pet.
5. Em `POST /api/matches/{petId}`, informe o id: resposta `204`.
6. Em `GET /api/matches`, confira o pet com o status `aguardando_contato`.
7. Em `PUT /api/matches/{petId}`, envie `{"status":"visita_agendada"}` e confira de novo.
8. Teste `DELETE /api/matches/{petId}`. Por último, `DELETE /api/usuarios/me` com a senha da conta de teste.

**Pelo Postman:** em **Import → Link**, informe `<endereço da API>/swagger/v1/swagger.json`. Para as rotas protegidas, use **Authorization → Bearer Token**.

**Pelo terminal (curl)**

```bash
API=http://localhost:5024

curl -X POST $API/api/auth/cadastro -H "Content-Type: application/json" \
  -d '{"nome":"Maria Silva","email":"maria@email.com","senha":"12345678","aceitouTermos":true,"aceitouLGPD":true}'

curl "$API/api/pets?especie=gato"

curl -X POST $API/api/matches/1 -H "Authorization: Bearer SEU_TOKEN"
curl $API/api/matches -H "Authorization: Bearer SEU_TOKEN"
```

## Endpoints

Base: `/api`. A coluna **Auth** indica se é preciso enviar o cabeçalho `Authorization: Bearer <token>`.

### Saúde

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/health` | Não | A API está no ar? |
| GET | `/api/health/banco` | Não | A API consegue falar com o MySQL? |

### Autenticação

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/api/auth/cadastro` | Não | Cria a conta e devolve o usuário com o `token` |
| POST | `/api/auth/login` | Não | Autentica e devolve o usuário com o `token` |

```json
// POST /api/auth/cadastro
{ "nome": "Maria Silva", "email": "maria@email.com", "senha": "12345678", "aceitouTermos": true, "aceitouLGPD": true }

// POST /api/auth/login
{ "email": "maria@email.com", "senha": "12345678" }
```

### Pets

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/pets` | Não | Lista pets. Filtros opcionais: `especie`, `porte`, `faixaEtaria`, `sexo`, `cidade` |
| GET | `/api/pets/recentes` | Não | Os 6 pets resgatados mais recentemente |
| GET | `/api/pets/cidades` | Não | Cidades com pets cadastrados |

Valores dos filtros: `especie` (cachorro, gato, coelho, hamster, calopsita, periquito, porquinho-da-india) · `porte` (pequeno, medio, grande) · `faixaEtaria` (filhote, adulto, idoso) · `sexo` (macho, femea). Exemplo: `GET /api/pets?especie=gato&cidade=Salvador`.

### Matches

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/matches` | Sim | Lista os matches do usuário logado, com os dados do pet e o WhatsApp da ONG |
| POST | `/api/matches/{petId}` | Sim | Registra o match com o pet |
| PUT | `/api/matches/{petId}` | Sim | Altera o status do match |
| DELETE | `/api/matches/{petId}` | Sim | Desfaz o match |

```json
// PUT /api/matches/{petId}
{ "status": "visita_agendada" }
```

### Usuário (a conta de quem está logado)

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/usuarios/me` | Sim | Mostra o perfil |
| PUT | `/api/usuarios/me` | Sim | Altera nome e e-mail |
| PUT | `/api/usuarios/me/senha` | Sim | Troca a senha |
| DELETE | `/api/usuarios/me` | Sim | **Exclui a conta** e todos os seus matches |

```json
// PUT /api/usuarios/me
{ "nome": "Maria Souza", "email": "maria.souza@email.com" }

// PUT /api/usuarios/me/senha
{ "senhaAtual": "12345678", "novaSenha": "abcdefgh" }

// DELETE /api/usuarios/me
{ "senha": "abcdefgh" }
```

## Códigos de resposta

| Código | Quando acontece |
|---|---|
| `200 OK` | Consulta ou operação com corpo de resposta |
| `204 No Content` | Operação concluída sem corpo (match criado, alterado ou removido; senha trocada; conta excluída) |
| `400 Bad Request` | Dados inválidos, termos não aceitos, status inválido ou senha atual incorreta |
| `401 Unauthorized` | Token ausente, inválido ou expirado; ou e-mail/senha incorretos no login |
| `404 Not Found` | Pet ou match inexistente |
| `409 Conflict` | E-mail já cadastrado em outra conta |
| `503 Service Unavailable` | API sem acesso ao banco (`/api/health/banco`) |

**Por endpoint (os principais)**

| Endpoint | Respostas possíveis |
|---|---|
| `POST /api/auth/cadastro` | 200, 400, 409 |
| `POST /api/auth/login` | 200, 400, 401 |
| `GET /api/pets` (e demais GET de pets) | 200 |
| `GET /api/matches` | 200, 401 |
| `POST /api/matches/{petId}` | 204, 401, 404 |
| `PUT /api/matches/{petId}` | 204, 400, 401, 404 |
| `DELETE /api/matches/{petId}` | 204, 401, 404 |
| `GET /api/usuarios/me` | 200, 401 |
| `PUT /api/usuarios/me` | 200, 400, 401, 409 |
| `PUT /api/usuarios/me/senha` | 204, 400, 401 |
| `DELETE /api/usuarios/me` | 204, 400, 401 |
| `GET /api/health/banco` | 200, 503 |

As mensagens de erro de negócio vêm em JSON no formato `{ "message": "..." }`. Erros de validação de campos vêm na lista padrão do ASP.NET (`errors`).

## Estrutura do repositório

```
MatchPet.Api/
├── Controllers/
│   ├── AuthController.cs      # cadastro e login
│   ├── PetsController.cs      # catálogo, filtros, recentes, cidades
│   ├── MatchesController.cs   # listar, criar, alterar status e remover matches
│   ├── UsuariosController.cs  # perfil, alterar dados/senha, excluir conta
│   └── HealthController.cs    # saúde da API e do banco
├── Data/
│   ├── AppDbContext.cs        # mapeamento do EF Core + carga inicial (Seed)
│   ├── ConexaoBanco.cs        # connection string usada no /api/health/banco
│   └── pets.json              # catálogo inicial: 24 pets
├── DTOs/Dtos.cs               # contratos de entrada e saída, com validação
├── Models/Entidades.cs        # entidades: Usuario, Ong, Pet, Match
├── Services/TokenService.cs   # geração do JWT
├── Properties/launchSettings.json  # portas do ambiente local
├── appsettings.json           # configuração sem segredos
├── Dockerfile                 # imagem usada no deploy
└── Program.cs                 # composição da aplicação
```
