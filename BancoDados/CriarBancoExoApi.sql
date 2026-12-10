    CREATE TABLE dbo.Livros
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Titulo VARCHAR(150) NOT NULL,
        QuantidadePaginas INT NULL,
        Disponivel BIT NULL,

        CONSTRAINT PK_Livros PRIMARY KEY (Id),
        CONSTRAINT CK_Livros_QuantidadePaginas
            CHECK (QuantidadePaginas IS NULL OR QuantidadePaginas >= 0)
    );
END;
GO

/* =========================================================
   Tabela: Usuarios
   ========================================================= */
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Email VARCHAR(255) NOT NULL,
        Senha VARCHAR(120) NOT NULL,

        CONSTRAINT PK_Usuarios PRIMARY KEY (Id),
        CONSTRAINT UQ_Usuarios_Email UNIQUE (Email)
    );
END;
GO

/* =========================================================
   Tabela: Projetos
   ========================================================= */
IF OBJECT_ID(N'dbo.Projetos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projetos
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Nome VARCHAR(150) NOT NULL,
        Descricao VARCHAR(500) NULL,
        DataCriacao DATETIME2 NOT NULL
            CONSTRAINT DF_Projetos_DataCriacao DEFAULT (GETDATE()),
        Status VARCHAR(30) NOT NULL
            CONSTRAINT DF_Projetos_Status DEFAULT ('Em andamento'),

        CONSTRAINT PK_Projetos PRIMARY KEY (Id)
    );
END;
GO

/* =========================================================
   Dados iniciais para demonstração
   Os INSERTs evitam duplicar registros ao executar o script
   novamente.
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.Livros WHERE Titulo = 'Titulo A')
BEGIN
    INSERT INTO dbo.Livros (Titulo, QuantidadePaginas, Disponivel)
    VALUES ('Titulo A', 120, 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Livros WHERE Titulo = 'Titulo B')
BEGIN
    INSERT INTO dbo.Livros (Titulo, QuantidadePaginas, Disponivel)
    VALUES ('Titulo B', 220, 0);
END;
GO

/*
    Conta demonstrativa:
    E-mail: email@sp.br
    Senha: 1234

    O valor abaixo é um hash gerado pelo PasswordHasher<Usuario>
    do ASP.NET Core. A API valida a senha usando PasswordService.
*/
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = 'email@sp.br')
BEGIN
    INSERT INTO dbo.Usuarios (Email, Senha)
    VALUES
    (
        'email@sp.br',
        'AQAAAAEAACcQAAAAECR2F2CAHqiKr3XH2YBSnfs1ktyDC09Vl9T5dhjXrjOvYt3sHlgskAHu6CnnuuiAzw=='
    );
END;
GO

/* =========================================================
   Conferência das tabelas e dados criados
   ========================================================= */
SELECT Id, Titulo, QuantidadePaginas, Disponivel
FROM dbo.Livros
ORDER BY Id;

SELECT Id, Email
FROM dbo.Usuarios
ORDER BY Id;

SELECT Id, Nome, Descricao, DataCriacao, Status
FROM dbo.Projetos
ORDER BY Id;
GO
