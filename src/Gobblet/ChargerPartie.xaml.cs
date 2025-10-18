using GobbletPersistance.PersistanceReelle;
using Gobblet.Model;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Gobblet
{



    public class PartieInfo
    {
        public string? NomFichier { get; set; }
        public string? NomSauvegarde { get; set; }
        public string? Joueurs { get; set; }
        public string? Date { get; set; }
    }

    public partial class ChargerPartie : ContentPage
    {


        public ObservableCollection<PartieInfo> Parties { get; set; } = new();
        private readonly PartiePersistence _persistence;
        private readonly string _dossierGobblet;
        public ChargerPartie()
        {
            InitializeComponent();
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _dossierGobblet = Path.Combine(appData, "Gobblet");
            _persistence = new PartiePersistence(_dossierGobblet);

            ChargerListeParties();
            BindingContext = this;

        }

        private async void OnRetourClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void OnSupprimerClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is PartieInfo info)
            {
                _persistence.SupprimerPartie(info.NomFichier);
                ChargerListeParties();
            }
        }
        private async void OnChargerClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is PartieInfo info)
            {
                var partie = _persistence.ChargerPartie(info.NomFichier);
                if (partie != null)
                {
                    // Passe les joueurs et la partie à GameView
                    await Navigation.PushAsync(new GameView(partie.Joueurs, partie));
                }
                else
                {
                    await DisplayAlert("Erreur", "Impossible de charger la partie.", "OK");
                }
            }
        }


        private void ChargerListeParties()
        {
            Parties.Clear();
            foreach (var fichier in _persistence.GetListParties())
            {
                var partie = _persistence.ChargerPartie(fichier);
                if (partie != null)
                {
                    Parties.Add(new PartieInfo
                    {
                        NomFichier = fichier,
                        NomSauvegarde = Path.GetFileNameWithoutExtension(fichier),
                        Joueurs = $"{partie.Joueurs[0].Pseudo} vs {partie.Joueurs[1].Pseudo}",
                        Date = File.GetCreationTime(Path.Combine(_dossierGobblet, fichier)).ToString("g")
                    });
                }
            }

        }
    }
}