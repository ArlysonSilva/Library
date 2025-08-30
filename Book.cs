class Book
{

    //attributes
    private string? _title;
    private string? _author;
    private int _publicationDate;
    private string? _isbn;

    public bool _available { get; set; }

    //properties
    public string? Title
    {
        get { return _title; }
        set { this._title = value; }
    }
    public string? Author
    {
        get { return _author; }
        set { this._author = value; }
    }
    public int PublicationDate
    {
        get { return _publicationDate; }
        set { this._publicationDate = value; }
    }
    public string? ISBN
    {
        get { return _isbn; }
        set { this._isbn = value; }
    }

    public Book()
    {
        _available = true;
    }
    //methods
    public void ShowInfo()
    {
        Console.WriteLine($"\nTitle: {_title}\nAuthor: {_author}\nPublication Date: {_publicationDate}\n ISBN: {_isbn} ");
    }


}