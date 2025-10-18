using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
    [DataContract(Name ="case")]
    public class Case : INotifyPropertyChanged
    {
        private Stack<Gobelet> _gobelets = new Stack<Gobelet>();
        [DataMember(Name = "gobelets")]
        public Stack<Gobelet> Gobelets
        {
            get => _gobelets;
            set
            {
                if (_gobelets != value)
                {
                    _gobelets = value;
                    OnPropertyChanged(nameof(Gobelets));
                }
            }
        }


        [DataMember(Name ="estSelectionee")]
        private bool _estSelectionee;
        public bool EstSelectionee
        {
            get => _estSelectionee;
            set
            {
                if(_estSelectionee != value)
                {
                    _estSelectionee = value;
                    OnPropertyChanged(nameof(EstSelectionee));
                }
            }
        }

        [DataMember(Name ="couleur")]
        private bool? _couleur;
        public bool? Couleur
        {
            get
            {
                if (EstVide())
                {
                    return null;
                }
                _couleur = PremierElement().Couleur;
                return _couleur;
            }
            set
            {
                if ( !EstVide() && value.HasValue)
                {
                    PremierElement().Couleur = value.Value;
                    _couleur = value;
                }
                else
                {
                    _couleur = null;
                }
            }

        }
        public Case() 
        {
            Gobelets = new Stack<Gobelet>();
            EstSelectionee = false;

        }


        public Gobelet Depiler() => _gobelets.Pop();
        public void Empiler(Gobelet gobelet) { _gobelets.Push(gobelet); }

        public bool EstVide() => _gobelets.Count == 0;
        
        public Gobelet PremierElement() => _gobelets.Peek();
        public int NbGobelet() => _gobelets.Count;

        public void Clear() => _gobelets.Clear();


        public override string? ToString()
        {
            if (EstVide())
            {
                return "";
            }
            
            return PremierElement().Taille.ToString();
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        [OnDeserialized] // pour quand on charge si la case est vide
        private void OnDeserialized(StreamingContext context)
        {
            Gobelets ??= new Stack<Gobelet>();
        }
    }

}

