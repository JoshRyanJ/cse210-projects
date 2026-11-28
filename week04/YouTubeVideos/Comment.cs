using System;

public class Comment
{
    private string _authorName;
    private string _commentText;

    public Comment(string authorName, string commentText)
    {
        _authorName = authorName;
        _commentText = commentText;

    }

    public void DisplayComment()
    {
        Console.WriteLine($" - {_authorName}: {_commentText}");
    }
}