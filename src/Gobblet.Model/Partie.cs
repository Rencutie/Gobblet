using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    [DataContract(Name = "partie")]
    public class Partie : INotifyPropertyChanged
    {
        [DataMember(Name = "joueurs")]
        public List<Joueur> Joueurs { get; set; }


        [DataMember(Name = "bancs")]
        public List<Banc> Bancs { get; set; }


        [DataMember(Name = "plateau")]
        public Plateau Plateau { get; set; }

        [DataMember(Name = "estFinie")]
        public bool EstFinie { get; set; }
        
        private Joueur _joueurCourant;
        [DataMember(Name = "joueurCourant")]
        public Joueur JoueurCourant {
            get => _joueurCourant;
            set
            {
                if (_joueurCourant != value)
                {
                    _joueurCourant = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(JoueurCourant)));

                }
            } 
        }

        [DataMember(Name = "bancCourant")]
        public Banc BancCourant { get; set; }

        public Partie(Joueur joueur1, Joueur joueur2, Banc banc1, Banc banc2, Plateau plateau)
        {
            List<Joueur> joueurs = [joueur1, joueur2];
            this.Joueurs = joueurs;

            List<Banc> bancs = [banc1, banc2];
            this.Bancs = bancs;

            this.EstFinie = false;
            Plateau = plateau;
            _joueurCourant = joueur1;
            BancCourant = banc1;
        }
        public Partie()
        {
            // par défaut pour la deserialisation
            Joueurs = new List<Joueur>();
            Bancs = new List<Banc>();
            Plateau = new Plateau();
            EstFinie = false;
            _joueurCourant = Joueurs[0];
            BancCourant = Bancs[0];
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void JoueurSuivant()
        {
            if (JoueurCourant == Joueurs[0])
                JoueurCourant = Joueurs[1];
            else
                JoueurCourant = Joueurs[0];

            if (BancCourant == Bancs[0])
                BancCourant = Bancs[1];
            else
                BancCourant = Bancs[0];
        }

        public void Finir()
        {
            EstFinie = true;
        }

        public void Recommencer()
        {
            EstFinie = false;
            Plateau.Reset();
            Bancs[0].Reset();
            Bancs[1].Reset();
        }
    }
}
