using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model;
using Microsoft.Maui.Controls;
using Plugin.Maui.Audio;

namespace Gobblet
{
    public class GestionnaireDeTourVues
    {
        public GameView Page { get; set; }

        public GestionnaireDeTourVues(GameView page)
        {
            Page=page;
        }

        public Joueur GetJoueurCourant() => Page.GestionnairePartie.Partie.JoueurCourant;

        public Banc GetBancCourant() => Page.GestionnairePartie.Partie.BancCourant;


        private void ChangerJoueur()
        {
            Joueur j = Page.GestionnairePartie.Partie.Joueurs[0];
            Page.GestionnairePartie.Partie.Joueurs[0] = Page.GestionnairePartie.Partie.Joueurs[1];
            Page.GestionnairePartie.Partie.Joueurs[1] = j;
            Page.GestionnairePartie.Partie.JoueurSuivant();
        }

        private (int, int) TrouverCoordonneesCase(Case c)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (Page.GestionnairePartie.Partie.Plateau.GetCase(i, j) == c)
                    {
                        return (i, j);
                    }
                }
            }
            return (-1, -1);
        }


        public bool VerifierCoup(Case caseDeb, Case caseFin, bool estDepuisBanc)
        {
            VerificateurCoup vCoup = new(Page.GestionnairePartie.Partie.Joueurs[1]);
            VerificateurCouleur vCoul = new VerificateurCouleur();

            if (caseDeb == null || caseFin == null)
                return false;

            try
            {
                if (!vCoul.VerifierCouleur(caseDeb, GetJoueurCourant()))
                {
                    return false;
                }
            }
            catch (MauvaiseCouleurException)
            {
                return false;
            }


            try
            {
                if (estDepuisBanc)
                {
                    int x, y;
                    (x, y) = TrouverCoordonneesCase(caseFin);

                    if (!vCoup.VerifierCoupValideBanc(Page.GestionnairePartie.Partie.Plateau, GetBancCourant(), caseDeb, x, y))
                    {
                        caseDeb.EstSelectionee = false;
                        caseFin.EstSelectionee = false;
                        //MsgErreur = "Erreur, votre adversaire n'est pas sur le point de gagner";
                        //TODO FAIRE UN MESSAGE D ERREUR VIA UNE EXCEPTION
                        return false;
                    }

                }
                else
                {
                    if (!vCoup.VerifierCoupValidePlateau(caseDeb, caseFin))
                    {
                        caseDeb.EstSelectionee = false;
                        caseFin.EstSelectionee = false;
                        return false;
                    }

                }

                return true;
            }
            catch (GobeletTropPetitException)
            { 
                throw;
            }
        }

        public Task FaireJouer()
        {
            if (GetJoueurCourant() is Bot)
            {
                return FaireJouerBot();
            }
            else
            {
                return Task.CompletedTask;
            }
        }

        public async Task FaireJouerBot()
        {

            int estBanc;
            int xDep, yDep;
            int xArr, yArr;
            int depart;
            Case caseDep, caseFin;
            Deplaceur deplaceur = new Deplaceur();
            VerificateurVictoire vVictoire = new VerificateurVictoire();
            estBanc = RandomNumberGenerator.GetInt32(0, 2);
            bool estDepuisBanc;

            

            if (estBanc == 0)
            {
                estDepuisBanc = false;
                xDep = RandomNumberGenerator.GetInt32(1, 5);
                yDep = RandomNumberGenerator.GetInt32(1, 5);
                caseDep = Page.GestionnairePartie.Partie.Plateau.GetCase(yDep - 1,xDep - 1);
            }
            else
            {
                estDepuisBanc = true;
                depart = RandomNumberGenerator.GetInt32(0, 3);
                caseDep = GetBancCourant().GetCase(depart);
            }

            xArr = RandomNumberGenerator.GetInt32(1, 5);
            yArr = RandomNumberGenerator.GetInt32(1, 5);        
            caseFin = Page.GestionnairePartie.Partie.Plateau.GetCase(yArr-1, xArr-1);

            try
            {
                if (VerifierCoup(caseDep, caseFin, estDepuisBanc))
                {
                    await Task.Delay(1000); // Pause pour simuler le temps de réflexion du bot²

                    if (caseFin.EstVide())
                    {

                        var audioPlayer = AudioManager.Current.CreatePlayer(
                        await FileSystem.OpenAppPackageFileAsync("move-self.mp3")
                    );
                        audioPlayer.Volume = EffetSonoreManager.Volume;
                        audioPlayer.Play();
                    }
                    else
                    {
                        var audioPlayer = AudioManager.Current.CreatePlayer(
                        await FileSystem.OpenAppPackageFileAsync("capture.mp3")
                    );
                        audioPlayer.Volume = EffetSonoreManager.Volume;
                        audioPlayer.Play();
                    }

                    deplaceur.Deplacer(caseDep, caseFin);
                    caseDep.EstSelectionee = false;
                    caseFin.EstSelectionee = false;


                    if (vVictoire.VerifierVictoire(Page.GestionnairePartie.Partie.Plateau, GetJoueurCourant()))
                    {
                        Page.GestionnairePartie.Partie.Finir();
                        throw new PartieGagneeException($"{GetJoueurCourant().Pseudo}");
                    }
                    else if (vVictoire.VerifierVictoire(Page.GestionnairePartie.Partie.Plateau, Page.GestionnairePartie.Partie.Joueurs[1]))
                    {
                        Page.GestionnairePartie.Partie.Finir();
                        throw new PartieGagneeException($"{Page.GestionnairePartie.Partie.Joueurs[1].Pseudo}");
                    }

                    ChangerJoueur();

                    Page.PlateauApplati = MettreAJourPlateauApplati();
                    (Page.Banc1Applati, Page.Banc2Applati) = MettreAJourBancsAffiches();

                    FaireJouer();
                }

                else
                {
                    FaireJouerBot();
                }
            }
            catch(PartieGagneeException ex)
            {
                throw;
            }
            catch (Exception)
            {
                FaireJouerBot();
            }
            //return null;
        }





        public async Task FaireJouerHumain(Case caseDeb, Case caseFin, bool estDepuisBanc)
        {
            Deplaceur deplaceur = new Deplaceur();
            VerificateurVictoire vVictoire = new VerificateurVictoire();
            try
            {
                bool estCoupValide = VerifierCoup(caseDeb, caseFin, estDepuisBanc);
                if (!estCoupValide)
                {
                    throw new CoupInvalideException("Erreur : Votre adversaire n'est pas sur le point de gagner");
                }
            }
            catch (GobeletTropPetitException)
            {
                caseDeb.EstSelectionee = false;
                caseFin.EstSelectionee = false;
                throw; //relance l'exception gobelet trop petit
            }

            try
            {
                if (caseDeb.EstSelectionee == true && caseFin.EstSelectionee == true)
                {

                    if (caseFin.EstVide())
                    {

                        var audioPlayer = AudioManager.Current.CreatePlayer(
                        await FileSystem.OpenAppPackageFileAsync("move-self.mp3")
                    );
                        audioPlayer.Volume = EffetSonoreManager.Volume;
                        audioPlayer.Play();
                    }
                    else
                    {
                        var audioPlayer = AudioManager.Current.CreatePlayer(
                        await FileSystem.OpenAppPackageFileAsync("capture.mp3")
                    );
                        audioPlayer.Volume = EffetSonoreManager.Volume;
                        audioPlayer.Play();
                    }

                    deplaceur.Deplacer(caseDeb, caseFin);
                    caseDeb.EstSelectionee = false;
                    caseFin.EstSelectionee = false;
                    //estDepuisBanc = false;

                    if (vVictoire.VerifierVictoire(Page.GestionnairePartie.Partie.Plateau, GetJoueurCourant()))
                    {
                        Page.GestionnairePartie.Partie.Finir();
                        throw new PartieGagneeException($"{GetJoueurCourant().Pseudo}");
                    }
                    else if (vVictoire.VerifierVictoire(Page.GestionnairePartie.Partie.Plateau, Page.GestionnairePartie.Partie.Joueurs[1]))
                    {
                        Page.GestionnairePartie.Partie.Finir();
                        throw new PartieGagneeException($"{Page.GestionnairePartie.Partie.Joueurs[1].Pseudo}");
                    }



                    ChangerJoueur();

                    Page.PlateauApplati = MettreAJourPlateauApplati();
                    (Page.Banc1Applati, Page.Banc2Applati) = MettreAJourBancsAffiches();


                    FaireJouer();
                }
            }
            catch (PartieGagneeException)
            {
                throw;
            }

            
        }


        public List<Case> MettreAJourPlateauApplati()
        {
            List<Case> liste = new List<Case>();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    liste.Add(Page.GestionnairePartie.Partie.Plateau.GetCase(i, j));
                }
            }
            return liste;
        }

        public (List<Case>, List<Case>) MettreAJourBancsAffiches()
        {
            List<Case> liste1 = new List<Case>();
            List<Case> liste2 = new List<Case>();

            foreach (Case c in Page.GestionnairePartie.Partie.Bancs[0].Gobelets)
                liste1.Add(c);

            foreach (Case c in Page.GestionnairePartie.Partie.Bancs[1].Gobelets)
                liste2.Add(c);


            return (liste1, liste2);
        }



    }
}
