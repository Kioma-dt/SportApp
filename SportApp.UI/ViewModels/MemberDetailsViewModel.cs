using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportApp.Application.SportTeamUseCases.Queries;
using System.Collections.ObjectModel;

namespace SportApp.UI.ViewModels
{
    [QueryProperty("Member", "Member")]
    public partial class MemberDetailsViewModel : ObservableObject
    {
        private readonly IMediator _mediator;

        public MemberDetailsViewModel(IMediator mediator)
        {
            _mediator = mediator;
        }


        [ObservableProperty]
        public partial Member Member {  get; set; }


        [RelayCommand]
        async Task GoBackAsync()
        {
            Shell.Current?.GoToAsync("..");
        }
    }
}
