using System.Runtime.Serialization;

namespace Gobblet.Model
{
    [DataContract(Name = "banc")]
    public class Banc
    
    {
        [DataMember(Name = "gobelets")]
        public List<Case> Gobelets { get; set; }

        [DataMember(Name = "joueur")]
        public Joueur Joueur { get; set; }

        public Banc(Joueur joueur)
        {
            Gobelets = new List<Case>();

            for (int i = 0; i < 3; i++)
            {
                Case uneCase = new Case();
                for (int j = 1; j < 5; j++)
                    uneCase.Empiler(new Gobelet(j, joueur.Couleur));
                Gobelets.Add(uneCase);
            }

            this.Joueur = joueur;
            
        }
        public Banc()
        {
            //pour la désérialisation
            Gobelets = new List<Case>();
            Joueur = new Humain("JoueurVide", true);
        }

        public Case GetCase(int x)
        {
            return Gobelets[x];
        }

        public void Reset()
        {
            for (int i=0; i<3; i++)
            {
                Gobelets[i].Clear();
            }


            for (int i = 0; i < 3; i++)
            {
                for (int j = 1; j < 5; j++)
                    Gobelets[i].Empiler(new Gobelet(j, Joueur.Couleur));
            }
        }

    }
}
