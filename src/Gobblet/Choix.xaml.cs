using System.ComponentModel;
using CommunityToolkit.Maui.Views;
using Gobblet.Model;
using GobbletPersistance.PersistanceReelle;
using Microsoft.UI.Xaml.Controls;
namespace Gobblet;

public partial class Choix : ContentPage, INotifyPropertyChanged
{

    public Joueur? Joueur1 { get; set; }
	public Joueur? Joueur2 { get; set; }
    public List<Joueur>? Joueurs { get; set; }

    private string _msgErreur;

    public string MsgErreur
    {
        get
        {
            return _msgErreur;
        }
        set
        {
            _msgErreur = value;
            OnPropertyChanged(nameof(MsgErreur));
        }
    }

    public Choix()
	{
		InitializeComponent();
        BindingContext = this;
        _msgErreur = "";
    }



    private void OnReglesClicked(object sender, EventArgs e)
    {
        this.ShowPopup(new Regles());
    }


    private void OnParametresClicked(object sender, EventArgs e)
    {
        this.ShowPopup(new Parametres());
    }

    private async void OnRetourClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }

    private async void OnClickedJouerAsync(object sender, EventArgs e)
    {

        string pseudo1 = PseudoJoueur1Entry.Text?.Trim() ?? "";
        string pseudo2 = PseudoJoueur2Entry.Text?.Trim() ?? "";
        VerificateurNom verificateurNom = new VerificateurNom();

        try
        {
            if (verificateurNom.VerifierNomValide(pseudo1) && verificateurNom.VerifierNomValide(pseudo2))
            {
                if (BotJoueur1.IsToggled)
                {
                    if (pseudo1 == "")
                        Joueur1 = new Bot(1, true);
                    else
                        Joueur1 = new Bot(pseudo1, true);
                }
                else
                {
                    if (pseudo1 == "")
                        Joueur1 = new Humain(1, true);
                    else
                        Joueur1 = new Humain(pseudo1, true);
                }

                if (BotJoueur2.IsToggled)
                {
                    if (pseudo2 == "")
                        Joueur2 = new Bot(2, false);
                    else
                        Joueur2 = new Bot(pseudo2, false);
                }

                else
                {
                    if (pseudo2 == "")
                        Joueur2 = new Humain(2, false);
                    else
                        Joueur2 = new Humain(pseudo2, false);
                }
            }
        }
        catch (FormatException)
        {
            PseudoJoueur1Entry.Text = "";
            PseudoJoueur2Entry.Text = "";
            MsgErreur = "Erreur : un des pseudos entrés est invalide";
            return;
        }

        if (pseudo1 != "" && pseudo2 != "" && pseudo1 == pseudo2)
        {
            PseudoJoueur1Entry.Text = "";
            PseudoJoueur2Entry.Text = "";
            MsgErreur = "Erreur : les deux pseudos sont égaux";
            return;
        }

        Joueur1 = ChargerJoueur(Joueur1);
        Joueur2 = ChargerJoueur(Joueur2);
        Joueur2.Couleur = false;
        Joueur1.Couleur = true;

        Joueurs = new List<Joueur> { Joueur1, Joueur2 };

        await Navigation.PushAsync(new GameView(Joueurs));
    }
    private Joueur ChargerJoueur(Joueur joueur)
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string dossierGobblet = Path.Combine(appData, "Gobblet/Joueur");
        Directory.CreateDirectory(dossierGobblet);
        JoueurPersistence persistence = new JoueurPersistence(dossierGobblet);
        List<Joueur> joueurs = persistence.ChargerJoueurs() ?? new List<Joueur>();
        Joueur? res  = persistence.RechercheJoueur(joueurs, joueur.Pseudo);
        if (res is null)
            return joueur;
        return res;
    }
}