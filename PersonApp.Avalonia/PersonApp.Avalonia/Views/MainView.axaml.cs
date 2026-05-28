using Avalonia.Controls;
using PersonApp.Core.Repositories;
using PersonApp.Core.ViewModels;

namespace PersonApp.Avalonia.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();

            DataContext = new MainViewModel(new InMemPersonRepositoryTest());
        }
    }
}