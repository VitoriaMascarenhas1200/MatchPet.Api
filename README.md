# MatchPet — API REST

> ## Acesse o front-end
> **Site publicado:** [`PREENCHER` — clique para abrir o MatchPet](https://SEU-FRONT.onrender.com)
> **Código do front-end:** [github.com/VitoriaMascarenhas1200/MatchPet](https://github.com/VitoriaMascarenhas1200/MatchPet)

| API publicada | Swagger (testar os endpoints) |
|---|---|
| `PREENCHER` (ex.: https://matchpet-api.onrender.com) | `PREENCHER` /swagger |

> **Plano gratuito do Render:** a API "dorme" após cerca de 15 minutos sem uso, e a primeira chamada depois disso pode levar cerca de 1 minuto. Aguarde e tente de novo.

*Trabalho do Desafio Sprint 04 — Implantação e Documentação de Sistemas.*

## Problema que a aplicação resolve

Muitos animais resgatados por ONGs de proteção animal esperam por um lar, enquanto muitas pessoas que querem adotar não sabem onde procurar. As informações ficam espalhadas em redes sociais e grupos de mensagem, sem filtros, sem um lugar único para consultar e sem um caminho claro para falar com quem cuida do animal. Do lado das ONGs, divulgar cada pet e organizar os interessados toma tempo que poderia ser dedicado aos cuidados.

O **MatchPet** aproxima as duas pontas: a pessoa encontra pets disponíveis em um só lugar, filtra por espécie, porte, idade, sexo e cidade, dá "match" nos que mais gostou (até 3 ao mesmo tempo), acompanha o andamento e fala **diretamente com a ONG** pelo WhatsApp. Um **painel de administrador** permite cadastrar e editar os pets e acompanhar os matches. A adoção em si continua sendo conduzida pela ONG, fora do sistema.

## Tecnologias utilizadas

| Camada | Tecnologia |
|---|---|
| Linguagem e framework | C# · ASP.NET Core 10 (Web API com Controllers) |
| Acesso a dados (ORM) | Entity Framework Core 9 + Pomelo.EntityFrameworkCore.MySql 9 |
| Banco de dados | MySQL 8 |
| Autenticação e perfis | JWT Bearer, com perfis de usuário e administrador |
| Senhas | BCrypt.Net-Next (hash com salt) |
| Documentação | Swagger / Swashbuckle (com botão **Authorize** para o token) |
| Deploy | Docker + Render |
| Versionamento | Git e GitHub |
| Front-end | Angular 20 (repositório separado, linkado no topo) |

## Como rodar a aplicação

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- MySQL 8 em execução, com um usuário que possa criar banco e tabelas
- Git

### Passo a passo

**1. Clonar o repositório e entrar na pasta do projeto**

```bash
git clone https://github.com/VitoriaMascarenhas1200/MatchPet-api.git
cd MatchPet-api/MatchPet.Api
```

Os comandos seguintes são executados na pasta que contém o arquivo `MatchPet.Api.csproj` (`MatchPet.Api`).

**2. Configurar o `appsettings.json`**

Ajuste a conexão com o seu MySQL (servidor, porta, usuário e senha). As seções `Jwt` e `Admin` também precisam existir:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=matchpet;User=root;Password=SUA_SENHA;AllowPublicKeyRetrieval=True;"
},
"Jwt": {
  "Key": "chave-de-desenvolvimento-com-no-minimo-32-caracteres"
},
"Admin": {
  "Email": "admin@matchpet.com",
  "Senha": "Admin@12345"
}
```

- O banco `matchpet` **não precisa existir**: a API o cria (se o usuário tiver permissão). Para criá-lo manualmente: `CREATE DATABASE matchpet CHARACTER SET utf8mb4;`
- `Jwt:Key` deve ter **32 caracteres ou mais**. Sem ela, a API não inicia.
- `Admin` define a conta de administrador, criada automaticamente na inicialização.

**3. Executar**

```bash
dotnet run --launch-profile http
```

Quando o terminal mostrar `Now listening on: http://localhost:5024`, abra no navegador **http://localhost:5024/swagger** para ver e testar os endpoints. Na primeira execução a API cria as tabelas e carrega 24 pets e 4 ONGs. Não é preciso rodar script SQL nem migration.

**4. Verificar**

| Endereço | Resposta esperada |
|---|---|
| http://localhost:5024/api/health | `{"status":"ok"}` |
| http://localhost:5024/api/health/banco | `{"status":"ok","banco":"conectado"}` |
| http://localhost:5024/api/pets/cidades | `["Camaçari","Lauro de Freitas","Salvador"]` |

**5. Contas para teste**

| Perfil | Como obter |
|---|---|
| Usuário comum | Criar em `POST /api/auth/cadastro` (senha de 8+ caracteres) |
| Administrador | Login com o e-mail e a senha da seção `Admin` (padrão: `admin@matchpet.com` / `Admin@12345`) |

**6. Testar no Swagger**

1. Faça login em `POST /api/auth/login` e copie o `token` da resposta.
2. Clique em **Authorize** (cadeado, no topo), cole **somente o token** (sem escrever `Bearer`) e confirme.
3. Teste as rotas protegidas. Em `GET /api/pets` anote o `id` de um pet e use-o em `POST /api/matches/{petId}`.
4. As rotas do grupo **Admin** só funcionam com o token da conta de administrador.

**7. Rodar o front-end (opcional)**

Siga o README do [repositório do front-end](https://github.com/VitoriaMascarenhas1200/MatchPet). Com a API em `localhost:5024`, o front em `http://localhost:4200` já se conecta.

### Configuração em produção

Cada valor do `appsettings.json` pode ser substituído por **variável de ambiente** (use `__` no lugar de `:`), que tem prioridade. No Render, defina:

| Variável | Valor |
|---|---|
| `ConnectionStrings__DefaultConnection` | `Server=SERVIDOR;Port=3306;Database=BANCO;User=USUARIO;Password=SENHA;` |
| `Jwt__Key` | texto aleatório com 32+ caracteres |
| `Admin__Email` e `Admin__Senha` | e-mail e senha do administrador |
| `Cors__Origins` | endereço do front publicado, sem barra no final |

## Endpoints

Base: `/api`. A coluna **Auth** indica o que a rota exige: **Não** (pública), **Sim** (qualquer usuário logado, com o cabeçalho `Authorization: Bearer <token>`) ou **Admin** (somente a conta de administrador).

### Saúde

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/health` | Não | A API está no ar? |
| GET | `/api/health/banco` | Não | A API consegue falar com o MySQL? |

### Autenticação

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/api/auth/cadastro` | Não | Cria a conta e devolve o usuário com o `token` e o `papel` |
| POST | `/api/auth/login` | Não | Autentica e devolve o usuário com o `token` e o `papel` (`usuario` ou `admin`) |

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
| POST | `/api/matches/{petId}` | Sim | Registra o match com o pet (máximo de **3** por usuário) |
| PUT | `/api/matches/{petId}` | Sim | Altera o status do match |
| DELETE | `/api/matches/{petId}` | Sim | Desfaz o match |

```json
// PUT /api/matches/{petId}  (status: aguardando_contato, visita_agendada ou adocao_concluida)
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

### Administrador

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/admin/resumo` | Admin | Totais de usuários, pets, ONGs e matches |
| GET | `/api/admin/ongs` | Admin | Lista as ONGs |
| GET | `/api/admin/pets` | Admin | Lista todos os pets (com `ongId`) |
| POST | `/api/admin/pets` | Admin | Cadastra um pet |
| PUT | `/api/admin/pets/{id}` | Admin | Edita um pet |
| DELETE | `/api/admin/pets/{id}` | Admin | Exclui um pet e os matches feitos com ele |
| GET | `/api/admin/matches` | Admin | Lista os matches de todos os usuários |
| PUT | `/api/admin/matches/{id}/status` | Admin | Altera o status de um match |

```json
// POST /api/admin/pets
{
  "id": 0, "nome": "Mel", "especie": "gato", "raca": "SRD", "porte": "pequeno", "faixaEtaria": "adulto",
  "idadeAnos": 2, "sexo": "femea", "cidade": "Salvador", "estado": "BA", "ongId": 1,
  "foto": "/img/mel.jpg", "descricao": "Gata carinhosa e calma.", "temperamento": "calma,dócil",
  "vacinado": true, "castrado": false, "dataResgate": "2026-12-01"
}
```

## Códigos de resposta

| Código | Quando acontece |
|---|---|
| `200 OK` | Consulta ou operação com corpo de resposta |
| `201 Created` | Pet cadastrado pelo administrador |
| `204 No Content` | Operação concluída sem corpo (match criado, alterado ou removido; senha trocada; conta ou pet excluídos) |
| `400 Bad Request` | Dados inválidos, termos não aceitos, status inválido, ONG inexistente ou senha atual incorreta |
| `401 Unauthorized` | Token ausente, inválido ou expirado; ou e-mail/senha incorretos no login |
| `403 Forbidden` | Usuário logado, mas sem perfil de administrador, tentando acessar `/api/admin` |
| `404 Not Found` | Pet ou match inexistente |
| `409 Conflict` | E-mail já cadastrado ou reservado, ou limite de 3 matches atingido |
| `503 Service Unavailable` | API sem acesso ao banco (`/api/health/banco`) |

**Por endpoint**

| Endpoint | Respostas possíveis |
|---|---|
| `POST /api/auth/cadastro` | 200, 400, 409 |
| `POST /api/auth/login` | 200, 400, 401 |
| `GET /api/pets` (e demais GET de pets) | 200 |
| `GET /api/matches` | 200, 401 |
| `POST /api/matches/{petId}` | 204, 401, 404, 409 |
| `PUT /api/matches/{petId}` | 204, 400, 401, 404 |
| `DELETE /api/matches/{petId}` | 204, 401, 404 |
| `GET /api/usuarios/me` | 200, 401 |
| `PUT /api/usuarios/me` | 200, 400, 401, 409 |
| `PUT /api/usuarios/me/senha` | 204, 400, 401 |
| `DELETE /api/usuarios/me` | 204, 400, 401 |
| `GET /api/admin/resumo`, `/ongs`, `/pets`, `/matches` | 200, 401, 403 |
| `POST /api/admin/pets` | 201, 400, 401, 403 |
| `PUT /api/admin/pets/{id}` | 200, 400, 401, 403, 404 |
| `DELETE /api/admin/pets/{id}` | 204, 401, 403, 404 |
| `PUT /api/admin/matches/{id}/status` | 204, 400, 401, 403, 404 |
| `GET /api/health/banco` | 200, 503 |

As mensagens de erro de negócio vêm em JSON no formato `{ "message": "..." }`. Erros de validação de campos vêm na lista padrão do ASP.NET (`errors`).

## Estrutura do repositório

```
MatchPet-api/
└── docs/                          # documento com as regras de negócio e todas as funcionalidades 
└── MatchPet.Api/
    ├── Controllers/
    │   ├── AuthController.cs      # cadastro e login
    │   ├── PetsController.cs      # catálogo, filtros, recentes, cidades
    │   ├── MatchesController.cs   # listar, criar, alterar status e remover matches
    │   ├── UsuariosController.cs  # perfil, alterar dados/senha, excluir conta
    │   ├── AdminController.cs     # painel do administrador: pets e matches
    │   └── HealthController.cs    # saúde da API e do banco
    ├── Data/
    │   ├── AppDbContext.cs        # mapeamento do EF Core + carga inicial (Seed)
    │   ├── ConexaoBanco.cs        # connection string usada no /api/health/banco
    │   └── pets.json              # catálogo inicial: 24 pets
    ├── DTOs/Dtos.cs               # contratos de entrada e saída, com validação
    ├── Models/Entidades.cs        # entidades: Usuario, Ong, Pet, Match
    ├── Services/TokenService.cs   # geração do JWT (e identificação do administrador)
    ├── Properties/launchSettings.json  # portas do ambiente local
    ├── appsettings.json           # configuração (banco, JWT, administrador, CORS)
    ├── Dockerfile                 # imagem usada no deploy
    ├── MatchPet.Api.csproj        # projeto e pacotes NuGet
    └── Program.cs                 # composição da aplicação
```
