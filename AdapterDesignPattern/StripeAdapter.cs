using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterDesignPattern;

// Adaptor(bridges IPaymentProcessor and StripeService)
public class StripeAdapter : IPaymentProcessor
{
    private readonly StripeService _stripeService;

    public StripeAdapter(StripeService stripeService)
    {
        _stripeService = stripeService;
    }

    public void ProcessPayments(decimal amount)
    {
        //transalte the data type and call the adaptee method
        double convertedAmount= Convert.ToDouble(amount);
        _stripeService.MakeCharge(convertedAmount, "USD");
    }
}
