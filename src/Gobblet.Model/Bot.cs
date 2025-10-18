using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Runtime.Serialization;

namespace Gobblet.Model
{
    [DataContract(Name ="bot")]
    public class Bot : Joueur
    {
        public Bot(int numero, bool couleur)  : base("bot"+numero, couleur) { }
       
        public Bot(string pseudo, bool couleur, int nbVictoire = 0) : base(pseudo, couleur, nbVictoire) { }
        public Bot() : base("bot", true, 0) { }
    }
}
