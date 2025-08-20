using Application.Abstractions;
using Application.ViewModels;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DefaultAuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        public DefaultAuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }
        public async Task<AuthorViewModel> Add(string firstName, string lastName)
        {
            Author author = Author.Create(firstName, lastName);
            Author savedAuthor = await _authorRepository.Add(author);
            return new AuthorViewModel(
                savedAuthor.FirstName,
                savedAuthor.LastName
            );
        }

        public async Task<List<AuthorViewModel>> GetAll()
        {
            List<Author> authors = await _authorRepository.GetAll();
            return authors
                .Select(author => new AuthorViewModel(
                    author.FirstName,
                    author.LastName
                )).ToList();
        }
    }
}
