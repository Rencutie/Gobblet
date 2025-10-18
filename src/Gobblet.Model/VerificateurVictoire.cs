using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    public class VerificateurVictoire
    {
        public bool VerifierVictoireImminente(Plateau plateau, Joueur joueur, int x, int y)
        {

            int nbGobeletCol = VerifierColoneImminente(plateau,joueur,y);
            if (nbGobeletCol == 3)
                return true;


            int nbGobeletLigne = VerifierLigneImminente(plateau, joueur, x);
            if (nbGobeletLigne == 3)
                return true;

            // Vérifie la diagonale principale si (x == y)
            if (x == y)
            {
                int nbGobeletDiag1 = VerifierDiagonalePrincipaleImminente(plateau, joueur);
                if (nbGobeletDiag1 == 3)
                    return true;
            }

            // Vérifie la diagonale secondaire si (x + y == 3)
            if (x + y == 3)
            {
                int nbGobeletDiag2 = VerifierDiagonaleSecondaireImminente(plateau, joueur);
                if (nbGobeletDiag2 == 3)
                    return true;
            }

            return false;
        }

        public int VerifierColoneImminente(Plateau plateau, Joueur joueur, int y)
        {
            // Vérifie la colone y
            int nbGobeletCol = 0;
            for (int col = 0; col < 4; col++)
            {
                var c = plateau.GetCase(col, y);
                if (!c.EstVide() && c.PremierElement().Couleur == joueur.Couleur)
                    nbGobeletCol++;
            }
            return nbGobeletCol;
        }

        public int VerifierLigneImminente(Plateau plateau, Joueur joueur, int x)
        {
            // Vérifie la ligne x
            int nbGobeletLigne = 0;
            for (int row = 0; row < 4; row++)
            {
                var c = plateau.GetCase(x, row);
                if (!c.EstVide() && c.PremierElement().Couleur == joueur.Couleur)
                    nbGobeletLigne++;

            }
            return nbGobeletLigne;
        }

        public int VerifierDiagonalePrincipaleImminente(Plateau plateau, Joueur joueur)
        {
            int nbGobeletDiag1 = 0;
            for (int i = 0; i < 4; i++)
            {
                var c = plateau.GetCase(i, i);
                if (!c.EstVide() && c.PremierElement().Couleur == joueur.Couleur)
                    nbGobeletDiag1++;

            }
            return nbGobeletDiag1;
        }

        public int VerifierDiagonaleSecondaireImminente(Plateau plateau, Joueur joueur)
        {
            int nbGobeletDiag2 = 0;
            for (int i = 0; i < 4; i++)
            {
                var c = plateau.GetCase(3 - i, i);
                if (!c.EstVide() && c.PremierElement().Couleur == joueur.Couleur)
                    nbGobeletDiag2++;
            }
            return nbGobeletDiag2;
        }


        public bool VerifierVictoire(Plateau plateau, Joueur joueur)
        {
            int i;
            for (i = 0; i < 4; i++)
            {
                if (VerifierLigne(plateau, joueur, i)) return true;
                if (VerifierColone(plateau, joueur, i)) return true;
            }
            if (VerifierDiagonales(plateau, joueur)) return true;
            return false;
        }

        public bool VerifierLigne(Plateau plateau, Joueur joueur, int numero)
        {
            for (int i=0; i<4; i++)
            {
                if (plateau.GetCase(i, numero).EstVide()) return false;
                if (plateau.GetCase(i, numero).PremierElement().Couleur != joueur.Couleur)
                {
                    return false;
                }
            }
            return true;
        }

        public bool VerifierColone(Plateau plateau, Joueur joueur, int numero)
        {
            for (int i = 0; i < 4; i++)
            {
                if (plateau.GetCase(numero, i).EstVide()) return false;
                if (plateau.GetCase(numero, i).PremierElement().Couleur != joueur.Couleur)
                {
                    return false;
                }
            }
            return true;
        }

        public bool VerifierDiagonales(Plateau plateau, Joueur joueur)
        {
            bool trouve = true;
            for (int i = 0; i < 4; i++)
            {

                //Premiere diagonale (1,1 jusqu'a 4,4)
                if (plateau.GetCase(i, i).EstVide())
                {
                    trouve = false;
                    break;
                }
                if (plateau.GetCase(i, i).PremierElement().Couleur != joueur.Couleur)
                {
                   trouve = false;
                   break;
                }
            }
            if (trouve) return true;
            trouve = true;
            for (int i = 0; i < 4; i++)
            {
                //Deuxieme diagonale (1,4 jusqu'a 4,1)
                if (plateau.GetCase(i, 3 - i).EstVide()) {
                    trouve = false;
                    break;
                }
                if (plateau.GetCase(i, 3 - i).PremierElement().Couleur != joueur.Couleur)
                {
                    trouve = false;
                    break;
                }
            }
            return trouve;
        }



    }
}
