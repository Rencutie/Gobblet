using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model.Evenements;

namespace Gobblet.Model
{
    public class GestionnaireDeTour
    {
        public List<Joueur> Joueurs { get; private init; }
        
        public List<Banc> Bancs { get; private init; }
        public Plateau Plateau { get; private init; }



        public GestionnaireDeTour(Joueur joueur1, Joueur joueur2,Banc banc1, Banc banc2, Plateau plateau)
        {
            List<Joueur> joueurs = [joueur1, joueur2];
            List<Banc> bancs = [banc1, banc2];
            this.Joueurs = joueurs;
            this.Bancs = bancs;
            this.Plateau = plateau;
        }

        public Joueur GetJoueurCourant()
        {
            return Joueurs.First();
        }

        public Banc GetBancCourant()
        {
            return Bancs.First();
        }

        public void LancerTour(object? sender, EventArgs e)
        {
            JouerTour();
        }

        public void ChangerJoueur()
        {
            Joueur joueur = GetJoueurCourant();
            Joueurs.Remove(joueur);
            Joueurs.Add(joueur);

            Banc banc = GetBancCourant();
            Bancs.Remove(banc);
            Bancs.Add(banc);
        }

        public void JouerTour()
        {
            int arrivee, depart;
            int nbActions = 0;
            Afficheur afficheur = new Afficheur();
            Deplaceur deplaceur = new Deplaceur();
            Saisisseur saisisseur = new Saisisseur();
            VerificateurVictoire vVictoire = new VerificateurVictoire();    

            Banc bancCourant;
            Case caseDep, caseFin;
            int xDep, yDep, xArr, yArr;


            while (nbActions < 2)
            {
                afficheur.AfficherPlateau(Plateau);
                afficheur.AfficherBanc(Bancs[0], Joueurs[0]);
                afficheur.AfficherBanc(Bancs[1], Joueurs[1]);
                afficheur.Afficher($"{GetJoueurCourant().Pseudo}, c'est votre tour");

                if (GetJoueurCourant() is Bot)
                {
                    Thread.Sleep(1000); // attend 1 secondes si le joueur courant est un bot
                }
                bancCourant = GetBancCourant();
                (depart, arrivee) = saisisseur.SaisirAction(GetJoueurCourant(),Plateau,bancCourant);

                   
                xArr = (arrivee / 10) - 1;
                yArr = (arrivee % 10) - 1;
                caseFin = Plateau.GetCase(yArr, xArr);

                if (depart >= 0 && depart <= 2)
                {
                    caseDep = bancCourant.GetCase(depart);
                }

                else
                {
                    xDep = (depart / 10) - 1;
                    yDep = (depart % 10) - 1;
                    caseDep = Plateau.GetCase(yDep, xDep);
                }

                deplaceur.Deplacer(caseDep, caseFin);

                if (vVictoire.VerifierVictoire(Plateau, GetJoueurCourant()))
                {
                    throw new PartieGagneeException();
                }

                ChangerJoueur();
                nbActions++;
            }
        }
    }
}
