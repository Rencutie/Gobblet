using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    public class VerificateurCouleur
    {
        public bool VerifierCouleur(Case debut, Joueur joueur)
        {
            if (debut.EstVide() || debut.PremierElement().Couleur != joueur.Couleur)
                throw new MauvaiseCouleurException();

            return true;
        }
    }
}
