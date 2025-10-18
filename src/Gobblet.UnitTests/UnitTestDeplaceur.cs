using System.Globalization;
using Gobblet.Model;

namespace Gobblet.UnitTests
{
    public class UnitTestDeplaceur
    {
        [Fact]
        public void Constructeur_RendPasNull()
        {
            // Arrange & Act
            Deplaceur deplaceur = new Deplaceur();
            
            // Assert
            Assert.NotNull(deplaceur);
        }

        [Fact]
        public void Deplacer_DeplaceUnGobeletDuneCaseALautre()
        {
            // Arrange
            Case caseDeb = new Case();
            Case caseFin = new Case();
            Gobelet gobelet = new Gobelet(3, true);
            caseDeb.Empiler(gobelet);
            Deplaceur deplaceur = new Deplaceur();

            // Act
            deplaceur.Deplacer(caseDeb, caseFin);

            // Assert
            Assert.True(caseDeb.EstVide()); // Vérifie que la case de départ est vide
            Assert.False(caseFin.EstVide()); // Vérifie que la case d'arrivée n'est pas vide
            Assert.Equal(gobelet, caseFin.PremierElement()); // Vérifie que le gobelet déplacé est le bon
        }

        [Fact]
        public void Deplacer_LanceExceptionSiCaseDebEstVide()
        {
            // Arrange
            Case caseDeb = new Case();
            Case caseFin = new Case();
            Deplaceur deplaceur = new Deplaceur();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => deplaceur.Deplacer(caseDeb, caseFin));
        }

        [Fact]
        public void Deplacer_MaintientLEtatDeLaCaseFinSiCaseDebEstVide()
        {
            // Arrange
            Case caseDeb = new Case();
            Case caseFin = new Case();
            Gobelet gobeletExistant = new Gobelet(2, false);
            caseFin.Empiler(gobeletExistant);
            Deplaceur deplaceur = new Deplaceur();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => deplaceur.Deplacer(caseDeb, caseFin));
            Assert.Equal(gobeletExistant, caseFin.PremierElement()); // Vérifie que la case d'arrivée reste inchangée
        }
    }
}