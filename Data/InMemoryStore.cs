public static class InMemoryStore
{
        public static List<Author> Authors  = new()
        {
            
       new Author {AuthorId=1,Name="Hammad"},
       new Author {AuthorId=2,Name="Abd"},
       new Author {AuthorId=3,Name="Daniyal"}
        };


        public static List<Book> Books= new()
        {
            new Book {BookId=1,Title ="Harry Potter",Year=2008,PageCount=200,AuthorId=2},
            new Book {BookId=2,Title ="Harry Potter2",Year=2009,PageCount=280,AuthorId=2},
            new Book {BookId=3,Title ="Harry Potter3",Year=2010,PageCount=190,AuthorId=2},
            new Book {BookId=4,Title ="Stuart Little1",Year=2011,PageCount=195,AuthorId=1},
            new Book {BookId=5,Title ="Stuart Little2",Year=2012,PageCount=192,AuthorId=1},
            new Book {BookId=6,Title ="Stuart Little3",Year=2019,PageCount=210,AuthorId=1},
            new Book {BookId=7,Title ="LOTD2",Year=2020,PageCount=211,AuthorId=3},
            new Book {BookId=8,Title ="LOTD3",Year=2021,PageCount=212,AuthorId=3},
        };

        


}