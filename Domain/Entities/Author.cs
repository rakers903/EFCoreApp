using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Author
    {
        private Author() { }
        public Guid Id { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public static void ValidateName(string name, string paramName)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidAuthorNameException($"{paramName} cannot be null or whitespace");
            }
            if (name.Length > 100)
            {
                throw new InvalidAuthorNameException($"{paramName} cannot be more than 100 characters");
            }
        }
        public static Author Create(string firstName, string lastName)
        {
            ValidateName(firstName, "firstName");
            ValidateName(lastName, "lastName");
            return new()
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName
            };
        }
    }
}
