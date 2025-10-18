using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model;

namespace Gobblet.UnitTests
{
    public class UnitTestGestionnaireDePartie
    {
        [Fact]
        public void Constructeur_InitialiseCorrectementLesProprietes()
        {
            // Arrange
            var joueur1 = new Humain("Joueur 1", true);
            var joueur2 = new Humain("Joueur 2", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);
            var gestionnaire = new GestionnaireDePartie(partie);
            

            // Act & Assert
            Assert.Equal(partie, gestionnaire.Partie);
        }


        [Fact]
        public void DemanderRejouer_ChoixOui_RecommenceLaPartie()
        {
            // Arrange
            var joueur1 = new Humain("Joueur 1", true);
            var joueur2 = new Humain("Joueur 2", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie= new Partie(joueur1, joueur2, banc1, banc2, plateau);
            var gestionnaire = new GestionnaireDePartie(partie);
            var choix = "non";
            Console.SetIn(new StringReader(choix)); //fais en sorte que cela rentrer automatiquement "oui" quand le gestionnaire lui demande si il veux rejouer

            // Act
            gestionnaire.DemanderRejouer();

            // Assert
            Assert.False(partie.EstFinie);
        }

        [Fact]
        public void DemanderRejouer_ChoixNon_NeRecommencePasLaPartie()
        {
            // Arrange
            var joueur1 = new Humain("Joueur 1", true);
            var joueur2 = new Humain("Joueur 2", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);
            var gestionnaire = new GestionnaireDePartie(partie);
            var choix = "non";
            Console.SetIn(new StringReader(choix)); //fais en sorte que cela rentrer automatiquement "non" quand le gestionnaire lui demande si il veux rejouer
            partie.EstFinie = true; // Simule que la partie est déjà finie

            // Act
            gestionnaire.DemanderRejouer();

            // Assert
            Assert.True(partie.EstFinie);
        }

        [Fact]
        public void Victoire_AfficheTexteVictoire()
        {
            // Arrange
            var joueur = new Humain("Joueur 1", true);
            var banc = new Banc(joueur);
            var plateau = new Plateau();
            var partie = new Partie(joueur, joueur, banc, banc, plateau);
            var gestionnaire = new GestionnaireDePartie(partie);
            string messageAffiche = string.Empty;
            gestionnaire.AfficheurTexte += (sender, e) => messageAffiche = e.Texte;
            // Act
            gestionnaire.Victoire(joueur);
            // Assert
            Assert.Equal("Joueur 1 a gagné", messageAffiche);
        }


        [Fact]
        public void JouerPartie_DeclencheLanceurDeTourChaqueTour()
        {
            var joueur = new Humain("Joueur", true);
            var banc = new Banc(joueur);
            var plateau = new Plateau();
            var partie = new Partie(joueur, joueur, banc, banc, plateau);
            var gestionnaire = new GestionnaireDePartie(partie);

            int tourLances = 0;
            gestionnaire.LanceurDeTour += (s, e) => {
                tourLances++; //si lanceur de tour est appelé, alors on ajoute 1 au compteur
                partie.Finir(); //puis on finie la partie pour que le compteur reste à 1
            };

            // Act
            gestionnaire.JouerPartie();

            // Assert
            Assert.Equal(1, tourLances);
        }



    }
}
