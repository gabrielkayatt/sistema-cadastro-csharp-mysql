# Sistema de Cadastro (C# Windows Forms + MySQL)

Aplicação desktop desenvolvida em **C# Windows Forms (.NET Framework 4.7.2)** para gerenciamento completo de **pessoas**, **telefones** e **usuários**, com autenticação e persistência em banco de dados **MySQL**.

## Principais Recursos

- Autenticação de usuários (`frmLogin`) com controle de nível de acesso e status ativo/inativo
- CRUD completo de pessoas (`frmPessoas`) com foto, data de nascimento e e-mail
- Gerenciamento de múltiplos telefones por pessoa (`frmFone`)
- Administração de usuários do sistema (`frmUsuario`) e alteração de senha (`frmSenha`)
- Arquitetura organizada em camadas simples (`Classes/` para regras de negócio e acesso a dados, `Telas/` para interface)

## Tecnologias Utilizadas

- C# / .NET Framework 4.7.2
- Windows Forms
- MySQL / MariaDB (`MySql.Data`)
- Visual Studio

## Pré-requisitos

- Windows com Visual Studio (suporte a .NET Framework 4.7.2 / Desktop Development)
- Servidor MySQL ou MariaDB em execução (ex.: XAMPP, WAMP ou MySQL Community Server)

## Como Configurar o Banco de Dados e Executar

1. **Importe o banco de dados:**
   - Abra o phpMyAdmin, MySQL Workbench ou terminal MySQL.
   - Execute o script [`cadastro.sql`](./cadastro.sql), que cria o banco `cadastro` e as tabelas `tab_pessoas`, `tab_fones` e `tab_usuarios` com dados iniciais de exemplo.

2. **Configure a conexão com o banco:**
   - Copie o arquivo `Classes/Conexao.example.cs` para `Classes/Conexao.cs`.
   - Edite os valores de `_servidor`, `_baseDeDados`, `_usuario` e `_senha` com as credenciais do seu ambiente local.
   - *Observação:* `Classes/Conexao.cs` está no `.gitignore` para evitar o versionamento de credenciais.

3. **Execute o projeto:**
   - Abra a solução `Cadastro.slnx` (ou `Cadastro.csproj`) no Visual Studio.
   - Restaure os pacotes NuGet (`MySql.Data`), se solicitado.
   - Pressione **F5** (ou **Start**) para compilar e executar.

## Estrutura do Projeto

```text
Cadastro-MySQL/
├── Classes/
│   ├── Conexao.example.cs   # Modelo de conexão com MySQL (copie para Conexao.cs)
│   ├── Fone.cs              # Operações de telefones
│   ├── Pessoa.cs            # Operações de pessoas
│   └── Usuario.cs           # Operações e autenticação de usuários
├── Telas/
│   ├── frmFone.cs           # Tela de telefones
│   ├── frmLogin.cs          # Tela de login
│   ├── frmPessoas.cs        # Tela de cadastro de pessoas
│   ├── frmPrincipal.cs      # Menu principal
│   ├── frmSenha.cs          # Alteração de senha
│   └── frmUsuario.cs        # Tela de usuários
├── cadastro.sql             # Script DDL/DML do banco de dados
├── Cadastro.csproj          # Arquivo do projeto .NET
├── Cadastro.slnx            # Solução Visual Studio
└── Program.cs               # Ponto de entrada da aplicação
```

## Licença

Projeto desenvolvido para fins de estudo e portfólio.
