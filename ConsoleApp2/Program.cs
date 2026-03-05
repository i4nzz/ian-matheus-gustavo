// Program.cs

// ================================================

// Console App - Hash Table (BUGADA de propósito)

// Cenário: Catalogo de Apelidos do Suporte

//

// O objetivo dos alunos será corrigir os problemas (colisões, busca e remoção)

// refatorando para Separate Chaining (encadeamento separado) com Linked List.

// ================================================



using System;

using System.Collections.Generic;



namespace BuggyHashTableConsoleApp

{

    internal static class Program

    {

        static void Main()

        {
            Console.WriteLine("=== Buggy Hash Table Demo (intencionalmente com erros) ===\n");

            var table = new BuggyHashTable(size: 7);

            // FEED (dados iniciais) - pequeno de propósito para gerar colisões

            var seed = new[] { "RANDY", "ERIC", "STAN", "ANA", "JULIA", "RICARDO", "RAY", "EDU", "RAFA", "NAT", "ELISA", "JUJU" };

            Console.WriteLine("Inserindo seed...\n");

            foreach (var name in seed)
            {
                Console.WriteLine($"Insert({name})");
                table.Insert(name);
            }



            Console.WriteLine("\nEstado interno após seed:");

            table.Dump();



            // Demonstrações que expõem os bugs

            Console.WriteLine("\n=== Demonstrações (espera-se comportamento incorreto em alguns casos) ===");



            // 1) Busca pode falhar com colisões e remoções

            DemoContains(table, "ERIC");

            DemoContains(table, "RANDY");

            DemoContains(table, "STAN");

            DemoContains(table, "INEXISTENTE");



            // 2) Remoção bugada que “quebra” o caminho de busca no endereçamento aberto

            Console.WriteLine("\nRemovendo ERIC (pode quebrar buscas de itens que estavam após ele na sondagem)...");

            table.Remove("ERIC");



            Console.WriteLine("\nEstado interno após Remove(ERIC):");

            table.Dump();



            DemoContains(table, "ERIC");

            DemoContains(table, "RANDY");

            DemoContains(table, "STAN");



            // 3) Inserção pode “perder” itens ou duplicar comportamentos estranhos

            Console.WriteLine("\nInserindo novamente RANDY (deveria ignorar duplicata; aqui pode comportar estranho)...");

            table.Insert("RANDY");



            Console.WriteLine("\nEstado interno após Insert(RANDY) novamente:");

            table.Dump();



            Console.WriteLine("\n=== Fim do demo ===");

            Console.WriteLine("\nTAREFA DOS ALUNOS:");

            Console.WriteLine("- Refatorar BuggyHashTable para Separate Chaining (array de buckets com lista encadeada).");

            Console.WriteLine("- Implementar Insert/Contains/Remove corretos, preservando a função hash ASCII%size.");

            Console.WriteLine("- Garantir que colisões não quebrem busca/remoção e que a tabela funcione sob carga.\n");



            Console.WriteLine("Pressione ENTER para sair.");

            Console.ReadLine();

        }



        private static void DemoContains(BuggyHashTable table, string key)

        {

            var result = table.Contains(key);

            Console.WriteLine($"Contains({key}) => {result}");

        }

    }



    /// <summary>

    /// Hash table BUGADA de propósito.

    /// - Tenta lidar com colisões via "próximo índice" (endereçamento aberto),

    ///  mas implementa sondagem e remoção de forma incorreta.

    ///

    /// PROBLEMAS INTENCIONAIS:

    /// 1) Insert: faz linear probing, mas para cedo e não lida bem com duplicatas/cheio.

    /// 2) Contains: para no primeiro null e assume que não existe (quebra após remoções).

    /// 3) Remove: simplesmente seta null (tombstone inexistente), quebrando buscas.

    /// 4) Sem rehash/redimensionamento e sem fator de carga.

    ///

    /// ALUNOS DEVEM REFAZER PARA SEPARATE CHAINING (encadeamento separado).

    /// </summary>

    public sealed class BuggyHashTable

    {
        private readonly LinkedList<string>[] _table;

        public BuggyHashTable(int size)
        {
            _table = new LinkedList<string>[size];
            for (int i = 0; i < size; i++)
            {
                _table[i] = new LinkedList<string>();
            }
        }



        public int Size => _table.Length;



        /// <summary>

        /// Função hash didática: soma ASCII % tamanho.

        /// </summary>

        public int Hash(string key)

        {

            if (key is null) throw new ArgumentNullException(nameof(key));



            int sum = 0;

            foreach (var ch in key)

                sum += (int)ch;



            return sum % _table.Length;

        }



        /// <summary>

        /// Inserção BUGADA:

        /// - Tenta "colocar no próximo índice" se ocupado.

        /// - Não trata corretamente duplicatas.

        /// - Não trata corretamente tabela cheia.

        /// </summary>

        public void Insert(string key)

        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            // evita duplicata
            foreach (var bucket in _table)
            {
                foreach (var item in bucket)
                {
                    if (string.Equals(item, key, StringComparison.Ordinal))
                    {
                        return;
                    }
                }
            }

            var index = Hash(key);
            var startIndex = index;
            do
            {
                if (_table[index].Count == 0)
                {
                    _table[index].AddLast(key);
                    return;
                }

                index = (index + 1) % _table.Length;

            } while (index != startIndex);
            var originalIndex = Hash(key);
            _table[originalIndex].AddLast(key);
        }

        /// <summary>

        /// Busca BUGADA:

        /// - Começa no índice original.

        /// - Se não achar, procura nos próximos índices.

        /// - BUG: para ao encontrar null, assumindo que a chave não existe,

        ///  o que é falso após remoções (porque Remove seta null).

        /// </summary>
        public bool Contains(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;

            foreach (var bucket in _table)
            {
                foreach (var item in bucket)
                {
                    if (string.Equals(item, key, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Remoção corrigida:
        /// - Procura em todos os buckets e remove o nó correto.
        /// </summary>
        public bool Remove(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;

            foreach (var bucket in _table)
            {
                var node = bucket.First;

                while (node != null)
                {
                    if (string.Equals(node.Value, key, StringComparison.Ordinal))
                    {
                        bucket.Remove(node);
                        return true;
                    }

                    node = node.Next;
                }
            }

            return false;
        }

        public void Dump()
        {
            for (int i = 0; i < _table.Length; i++)
            {
                Console.Write($"[{i}] => ");

                if (_table[i].Count == 0)
                {
                    Console.WriteLine("null");
                    continue;
                }

                Console.WriteLine(string.Join(" -> ", _table[i]));
            }
        }
    }
}