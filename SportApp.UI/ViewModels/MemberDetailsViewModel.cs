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
        public partial Guid? SportTeamId { get; set; }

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

        public ObservableCollection<SportTeam> SportTeams { get; set; } = new();

        [ObservableProperty]
        public partial SportTeam? SelectedSportTeam { get; set; }



        public MemberDetailsViewModel(IMediator mediator)
        {
            _mediator = mediator;

            IsChangingMode = false;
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

                if (SelectedSportTeam is not null && SelectedSportTeam.Id != SportTeamId.Value)
                {
                    await _mediator.Send(new AddMemberToSportTeamCommand(Member.Id, SelectedSportTeam.Id));
                    SportTeamId = SelectedSportTeam.Id;
                }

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

        [RelayCommand]
        public async Task DeleteMember()
        {
            await _mediator.Send(new DeleteMemberCommand(Member.Id));

            await GoBackCommand.ExecuteAsync(null);
        }

        [RelayCommand]
        public async Task ChangeImage()
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selct Image",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                string targetPath = ImageFilePathService.GetImagePath(Member.Id, Path.GetExtension(result.FileName));

                using var stream = await result.OpenReadAsync();
                using var fileStream = File.Create(targetPath);
                await stream.CopyToAsync(fileStream);

                OnPropertyChanged(nameof(Member));
            }
        }

        async Task GetSportTeams()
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


        async partial void OnMemberChanged(Member value)
        {
            if (value == null)
                return;

            Name = value.Name;
            Score = value.Score.ToString();
            DateOfBirth = value.Info?.DateOfBirth ?? DateTime.Today;
            GamesPalyed = value.Info?.GamesPlayed.ToString() ?? string.Empty;
            SportTeamId = value.SportTeamId;

            await GetSportTeams();

            if (SportTeamId is not null)
            {
                SelectedSportTeam = SportTeams.FirstOrDefault(x => x.Id == SportTeamId.Value);
            }
        }
    }
}
