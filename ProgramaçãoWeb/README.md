🛒 Sistema de Cadastro de Produtos - Front-end (C#)
Este repositório contém a interface do usuário desenvolvida em Windows Forms (C#) como parte da atividade de arquitetura cliente-servidor. O objetivo principal é realizar a autenticação de usuários consumindo uma API externa.

🏗️ Estrutura do Projeto
O projeto foi organizado seguindo boas práticas de programação, separando a interface da lógica de negócios:

Models/: Contém a classe Usuario.cs, responsável pelo transporte de dados (DTO).

Services/: Contém a classe AutenticacaoService.cs, que isola a lógica de validação e comunicação.

Form1.cs: Camada de interface (UI) que interage com o usuário.

🚀 Funcionalidades Implementadas
[x] Tela de Login: Design personalizado com cores vibrantes.

[x] Feedback Visual: Alteração do cursor para Hand nos botões e efeito de foco.

[x] Segurança Visual: Campo de senha configurado com PasswordChar.

[x] Arquitetura em Camadas: Separação total entre componentes visuais e lógica de autenticação.

🛠️ Tecnologias Utilizadas
Linguagem: C#

Framework: .NET (Windows Forms)

IDE: Visual Studio Community 2022

📊 Diagrama de Classes
Abaixo está a representação da estrutura das classes desenvolvidas:

📖 Como Executar
Abra o arquivo .sln no Visual Studio Community.

Certifique-se de que todas as dependências foram carregadas.

Pressione F5 para iniciar a aplicação.

Teste de Login: Digite o usuário e senha para receber o feedback de sucesso.