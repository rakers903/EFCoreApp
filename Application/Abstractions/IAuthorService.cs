using Application.ViewModels;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IAuthorService
    {
        Task<List<AuthorViewModel>> GetAll();
        Task<AuthorViewModel> Add(string firstName, string lastName);
    }
}
