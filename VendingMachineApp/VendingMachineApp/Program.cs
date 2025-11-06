namespace VendingMachineApp;

using System;

class Program
{
    struct Product
    {
        public string name;
        public decimal price;
        public int stock;
        public int productId;

        public Product(string name, decimal price, int stock, int productId) : this()
        {
            this.name = name ?? string.Empty;
            this.price = price;
            this.stock = stock;
            this.productId = productId;
        }
    }

    static Product[] Products =
    {
        new Product("Barra de Chocolate", 1.5m, 5, 1),
        new Product("Batata Frita", 1.8m, 5, 2),
        new Product("Refrigerante", 2.0m, 5, 3),
        new Product("Agua 0.5L", 1.2m, 5, 11),
        new Product("Bolachas", 1.6m, 5, 12),
        new Product("Café", 1.0m, 5, 13),
        new Product("Chocolate Barato", 0.8m, 5, 21),
        new Product("Barra de Cereal", 1.3m, 5, 22)
    };

    static int[] CartProductIds = new int[32];
    static int cartCount = 0;
    static bool cancelPurchase = false;
    static readonly int RowTotal = 0;
    static readonly int RowProductsStart = 2;
    static int CartStartRow = 0; // calculado depois de imprimir produtos
    static int lastCartLines = 0;

    static void Main(string[] args)
    {
        Console.Clear();
        ShowProducts();

        while (!cancelPurchase)
        {
            AddToCart(); // lê X para cancelar
            ShowCart(); // redesenha carrinho + TOTAL no fim
        }
    }

    static void ClearArea(int left, int top, int width, int height)
    {
        string blanks = new string(' ', Math.Max(1, width));
        for (int r = 0; r < height; r++)
        {
            Console.SetCursorPosition(left, top + r);
            Console.Write(blanks);
        }
    }


    static void ShowProducts()
    {
        Console.SetCursorPosition(0, RowProductsStart);
        Console.WriteLine("ID   Nome                    Preço");
        Console.WriteLine("-----------------------------------");
        for (int i = 0; i < Products.Length; i++)
            Console.WriteLine($"{Products[i].productId:D2}   {Products[i].name,-22}  {Products[i].price,5:0.00}€");

        CartStartRow = Console.CursorTop + 1; // carrinho logo após a tabela
        lastCartLines = 0;
    }

    static void AddToCart()
    {
        // posiciona o prompt logo abaixo do carrinho
        int promptRow = CartStartRow + Math.Max(1, lastCartLines) + 1;
        Console.SetCursorPosition(0, promptRow);
        ClearArea(0, promptRow, Console.BufferWidth, 1);

        Console.Write("Insira o ID do Produto (X para cancelar): ");
        string s = Console.ReadLine() ?? "";

        if (s.Equals("x", StringComparison.OrdinalIgnoreCase))
        {
            cancelPurchase = true;
            return;
        }

        if (!int.TryParse(s, out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        int index = VerifyIdIndex(id);
        if (index == -1)
        {
            Console.WriteLine("ID de produto não encontrado.");
            return;
        }

        if (cartCount >= CartProductIds.Length)
        {
            Console.WriteLine("Carrinho cheio.");
            return;
        }

        CartProductIds[cartCount++] = id;
    }

    static int VerifyIdIndex(int id)
    {
        for (int i = 0; i < Products.Length; i++)
            if (Products[i].productId == id)
                return i;
        return -1;
    }

    static void ShowCart()
    {
        // limpa a área antiga do carrinho
        if (lastCartLines > 0)
            ClearArea(0, CartStartRow, Console.BufferWidth, lastCartLines);

        int lines = 0;
        Console.SetCursorPosition(0, CartStartRow);
        Console.WriteLine("Carrinho:");
        lines++;

        if (cartCount == 0)
        {
            Console.WriteLine("(vazio)");
            lines++;
            lastCartLines = lines;
            return;
        }

        Console.WriteLine("ID   Nome                    Preço");
        Console.WriteLine("-----------------------------------");
        lines += 2;

        decimal total = 0m;
        for (int i = 0; i < cartCount; i++)
        {
            int id = CartProductIds[i];
            int p = VerifyIdIndex(id);
            if (p >= 0)
            {
                var prod = Products[p];
                Console.WriteLine($"{prod.productId:D2}   {prod.name,-22}  {prod.price:0.00}€");
                total += prod.price;
                lines++;
            }
        }

        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"TOTAL:               {total:0.00}€");
        lines += 2;

        lastCartLines = lines;
    }


    static void UpdateTotalUI()
    {
        decimal total = CartTotal(); // tu já consegues calcular isto

        Console.SetCursorPosition(7, 0); // coluna 7, linha 0 (depois de "TOTAL: ")
        Console.Write(total.ToString("0.00") + "€"); // espaços no fim para limpar
    }

    static decimal CartTotal()
    {
        decimal total = 0m;
        for (int i = 0; i < cartCount; i++)
        {
            int id = CartProductIds[i];
            int idx = VerifyIdIndex(id);
            if (idx >= 0) total += Products[idx].price;
        }

        return total;
    }
}
