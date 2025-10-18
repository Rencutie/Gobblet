using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    public class Deplaceur
    {
        public void Deplacer(Case CaseDeb, Case CaseFin)
        {
            Gobelet gob = CaseDeb.Depiler();
            CaseFin.Empiler(gob);
        }
    }
}
