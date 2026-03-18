using System.Collections.ObjectModel;
using Wiki.Models;

namespace Wiki.ViewModels
{
    public class PlayerSkillsViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        public ObservableCollection<PlayerSkill> MisHabilidades { get; set; }

        public PlayerSkillsViewModel()
        {
            MisHabilidades = new ObservableCollection<PlayerSkill>
            {
                new PlayerSkill {
                    Nombre = "OVERCLOCK",
                    Descripcion = "Aumenta la velocidad de proceso a costa de calor.",
                    IconoPath = "overclock.png",
                    CosteEnergia = 50
                },
                new PlayerSkill {
                    Nombre = "BACKDOOR",
                    Descripcion = "Ignora las defensas básicas del enemigo.",
                    IconoPath = "backdoor.png",
                    CosteEnergia = 30
                }
            };
        }
    }
}