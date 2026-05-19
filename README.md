# Sistema-basico-login

##  Sobre o projeto

A aplicação consiste em um formulário de login que se comunica com um servidor PHP/MySQL local. O usuário informa suas credenciais, que são validadas via requisição HTTP, e caso o login seja bem-sucedido, é redirecionado para a tela principal.

---

## Funcionalidades

- Login com validação via servidor PHP
- Opção "Lembrar credenciais" (salva usuário e senha em arquivo local)
- Carrega automaticamente as credenciais salvas ao abrir o programa
- Feedback de erro para campos vazios ou login incorreto

---

##  Tecnologias utilizadas

- **C#** — Windows Forms (.NET Framework)
- **PHP** — backend simples de autenticação
- **MySQL** — banco de dados de usuários
- **XAMPP / WAMP** — servidor local

---

##  Como rodar

### Pré-requisitos

- Visual Studio (com suporte a Windows Forms)
- XAMPP ou WAMP rodando localmente
- MySQL com o banco configurado

### 1. Banco de dados

Execute no seu MySQL:

```sql
CREATE TABLE usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuario VARCHAR(50) NOT NULL,
    senha VARCHAR(255) NOT NULL
);

INSERT INTO usuarios (usuario, senha) VALUES ('admin', '1234');
```

### 2. PHP

Coloque o arquivo `login.php` na pasta `seminario` dentro do diretório do seu servidor local (ex: `htdocs/seminario/`).

### 3. C#

Abra o projeto no Visual Studio e execute. O servidor precisa estar rodando em `http://localhost/seminario/`.

---

##  Usuário padrão

| Usuário | Senha |
|---------|-------|
| admin   | 1234  |

---

*Trabalho acadêmico.*

