using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model;

namespace Gobblet.UnitTests
{
    public class UnitTestBot
    {
        [Fact]
        public void Constructeur_InitialiseCorrectementLesProprietes()
        {
            // Arrange
            string pseudo = "Roger";
            bool couleur = true;

            // Act
            Joueur bot = new Bot(pseudo, couleur);

            // Assert
            Assert.Equal(pseudo, bot.Pseudo);
            Assert.Equal(couleur, bot.Couleur);
        }

        [Fact]
        public void ConstructeurAssignePseudoParDefautSiChiffreDonne()
        {
            // Arrange
            bool couleur = true;

            // Act
            Joueur bot1 = new Bot(1, couleur);
            Joueur bot2 = new Bot(2, couleur);

            // Assert
            Assert.Equal("bot1", bot1.Pseudo);
            Assert.Equal("bot2", bot2.Pseudo);
        }

        [Fact]
        public void Bot_PeutChangerNbVictoire()
        {
            // Arrange
            Joueur bot = new Bot("Roger", false);

            // Act
            bot.NbVictoire++;
            bot.NbVictoire++;

            // Assert
            Assert.Equal(2, bot.NbVictoire);
        }

        [Fact]
        public void Bot_CouleurEstCorrecte()
        {
            // Arrange
            Joueur bot = new Bot("Charlie", true);

            // Act & Assert
            Assert.True(bot.Couleur);
        }

        [Fact]
        public void Bot_NbVictoireInitialiseAZero()
        {
            // Arrange
            Joueur bot = new Bot("Testeur", true);

            // Assert
            Assert.Equal(0, bot.NbVictoire);
        }
    }
}
