using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterDesignPattern;

//Adaptee (Third-party or legacy class with incompatible interface)
public class StripeService
{
    public void MakeCharge(double dollarAmount, string currency)
    {
        Console.WriteLine($"Charged {dollarAmount} {currency} using Stripe");
    }
}
