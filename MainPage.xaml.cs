using CollectionViewHandler2BugRepro.ViewModels;

namespace CollectionViewHandler2BugRepro;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        BindingContext = new MainViewModel();
    }
}