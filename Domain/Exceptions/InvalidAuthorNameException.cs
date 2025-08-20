using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class InvalidAuthorNameException: DomainException
    {
        public InvalidAuthorNameException(string message)
            : base(message)
        {

        }
    }
}
