using SportApp.UI.ViewModels;

namespace SportApp.UI.Pages;

public partial class CreateMemberPage : ContentPage
{
	public CreateMemberPage(CreateMemberViewModel viewModel)
	{
		InitializeComponent();

		BindingContext = viewModel;

        DateEntry.MaximumDate = DateTime.Today;
    }
}