using RR.Services;
using RR.Views;
using Microsoft.Maui.Controls;

namespace RR
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; }

        public App()
        {
            InitializeComponent();

            // Inicializar Database
            Database = new DatabaseService();

            // Abrir ventana principal
            // Ejemplo: LoginView
            // return new Window(new NavigationPage(new LoginView()));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new LoginView()));
        }
    }
}
