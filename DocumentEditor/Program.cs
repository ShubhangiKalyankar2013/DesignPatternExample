namespace DocumentEditor;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        //DocumentEditor_baddesign editor = new DocumentEditor_baddesign();
        //editor.AddText("This is a sample text.");
        //editor.AddImage("path/to/image.png");
        //string content = editor.RenderDocument(editor.elements);
        //editor.Savetofile(content);

        Document document = new Document();
        Persistence persistence = new FileStorage();

        DocumentEditor documentEditor = new DocumentEditor(document, persistence);

        documentEditor.AddText("This is a sample text.");
        documentEditor.AddImage("path/to/image.png");
        documentEditor.RenderDocument();
        documentEditor.SaveDocument();
    }
}
