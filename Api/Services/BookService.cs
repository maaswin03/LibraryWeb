using Api.Models;

namespace Api.Services;

public interface IBookService
{
    IEnumerable<Book> GetAllBooks();
}

public class BookService : IBookService
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Classic", YearPublished = 1925 },
        new Book { Id = 2, Title = "1984", Author = "George Orwell", Genre = "Dystopian", YearPublished = 1949 },
        new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = "Fiction", YearPublished = 1960 },
        new Book { Id = 4, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Genre = "Classic", YearPublished = 1951 },
        new Book { Id = 5, Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = "Fantasy", YearPublished = 1937 },
        new Book { Id = 6, Title = "Fahrenheit 451", Author = "Ray Bradbury", Genre = "Sci-Fi", YearPublished = 1953 },
        new Book { Id = 7, Title = "Brave New World", Author = "Aldous Huxley", Genre = "Dystopian", YearPublished = 1932 },
        new Book { Id = 8, Title = "The Grapes of Wrath", Author = "John Steinbeck", Genre = "Historical", YearPublished = 1939 },
        new Book { Id = 9, Title = "Lord of the Flies", Author = "William Golding", Genre = "Fiction", YearPublished = 1954 },
        new Book { Id = 10, Title = "Animal Farm", Author = "George Orwell", Genre = "Political Fable", YearPublished = 1945 },
        new Book { Id = 11, Title = "Moby-Dick", Author = "Herman Melville", Genre = "Adventure", YearPublished = 1851 },
        new Book { Id = 12, Title = "The Odyssey", Author = "Homer", Genre = "Epic Poet", YearPublished = -800 },
        new Book { Id = 13, Title = "Ulysses", Author = "James Joyce", Genre = "Modernist Fiction", YearPublished = 1922 },
        new Book { Id = 14, Title = "Crime and Punishment", Author = "Fyodor Dostoevsky", Genre = "Psychological Fiction", YearPublished = 1866 },
        new Book { Id = 15, Title = "The Brothers Karamazov", Author = "Fyodor Dostoevsky", Genre = "Philosophical Fiction", YearPublished = 1880 },
        new Book { Id = 16, Title = "War and Peace", Author = "Leo Tolstoy", Genre = "Historical Fiction", YearPublished = 1869 },
        new Book { Id = 17, Title = "Hamlet", Author = "William Shakespeare", Genre = "Tragedy", YearPublished = 1603 },
        new Book { Id = 18, Title = "Pride and Prejudice", Author = "Jane Austen", Genre = "Romance", YearPublished = 1813 },
        new Book { Id = 19, Title = "The Divine Comedy", Author = "Dante Alighieri", Genre = "Epic Poetry", YearPublished = 1320 },
        new Book { Id = 20, Title = "The Divine Comedy", Author = "Dante Alighieri", Genre = "Epic Poetry", YearPublished = 1320 }
    };

    public IEnumerable<Book> GetAllBooks()
    {
        return _books;
    }
}
