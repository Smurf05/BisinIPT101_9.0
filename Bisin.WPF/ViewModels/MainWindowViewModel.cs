using Bisin.Domain.Entities;
using Bisin.Framework.Interfaces;
using Bisin.Framework.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace Bisin.WPF.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly IMotorcycleRepository _repo;

        public ObservableCollection<Motorcycle> Motorcycles { get; } = new();

        [ObservableProperty]
        private string? searchText;

        [ObservableProperty]
        private Motorcycle? selectedMotorcycle;

        [ObservableProperty]
        private string statusText = "";

        public MainWindowViewModel(IMotorcycleRepository repo)
        {
            _repo = repo;
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Motorcycles.Clear();
            var all = await _repo.GetAllAsync();
            foreach (var m in all) Motorcycles.Add(m);
            StatusText = $"Loaded {Motorcycles.Count} item(s).";
        }

        [RelayCommand]
        private async Task Search()
        {
            Motorcycles.Clear();
            var results = await _repo.SearchAsync(SearchText);
            foreach (var m in results) Motorcycles.Add(m);
            StatusText = $"Found {Motorcycles.Count} item(s).";
        }

        [RelayCommand]
        private async Task ClearSearch()
        {
            SearchText = "";
            await LoadDataAsync();
        }

        [RelayCommand]
        private void Add()
        {
            var vm = new MotorcycleEditViewModel(_repo);
            var win = new Views.MotorcycleEditWindow(vm) { Owner = Application.Current.MainWindow };
            win.ShowDialog();

            
            _ = LoadDataAsync();
        }

        [RelayCommand]
        private void Edit()
        {
            if (SelectedMotorcycle == null)
            {
                MessageBox.Show("Please select an item to edit.", "Edit", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var copy = new Motorcycle
            {
                Id = SelectedMotorcycle.Id,
                Brand = SelectedMotorcycle.Brand,
                Model = SelectedMotorcycle.Model,
                Color = SelectedMotorcycle.Color,
                EngineNumber = SelectedMotorcycle.EngineNumber,
                ChassisNumber = SelectedMotorcycle.ChassisNumber
            };

            var vm = new MotorcycleEditViewModel(_repo, copy);
            var win = new Views.MotorcycleEditWindow(vm) { Owner = Application.Current.MainWindow };
            win.ShowDialog();

            _ = LoadDataAsync();
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (SelectedMotorcycle == null)
            {
                MessageBox.Show("Please select an item to delete.", "Delete", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var res = MessageBox.Show($"Delete motorcycle '{SelectedMotorcycle.Brand} {SelectedMotorcycle.Model}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res != MessageBoxResult.Yes) return;

            await _repo.DeleteAsync(SelectedMotorcycle);
            await LoadDataAsync();
        }
    }
}
