using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportApp.Application.MemberUseCaeses.Commands;
using SportApp.Application.SportTeamUseCases.Queries;
using System.Collections.ObjectModel;

namespace SportApp.UI.ViewModels
{
    [QueryProperty("Member", "Member")]
    public partial class MemberDetailsViewModel : ObservableObject
    {
        private readonly IMediator _mediator;


        [ObservableProperty]
        public partial Member Member { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotChangingMode))]
        public partial bool IsChangingMode { get; set; }

        public bool IsNotChangingMode => !IsChangingMode;

        [ObservableProperty]
        public partial string? Name { get; set; }

        [ObservableProperty]
        public partial string Score { get; set; }

        [ObservableProperty]
        public partial DateTime DateOfBirth { get; set; } = DateTime.Today;

        [ObservableProperty]
        public partial string? GamesPalyed { get; set; }

        [ObservableProperty]
        public partial string? Error { get; set; } = null;

        [ObservableProperty]
        public partial bool IsError { get; set; } = false;

        public MemberDetailsViewModel(IMediator mediator)
        {
            _mediator = mediator;

            IsChangingMode = false;

            //Name = Member?.Name;
            //Score = Member?.Score.ToString() ?? String.Empty;
            //DateOfBirth = Member?.Info?.DateOfBirth ?? DateTime.Today;
            //GamesPalyed = Member?.Info?.GamesPlayed.ToString() ?? String.Empty;
        }

        [RelayCommand]
        public async Task SaveChanges()
        {
            try
            {
                var name = Name;

                if (String.IsNullOrWhiteSpace(name))
                {
                    throw new FormatException("Name Is Empty");
                }

                var score = int.Parse(Score ?? String.Empty);

                if (score < 0)
                {
                    throw new FormatException("Score Should Be >= 0");
                }

                var dateOfBirth = DateOfBirth;

                var gamesPlayed = uint.Parse(GamesPalyed ?? String.Empty);

                Member = await _mediator.Send(new UpdateMemberCommand(Member.Id,
                    name,
                    score,
                    dateOfBirth,
                    gamesPlayed));

                IsChangingMode = false;
            }
            catch (FormatException ex)
            {
                IsError = true;
                Error = $"Can't Save Changes {ex.Message}";
            }
        }

        [RelayCommand]
        public void StartChanging()
        {
            IsChangingMode = true;
        }


        [RelayCommand]
        async Task GoBackAsync()
        {
            Shell.Current?.GoToAsync("..");
        }


        partial void OnMemberChanged(Member value)
        {
            if (value == null)
                return;

            Name = value.Name;
            Score = value.Score.ToString();
            DateOfBirth = value.Info?.DateOfBirth ?? DateTime.Today;
            GamesPalyed = value.Info?.GamesPlayed.ToString() ?? string.Empty;
        }
    }
}
