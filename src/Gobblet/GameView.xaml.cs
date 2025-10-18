using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Cryptography;
using CommunityToolkit.Maui.Views;
using Gobblet.Model;
using GobbletPersistance.PersistanceReelle;
using GobbletPersistance.PersistanceStub;
using Plugin.Maui.Audio;
namespace Gobblet;

public partial class GameView : ContentPage, INotifyPropertyChanged
{
    public List<Joueur> Joueurs { get; set; }
    public List<Banc> Bancs { get; set; }

    public Plateau Plateau;

    public Partie Partie { get; set; }

    public GestionnaireDePartie GestionnairePartie { get; set; }

    private Case? _caseDeb;

    private Case? _caseFin;

    private bool _estDepuisBanc;

    private string _msgErreur = "";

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


    private List<Case> _plateauApplati;

    public List<Case> PlateauApplati
    {
        get
        {
            return _plateauApplati;
        }
        set
        {
            _plateauApplati = value;
            OnPropertyChanged(nameof(PlateauApplati));
        }
    }

    private List<Case> _banc1Applati;

    public List<Case> Banc1Applati
    {
        get
        {
            return _banc1Applati;
        }
        set
        {
            _banc1Applati = value;
            OnPropertyChanged(nameof(Banc1Applati));
        }
    }


    private List<Case> _banc2Applati;

    public List<Case> Banc2Applati
    {
        get
        {
            return _banc2Applati;
        }
        set
        {
            _banc2Applati = value;
            OnPropertyChanged(nameof(Banc2Applati));
        }
    }







    public GameView(List<Joueur> joueurs, Partie? partie = null)
    {
        InitializeComponent();
        Joueurs = joueurs;

        if (partie == null)
        {
            Bancs = [new Banc(Joueurs[0]), new Banc(Joueurs[1])];
            Plateau = new Plateau();
            Partie = new Partie(Joueurs[0], Joueurs[1], Bancs[0], Bancs[1], Plateau);
        }

        else
        {
            Bancs = partie.Bancs;
            Plateau = partie.Plateau;
            Partie = partie;
        }

        _caseDeb = null;
        _caseFin = null;

        GestionnairePartie = new GestionnaireDePartie(Partie);
        GestionnaireDeTourVues gestionnaireDeTourVues = new GestionnaireDeTourVues(this);

        PlateauApplati = gestionnaireDeTourVues.MettreAJourPlateauApplati();
        (Banc1Applati, Banc2Applati) = gestionnaireDeTourVues.MettreAJourBancsAffiches();


        base.BindingContext = this;

        try
        {
            gestionnaireDeTourVues.FaireJouer();
        }
        catch (PartieGagneeException ex)
        {
            Navigation.PushAsync(new WinPage(ex.Message, GestionnairePartie.Partie, Banc1Applati, Banc2Applati, PlateauApplati));
        }
    }

    




    public void OnSettingsClicked(object sender, EventArgs e)
    {
        this.ShowPopup(new Parametres());
    }

    private async void OnQuitClicked(object sender, EventArgs e)
    {
        var popup = new QuitterPartie();
        var result = await this.ShowPopupAsync(popup);
        if (result is string and "Quitter")
        { 
            await Navigation.PushAsync(new MainPage());
        }
        else if (result is string and "Sauvegarder")
        {
            Joueur j1 = GestionnairePartie.Partie.Joueurs[0];
            Joueur j2 = GestionnairePartie.Partie.Joueurs[1];

            // avoir la date
            string timeString = DateTime.Now.ToString("yyyy-MM-dd");
            timeString += DateTime.Now.ToString("-HH-mm-ss");

            // faire le dossier
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dossierGobblet = Path.Combine(appData, "Gobblet");

            // créer si existe pas
            Directory.CreateDirectory(dossierGobblet);

            // sauvgearder
            PartiePersistence sauveur = new PartiePersistence(dossierGobblet);
            sauveur.SauvegarderPartie(Partie, $"{timeString}_{j1.Pseudo}_vs_{j2.Pseudo}.xml");

            await Navigation.PushAsync(new MainPage());
        }
    }
    private void OnBanc1Tapped(object sender, TappedEventArgs e)
    {

        var tappedCase = (sender as BindableObject)?.BindingContext as Case;
        if (tappedCase == null)
            return;


        if (GestionnairePartie.Partie.Joueurs[0].Couleur != Bancs[0].Joueur.Couleur)
            return; // interdit

        // désélection si deja séléctionée
        if (tappedCase.EstSelectionee)
        {
            tappedCase.EstSelectionee = false;
            _caseDeb = null;
            _estDepuisBanc = false;
            return;
        }

        // Désélectionner toutes les autres cases du banc 
        foreach (Case c in Bancs[0].Gobelets)
            c.EstSelectionee = false;

        // Sélectionner la case tapée
        tappedCase.EstSelectionee = true;
        _caseDeb = tappedCase;
        MsgErreur = "";
        _estDepuisBanc = true;
    }

