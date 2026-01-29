using Dottor06BankAccount;

string opt = @"
0 - Exit
1 - Deposita
2 - Preleva
3 - Stampa saldo";

WriteColoredLine("inserisci il nome del titolare del conto:", ConsoleColor.Blue);
var account = new BankAccount(Console.ReadLine() ?? "");
bool run = true;
while (run)
{
    WriteColoredLine(opt, ConsoleColor.Blue);
    if (int.TryParse(Console.ReadLine(), out int o))
    {
        switch (o)
        {
            default:
                WriteColoredLine("opzione non valida", ConsoleColor.Red);
                break;
            case 0:
                run = false;
                break;
            case 1:
                Deposit(account);
                break;
            case 2:
                WithDraw(account);
                break;
            case 3:
                account.PrintBalance();
                break;
        }
        if (!run) continue;
        Console.WriteLine("premi invio per continuare");
        Console.ReadLine();
    }
    else
    {
        WriteColoredLine("opzione non valida", ConsoleColor.Red);
    }
}

static void Deposit(BankAccount account)
{
    WriteColoredLine("inserisci l'importo del versamento:", ConsoleColor.Blue);
    if (!int.TryParse(Console.ReadLine(), out int grade))
    {
        WriteColoredLine("input non valido. Inserisci un intero.", ConsoleColor.Red);
        Deposit(account);
    }
    else
    {
        if (account.Deposit(grade))
        {
            WriteColoredLine("bilancio aggiornato con successo.", ConsoleColor.Green);
        }
        else
        {
            WriteColoredLine("importo non valido.", ConsoleColor.Red);
            Deposit(account);
        }
    }
}

static void WithDraw(BankAccount account)
{
    WriteColoredLine("inserisci l'importo da prelevare:", ConsoleColor.Blue);
    if (!int.TryParse(Console.ReadLine(), out int grade))
    {
        WriteColoredLine("input non valido. Inserisci un intero.", ConsoleColor.Red);
        WithDraw(account);
    }
    else
    {
        if (account.Withdraw(grade))
        {
            WriteColoredLine("importo prelevato con successo.", ConsoleColor.Green);
        }
        else
        {
            WriteColoredLine("importo non valido. Deve essere minore del bilancio.", ConsoleColor.Red);
            WithDraw(account);
        }
    }
}

partial class Program
{

    public static void WriteColoredLine(string message, ConsoleColor color)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previousColor;
    }
}