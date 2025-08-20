using Application.Abstractions;
using Application.ViewModels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreApp
{
    internal class Application : IHostedService
    {
        private readonly AppSettings _appSettings;
        private readonly IAuthorService _authorService;
        private readonly IHostApplicationLifetime _applicationLifetime;
        public Application(
            IOptions<AppSettings> appSettings, 
            IAuthorService authorService,
            IHostApplicationLifetime applicationLifetime
        )
        {
            _appSettings = appSettings.Value;
            _authorService = authorService;
            _applicationLifetime = applicationLifetime;
        }
        public async void Start()
        {
            while(true)
            {
                Console.WriteLine("1. List all authors | 2. Add an author | 3. exit");
                string? input = Console.ReadLine();
                switch(input)
                {
                    case "1":
                        await GetAll();
                        break;
                    case "2":
                        await Add();
                        break;
                    case "3":
                        Exit();
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
        public async Task GetAll()
        {
            var authors = await _authorService.GetAll();
            authors.ForEach(author => Console.WriteLine($"Author: First name: {author.FirstName}, Last name: {author.LastName}"));
        }
        public async Task Add()
        {
            Console.WriteLine("Enter the authors first name");
            string? firstName = Console.ReadLine();
            Console.WriteLine("Enter the authors last name");
            string? lastName = Console.ReadLine();
            if(firstName != null && lastName != null)
            {
                AuthorViewModel addedAuthor = await _authorService.Add(firstName, lastName);
                Console.WriteLine($"Added author: First name: {addedAuthor.FirstName}, Last name: {addedAuthor.LastName}");
            }
        }
        public void Exit()
        {
            Console.WriteLine("Exiting application...");
            _applicationLifetime.StopApplication();
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine($"Welcome to {_appSettings.Name}!");
            Start();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
