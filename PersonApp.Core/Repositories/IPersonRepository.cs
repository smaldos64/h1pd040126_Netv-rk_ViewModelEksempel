using PersonApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonApp.Core.Repositories
{
    public interface IPersonRepository
    {
        IEnumerable<Person> HentAlle();
        void Gem(Person person);
    }
}
