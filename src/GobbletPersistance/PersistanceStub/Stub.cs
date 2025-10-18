using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model;

namespace GobbletPersistance.PersistanceStub
{
    public class Stub
    {
        public List<Joueur> CreerJoueurs()
        {
            Joueur j1 = new Humain("Toto",true);
            Joueur j2 = new Humain("Tutu", false);
            List<Joueur> liste = [j1, j2];
            return liste;
        }

        public Plateau CreerPlateau()
        {
            Plateau plateau = new Plateau();

            plateau.GetCase(0, 1).Empiler(new Gobelet(4, false));
            plateau.GetCase(0, 2).Empiler(new Gobelet(2, true));
            plateau.GetCase(0, 3).Empiler(new Gobelet(1, false));

            plateau.GetCase(1, 0).Empiler(new Gobelet(4, true));
            plateau.GetCase(1, 1).Empiler(new Gobelet(2, false));
            plateau.GetCase(1, 2).Empiler(new Gobelet(2, false));
            plateau.GetCase(1, 3).Empiler(new Gobelet(3, true));

            plateau.GetCase(2, 0).Empiler(new Gobelet(3, false));
            plateau.GetCase(2, 1).Empiler(new Gobelet(4, true));
            plateau.GetCase(2, 2).Empiler(new Gobelet(1, true));
            plateau.GetCase(2, 3).Empiler(new Gobelet(3, false));

            plateau.GetCase(3, 0).Empiler(new Gobelet(2, true));
            plateau.GetCase(3, 1).Empiler(new Gobelet(1, false));
            plateau.GetCase(3, 2).Empiler(new Gobelet(4, false));
            plateau.GetCase(3, 3).Empiler(new Gobelet(1, false));

            return plateau;
        }

        public List<Banc> CreerBancs(List<Joueur> joueurs)
        {
            List<Banc> liste = new List<Banc>();
            foreach (Joueur joueur in joueurs)
            {
                liste.Add(new Banc(joueur));
            }
            return liste;
        }



    }
}
