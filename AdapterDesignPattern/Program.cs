namespace AdapterDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {
        // Existing third-party service
        StripeService service = new StripeService();

        //Wrap it in the adaptor so the client can use it seamlessly
        IPaymentProcessor paymentProcessor = new StripeAdapter(service);

        //Client callls the standard interface method
        paymentProcessor.ProcessPayments(90);
    }
}
