using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterDesignPattern;

// target interface (what your app expects)
public interface IPaymentProcessor
{
    void ProcessPayments(decimal amount);
}
