namespace RefactoringLab.Part02.Enrollment;

public class CheckoutFacade
{
    private PaymentGateway _payment = new PaymentGateway();
    private SeatInventory _seats = new SeatInventory();
    private InvoiceGenerator _invoices = new InvoiceGenerator();
    private EmailService _email = new EmailService();

    public void EnrollCourse(string studentId,string courseId, decimal amount)
    {
        _payment.Charge(studentId, amount);
        _seats.Reserve(courseId, studentId);
        var invoiceId = _invoices.Create(studentId, amount);
        _email.Send(studentId, "Enrollment confirmed", $"Invoice {invoiceId} for {courseId}");
    }
}
