using Gobblet.Model;
using Xunit;

namespace Gobblet.UnitTests
{
    public class UnitTestPlateau
    {
        [Fact]
        public void Constructeur_InitialiseCorrectementLePlateau()
        {
            // Act
            Plateau plateau = new Plateau();

            // Assert
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Assert.NotNull(plateau.GetCase(i, j)); // Vérifie que chaque case est initialisée
                    Assert.True(plateau.GetCase(i, j).EstVide()); // Vérifie que chaque case est vide
                }
            }
        }

        [Fact]
        public void GetCase_RetourneLaBonneCase()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Case caseAttendue = plateau.GetCase(2, 3);

            // Act
            Case caseRecuperee = plateau.GetCase(2, 3);

            // Assert
            Assert.Equal(caseAttendue, caseRecuperee); // Vérifie que la case retournée est correcte
        }

        [Fact]
        public void GetCase_LanceExceptionSiCoordonneesSontInvalides()
        {
            // Arrange
            Plateau plateau = new Plateau();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => plateau.GetCase(-1, 0)); // Coordonnée x invalide
            Assert.Throws<ArgumentOutOfRangeException>(() => plateau.GetCase(0, -1)); // Coordonnée y invalide
            Assert.Throws<ArgumentOutOfRangeException>(() => plateau.GetCase(4, 0)); // Coordonnée x hors limite
            Assert.Throws<ArgumentOutOfRangeException>(() => plateau.GetCase(0, 4)); // Coordonnée y hors limite
        }


        [Fact]
         public void ModifierCase_ModifieLaBonneCase()
        {
            var plateau = new Plateau();
            var gobelet = new Gobelet(2, true);
            var uneCase = plateau.GetCase(1, 1);
            uneCase.Empiler(gobelet);
            Assert.Equal(gobelet, plateau.GetCase(1, 1).PremierElement());
        }

        [Fact]
        public void Reset_RéinitialiseLePlateau()
        {
            // Arrange
            Plateau plateau = new Plateau();

            plateau.GetCase(0, 0).Empiler(new Gobelet(1, true));
            plateau.GetCase(1, 1).Empiler(new Gobelet(3, false));
            plateau.GetCase(1, 1).Empiler(new Gobelet(4, true)); 
            plateau.GetCase(2, 2).Empiler(new Gobelet(4, true));
            plateau.GetCase(3, 3).Empiler(new Gobelet(2, false));
            
            // Act
            plateau.Reset();
            
            // Assert
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Assert.True(plateau.GetCase(i, j).EstVide()); // Vérifie que chaque case est vide après réinitialisation
                }
            }
        }
    }
}