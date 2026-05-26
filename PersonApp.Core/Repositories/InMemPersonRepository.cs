using PersonApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonApp.Core.Repositories
{
    public class InMemPersonRepository : IPersonRepository
    {
        private readonly List<Person> _personer = new()
        {
            new Person { Navn = "Anders Andersen", Email = "anders@mail.dk" }
        };

        public IEnumerable<Person> HentAlle()
        {
            return(_personer);
        }

        public void Gem(Person person)
        {
            _personer.Add(person);
        }
    }
}
