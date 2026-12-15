using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentEditor;
public class DBStorage : Persistence
{
    public override void Save(string data)
    {
       Console.WriteLine("Saving data to the database: " + data);
        //throw new NotImplementedException();
    }
}
