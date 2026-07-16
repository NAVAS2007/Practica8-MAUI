using Microsoft.Extensions.DependencyInjection;

namespace StackLayout_Navasito
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new MainPage();
        }
    }
}