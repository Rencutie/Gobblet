using Gobblet.Model;
using Xunit;

namespace Gobblet.UnitTests
{
    public class UnitTestGobelet
    {
        [Fact]
        public void Constructeur_InitialiseCorrectementLesProprietes()
        {
            // Arrange
            int taille = 3;
            bool couleur = true;

            // Act
            Gobelet gobelet = new Gobelet(taille, couleur);

            // Assert
            Assert.Equal(taille, gobelet.Taille);
            Assert.Equal(couleur, gobelet.Couleur);
        }

        [Fact]
        public void Constructeur_LanceExceptionSiTailleEstInvalide()
        {
            // Arrange
            int tailleInvalide1 = 0;
            int tailleInvalide2 = 5;
            bool couleur = false;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Gobelet(tailleInvalide1, couleur));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Gobelet(tailleInvalide2, couleur));
        }

        [Fact]
        public void Gobelet_CouleurEstCorrecte()
        {
            // Arrange
            Gobelet gobelet = new Gobelet(2, true);

            // Act & Assert
            Assert.True(gobelet.Couleur);
        }

        [Fact]
        public void Gobelet_TailleEstCorrecte()
        {
            // Arrange
            Gobelet gobelet = new Gobelet(4, false);

            // Act & Assert
            Assert.Equal(4, gobelet.Taille);
        }


        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void Constructeur_AccepteToutesTaillesValides(int taille)
        {
            var gobelet = new Gobelet(taille, true);
            Assert.Equal(taille, gobelet.Taille);
        }
    }
}
