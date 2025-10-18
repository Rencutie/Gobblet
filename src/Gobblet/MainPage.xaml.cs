using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Maui.Views;
using Gobblet.Model;
using GobbletPersistance;
using GobbletPersistance.PersistanceReelle;
using GobbletPersistance.PersistanceStub;
namespace Gobblet
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Joueur>? _joueurs;
        public ObservableCollection<Joueur>? TopJoueurs 
        {
            get => _joueurs;
            set
            {
                _joueurs = value;
                OnPropertyChanged(nameof(TopJoueurs));
            }
        }
        private readonly string _dossierGobblet;

        public MainPage()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _dossierGobblet = Path.Combine(appData, "Gobblet/Joueur");

            InitializeComponent();
            _joueurs = ChargerTopJoueurs(); 
            BindingContext = this;
        }


        private ObservableCollection<Joueur>? ChargerTopJoueurs()
        {

            JoueurPersistence chargeurJoueur = new JoueurPersistence(_dossierGobblet);
            List<Joueur> listTopJoueurs = chargeurJoueur.GetTop5Joueurs();

            return new ObservableCollection<Joueur>(listTopJoueurs);

        }

        private void OnClickedQuit(object sender, EventArgs e)
        {
            return;
        }
        private void OnClickedRegles(object sender, EventArgs e)
        {
            this.ShowPopup(new Regles());
        }


        private void OnParametresClicked(object sender, EventArgs e)
        {
            this.ShowPopup(new Parametres());
        }



        private async void OnClickedJouerAsync(object sender, EventArgs e) 
        {
            await Navigation.PushAsync(new Choix());
        }


        private async void OnClickedChargerPartieAsync(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChargerPartie());
        }


    }
}
