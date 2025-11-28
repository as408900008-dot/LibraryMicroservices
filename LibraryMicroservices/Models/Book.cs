using System;

namespace LibraryMicroservices_docker.Models
{
    public class Book
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Book()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}