using PersonApp.Core.Commands;
using PersonApp.Core.Models;
using PersonApp.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PersonApp.Core.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // Vi afhænger af interfacet (Abstraktion)
        private readonly IPersonRepository _personRepository;
        private string _nytNavn = string.Empty;
        private string _nyEmail = string.Empty;

        public ObservableCollection<Person> Personer { get; }

        public string NytNavn
        {
            get => _nytNavn;
            set 
            { 
                _nytNavn = value; 
                OnPropertyChanged();
                // Fortæller knappen at den skal tjekke KanTilfoeje() igen:
                if (TilfoejPersonCommand is RelayCommand relayCmd)
                {
                    relayCmd.RaiseCanExecuteChanged();
                }
            }
        }

        public string NyEmail
        {
            get => _nyEmail;
            set 
            { 
                _nyEmail = value; 
                OnPropertyChanged();
                // Fortæller knappen at den skal tjekke KanTilfoeje() igen:
                if (TilfoejPersonCommand is RelayCommand relayCmd)
                {
                    relayCmd.RaiseCanExecuteChanged();
                }
            }
        }

        public ICommand TilfoejPersonCommand { get; }

        // Repository kastes ind via constructoren (Dependency Injection)
        public MainViewModel(IPersonRepository personRepository)
        {
            _personRepository = personRepository ?? throw new ArgumentNullException(nameof(personRepository));

            // Hent startdata via vores repository
            Personer = new ObservableCollection<Person>(_personRepository.HentAlle());

            TilfoejPersonCommand = new RelayCommand(TilfoejPerson, KanTilfoeje);
        }

        private void TilfoejPerson()
        {
            var nyPerson = new Person { Navn = NytNavn, Email = NyEmail };

            // 1. Gem i datalaget
            _personRepository.Gem(nyPerson);

            // 2. Opdater listen i UI
            Personer.Add(nyPerson);

            NytNavn = string.Empty;
            NyEmail = string.Empty;
        }

        private bool KanTilfoeje() => !string.IsNullOrWhiteSpace(NytNavn) && !string.IsNullOrWhiteSpace(NyEmail);
    }
}
