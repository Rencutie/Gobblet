using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model;
using Xunit;

namespace Gobblet.UnitTests
{
    public class UnitTestPartie
    {
        [Fact]
        public void Constructeur_InitialiseCorrectementLeJeu()
        {
            // Arrange
            var joueur1 = new Humain("Alice", true);
            var joueur2 = new Humain("Bob", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);

            // Assert
            Assert.NotNull(partie.Plateau);
            Assert.Contains(joueur1, partie.Joueurs);
            Assert.Contains(joueur2, partie.Joueurs);
        }

        [Fact]
        public void Finir_MetEstFinieATrue()
        {
            // Arrange
            var joueur1 = new Humain("Joueur 1", true);
            var joueur2 = new Humain("Joueur 2", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);

            // Act
            partie.Finir();

            // Assert
            Assert.True(partie.EstFinie);
        }

        [Fact]
        public void Recommencer_RemetEstFinieAFauxEtResetLesPlateauxEtBancs()
        {
            // Arrange
            var joueur1 = new Humain("Joueur 1", true);
            var joueur2 = new Humain("Joueur 2", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);
            partie.Finir();

            // Act
            partie.Recommencer();

            // Assert
            Assert.False(partie.EstFinie);
            for (int i = 0; i < 3; i++)
            {
                Assert.Equal(4, partie.Bancs[0].Gobelets[0].NbGobelet());
                Assert.Equal(4, partie.Bancs[1].Gobelets[0].NbGobelet());
            }
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Assert.True(partie.Plateau.GetCase(i, j).EstVide());
                }
            }
        }
        [Fact]
        public void PartieComplete_SimuleVictoireEtatPlateauEtJoueurs()
        {
            // Arrange
            var joueur1 = new Humain("Alice", true);
            var joueur2 = new Humain("Bob", false);
            var banc1 = new Banc(joueur1);
            var banc2 = new Banc(joueur2);
            var plateau = new Plateau();
            var partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);
            var gestionnaire = new GestionnaireDePartie(partie);

            // Joueur1 place ses gobelets sur la première ligne pour gagner
            for (int x = 0; x < 4; x++)
            {
                // On prend le plus grand gobelet de la case du banc (haut de pile)
                var gobelet = banc1.GetCase(x % 3).Depiler();
                plateau.GetCase(x, 0).Empiler(gobelet);
            }

            // Vérifie que les cases sont occupées par les bons gobelets
            for (int x = 0; x < 4; x++)
            {
                var g = plateau.GetCase(x, 0).PremierElement();
                Assert.True(g.Couleur == joueur1.Couleur);
            }

            // Vérifie que le banc du joueur1 a bien perdu 4 gobelets
            int totalRestant = banc1.Gobelets.Sum(c => c.NbGobelet());
            Assert.Equal(8, totalRestant);

            // Vérifie que le banc du joueur2 est toujours plein (3x4=12)
            int totalBob = banc2.Gobelets.Sum(c => c.NbGobelet());
            Assert.Equal(12, totalBob);

            // Vérifie la victoire de joueur1
            var verifVictoire = new VerificateurVictoire();
            Assert.True(verifVictoire.VerifierVictoire(plateau, joueur1));
            Assert.False(verifVictoire.VerifierVictoire(plateau, joueur2));

            // Incrémente le nombre de victoires
            joueur1.NbVictoire++;
            Assert.Equal(1, joueur1.NbVictoire);
            Assert.Equal(0, joueur2.NbVictoire);
        }


    }
}