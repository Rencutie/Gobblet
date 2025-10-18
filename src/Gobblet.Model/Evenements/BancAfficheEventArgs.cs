using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model.Evenements
{
    public class BancAfficheEventArgs : EventArgs
    {
        public Joueur Joueur {  get; set; }
        public Banc Banc { get; set; }

        public BancAfficheEventArgs(Joueur joueur, Banc banc)
        {
            Joueur = joueur;
            Banc = banc;
        }
    }
}
