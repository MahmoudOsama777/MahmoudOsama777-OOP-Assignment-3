using RefactoringLab;

var aramex = new Carrier("aramex-1", 2);
var fedEx = new Carrier("fedex-1", 2);

var shippingCostCalculator = new ShippingCostCalculator(new AramexShippingCostStrategy());
Console.WriteLine($"Aramex 2kg → {shippingCostCalculator.Calculate(aramex)}");

shippingCostCalculator = new ShippingCostCalculator(new FedExShippingCostStrategy());
Console.WriteLine($"FedEx 2kg → {shippingCostCalculator.Calculate(fedEx)}");

Console.WriteLine();


var processor = new OrderProcessor(new SmtpEmailSender(),new SqlOrderRepository());
processor.Process(1001, "customer@example.com");
Console.WriteLine();


new Email(new Urgent(), new Scheduled { SendAt = DateTime.Today.AddHours(18) })
    .Send("customer@example.com", "Your order ships tomorrow");
new Sms(new Urgent())
    .Send("+201000000000", "OTP 4821");
