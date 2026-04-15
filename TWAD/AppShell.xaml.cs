namespace TWAD
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Pages.AddAccountPage), typeof(Pages.AddAccountPage));
            Routing.RegisterRoute(nameof(Pages.ExportImportPage), typeof(Pages.ExportImportPage));
        }
    }
}
