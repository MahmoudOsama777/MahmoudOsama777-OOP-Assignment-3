namespace RefactoringLab;

public class Urgent
{
    public string GetNotifyLine() => "[URGENT] ";
}

public class Scheduled
{
    public DateTime SendAt { get; set; }

    public string GetNotifyLine() => $" scheduled {SendAt:g}";
}

public class Email
{
    private readonly Urgent? _urgent;
    private readonly Scheduled? _scheduled;

    public Email(Urgent? urgent = null, Scheduled? scheduled = null)
    {
        _urgent = urgent;
        _scheduled = scheduled;
    }

    public void Send(string to, string message)
    {
        Console.WriteLine($"[email{_scheduled?.GetNotifyLine()}] {to}: {_urgent?.GetNotifyLine()}{message}");
    }
}

public class Sms
{
    private readonly Urgent? _urgent;
    private readonly Scheduled? _scheduled;

    public Sms(Urgent? urgent = null, Scheduled? scheduled = null)
    {
        _urgent = urgent;
        _scheduled = scheduled;
    }

    public void Send(string to, string message)
    {
        Console.WriteLine($"[sms{_scheduled?.GetNotifyLine()}] {to}: {_urgent?.GetNotifyLine()}{message}");
    }
}

public class Logger
{
    private readonly Urgent? _urgent;
    private readonly Scheduled? _scheduled;

    public Logger(Urgent? urgent = null, Scheduled? scheduled = null)
    {
        _urgent = urgent;
        _scheduled = scheduled;
    }

    public void Send(string to, string message)
    {
        Console.WriteLine($"[log{_scheduled?.GetNotifyLine()}] {to}: {_urgent?.GetNotifyLine()}{message}");
    }
}