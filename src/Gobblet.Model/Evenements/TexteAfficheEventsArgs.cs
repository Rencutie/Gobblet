using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model.Evenements
{
    
    public class TexteAfficheEventArgs : EventArgs
    {
        public TexteAfficheEventArgs(string texte, ConsoleColor couleur = ConsoleColor.White)
        {
            Texte = texte;
            Couleur = couleur;
        }
        public string Texte { get; set; }
        public ConsoleColor Couleur { get; set; }
    }

}
