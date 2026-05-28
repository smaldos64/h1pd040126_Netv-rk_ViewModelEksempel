using PersonApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonApp.Core.Repositories
{
    public class InMemPersonRepositoryTest : IPersonRepository
    {
        private readonly List<Person> _personer = new()
        {
            new Person { Navn = "Alexander Dougherty", Email = "alex@tech.dk" },
            new Person { Navn = "Casper Christiansen", Email = "casper@tech.dk" },
            new Person { Navn = "Malthe Kristensen", Email = "malthe@tech.dk" },
            new Person { Navn = "Nicklas Mikkelsen", Email = "mikkel@tech.dk" },
            new Person { Navn = "Sylvester Jensen", Email = "sylvester@tech.dk" },
            new Person { Navn = "Tobias Christiansen", Email = "tobias_c@tech.dk" },
            new Person { Navn = "Tobias Thøgersen", Email = "tobias_t@tech.dk" }

        };

        public IEnumerable<Person> HentAlle()
        {
            return (_personer);
        }

        public void Gem(Person person)
        {
            person.Navn = person.Navn.Trim() + " => alternativ klasse !!!";
            _personer.Add(person);
        }
    }
}
