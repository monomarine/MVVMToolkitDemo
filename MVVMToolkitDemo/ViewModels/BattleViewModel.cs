using MVVMToolkitDemo.Models;
using MVVMToolkitDemo.Services;
using System.Collections.ObjectModel;

namespace MVVMToolkitDemo.ViewModels
{
    class BattleViewModel
    {
        private readonly SaveManager _saveManager = new SaveManager();

        public BattleViewModel() => Load();
        public ObservableCollection<Fighter> Fighters { get; } = new();

        private Fighter _selectedFighter;
        private Fighter _targetFighert;
        private bool _isBattleActive = true;


        private void Attack() //атака выбранным бойцом
        {

        }

        private bool CanAttack() //возможность атаки
        {
            return false;
        }

        private void Defend() //защита выбранного боца
        {

        }
        private bool CanDefend() //возможность защиты
        {
            return false;
        }

        private void Heal() //лечение выбранного бойца
        {

        }

        private bool CanHeal() //возможность лечения
        {
            return false;
        }

        private void Run() // досрочное завершение
        {

        }

        private bool CanRun() // возможность досрочного завершения
        {
            return false;
        }

        private void Save() => _saveManager.Save<Fighter>(Fighters);

        private void Load()
        {
            var list = _saveManager.Load<Fighter>();
            if (list != null)
                foreach (Fighter f in list)
                    Fighters.Add(f);
        }

    }
}
