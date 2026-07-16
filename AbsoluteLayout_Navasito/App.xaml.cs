using Microsoft.Extensions.DependencyInjection;

namespace AbsoluteLayout_Navasito
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new StackLayout();
        }
    }
}