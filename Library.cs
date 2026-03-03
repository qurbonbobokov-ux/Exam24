using System;

namespace Exam;

using System.Collections.Generic;

public class Library : Book, ILibrary
{
    private List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void DisplayBooks()
    {
        foreach (var book in books)
        {
            Console.WriteLine($"Id: {book.Id}, Title: {book.Title}, Author: {book.Author}");
        }
    }
    public void UpdateBook(int id, string title, string author)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            Console.WriteLine("Book not found");
        }
        else
        {
            book.Title = title;
            book.Author = author;
        }
    }

    public void DeleteBook(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            Console.WriteLine("Book not found");
        }
        else
        {
            books.Remove(book);
        }
    }
    public Book SearchByTitle(string title)
    {
        return books.FirstOrDefault(b => b.Title.Equals(title));
    }
    public List<Book> SearchByAuthor(string author)
    {
        return books.Where(b => b.Author.Equals(author)).ToList();
    }
}