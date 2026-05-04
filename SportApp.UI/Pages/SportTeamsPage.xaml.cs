using SportApp.UI.ViewModels;
using SportApp.Domain.Entities;

namespace SportApp.UI.Pages;

public partial class SportTeamsPage : ContentPage
{
	public SportTeamsPage(SportTeamsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
		//viewModel.UpdateSportTeamsCommand.Execute(null);
	}
}