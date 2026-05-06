using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportApp.Application.MemberUseCaeses.Commands;
using System.Collections.ObjectModel;


namespace SportApp.UI.ViewModels
{
    [QueryProperty("SportTeamId", "SportTeamId")]
    public partial class CreateMemberViewModel : ObservableObject
    {
        private readonly IMediator _mediator;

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

        [ObservableProperty]
        public partial Guid SportTeamId { get; set; }

        public CreateMemberViewModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        [RelayCommand]
        public async Task Create()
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

                await _mediator.Send(new CreateMemberCommand(name, score, dateOfBirth, gamesPlayed, SportTeamId));

                await GoBackCommand.ExecuteAsync(null);
            }
            catch (FormatException ex)
            {
                IsError = true;
                Error = $"Can't Create: {ex.Message}";
            }
        }


        [RelayCommand]
        public async Task GoBackAsync()
        {
            await Shell.Current?.GoToAsync("..");
        }
    }
}
