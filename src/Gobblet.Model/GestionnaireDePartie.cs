using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model.Evenements;

namespace Gobblet.Model
{
    public class GestionnaireDePartie
    {

        public event EventHandler<TexteAfficheEventArgs>? AfficheurTexte;
        public event EventHandler<PartieGagneeEventArgs>? DeclancheurVictoire;
        public event EventHandler? LanceurDeTour;


        public Partie Partie { get; set; }


        public GestionnaireDePartie(Partie partie)
        {
            Partie = partie;
        }

        public void Victoire(Joueur joueur)
        {
            AfficheurTexte?.Invoke(this, new TexteAfficheEventArgs(joueur.Pseudo + " a gagné", ConsoleColor.Green));
        }

        public void DemanderRejouer()
        {
            AfficheurTexte?.Invoke(this, new TexteAfficheEventArgs("Souhaitez-vous rejouer une partie (oui/non) ? ", ConsoleColor.White));
            string? choix = Console.ReadLine()?.Trim();
            while (choix != "oui" && choix != "non")
            {
                AfficheurTexte?.Invoke(this, new TexteAfficheEventArgs("Veuillez rentrer un des choix demandés", ConsoleColor.Red));
                AfficheurTexte?.Invoke(this, new TexteAfficheEventArgs("Souhaitez-vous rejouer une partie (oui/non) ? ", ConsoleColor.White));
                choix = Console.ReadLine()?.Trim();
            }
            if (choix == "oui")
            {
                Partie.Recommencer();
            }
        }


        public void JouerPartie()
        {
            VerificateurVictoire vVictoire = new VerificateurVictoire();

            //boucle de jeu
            try
            {
                while (!Partie.EstFinie)
                {
                    LanceurDeTour?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (PartieGagneeException)
            {
                foreach (Joueur joueur in Partie.Joueurs)
                {
                    if (vVictoire.VerifierVictoire(Partie.Plateau, joueur))
                    {
                        DeclancheurVictoire?.Invoke(this, new PartieGagneeEventArgs(joueur, Partie.Plateau));
                        Partie.Finir();
                        DemanderRejouer();
                    }
                }
            }
        }

    }
}
