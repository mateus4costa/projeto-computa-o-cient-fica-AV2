Projeto AV2

Nomes: Emanuel Cunha da Costa - 06003365
       Bernardo da Silva - 06004026
       Eduardo Cabral - 06002546
       Mateus Sampaio - 06003438
       
Descrição geral

Este projeto implementa, em C# (.NET 9), cinco itens práticos sobre decidibilidade, reconhecimento e autômatos finitos determinísticos (AFD).

Estrutura do projeto

ProjetoAV2/
│
├── bin/
│   └── Debug/
│       └── net9.0/
│           ├── projetoAV2.dll
│           ├── projetoAV2.exe
│           ├── projetoAV2.deps.json
│           └── projetoAV2.runtimeconfig.json
│
├── obj/
│   ├── Debug/
│   ├── project.assets.json
│   └── outros arquivos de build automáticos
│
├── Program.cs               # Código principal com o menu e todos os itens
├── projetoAV2.csproj        # Arquivo de configuração do projeto .NET
├── dotnet.sln               # Solução .NET gerada automaticamente
└── README.md                # Documentação do projeto

Itens da avaliação

Item 1 — Problema × Instância

Carrega frases de um JSON embutido.
Usuário classifica cada uma como (P) problema ou (I) instância.
Ao final, mostra acertos, erros e total.

Item 2 — Decisores (L_fim_b e L_mult3_b)

Dois decisores sobre Σ = {a, b}.
L_fim_b: reconhece cadeias que terminam em b.
L_mult3_b: reconhece cadeias com número de b múltiplo de 3.
Ambos sempre terminam e retornam “sim” ou “não”.

Item 3 — Reconhecedor que pode não terminar

Descreve no console a linguagem a ser reconhecida.
Implementa execução que pode não finalizar.
Permite definir limite de passos.
Registra no console quando a execução foi interrompida.

Item 4 — Detector ingênuo de loop + reflexão

Executa processo passo a passo e registra estados.
Detecta possível repetição de estado (loop).
Limite de passos configurável.
Exibe reflexão sobre falsos positivos e negativos.

Item 5 — Simulador de AFD

Define um AFD simples em código sobre Σ = {a, b}.
Mostra o estado atual a cada símbolo consumido.
Ao final, informa se a cadeia é aceita ou rejeitada.