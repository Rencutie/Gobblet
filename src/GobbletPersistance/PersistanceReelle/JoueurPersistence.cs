using System.Runtime.Serialization;
using System.Xml;
using Gobblet.Model;

namespace GobbletPersistance.PersistanceReelle
{
    public class JoueurPersistence
    {
        private readonly string _cheminDossier;
        private readonly string _nomFichier = "joueurs.xml";

        public JoueurPersistence(string cheminDossier)
        {
            _cheminDossier = cheminDossier;
        }

        private string CheminFichier => Path.Combine(_cheminDossier, _nomFichier);

        public void SauvegarderJoueurs(List<Joueur> joueurs)
        {
            var serializer = new DataContractSerializer(typeof(List<Joueur>));
            Directory.CreateDirectory(_cheminDossier);

            using (Stream s = File.Create(CheminFichier))
            {
                serializer.WriteObject(s, joueurs);
            }
        }

        public List<Joueur>? ChargerJoueurs()
        {
            try
            {
                var serializer = new DataContractSerializer(typeof(List<Joueur>));
                using (Stream s = File.OpenRead(CheminFichier))
                {
                    return serializer.ReadObject(s) as List<Joueur>;
                }
            }
            catch { return null; }
        }

        public List<Joueur> GetTop5Joueurs()
        {
            var joueurs = ChargerJoueurs() ?? new List<Joueur>();
            return joueurs
                .OrderByDescending(j => j.NbVictoire)
                .ThenBy(j => j.Pseudo)
                .Take(5)
                .ToList();
        }

        public Joueur? RechercheJoueur(List<Joueur> listeJoueurs, string pseudo)
        {
            return listeJoueurs.FirstOrDefault(j => j.Pseudo == pseudo);
        }
    }
}
