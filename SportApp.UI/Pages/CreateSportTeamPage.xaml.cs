using SportApp.UI.ViewModels;

namespace SportApp.UI.Pages;

public partial class CreateSportTeamPage : ContentPage
{
	public CreateSportTeamPage(CreateSportTeamViewModel viewModel)
	{
		InitializeComponent();

		BindingContext = viewModel;

    }
}