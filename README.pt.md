# Aisha

<p align="center">
  <img src="./Aisha.png" alt="Logo da Aisha" width="120" height="120">
</p>

<p align="center">
  <a href="./README.md">English</a> | <b>Português</b>
</p>

---

Um bot para Discord construído em **.NET 10** utilizando **NetCord** e **Google Gemini** para interações de chat com inteligência artificial, sistema de economia e utilitários para usuários.

## ⚠️ Estado do Projeto: Versão Alpha

Este projeto está em **desenvolvimento ativo**. Funcionalidades podem mudar e APIs ou configurações estão sujeitas a atualizações.

---

## ✨ Funcionalidades

- **🤖 Integração com Google Gemini**: Converse com a Aisha usando o comando `/ai` ou mencionando (`@`) ela diretamente nos canais de chat. Comportamento totalmente configurável via JSON.
- **🪙 Sistema de Economia (Moeda)**: Reivindique recompensas diárias, transfira moedas para outros usuários e gerencie saldos com ferramentas administrativas.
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
3. Copie o arquivo `gemini-config.example.json` para `gemini-config.json` e ajuste os parâmetros de IA (modelo, temperatura, instruções de sistema) conforme necessário.

### 3. Executando o Bot
```bash
cd src
dotnet run
```

---

## 📜 Referência de Comandos

### Slash Commands (Comandos de Barra)

| Comando | Descrição | Permissão |
| :--- | :--- | :--- |
| `/ai` | Explica como a IA da Aisha funciona (ou mencione `@Aisha` para conversar). | Todos |
| `/bot info` | Exibe o nome, ID, criador do bot e tamanho do banco de dados. | Todos |
| `/bot status` | Mostra o tempo de atividade atual e o status de operação. | Todos |
| `/currency daily` | Resgate sua moeda diária (uma vez a cada 24 horas). | Todos |
| `/currency send <user> <amount>` | Transfere moeda para outro usuário com notificação via DM. | Todos |
| `/currency get [<user>]` | Consulta o seu saldo de moeda ou o de outro usuário. | Todos |
| `/currency set <user> <amount>` | Define o saldo exato de moeda de um usuário. | Apenas Dono |
| `/currency add <user> <amount>` | Adiciona moeda ao saldo de um usuário. | Apenas Dono |
| `/currency remove <user> <amount>` | Remove moeda do saldo de um usuário. | Apenas Dono |
| `/user info [<user>]` | Exibe informações detalhadas do perfil de um usuário. | Todos |
| `/user avatar [<user>]` | Obtém o link para o avatar de um usuário. | Todos |

### Menu de Contexto (Comandos de Usuário)

- **`Get information about a user.`**: Clique com o botão direito em qualquer usuário -> Aplicativos -> `Get information about a user.` para ver informações rápidas do perfil.
- **`Get the avatar of a user.`**: Clique com o botão direito em qualquer usuário -> Aplicativos -> `Get the avatar of a user.` para ver o avatar.

---

## 📄 Licença

Distribuído sob os termos do arquivo [LICENSE](./LICENSE).
