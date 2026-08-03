class Program
{
    static void Main(){
        Console.WriteLine("Hello, World!");
        Console.WriteLine("qual seu nome");
        string nome = Console.ReadLine();
        Console.WriteLine("olá " + nome + ", qual sua idade?");
        string idade = Console.ReadLine();
        Console.WriteLine("qual seu curso?");
        string curso = Console.ReadLine();

        Console.WriteLine("bem vindo " + nome + ", apenas " + idade + " e cursa " + curso);
    }
}


