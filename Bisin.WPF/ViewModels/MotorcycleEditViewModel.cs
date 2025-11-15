using Bisin.Domain.Entities;
using Bisin.Framework.Interfaces;
using Bisin.Framework.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace Bisin.WPF.ViewModels
{
    public partial class MotorcycleEditViewModel : ObservableObject
    {
        private readonly IMotorcycleRepository _repo;

        public Motorcycle Motorcycle { get; }

        public event Action? CloseRequested;

        public MotorcycleEditViewModel(IMotorcycleRepository repo, Motorcycle? motorcycle = null)
        {
            _repo = repo;
            Motorcycle = motorcycle ?? new Motorcycle();
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Motorcycle.Brand))
            {
                System.Windows.MessageBox.Show("Brand is required.", "Validation", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            if (Motorcycle.Id == 0)
            {
                await _repo.AddAsync(Motorcycle);
            }
            else
            {
                await _repo.UpdateAsync(Motorcycle);
            }

            CloseRequested?.Invoke();
        }

        [RelayCommand]
        private void Cancel()
        {
            CloseRequested?.Invoke();
        }
    }
}
