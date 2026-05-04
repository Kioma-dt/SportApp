using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportApp.Application.SportTeamUseCases.Queries;
using System.Collections.ObjectModel;

namespace SportApp.UI.ViewModels
{
    public partial class SportTeamsViewModel : ObservableObject
    {
        private readonly IMediator _mediator;

        public SportTeamsViewModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        public ObservableCollection<SportTeam> SportTeams { get; set; } = new();

        public ObservableCollection<Member> Members { get; set; } = new();

        [ObservableProperty]
        public partial SportTeam SelectedSportTeam {  get; set; }

        [ObservableProperty]
        public partial bool IsNotSelected { get; set; } = true;

        [RelayCommand]
        public async Task UpdateSportTeams() => await GetSportTeams();

        [RelayCommand]
        public async Task UpdateMembers()
        {
            IsNotSelected = false;
            await GetSportTeamMembers();
        }


        public async Task GetSportTeams()
        {
            var sportTeams = await _mediator.Send(new GetAllSportTeamsRequest());
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                SportTeams.Clear();

                foreach (var sportTeam in sportTeams)
                {
                    SportTeams.Add(sportTeam);
                }
            });
        }

        public async Task GetSportTeamMembers()
        {
            var members = await _mediator.Send(new GetMembersOfSportTeamRequest(SelectedSportTeam.Id));
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Members.Clear();

                foreach (var member in members)
                {
                    Members.Add(member);
                }
            });
        }
    }
}
