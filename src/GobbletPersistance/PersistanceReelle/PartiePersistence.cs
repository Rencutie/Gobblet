using System.Runtime.Serialization;
using System.Xml;
using Gobblet.Model;

namespace GobbletPersistance.PersistanceReelle
{
    public class PartiePersistence
    {
        private readonly string _cheminDossier;
        public PartiePersistence(string cheminDossier)
        {
            _cheminDossier = cheminDossier;
        }
        public void SauvegarderPartie(Partie partie, string cheminFichier)
        {
            cheminFichier = Path.Combine(_cheminDossier, cheminFichier);
            var serializer = new DataContractSerializer(typeof(Partie));
            Directory.CreateDirectory(_cheminDossier);

            using (Stream s = File.Create(cheminFichier))
            {
                serializer.WriteObject(s, partie);
            }
        }

        public Partie? ChargerPartie(string cheminFichier)
        {
            cheminFichier = Path.Combine(_cheminDossier, cheminFichier);
            try
            {
                var serializer = new DataContractSerializer(typeof(Partie));
                using (Stream s = File.OpenRead(cheminFichier))
                {
                    return serializer.ReadObject(s) as Partie;
                }
            }
            catch { return null; }
        }

        public void SupprimerPartie(string cheminFichier)
        {
            cheminFichier = Path.Combine(_cheminDossier, cheminFichier);
            if (File.Exists(cheminFichier))
            {
                File.Delete(cheminFichier);
            }
        }

        public List<string> GetListParties()
        {
            var list = new List<string>();
            if (Directory.Exists(_cheminDossier))
            {
                var files = Directory.GetFiles(_cheminDossier, "*.xml");
                foreach (var file in files)
                {
                    list.Add(Path.GetFileName(file));
                }
            }
            return list;

        }
    }
}
