// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

// Projeto AV2 - Todas as partes em um único programa console.

class ProgramaAV2
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Projeto AV2 - Menu principal ===");
            Console.WriteLine("1) Item 1 — problema × instância por JSON");
            Console.WriteLine("2) Item 2 — decidíveis: L_fim_b e L_mult3_b");
            Console.WriteLine("3) Item 3 — reconhecedor que pode não terminar");
            Console.WriteLine("4) Item 4 — detector ingênuo de loop + reflexão");
            Console.WriteLine("5) Item 5 — simulador de AFD de casos fixos");
            Console.WriteLine("0) Sair");
            Console.Write("Escolha uma opção (0-5): ");
            string? opc = Console.ReadLine();
            if (!int.TryParse(opc, out int op) || op < 0 || op > 5)
            {
                Console.WriteLine("Entrada inválida. Pressione ENTER para continuar.");
                Console.ReadLine();
                continue;
            }

            switch (op)
            {
                case 0: return;
                case 1: Item1_ProblemaInstancia(); break;
                case 2: Item2_Decisores(); break;
                case 3: Item3_ReconhecedorPodeNaoTerminar(); break;
                case 4: Item4_DetectorIngenuoLoop(); break;
                case 5: Item5_SimuladorAFD(); break;
            }

            Console.WriteLine("\nPressione ENTER para voltar ao menu.");
            Console.ReadLine();
        }
    }

    // ---------------------- ITEM 1 ----------------------
    static void Item1_ProblemaInstancia()
    {
        Console.Clear();
        Console.WriteLine("Item 1 — Classificar frases como Problema (P) ou Instância (I)");

        // JSON embutido (corrigido: aspas duplas escapadas corretamente)
        const string json = @"[
  { ""texto"": ""O serviço X não responde quando clico no botão Y"", ""esperado"": ""P"" },
  { ""texto"": ""Usuário: joao, Ação: salvar, Arquivo: doc.txt"", ""esperado"": ""I"" },
  { ""texto"": ""Ao inserir dados inválidos o sistema trava"", ""esperado"": ""P"" },
  { ""texto"": ""Entrada: aabb, Resultado: rejeitado"", ""esperado"": ""I"" }
]";

        List<FraseItem> itens;
        try
        {
            itens = JsonSerializer.Deserialize<List<FraseItem>>(json) ?? new List<FraseItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao carregar JSON embutido: {ex.Message}");
            return;
        }

        int corretos = 0, total = itens.Count;
        Console.WriteLine($"Foram carregadas {total} linhas. Digite P para problema ou I para instância.");

        for (int i = 0; i < itens.Count; i++)
        {
            var it = itens[i];
            Console.WriteLine($"\nLinha {i + 1}: {it.texto}");
            string resposta;
            while (true)
            {
                Console.Write("Classifique (P/I): ");
                resposta = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (resposta == "P" || resposta == "I") break;
                Console.WriteLine("Entrada inválida. Use apenas P ou I.");
            }

            bool acerto = resposta == it.esperado.ToUpper();
            if (acerto) { Console.WriteLine("Correto."); corretos++; }
            else { Console.WriteLine($"Incorreto. Esperado: {it.esperado.ToUpper()}"); }
        }

        Console.WriteLine($"\nResultado: {corretos}/{total} acertos — {total - corretos} erros.");
    }

    class FraseItem
    {
        public string texto { get; set; } = string.Empty;
        public string esperado { get; set; } = string.Empty;
    }

    // ---------------------- ITEM 2 ----------------------
    static void Item2_Decisores()
    {
        Console.Clear();
        Console.WriteLine("Item 2 — Decisores (terminam sempre) sobre Σ={a,b}");
        while (true)
        {
            Console.WriteLine("1) L_fim_b — decide se a palavra termina com 'b'");
            Console.WriteLine("2) L_mult3_b — decide se o número de 'b' é múltiplo de 3");
            Console.WriteLine("0) Voltar");
            Console.Write("Escolha: ");
            string? opc = Console.ReadLine();
            if (!int.TryParse(opc, out int op) || op < 0 || op > 2)
            {
                Console.WriteLine("Entrada inválida.");
                continue;
            }
            if (op == 0) break;

            Console.Write("Entre uma palavra sobre Σ={a,b}: ");
            string s = (Console.ReadLine() ?? "").Trim();
            if (!ValidarSigmaAB(s)) { Console.WriteLine("Entrada inválida: use apenas 'a' e 'b'."); continue; }

            if (op == 1)
            {
                bool aceita = DecisorTerminaComB(s);
                Console.WriteLine(aceita ? "SIM (a palavra termina com 'b')" : "NÃO (não termina com 'b')");
            }
            else if (op == 2)
            {
                bool aceita = DecisorNumBMultiplo3(s);
                Console.WriteLine(aceita ? "SIM (número de 'b' é múltiplo de 3)" : "NÃO");
            }
        }
    }

    static bool ValidarSigmaAB(string s)
    {
        foreach (char c in s)
            if (c != 'a' && c != 'b') return false;
        return true;
    }

    static bool DecisorTerminaComB(string s)
    {
        if (s.Length == 0) return false;
        return s[^1] == 'b';
    }

    static bool DecisorNumBMultiplo3(string s)
    {
        int contador = 0;
        foreach (char c in s) if (c == 'b') contador++;
        return contador % 3 == 0;
    }

    // ---------------------- ITEM 3 ----------------------
    static void Item3_ReconhecedorPodeNaoTerminar()
    {
        Console.Clear();
        Console.WriteLine("Item 3 — Reconhecedor que pode NÃO terminar");
        Console.WriteLine("Linguagem alvo: L = { a^n b^n | n >= 0 } sobre Σ={a,b}");
        Console.Write("Digite a palavra a ser testada: ");
        string w = (Console.ReadLine() ?? "").Trim();
        if (!ValidarSigmaAB(w)) { Console.WriteLine("Entrada inválida: use apenas 'a' e 'b'."); return; }

        int limitePassos = LerInteiro("Defina um limite de passos (int positivo) para abortar a busca: ", 1, 1000000);
        Console.WriteLine("Executando reconhecedor semi-decidível...\n");

        bool? resultado = Reconhecedor_a_n_b_n_SemiDecisor(w, limitePassos, out int passosUsados);
        if (resultado == true) Console.WriteLine($"ACEITA — reconhecedor encontrou prova em {passosUsados} passos.");
        else if (resultado == false) Console.WriteLine($"REJEITA — reconhecedor provou que não pertence em {passosUsados} passos.");
        else Console.WriteLine($"EXECUÇÃO INTERROMPIDA ({passosUsados} passos) — sem conclusão.");
    }

    static bool? Reconhecedor_a_n_b_n_SemiDecisor(string w, int limitePassos, out int passos)
    {
        passos = 0;
        int i = 0;
        while (i < w.Length && w[i] == 'a') i++;
        int j = i;
        while (j < w.Length && w[j] == 'b') j++;
        if (j != w.Length) { passos = 1; return false; }

        int m = i;
        int n = w.Length - i;
        if (m == n) { passos = 2; return true; }

        for (int k = 0; ; k++)
        {
            passos++;
            if (passos > limitePassos) return null;
            if (k == m && k == n) return true;
        }
    }

    static int LerInteiro(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int v) && v >= min && v <= max) return v;
            Console.WriteLine($"Valor inválido. Entre {min} e {max}.");
        }
    }

    // ---------------------- ITEM 4 ----------------------
    static void Item4_DetectorIngenuoLoop()
    {
        Console.Clear();
        Console.WriteLine("Item 4 — Detector ingênuo de laço + reflexão");
        int limite = LerInteiro("Defina limite de passos (int positivo): ", 1, 1000000);

        var estado = (contador: 0, etiqueta: "S");
        var visitados = new HashSet<string>();

        for (int passo = 1; passo <= limite; passo++)
        {
            string rep = EstadoParaChave(estado);
            if (visitados.Contains(rep))
                Console.WriteLine($"Passo {passo}: Estado repetido -> possível laço. Estado: {rep}");
            else
            {
                visitados.Add(rep);
                Console.WriteLine($"Passo {passo}: Estado novo -> {rep}");
            }

            estado.contador++;
            if (estado.contador % 3 == 0)
                estado.etiqueta = estado.etiqueta == "S" ? "T" : "S";
        }

        Console.WriteLine("\nFim da execução (limite atingido).");
    }

    static string EstadoParaChave((int contador, string etiqueta) e) => $"c={e.contador};et={e.etiqueta}";

    // ---------------------- ITEM 5 ----------------------
    static void Item5_SimuladorAFD()
    {
        Console.Clear();
        Console.WriteLine("Item 5 — Simulador de AFD (Σ={a,b})");

        AFD afd = new AFD
        {
            Estados = new List<string> { "q0", "q1" },
            Alfabeto = new List<char> { 'a', 'b' },
            EstadoInicial = "q0",
            EstadosFinais = new HashSet<string> { "q0" },
            Transicoes = new Dictionary<(string, char), string>
            {
                [("q0", 'a')] = "q1",
                [("q0", 'b')] = "q0",
                [("q1", 'a')] = "q0",
                [("q1", 'b')] = "q1",
            }
        };

        Console.WriteLine("AFD: reconhece palavras com número de 'a' par.");
        Console.Write("Digite a palavra sobre Σ={a,b}: ");
        string w = (Console.ReadLine() ?? "").Trim();
        if (!ValidarSigmaAB(w)) { Console.WriteLine("Entrada inválida."); return; }

        string atual = afd.EstadoInicial;
        Console.WriteLine($"Estado inicial: {atual}");
        foreach (char s in w)
        {
            if (!afd.Transicoes.ContainsKey((atual, s)))
            {
                Console.WriteLine($"Transição indefinida ({atual}, {s}) -> rejeitado");
                return;
            }
            atual = afd.Transicoes[(atual, s)];
            Console.WriteLine($"Consumiu '{s}' → estado atual: {atual}");
        }

        Console.WriteLine(afd.EstadosFinais.Contains(atual)
            ? $"\nPalavra aceita (estado final: {atual})."
            : $"\nPalavra rejeitada (estado final: {atual}).");
    }

    class AFD
    {
        public List<string> Estados { get; set; } = new();
        public List<char> Alfabeto { get; set; } = new();
        public string EstadoInicial { get; set; } = string.Empty;
        public HashSet<string> EstadosFinais { get; set; } = new();
        public Dictionary<(string, char), string> Transicoes { get; set; } = new();
    }
}
