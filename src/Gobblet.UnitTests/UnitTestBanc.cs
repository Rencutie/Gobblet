using System.Globalization;
using Gobblet.Model;

namespace Gobblet.UnitTests
{
    public class UnitTestBanc
    {
        [Fact]
        public void Constructeur_InitialiseCorrectement()
        {
            // Arrange
            Joueur joueur = new Humain("Bob", false);
            
            // Act
            Banc banc = new Banc(joueur);
            
            // Assert
            Assert.Equal(3, banc.Gobelets.Count); // Vérifie que le banc contient 3 cases
            for (int i = 0; i < 3; i++)
            {
                Assert.Equal(4, banc.GetCase(i).NbGobelet()); // Vérifie que chaque case contient 4 gobelets
            }
        }


        [Fact]
        public void GetCase_RetourneLaBonneCase()
        {
            // Arrange
            Joueur joueur = new Humain("Bob", false);
            Banc banc = new Banc(joueur);

            // Act
            Case case0 = banc.GetCase(0);
            Case case1 = banc.GetCase(1);
            Case case2 = banc.GetCase(2);

            // Assert
            Assert.NotNull(case0);
            Assert.NotNull(case1);
            Assert.NotNull(case2);
            Assert.Throws<ArgumentOutOfRangeException>(() => banc.GetCase(3)); // Vérifie qu'une exception est levée pour un index invalide
        }

        [Fact]
        public void Reset_ResetBienLeBanc()
        {
            //Arrange
            Joueur joueur = new Humain("Bob", false);
            Banc banc = new Banc(joueur);


            // Act
            banc.GetCase(0).Empiler(new Gobelet(1, false));
            banc.GetCase(0).Empiler(new Gobelet(2, false));
            banc.GetCase(0).Empiler(new Gobelet(3, false));

            banc.GetCase(0).Empiler(new Gobelet(1, false));
            banc.GetCase(0).Empiler(new Gobelet(2, false));

            banc.GetCase(0).Empiler(new Gobelet(1, false));
            banc.GetCase(0).Empiler(new Gobelet(2, false));
            banc.GetCase(0).Empiler(new Gobelet(3, false));
            banc.GetCase(0).Empiler(new Gobelet(4, true));

            banc.Reset();

            // Assert

            Assert.Equal(4, banc.GetCase(0).NbGobelet());
            Assert.Equal(4, banc.GetCase(1).NbGobelet());
            Assert.Equal(4, banc.GetCase(2).NbGobelet());
        }
    }
}