using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    public class VerificateurNom
    {
        public bool VerifierNomValide(string nom)
        {
            if (nom!="" && (nom.Length < 3 || nom.Length > 15)) throw new FormatException("Le nom doit être entre 3 et 15 characters inclus");
            foreach (char c in nom)
            {
                if (c > 127) throw new FormatException("Seuls les caracteres ASCII sont acceptés");
            }
            return true;
        }
    }
}