    private void OnBanc2Tapped(object sender, TappedEventArgs e)
    {
        // Récupérer la case cliqué
        var tappedCase = (sender as BindableObject)?.BindingContext as Case;
        if (tappedCase == null)
            return;

        if (GestionnairePartie.Partie.Joueurs[0].Couleur != Bancs[1].Joueur.Couleur)
            return; // interdit

        //TODO regler bug plateau 

        // désélection si deja séléctionée
        if (tappedCase.EstSelectionee)
        {
            tappedCase.EstSelectionee = false;
            _caseDeb = null;
            _estDepuisBanc = false;
            return;
        }

        // Désélectionner toutes les autres cases du banc 
        foreach (Case c in Bancs[1].Gobelets)
            c.EstSelectionee = false;

        // Sélectionner la case tapée
        tappedCase.EstSelectionee = true;
        _caseDeb = tappedCase;
        MsgErreur = "";
        _estDepuisBanc = true;
    }


    private async void OnPlateauTapped(object sender, TappedEventArgs e)
    {
        var tappedCase = (sender as BindableObject)?.BindingContext as Case;
        if (tappedCase == null)
            return;

        // faire les verifications
       
        if (tappedCase.EstVide() && _caseDeb == null)
            return;

        if (!tappedCase.EstVide() && tappedCase.Couleur != GestionnairePartie.Partie.Joueurs[0].Couleur && _caseDeb == null)
            return;


        // désélection si deja séléctionée
        if (tappedCase.EstSelectionee)
        {
            tappedCase.EstSelectionee = false;
            if (tappedCase == _caseDeb)
                _caseDeb = null;

            else if (tappedCase == _caseFin)
                _caseFin = null;

            return;
        }

        // Désélectionner toutes les autres cases du plateau 
        foreach (List<Case> listC in Plateau.Gobelets)
            foreach (Case c in listC)
                if (_caseDeb == null || c != _caseDeb)
                    c.EstSelectionee = false;

        // Sélectionner la case tapée
        tappedCase.EstSelectionee = true;
        if (_caseDeb == null)
        {
            _caseDeb = tappedCase;
            MsgErreur = "";
        }
        else
            _caseFin = tappedCase;

        if (_caseDeb != null && _caseFin != null)
        {
            try
            {
                GestionnaireDeTourVues gestionnaireDeTourVues = new GestionnaireDeTourVues(this);
                await gestionnaireDeTourVues.FaireJouerHumain(_caseDeb, _caseFin, _estDepuisBanc);
                _caseDeb = null;
                _caseFin = null;
                _estDepuisBanc = false;
            }
            catch (PartieGagneeException ex)
            {
                await Navigation.PushAsync(new WinPage(ex.Message,GestionnairePartie.Partie,Banc1Applati,Banc2Applati,PlateauApplati));
            }
            catch (Exception ex)
            {
                _caseDeb = null;
                _caseFin = null;
                _estDepuisBanc = false;
                MsgErreur = ex.Message;
            }
        }
    }
}
