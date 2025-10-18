using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    [DataContract(Name ="gobblet")]
    public class Gobelet
    {
        [DataMember(Name = "taille")]
        public int Taille { get; set; }

        [DataMember(Name ="couleur")]
        public bool Couleur { get; set; }

        public Gobelet(int taille, bool couleur)
        {
            if (taille > 0 && taille < 5)
            {
                this.Taille = taille;
                this.Couleur = couleur;
            }
            else
            {
                 throw new ArgumentOutOfRangeException();
            }

        }


    }
}
