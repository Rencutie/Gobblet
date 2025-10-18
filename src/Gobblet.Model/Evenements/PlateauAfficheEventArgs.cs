using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model.Evenements
{
    public class PlateauAfficheEventArgs
    {
        public Plateau Plateau { get; set; }

        public PlateauAfficheEventArgs(Plateau plateau)
        {
            Plateau = plateau;
        }
    }
}
