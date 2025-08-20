using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using System.Text;

namespace Domain.Tests
{
    public class AuthorTests
    {
        public string CreateLongName(int length)
        {
            StringBuilder nameBuilder = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                nameBuilder.Append("a");
            }
            return nameBuilder.ToString();
        }
        [Theory]
        [InlineData(null, "Smith")]
        [InlineData("", "Smith")]
        [InlineData(" ", "Smith")]
        public void Create_WhenFirstNameIsNullOrWhiteSpace_ThrowsArgumentException(string firstName, string lastName)
        {
            Action act = () => Author.Create(firstName, lastName);
            act.Should().Throw<InvalidAuthorNameException>()
                .WithMessage("firstName cannot be null or whitespace");
        }
        [Fact]
        public void Create_WhenFirstNameMoreThanMaxLength_ThrowsArgumentException()
        {
            string firstName = CreateLongName(101);
            Action act = () => Author.Create(firstName, "Smith");
            act.Should().Throw<InvalidAuthorNameException>()
                .WithMessage("firstName cannot be more than 100 characters");
        }
        [Fact]
        public void Create_WhenFirstNameIsMaxLength_Succeeds()
        {
            string firstName = CreateLongName(100);
            Author actual = Author.Create(firstName, "Smith");
            actual.FirstName.Should().Be(firstName);
            actual.LastName.Should().Be("Smith");
            actual.Id.Should().NotBe(Guid.Empty);
        }
        [Theory]
        [InlineData("John", null)]
        [InlineData("John", "")]
        [InlineData("John", " ")]
        public void Create_WhenLastNameIsNullOrWhiteSpace_ThrowsArgumentException(string firstName, string lastName)
        {
            Action act = () => Author.Create(firstName, lastName);
            act.Should().Throw<InvalidAuthorNameException>()
                .WithMessage("lastName cannot be null or whitespace");
        }
        [Fact]
        public void Create_WhenLastNameIsMoreThanMaxLength_ThrowsArgumentException()
        {
            string lastName = CreateLongName(101);
            Action act = () => Author.Create("John", lastName);
            act.Should().Throw<InvalidAuthorNameException>()
                .WithMessage("lastName cannot be more than 100 characters");
        }
        [Fact]
        public void Create_WhenLastNameIsMaxLength_Succeeds()
        {
            string lastName = CreateLongName(100);
            Author actual = Author.Create("John", lastName);
            actual.FirstName.Should().Be("John");
            actual.LastName.Should().Be(lastName);
            actual.Id.Should().NotBe(Guid.Empty);
        }
        [Fact]
        public void Create_WhenValidName_ReturnsAuthor()
        {
            Author actual = Author.Create("John", "Smith");
            actual.FirstName.Should().Be("John");
            actual.LastName.Should().Be("Smith");
            actual.Id.Should().NotBe(Guid.Empty);
        }
    }
}