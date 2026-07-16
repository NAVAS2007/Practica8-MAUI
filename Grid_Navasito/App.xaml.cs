using Microsoft.Extensions.DependencyInjection;

namespace Grid_Navasito
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new EjemploGrid();
        }
    }
}
      