using Gobblet.Model;
using GobbletPersistance.PersistanceReelle;
using Windows.Services.Maps.Guidance;
namespace Gobblet;

public partial class WinPage : ContentPage
{
    private readonly string _dossierGobblet;
    
    private readonly Partie _partie;

    private String Pseudo { get; set; }

    public string MsgVictoire { get; set; }
    
    public string Couleur { get; set; }

    public List<Case> Banc1Applati { get; set; }

    public List<Case> Banc2Applati { get; set; }

    public List<Case> PlateauApplati { get; set; }


    public WinPage(string pseudo, Partie partie, List<Case> banc1Applati, List<Case> banc2Applati, List<Case> plateauApplati)
    {
        InitializeComponent();
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _dossierGobblet = Path.Combine(appData, "Gobblet/Joueur");
        Directory.CreateDirectory(_dossierGobblet);
        _partie = partie;
        Pseudo = pseudo;
        Banc1Applati = banc1Applati;
        Banc2Applati = banc2Applati;
        PlateauApplati = plateauApplati;
        MsgVictoire = $"{Pseudo} a gagné !";
        foreach (Joueur j in partie.Joueurs)
        {
            if (j.Pseudo == pseudo)
            {
                j.NbVictoire++;
                SauvgarderJoueur(j);
                if (j.Couleur == true)
                {
                    Couleur = "#5F4128";
                }
                else
                {
                    Couleur = "#CF914C";
                }
            }
        }

        BindingContext = this;
    }
    private async void OnClickedQuit(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }
    private async void OnClickedPlayAgain(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GameView(_partie.Joueurs));
    }
    private void SauvgarderJoueur(Joueur joueur)
    {
        JoueurPersistence persistence = new JoueurPersistence(_dossierGobblet);
        List<Joueur> joueurs = persistence.ChargerJoueurs() ?? new List<Joueur>();
        Joueur? existant = persistence.RechercheJoueur(joueurs, joueur.Pseudo);
        if (existant is null)
            joueurs.Add(joueur);
        else
            existant.NbVictoire++;
        persistence.SauvegarderJoueurs(joueurs);
        
    }

}