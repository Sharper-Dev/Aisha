# Aisha

<p align="center">
  <img src="./Aisha.png" alt="Logo da Aisha" width="120" height="120">
</p>

<p align="center">
  <a href="./README.md">English</a> | <b>Português</b>
</p>

---

Um bot para Discord construído em **.NET 10** utilizando **NetCord** e **Google Gemini** para interações de chat com inteligência artificial, sistema de economia e utilitários para usuários.

---

## ✨ Funcionalidades

- **🤖 Integração com Google Gemini**: Converse com a Aisha usando o comando `/ai` ou mencionando (`@`) ela diretamente nos canais de chat. Comportamento totalmente configurável via JSON.
- **🪙 Sistema de Economia (Moeda)**: Resgate recompensas diárias, transfira moedas para outros usuários e consulte saldos.
- **👤 Utilitários de Usuário**: Inspeção rápida de detalhes de usuários, data de entrada, cargos e avatares em alta resolução via comandos de barra ou menu de contexto.
- **📊 Monitoramento do Bot**: Verificações de status em tempo real, rastreamento de tempo de atividade (uptime) e estatísticas do banco de dados.

---

## 🛠️ Tecnologias e Requisitos

- **Framework**: [.NET 10 SDK](https://dotnet.microsoft.com/)
- **Biblioteca Discord**: [NetCord](https://github.com/NetCordDev/NetCord) (Gateway e hospedagem de Application Commands)
- **Banco de Dados**: Entity Framework Core com SQLite (`BotDb.db`)
- **Provedor de IA**: Google GenAI SDK (`Google.GenAI`) utilizando modelos Gemini

---

## ⚙️ Como Iniciar e Instalar

### 1. Pré-requisitos
- Instale o [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- Crie uma aplicação e um Bot no [Discord Developer Portal](https://discord.com/developers/applications) com a intenção **Message Content Intent** habilitada.
- Obtenha uma chave de API do Google Gemini no [Google AI Studio](https://aistudio.google.com/).

### 2. Configuração
1. Clone o repositório e navegue até a pasta `src/`.
2. Configure suas chaves secretas usando o sistema de User Secrets do .NET ou variáveis de ambiente:
   ```bash
   dotnet user-secrets set "Discord:Token" "SEU_TOKEN_DO_BOT_DISCORD"
   dotnet user-secrets set "Gemini:Key" "SUA_CHAVE_API_GEMINI"
   ```
   *Opcional*: Defina `Database:ConnectionString` para usar um caminho de banco de dados específico. Se não configurado, o bot utilizará um arquivo local `BotDb.db` por padrão.
3. Copie o arquivo `gemini-config.example.json` para `gemini-config.json` e ajuste os parâmetros de IA (modelo, temperatura, instruções de sistema) conforme necessário.

### 3. Executando o Bot
```bash
cd src
dotnet run
```

### Executando com Docker
Na raiz do repositório, confirme que `src/gemini-config.json` existe e então construa e execute:
```bash
docker build -t aisha:local .
docker run -d --name aisha --restart unless-stopped \
  -e "Discord__Token=SEU_TOKEN_DO_BOT_DISCORD" \
  -e "Gemini__Key=SUA_CHAVE_API_GEMINI" \
  -e "Bot__OwnerId=SEU_ID_DE_USUARIO_DO_DISCORD" \
  -v aisha-data:/data \
  aisha:local
```
O banco fica no volume `aisha-data`. Para preservar os dados existentes, copie `src/BotDb.db` para esse volume antes da primeira execução. Reconstrua a imagem após alterar `gemini-config.json`.

---

## 📜 Referência de Comandos

### Slash Commands (Comandos de Barra)

| Comando | Descrição | Permissão |
| :--- | :--- | :--- |
| `/ia` | Explica como a IA da Aisha funciona (ou mencione `@Aisha` para conversar). | Todos |
| `/bot info` | Exibe o nome, ID, criador do bot e tamanho do banco de dados. | Todos |
| `/bot status` | Mostra o tempo de atividade atual e o status de operação. | Todos |
| `/economia diaria` | Resgate sua moeda diária (uma vez a cada 24 horas). | Todos |
| `/economia enviar <destinatário> <quantidade>` | Transfere moeda para outro usuário com notificação via DM. | Todos |
| `/economia consultar [<usuário>]` | Consulta o seu saldo de moeda ou o de outro usuário. | Todos |
| `/usuario info [<usuário>]` | Exibe informações detalhadas do perfil de um usuário. | Todos |
| `/usuario avatar [<usuário>]` | Obtém o link para o avatar de um usuário. | Todos |

### Menu de Contexto (Comandos de Usuário)

- **`Pegar informação do usuário`**: Clique com o botão direito em qualquer usuário -> Aplicativos -> `Pegar informação do usuário` para ver informações rápidas do perfil.
- **`Pegar avatar do usuário`**: Clique com o botão direito em qualquer usuário -> Aplicativos -> `Pegar avatar do usuário` para ver o avatar.
- **`Enviar moedas para esse usuário`**: Clique com o botão direito em qualquer usuário -> Aplicativos -> `Enviar moedas para esse usuário` para abrir um modal de transferência.

---

## 📄 Licença

Distribuído sob os termos do arquivo [LICENSE](./LICENSE).
