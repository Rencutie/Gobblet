using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    public class VerificateurCoup 
    {
        public Joueur Joueur { get; set; }

        public VerificateurCoup(Joueur joueur)
        {
            Joueur = joueur;
        }

        public bool VerifierCoupValideBanc(Plateau plateau, Banc banc, Case caseDeb, int xFin, int yFin)
        {
            if (caseDeb.EstVide()) 
                throw new PileVideException("Erreur : La case est vide, veuillez recommencer");
            VerificateurVictoire vVictoire = new VerificateurVictoire();
            if (!plateau.GetCase(xFin, yFin).EstVide())
            {
                if (plateau.GetCase(xFin, yFin).PremierElement().Taille >= caseDeb.PremierElement().Taille)
                {
                    throw new GobeletTropPetitException("Erreur : Le gobelet est trop petit");
                }
                if (!vVictoire.VerifierVictoireImminente(plateau, Joueur, xFin, yFin))
                {
                    return false;
                }
            }
            return true;
        }

        public bool VerifierCoupValidePlateau(Case caseDeb, Case caseFin)
        {
            if (caseDeb.EstVide()) throw new PileVideException("Erreur : La case est vide, veuillez recommencer.");
            if (caseFin.EstVide()) return true;
            if (caseFin.PremierElement().Taille < caseDeb.PremierElement().Taille) return true;
            else
            {
                throw new GobeletTropPetitException("Erreur : Le gobelet est trop petit");
            }
        }
    }
}
