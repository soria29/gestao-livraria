using gestao_livraria.Entities;

namespace gestao_livraria.Response;

public class Library
{
    public List<Book> Books { get; } = new List<Book>();
}
