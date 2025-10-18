using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Gobblet.Model
{
    [DataContract(Name = "joueur")]
    [KnownType(typeof(Humain))]
    [KnownType(typeof(Bot))]
    public abstract class Joueur
    {
        [DataMember(Name = "pseudo")]
        public string Pseudo { get; set; }

        [DataMember(Name ="Couleur")]
        public bool Couleur { get; set; }

        [DataMember(Name = "victoires")]
        public int NbVictoire { get; set; }

        protected Joueur(int numero, bool couleur)
        {
            this.Pseudo = "Joueur" + numero.ToString();
            this.Couleur = couleur;
        }

        protected Joueur(string pseudo, bool couleur, int nbVictoire = 0)
        {
            this.Pseudo = pseudo;
            this.Couleur = couleur;
            this.NbVictoire = nbVictoire;
        }
        public Joueur()
        {
            // par défaut pour la désérialisation
            this.Pseudo = "JoueurVide";
            this.Couleur = true;
            this.NbVictoire = 0;
        }
    }
}
