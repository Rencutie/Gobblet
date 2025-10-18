using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model.Evenements
{
    public class PartieGagneeEventArgs : EventArgs
    {
        public Joueur Joueur { get; set; }
        public Plateau Plateau { get; set; }

        public PartieGagneeEventArgs(Joueur joueur, Plateau plateau)
        {
            Joueur = joueur;
            Plateau = plateau;
        }
    }
}
