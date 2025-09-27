# 2025-09-26-tipagem-e-intro-estruturas-de-dados

- Entender e escrever funções:
    - Assinatura de uma função (nomes, parâmetros, etc);
    - Retorno de uma função (return e throw exception);
    - Compor funções, uma função que chama outra função;
- Programar de forma modular:
    - Criar arquivos separados - módulos (exportar e importar)
- Ideia da tipagem, mesmo que seja dinâmica:
    - typeof(x), está Number, String, undefined, NaN, ...

Procedimento: programação procedimental (procedural), programação baseada na criação de procedimentos (rotinas, funções, proc).

Funções existem em praticamente todas as linguagens de programação, às vezes com nomes diferentes.

```plain

e1      +----------+
---->   |          | retorno
e2      | função   | ---->
---->   |          |
        +----------+

```

Linguagem de Programação (+framework)
Público e Problema alvo.

JavaScript (React, Vue.JS, Express, Nest...)
Ex.: desenvolvida por Brendan Eich, encomendada pela então Netscape (navegador dos primóridos da Internet). Dinâmica e interpretada.

Python, inventanda por Guido Van Rossum, projetada para flexível e aproximada da linguagem humana, hoje é usada para Ciência e Engenharia de Dados (documentário: a história do Python). Dinâmica e interpretada.

PHP, uma linguagem inventada para a Web, para as pessoas manterem sites pessoais (Personal Home Page). Dinâmica, interpretada.

Elixir, linguagem funciona criada por Jose Valim (BR).

Linguagem "mãe" é a linguagem C, software de sistema, SO, voltado ao hardware e à performance (e a escrever novas linguagens), criada por Dennis Ritchie e Ken Thompson (manter o Unix). Não é dinâmica e não é interpretada, é **estática e compilada**.

Grupo de linguagens estáticas, compiladas, com melhor performance e segurança (organização).

Cobol
Visual Basic
Clipper
Delphi

Estaticamente e fortemente tipadas.
Obrigam a estruturar o código.
São compiladas (geram um executável/binário).
São "corporativista".

--- Similares
Java (Sun Microsystem, 90's para setup box)
C# (Microsoft substituir o VB e concorrer com Java)

--- Bem diferente
Go (Google para alta performance em programação paralela)
Kotlin (Jetbrains, Java mais moderno)
Rust
Swift

Linguagem C sharp (C#)
----------------------
Microsoft
Anders Helsberg (mesma pessoa que projetou o Delphi)
Proposta: basear-se no C++, Java e Delphi, para criar uma linguagem moderna.

É parte de uma iniciativa maior, a Plataforma .NET (dotnet), outros produtos:
- .NET framework 8 ou 9: https://dotnet.microsoft.com/en-us/download;
- Visual Studio (Visual Studio Code).
