using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    public class VerificateurExistance
    {
        public bool VerifierCaseExisteBanc(int x)
        {
            return (x >= 0 && x <= 2);
        }

        public bool VerifierCaseExistePlateau(int x, int y)
        {
            return (x >= 0 && x <= 3) && (y >= 0 && y <= 3);
        }
    }
}
