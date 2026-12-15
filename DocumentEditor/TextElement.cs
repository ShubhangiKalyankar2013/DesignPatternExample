namespace DocumentEditor;

//concrete implementation of DocumentElement for text
public class TextElement : DocumentElement
{
    private string _text;

    public TextElement(string text)
    {
        _text = text;
    }
    public override string Render()
    {
        return _text;
    }
}
