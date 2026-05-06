using SportApp.UI.ViewModels;

namespace SportApp.UI.Pages;

public partial class MemberDetailsPage : ContentPage
{
	public MemberDetailsPage(MemberDetailsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;

        DateEntry.MaximumDate = DateTime.Today;
    }
}