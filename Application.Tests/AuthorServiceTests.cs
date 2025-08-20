using Application.Abstractions;
using Application.Services;
using Domain.Entities;
using Domain.Repositories;
using Moq;
using FluentAssertions;
using Application.ViewModels;
using System.Threading.Tasks;

namespace Application.Tests
{
    public class AuthorServiceTests
    {
        [Fact]
        public async Task GetAll_ReturnsAuthorViewModels()
        {
            List<Author> authors = new List<Author>()
            {
                Author.Create("Bob", "Bobbins"),
                Author.Create("Steve", "Stevens")
            };
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(m => m.GetAll())
                .Returns(Task.FromResult(authors));
            IAuthorService authorService = new DefaultAuthorService(authorRepositoryMock.Object);

            var actual = await authorService.GetAll();

            actual.Should().AllBeOfType<AuthorViewModel>();
            actual.Should().ContainSingle(a => a.FirstName == "Bob" && a.LastName == "Bobbins");
            actual.Should().ContainSingle(a => a.FirstName == "Steve" && a.LastName == "Stevens");
            actual.Should().HaveCount(2);
        }
        [Fact]
        public async Task Add_ValidParameters_ReturnsAuthorViewModel()
        {
            string firstName = "John";
            string lastName = "Smith";
            Author author = Author.Create(firstName, lastName);
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(m => m.Add(It.Is<Author>(
                auth => auth.FirstName == firstName && auth.LastName == lastName)))
            .Returns(Task.FromResult(author));
            IAuthorService authorService = new DefaultAuthorService(authorRepositoryMock.Object);

            var actual = await authorService.Add(firstName, lastName);

            actual.Should().BeOfType<AuthorViewModel>();
            actual.FirstName.Should().Be("John");
            actual.LastName.Should().Be("Smith");
        }
    }
}