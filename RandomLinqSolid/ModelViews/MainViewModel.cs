using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomLinqSolid.Services;

namespace RandomLinqSolid.ModelViews
{
    // Hereda de ObservableObject → permite notificaciones automáticas a la vista
    public partial class MainViewModel : ObservableObject
    {
        // Servicio inyectado por el contenedor de dependencias
        private readonly IRandomService _randomService;

        // Propiedad observable: cuando cambia, la vista se actualiza automáticamente
        [ObservableProperty]
        private string texto = ""; // Aquí mostraremos los números como texto

        // Constructor recibe el servicio → Principio DIP (Solid)
        public MainViewModel(IRandomService randomService)
        {
            _randomService = randomService;
        }

        // Comando que el botón ejecuta
        [RelayCommand]
        private void Generate()
        {
            // Llamamos al servicio para que genere 14 números
            var numeross = _randomService.GenerateNumbers(14);

            // Convertimos la secuencia en un texto con comas
            Texto = string.Join(", ", numeross);
        }
    }
}
