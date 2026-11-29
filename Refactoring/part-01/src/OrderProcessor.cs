namespace RefactoringLab;

public interface ISender
{
    public void Send(string to, string body);
}
public interface IRepository
{
    public void Save(int orderId, DateTime processedAt);
}

public class OrderProcessor
{
    private readonly ISender sender;
    private readonly IRepository repository;

    public OrderProcessor(ISender sender,IRepository repository)
    {
        this.sender = sender;
        this.repository = repository;
    }

    public void Process(int orderId, string customerEmail)
    {
        repository.Save(orderId, DateTime.Now);
        sender.Send(customerEmail, $"Order {orderId} confirmed at {DateTime.Now}");
    }
}

public class SqlOrderRepository : IRepository
{
    public void Save(int orderId, DateTime processedAt) =>
        Console.WriteLine($"[SQL] save order {orderId} @ {processedAt:O}");
}

public class SmtpEmailSender : ISender
{
    public void Send(string to, string body) =>
        Console.WriteLine($"[SMTP] to={to} body={body}");
}
