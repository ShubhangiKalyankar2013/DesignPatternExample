using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentEditor;
public class FileStorage : Persistence
{
    public override void Save(string data)
    {
        File.WriteAllText("document.txt", data);
    }
}
