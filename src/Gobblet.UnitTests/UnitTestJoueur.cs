using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model;

namespace Gobblet.UnitTests
{
    public class JoueurTest
    {
        [Fact]
        public void Constructeur_InitialiseCorrectementLesProprietes()
        {
            // Arrange
            string pseudo = "Alice";
            bool couleur = true;

            // Act
            Joueur joueur = new Humain(pseudo, couleur);

            // Assert
            Assert.Equal(pseudo, joueur.Pseudo);
            Assert.Equal(couleur, joueur.Couleur);
        }
        [Fact]
        public void ConstructeurAssignePseudoParDefautSiChiffreDonne()
        {
            // Arrange
            bool couleur = true;

            // Act
            Joueur joueur1 = new Humain(1, couleur);
            Joueur joueur2 = new Humain(2, couleur);

            // Assert
            Assert.Equal("Joueur1", joueur1.Pseudo);
            Assert.Equal("Joueur2", joueur2.Pseudo);
        }
        [Fact]
        public void Joueur_PeutChangerNbVictoire()
        {
            // Arrange
            Joueur joueur = new Humain("Bob", false);

            // Act
            joueur.NbVictoire++;
            joueur.NbVictoire++;

            // Assert
            Assert.Equal(2, joueur.NbVictoire);
        }

        [Fact]
        public void Joueur_CouleurEstCorrecte()
        {
            // Arrange
            Joueur joueur = new Humain("Charlie", true);

            // Act & Assert
            Assert.True(joueur.Couleur);
        }

        [Fact]
        public void Joueur_NbVictoireInitialiseAZero()
        {
            // Arrange
            Joueur joueur = new Humain("Testeur", true);

            // Assert
            Assert.Equal(0, joueur.NbVictoire);
        }

    }
}
