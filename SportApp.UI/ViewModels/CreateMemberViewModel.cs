using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SportApp.UI.ViewModels
{
    public partial class CreateMemberViewModel : ObservableObject
    {
        private readonly IMediator _mediator;

        public CreateMemberViewModel(IMediator mediator)
        {
            _mediator = mediator;
        }


        [ObservableProperty]
        public partial Member Member { get; set; }


        [RelayCommand]
        async Task GoBackAsync()
        {
            Shell.Current?.GoToAsync("..");
        }
    }
}
