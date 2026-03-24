using System.Collections.ObjectModel;
using Wiki.Models;
using Wiki.Services;
using System.Threading.Tasks;

namespace Wiki.ViewModels
{
    public class DatosSujetoView
    {
        private readonly ApiService _apiService = new ApiService();
        public ObservableCollection<Habilidades> MisHabilidades { get; set; }

        public DatosSujetoView()
        {
            MisHabilidades = new ObservableCollection<Habilidades>();
            CargarHabilidades();
        }

        private async void CargarHabilidades()
        {
            var habilidadesApi = await _apiService.GetHabilidadesSujetoAsync(UserSession.UsuarioId);

            MisHabilidades.Clear();
            foreach (var h in habilidadesApi)
            {
                MisHabilidades.Add(h);
            }
        }
    }
}