using TWAD.ViewModels;

namespace TWAD.Pages;

public partial class ExportImportPage : ContentPage
{
    public ExportImportPage(ExportImportViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}