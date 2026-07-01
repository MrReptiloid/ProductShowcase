using CommunityToolkit.Mvvm.ComponentModel;

namespace ProductShowcase.ViewModels;

public partial class DotViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isActive;

    public int Index { get; init; }
}
