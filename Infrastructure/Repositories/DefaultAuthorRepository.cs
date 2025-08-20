using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class DefaultAuthorRepository : IAuthorRepository
    {
        private readonly DatabaseSettings _databaseSettings;
        public DefaultAuthorRepository(IOptions<DatabaseSettings> databaseSettings)
        {
            _databaseSettings = databaseSettings.Value;
        }
        public Task<Author> Add(Author author)
        {
            throw new NotImplementedException();
        }

        public Task<List<Author>> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
