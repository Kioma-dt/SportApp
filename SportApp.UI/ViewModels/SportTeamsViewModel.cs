using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportApp.Application.SportTeamUseCases.Queries;
using SportApp.UI.Pages;
using System.Collections.ObjectModel;

namespace SportApp.UI.ViewModels
{
    public partial class SportTeamsViewModel : ObservableObject
    {
        private readonly IMediator _mediator;

        public SportTeamsViewModel(IMediator mediator)
        {
            _mediator = mediator;
            IsSelected = false;
        }

        public ObservableCollection<SportTeam> SportTeams { get; set; } = new();

        public ObservableCollection<Member> Members { get; set; } = new();

        [ObservableProperty]
        public partial SportTeam? SelectedSportTeam {  get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotSelected))]
        public partial bool IsSelected { get; set; }

        public bool IsNotSelected  => !IsSelected;

        [RelayCommand]
        public async Task UpdateSportTeams() => await GetSportTeams();

        [RelayCommand]
        public async Task UpdateMembers()
        {
            IsSelected = true;
            await GetSportTeamMembers();
        }

        [RelayCommand]
        public async Task ShowMemberDetails(Member member) => await GoToMemberDetailsPage(member);

        [RelayCommand]
        public async Task CreateSportTeam() => await GoToCreateSportTeamPage();

        [RelayCommand]
        public async Task AddMember() => await GoToCreateMemberPage();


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
            if (SelectedSportTeam is not null)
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
                Members = new ObservableCollection<Member>(Members);
                OnPropertyChanged(nameof(Members));
            }
            else
            {
                Members.Clear();
            }
        }

        public async Task GoToMemberDetailsPage(Member member)
        {
            member.AddToSportTeam(SelectedSportTeam.Id);
            IDictionary<string, object> parameters =
                new Dictionary<string, object>()
                {
                    { "Member", member },
                };

            SelectedSportTeam = null;
            await UpdateMembersCommand.ExecuteAsync(null);
            IsSelected = false;

            await Shell.Current.GoToAsync(nameof(MemberDetailsPage), parameters);
        }

        public async Task GoToCreateSportTeamPage()
        {
            SelectedSportTeam = null;
            await UpdateMembersCommand.ExecuteAsync(null);
            IsSelected = false;

            await Shell.Current.GoToAsync(nameof(CreateSportTeamPage));
        }

        public async Task GoToCreateMemberPage()
        {
            if (SelectedSportTeam is not null)
            {
                

                IDictionary<string, object> parameters =
                   new Dictionary<string, object>()
                   {
                      { "SportTeamId", SelectedSportTeam.Id }
                   };

                SelectedSportTeam = null;
                await UpdateMembersCommand.ExecuteAsync(null);
                IsSelected = false;

                await Shell.Current.GoToAsync(nameof(CreateMemberPage), parameters);
            }
           
        }
    }
}
