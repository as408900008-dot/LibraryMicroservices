using System;

namespace LibraryMicroservices_docker
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создание и запуск приложения
            var app = new LibraryApp();
            app.Run();
        }
    }
}