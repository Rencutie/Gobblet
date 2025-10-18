using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Gobblet.Model
{
    [DataContract(Name ="humain")]
    public class Humain : Joueur
    {
        public Humain(int numero, bool couleur) : base(numero, couleur)
        {
        }

        public Humain(string pseudo, bool couleur, int nbVictoire = 0) : base(pseudo, couleur, nbVictoire)
        {
        }
        public Humain() : base("humain", true, 0) { }

    }
}
