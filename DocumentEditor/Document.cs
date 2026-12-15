using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentEditor;

//Document class that represents a document with a list of elements
public class Document 
{
    private List<DocumentElement> _documentElements;

    public Document()
    {
        _documentElements = new List<DocumentElement>();
    }

    public void AddElement(DocumentElement element)
    {
        _documentElements.Add(element);
    }

    public string Render()
    {
        var renderedElements = _documentElements.Select(e => e.Render());
        return string.Join(Environment.NewLine, renderedElements);
    }
}