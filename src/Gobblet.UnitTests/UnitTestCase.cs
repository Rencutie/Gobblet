using Gobblet.Model;
using Xunit;

namespace Gobblet.UnitTests
{
    public class UnitTestCase
    {

        [Fact] 
        public void Constructeur_RendPasNull()
        {
            // Arrange & Act
            Case uneCase = new Case();

            // Assert
            Assert.NotNull(uneCase);
        }


        [Fact]
        public void Empiler_AjouteUnGobeletALaCase()
        {
            // Arrange
            Case uneCase = new Case();
            Gobelet gobelet = new Gobelet(3, true);

            // Act
            uneCase.Empiler(gobelet);

            // Assert
            Assert.False(uneCase.EstVide());
            Assert.Equal(gobelet, uneCase.PremierElement());
            Assert.Equal(1, uneCase.NbGobelet());
        }

        [Fact]
        public void Depiler_RetireLeDernierGobeletDeLaCase()
        {
            // Arrange
            Case uneCase = new Case();
            Gobelet gobelet = new Gobelet(2, false);
            uneCase.Empiler(gobelet);

            // Act
            Gobelet gobeletDepile = uneCase.Depiler();

            // Assert
            Assert.True(uneCase.EstVide());
            Assert.Equal(gobelet, gobeletDepile);
        }

        [Fact]
        public void Depiler_LanceExceptionSiCaseEstVide()
        {
            // Arrange
            Case uneCase = new Case();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => uneCase.Depiler());
        }

        [Fact]
        public void NbGobelet_RetourneLeNombreDeGobeletsDansLaCase()
        {
            // Arrange
            Case uneCase = new Case();
            uneCase.Empiler(new Gobelet(1, true));
            uneCase.Empiler(new Gobelet(2, false));

            // Act
            int nbGobelets = uneCase.NbGobelet();

            // Assert
            Assert.Equal(2, nbGobelets);
        }

        [Fact]
        public void PremierElement_LanceExceptionSiCaseVide()
        {
            var uneCase = new Case();
            Assert.Throws<InvalidOperationException>(() => uneCase.PremierElement());
        }

        [Fact]
        public void EmpilerPlusieursGobelets_DepilerLesRetireDansLeBonOrdre()
        {
            var uneCase = new Case();
            var g1 = new Gobelet(1, true);
            var g2 = new Gobelet(2, false);
            uneCase.Empiler(g1);
            uneCase.Empiler(g2);
            Assert.Equal(g2, uneCase.Depiler());
            Assert.Equal(g1, uneCase.Depiler());
            Assert.True(uneCase.EstVide());
        }

        [Fact]
        public void NbGobelet_RetourneZero_SiCaseVide()
        {
            var uneCase = new Case();
            Assert.Equal(0, uneCase.NbGobelet());
        }

        [Fact]
        public void Clear_VideLaCase()
        {
            // Arrange
            Case uneCase = new Case();
            uneCase.Empiler(new Gobelet(1, true));
            uneCase.Empiler(new Gobelet(2, false));

            // Act
            uneCase.Clear();

            // Assert
            Assert.True(uneCase.EstVide());
            Assert.Equal(0, uneCase.NbGobelet());
        }
    }
}