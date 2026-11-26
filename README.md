# 🔗 EncurtaLink

Um encurtador de URLs simples, leve e rápido construído com **ASP.NET Core Minimal API** em **.NET 10** e persistência local em JSON — sem banco de dados externo e sem dependências adicionais.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Minimal%20API-239120?style=flat&logo=csharp&logoColor=white)
![JSON](https://img.shields.io/badge/Persistência-JSON-000000?style=flat&logo=json&logoColor=white)

---

## ✨ Funcionalidades

- **Encurtamento de URLs**: gera códigos curtos aleatórios de 6 caracteres a partir de um `Guid`.
- **Validação de endereço**: verifica se a URL informada é absoluta e válida (`http://` ou `https://`).
- **Redirecionamento automático**: redireciona o usuário diretamente para a URL original ao acessar o código curto.
- **Contagem de cliques e métricas**: registra a quantidade de acessos e a data/hora de criação (UTC) de cada link.
- **Persistência em disco**: salva automaticamente os links e cliques no arquivo `links.json`, mantendo os dados entre reinicializações.

---

## 🛠️ Tecnologias

- [.NET 10](https://dotnet.microsoft.com/)
- ASP.NET Core Minimal APIs
- `System.Text.Json` para serialização e persistência local

---

## 📁 Estrutura do Projeto

```text
Encurtador/
├── Properties/
│   └── launchSettings.json   # Perfis de execução local (HTTP/HTTPS)
├── Program.cs                # Definição das rotas, lógica e modelos
├── Encurtador.csproj         # Configuração do projeto .NET 10
├── links.json                # Base de dados local em JSON
├── appsettings.json          # Configurações da aplicação
└── README.md
```

---

## 🚀 Como Executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado na máquina.

### Rodando o projeto

```bash
# 1. Acesse a pasta do projeto
cd Encurtador

# 2. Execute a aplicação
dotnet run
```

Por padrão, a API estará disponível em:

- **HTTP**: `http://localhost:5199`
- **HTTPS**: `https://localhost:7194` (usando `dotnet run --launch-profile https`)

---

## 📡 Endpoints da API

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `POST` | `/encurtar` | Cria um novo link encurtado |
| `GET` | `/{codigo}` | Redireciona para a URL original e incrementa o contador de cliques |
| `GET` | `/status/{codigo}` | Consulta os dados, cliques e data de criação do link |

---

### 1. Encurtar uma URL

`POST /encurtar`

**Exemplo de requisição (`curl`):**

```bash
curl -X POST http://localhost:5199/encurtar \
  -H "Content-Type: application/json" \
  -d '{"urlOriginal": "https://learn.microsoft.com/pt-br/dotnet/csharp/"}'
```

**Resposta (`201 Created`):**

```json
{
  "urlCurta": "http://localhost:5199/fa5e70"
}
```

**Resposta em caso de URL inválida (`400 Bad Request`):**

```json
{
  "erro": "URL inválida. Certifique-se de incluir http:// ou https://."
}
```

---

### 2. Acessar o link encurtado

`GET /{codigo}`

```bash
curl -i http://localhost:5199/fa5e70
```

- Retorna `302 Found` redirecionando para a URL original e soma `+1` em `Cliques`.
- Retorna `404 Not Found` se o código não existir.

---

### 3. Consultar estatísticas do link

`GET /status/{codigo}`

```bash
curl http://localhost:5199/status/fa5e70
```

**Resposta (`200 OK`):**

```json
{
  "urlOriginal": "https://learn.microsoft.com/pt-br/dotnet/csharp/",
  "cliques": 1,
  "criadoEm": "2026-11-26T19:33:23.532248Z"
}
```

---

## 💾 Persistência

Os links são carregados na memória ao iniciar a aplicação e salvos automaticamente no arquivo `links.json` a cada criação ou acesso:

```json
{
  "fa5e70": {
    "UrlOriginal": "https://learn.microsoft.com/pt-br/dotnet/csharp/",
    "Cliques": 1,
    "CriadoEm": "2026-11-26T19:33:23.532248Z"
  }
}
```

---

#
