using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentEditor;
public class DocumentEditor
{
    private Document _document;
    private Persistence _persistence;
    string _data;

    public DocumentEditor(Document document, Persistence persistence)
    {
        _document = document;
        _persistence = persistence;
    }

    public void AddText(string text)
    {
        _document.AddElement(new TextElement(text));
    }

    public void AddImage(string imagePath)
    {
        _document.AddElement(new ImageElement(imagePath));
    }

    public string RenderDocument() {

        if (_data == null)
        {
            _data = _document.Render();
        }

        return _data;
    }

    public void SaveDocument()
    {
        _persistence.Save(RenderDocument());
    }

}
