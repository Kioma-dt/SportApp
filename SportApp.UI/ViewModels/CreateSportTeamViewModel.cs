using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SportApp.Application.SportTeamUseCases;
using SportApp.Application.Exceptions;
using SportApp.Application.SportTeamUseCases.Commands;
using Microsoft.Maui.Graphics.Text;

namespace SportApp.UI.ViewModels
{
    public partial class CreateSportTeamViewModel : ObservableObject
    {
        private readonly IMediator _mediator;

        [ObservableProperty]
        public partial string? Name { get; set; }

        [ObservableProperty]
        public partial bool IsProfessional { get; set; } = true;

        [ObservableProperty]
        public partial string? Rating { get; set; }

        [ObservableProperty]
        public partial string? Error { get; set; } = null;

        [ObservableProperty]
        public partial bool IsError { get; set; } = false;

        public CreateSportTeamViewModel(IMediator mediator)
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

                var isProfessonal = IsProfessional;

                var rating = double.Parse(Rating ?? String.Empty);

                if (rating < 0 || rating > 10)
                {
                    throw new FormatException("Rating Should Be >= 0 and <= 10");
                }

                await _mediator.Send(new CreateSportTeamCommand(name, isProfessonal, rating));

                await GoBackCommand.ExecuteAsync(null);
            }
            catch(FormatException ex)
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
