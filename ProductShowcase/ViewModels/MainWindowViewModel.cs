using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ProductShowcase.Abstractions;
using ProductShowcase.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProductShowcase.ViewModels;

public partial class MainWindowViewModel : ViewModelBase, IDisposable
{
    private readonly IProductRepository _productRepository;
    private readonly ICarouselLoopService _carouselLoopService;
    private readonly CancellationTokenSource _cts = new();
    private bool _disposed;

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private ObservableCollection<DotViewModel> _dots = new();

    [ObservableProperty]
    private int _currentSelectionIndex;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public MainWindowViewModel(IProductRepository productRepository, ICarouselLoopService carouselLoopService)
    {
        _productRepository = productRepository;
        _carouselLoopService = carouselLoopService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsLoading || Products.Count > 0)
            return;

        IsLoading = true;

        try
        {
            IEnumerable<Product> data = await _productRepository.GetProductsAsync();
            var productList = data.ToList();

            Products = new ObservableCollection<Product>(productList);
            Dots = new ObservableCollection<DotViewModel>(
                productList.Select((_, i) => new DotViewModel { Index = i, IsActive = i == 0 })
            );

            _carouselLoopService.StartLoop(OnTimerTick, TimeSpan.FromSeconds(3), _cts.Token);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не вдалося завантажити товари: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnCurrentSelectionIndexChanged(int value)
    {
        foreach (var dot in Dots)
            dot.IsActive = dot.Index == value;
    }

    [RelayCommand]
    private void Next()
    {
        if (Products.Count == 0) return;
        CurrentSelectionIndex = (CurrentSelectionIndex + 1) % Products.Count;
        _carouselLoopService.ResetInterval();
    }

    [RelayCommand]
    private void Previous()
    {
        if (Products.Count == 0) return;
        CurrentSelectionIndex = (CurrentSelectionIndex - 1 + Products.Count) % Products.Count;
        _carouselLoopService.ResetInterval();
    }

    private void OnTimerTick()
    {
        if (Products.Count == 0) return;
        CurrentSelectionIndex = (CurrentSelectionIndex + 1) % Products.Count;
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;

        _cts.Cancel();
        _cts.Dispose();
        GC.SuppressFinalize(this);
    }
}
