using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Gobblet.Model
{
    [DataContract(Name = "plateau")]
    public class Plateau
    {
        [DataMember(Name = "gobelets")]
        public List<List<Case>> Gobelets { get; set; }

        public Plateau()
        {
            Gobelets = new List<List<Case>>();

            for (int i = 0; i < 4; i++) // lignes
            {
                var ligne = new List<Case>();
                for (int j = 0; j < 4; j++) // colonnes
                {
                    ligne.Add(new Case());
                }
                Gobelets.Add(ligne);
            }
        }

        public Case GetCase(int x, int y)
        {
            return Gobelets[x][y];
        }

        public void Reset()
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4 ; j++)
                {
                    Gobelets[i][j].Clear();
                }
            }
        }

        public (Case,Case) JouerBot(Joueur joueur, Banc banc)
        {
            int depart;
            int xArr, yArr;
            int xDep, yDep;
            int estBanc;
            Case caseDeb, caseFin;
            VerificateurCoup vCoup = new VerificateurCoup(joueur);
            estBanc = RandomNumberGenerator.GetInt32(0, 2);

            if (estBanc == 0)
            {
                xDep = RandomNumberGenerator.GetInt32(1, 5);
                yDep = RandomNumberGenerator.GetInt32(1, 5);
                caseDeb = GetCase(xDep - 1, yDep - 1);
            }
            else
            {
                depart = RandomNumberGenerator.GetInt32(0, 3);
                caseDeb = banc.GetCase(depart);
            }

            xArr = RandomNumberGenerator.GetInt32(1, 5);
            yArr = RandomNumberGenerator.GetInt32(1, 5);
            caseFin = GetCase(xArr - 1, yArr - 1);

            try
            {
                if (estBanc == 1)
                {

                    if (!vCoup.VerifierCoupValideBanc(this, banc, caseDeb, xArr, yArr))
                    {
                        return JouerBot(joueur, banc);
                    }

                }
                else
                {
                    if (!vCoup.VerifierCoupValidePlateau(caseDeb, caseFin))
                    {
                        return JouerBot(joueur, banc);
                    }

                }

                Thread.Sleep(1000);
            }
            catch (Exception)
            {
                return JouerBot(joueur,banc);
            }
            
            return (caseDeb, caseFin);
        }

    }
}

