namespace DocumentEditor;
internal class DocumentEditor_baddesign
{
    public List<string> elements;
    public string renderedDocument;

    public DocumentEditor_baddesign()
    {
        elements = new List<string>();
        renderedDocument = string.Empty;
    }

    public void AddText(string text)
    {
        elements.Add(text);
    }

    public void AddImage(string imagePath)
    {
        elements.Add($"[Image: {imagePath}]");
    }

    public string RenderDocument(List<string> elements)
    {
        if (renderedDocument == string.Empty)
        {
            foreach (var element in elements)
            {
                Console.WriteLine(element);
                renderedDocument += element + Environment.NewLine;
            }
        }
        return renderedDocument;
    }

    public void Savetofile(string content)
    {
        File.WriteAllText("document.txt", content);
    }
}
