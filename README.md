# Microondas Digital Challenge



- **Título**: Micro-ondas Digital Challenge
- **Descrição**: Uma aplicação Full Stack (.NET 9 + Angular 19) que simula um painel de micro-ondas digital, permitindo controle de aquecimento, cadastro de programas customizados e autenticação segura.
- **Tecnologias**:
  - **Backend**: .NET 9, Entity Framework Core, SQL Server, MediatR, FluentValidation.
  - **Frontend**: Angular 19, TypeScript, SCSS.
  - **Infraestrutura**: Docker, Docker Compose, Nginx.
  - **Testes**: xUnit, FluentAssertions, NSubstitute.

- **Como instalar e usar o projeto**:

  Para rodar a solução completa (SQL Server + Backend + Frontend) utilizando Docker Compose:

  1.  **Executar**:
      ```powershell
      docker-compose up --build
      ```
      *(Use a flag `-d` para rodar em modo detached)*

  2.  **Acessar**:
      - **Frontend**: [http://localhost:4200](http://localhost:4200)
      - **Backend API**: [http://localhost:5047](http://localhost:5047)
      - **Swagger UI**: [http://localhost:5047/swagger](http://localhost:5047/swagger)

  3.  **Credenciais**:
      - Login: `admin` / `admin`


>  This is a challenge by [Coodesh](https://coodesh.com/)
