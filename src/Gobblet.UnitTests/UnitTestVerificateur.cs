using Gobblet.Model;
using Xunit;

namespace Gobblet.UnitTests
{
    public class VerificateurCouleurTest
    {
        [Fact]
        public void VerifierCouleur_RetourneTrue_SiCouleurCorrespond()
        {
            // Arrange
            var joueur = new Humain("Alice", true);
            var gobelet = new Gobelet(2, true);
            var pile = new Case();
            pile.Empiler(gobelet);
            var verif = new VerificateurCouleur();

            // Act
            var result = verif.VerifierCouleur(pile, joueur);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void VerifierCouleur_ThrowMauvaiseCouleurException_SiCaseVide()
        {
            // Arrange
            var joueur = new Humain("Alice", true);
            var pile = new Case();
            var verif = new VerificateurCouleur();

            // Act & Assert
            Assert.Throws<MauvaiseCouleurException>(() => verif.VerifierCouleur(pile, joueur));
        }

        [Fact]
        public void VerifierCouleur_ThrowMauvaiseCouleurException_SiCouleurNeCorrespondPas()
        {
            // Arrange
            var joueur = new Humain("Alice", true);
            var gobelet = new Gobelet(2, false);
            var pile = new Case();
            pile.Empiler(gobelet);
            var verif = new VerificateurCouleur();

            // Act & Assert
            Assert.Throws<MauvaiseCouleurException>(() => verif.VerifierCouleur(pile, joueur));
        }
    }

    public class VerificateurNomTest
    {
        [Theory]
        [InlineData("Bob")]
        [InlineData("Alice123")]
        [InlineData("NomValide15Cara")]
        public void VerifierNomValide_RetourneTrue_SiNomValide(string nom)
        {
            var verif = new VerificateurNom();
            Assert.True(verif.VerifierNomValide(nom));
        }

        [Theory]
        [InlineData("Bo")]
        [InlineData("0123456789abcdef")] // 16 caractères
        public void VerifierNomValide_ThrowFormatException_SiLongueurInvalide(string nom)
        {
            var verif = new VerificateurNom();
            Assert.Throws<FormatException>(() => verif.VerifierNomValide(nom));
        }

        [Fact]
        public void VerifierNomValide_ThrowFormatException_SiNonAscii()
        {
            var verif = new VerificateurNom();
            Assert.Throws<FormatException>(() => verif.VerifierNomValide("Jérôme"));
        }
    }

    public class VerificateurExistanceTest
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void VerifierCaseExisteBanc_RetourneTrue_SiIndexValide(int x)
        {
            var verif = new VerificateurExistance();
            Assert.True(verif.VerifierCaseExisteBanc(x));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        [InlineData(10)]
        public void VerifierCaseExisteBanc_RetourneFalse_SiIndexInvalide(int x)
        {
            var verif = new VerificateurExistance();
            Assert.False(verif.VerifierCaseExisteBanc(x));
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(3, 3)]
        [InlineData(2, 1)]
        public void VerifierCaseExistePlateau_RetourneTrue_SiCoordonneesValides(int x, int y)
        {
            var verif = new VerificateurExistance();
            Assert.True(verif.VerifierCaseExistePlateau(x, y));
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(4, 2)]
        [InlineData(0, 4)]
        public void VerifierCaseExistePlateau_RetourneFalse_SiCoordonneesInvalides(int x, int y)
        {
            var verif = new VerificateurExistance();
            Assert.False(verif.VerifierCaseExistePlateau(x, y));
        }
    }

    public class VerificateurCoupTest
    {
        [Fact]
        public void Constructeur_InitialiseCorrectement()
        {
            // Arrange
            Joueur joueur = new Humain("Alice", true);

            // Act
            var verif = new VerificateurCoup(joueur);

            // Assert
            Assert.Equal(joueur, verif.Joueur);
        }


        [Fact]
        public void VerifierCoupValidePlateau_RetourneTrue_SiCaseFinVide()
        {
            var caseDeb = new Case();
            var caseFin = new Case();
            caseDeb.Empiler(new Gobelet(2, true));
            Joueur joueur = new Humain("Alice", true);
            var verif = new VerificateurCoup(joueur);

            Assert.True(verif.VerifierCoupValidePlateau(caseDeb, caseFin));
        }

        [Fact]
        public void VerifierCoupValidePlateau_RetourneTrue_SiGobeletPlusGrandSurCaseDeb()
        {
            var caseDeb = new Case();
            var caseFin = new Case();
            caseDeb.Empiler(new Gobelet(3, true));
            caseFin.Empiler(new Gobelet(2, true));
            Joueur joueur = new Humain("Alice", true);
            var verif = new VerificateurCoup(joueur);

            Assert.True(verif.VerifierCoupValidePlateau(caseDeb, caseFin));
        }

        [Fact]
        public void VerifierCoupValidePlateau_ThrowPileVideException_SiCaseDebVide()
        {
            var caseDeb = new Case();
            var caseFin = new Case();
            Joueur joueur = new Humain("Alice", true);
            var verif = new VerificateurCoup(joueur);

            Assert.Throws<PileVideException>(() => verif.VerifierCoupValidePlateau(caseDeb, caseFin));
        }

        [Fact]
        public void VerifierCoupValidePlateau_ThrowGobeletTropPetitException_SiGobeletPlusPetit()
        {
            var caseDeb = new Case();
            var caseFin = new Case();
            caseDeb.Empiler(new Gobelet(1, true));
            caseFin.Empiler(new Gobelet(3, false));
            Joueur joueur = new Humain("Alice", true);
            var verif = new VerificateurCoup(joueur);

            Assert.Throws<GobeletTropPetitException>(() => verif.VerifierCoupValidePlateau(caseDeb, caseFin));
        }

        [Fact]
        public void VerifierCoupValideBanc_RetourneTrue_SiCaseFinVide()
        {
            // Arrange
            var caseDeb = new Case();
            caseDeb.Empiler(new Gobelet(2, true));
            var plateau = new Plateau();
            Joueur joueur = new Humain("Alice", true);
            var banc = new Banc(joueur);
            var verif = new VerificateurCoup(joueur);
            int xFin = 1, yFin = 1;
            var caseFin = plateau.GetCase(xFin, yFin); // vide par défaut

            // Act
            bool resultat = verif.VerifierCoupValideBanc(plateau, banc, caseDeb, xFin, yFin);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void VerifierCoupValideBanc_ThrowPileVideException_SiCaseDebVide()
        {
            // Arrange
            var caseDeb = new Case(); // vide
            var plateau = new Plateau();
            Joueur joueur = new Humain("Alice", true);
            var banc = new Banc(joueur);
            var verif = new VerificateurCoup(joueur);

            // Act & Assert
            Assert.Throws<PileVideException>(() =>
                verif.VerifierCoupValideBanc(plateau, banc, caseDeb, 0, 0));
        }

        [Fact]
        public void VerifierCoupValideBanc_ThrowGobeletTropPetitException_SiTropPetitPourRecouvrir()
        {
            // Arrange
            var caseDeb = new Case();
            caseDeb.Empiler(new Gobelet(1, true));
            var plateau = new Plateau();
            Joueur joueur = new Humain("Alice", true);
            var banc = new Banc(joueur);
            // on met un gobelet plus grand sur la case Fin
            var caseFin = plateau.GetCase(0, 0);
            caseFin.Empiler(new Gobelet(3, false));
            var verif = new VerificateurCoup(joueur);

            // Act & Assert
            Assert.Throws<GobeletTropPetitException>(() =>
                verif.VerifierCoupValideBanc(plateau, banc, caseDeb, 0, 0));
        }

        [Fact]
        public void VerifierCoupValideBanc_RetourneFalse_SiVictoireImminenteNonRespectee()
        {
            // Arrange
            var caseDeb = new Case();
            caseDeb.Empiler(new Gobelet(3, true));
            var plateau = new Plateau();
            Joueur joueur = new Humain("Alice", true);
            var banc = new Banc(joueur);
            // on met un gobelet plus petit sur la case cible
            var caseFin = plateau.GetCase(0, 0);
            caseFin.Empiler(new Gobelet(2, false));
            var verif = new VerificateurCoup(joueur);


            // Act
            bool resultat = verif.VerifierCoupValideBanc(plateau, banc, caseDeb, 0, 0);

            // Assert
            Assert.False(resultat);
        }



    }


    public class VerificateurVictoireTest
    {
        [Fact]
        public void VerifierVictoireImminente_RetourneTrue_SiVictoirePossible()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            // Simulez un plateau où placer à (0,0) donne la victoire
            plateau.GetCase(1, 0).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(2, 0).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(3, 0).Empiler(new Gobelet(2, joueur.Couleur));
            var verif = new VerificateurVictoire();

            // Act
            bool resultat = verif.VerifierVictoireImminente(plateau, joueur, 2, 0);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void VerifierVictoireImminente_RetourneTrue_SiVictoireImminenteSurDiagonalePrincipale()
        {
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            plateau.GetCase(1, 1).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(2, 2).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(3, 3).Empiler(new Gobelet(2, joueur.Couleur));
            var verif = new VerificateurVictoire();
            bool resultat = verif.VerifierVictoireImminente(plateau, joueur, 0, 0);
            Assert.True(resultat);
        }

        [Fact]
        public void VerifierVictoireImminente_RetourneTrue_SiVictoireImminenteSurDiagonaleSecondaire()
        {
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            plateau.GetCase(0, 3).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(1, 2).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(2, 1).Empiler(new Gobelet(2, joueur.Couleur));
            var verif = new VerificateurVictoire();
            bool resultat = verif.VerifierVictoireImminente(plateau, joueur, 0, 3);
            Assert.True(resultat);
        }




        [Fact]
        public void VerifierVictoireImminente_RetourneFalse_SiAucuneVictoirePossible()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Bob", false);
            int x = 1, y = 1;
            // Simulez un plateau où placer à (1,1) ne donne pas la victoire
            var verif = new VerificateurVictoire();

            // Act
            bool resultat = verif.VerifierVictoireImminente(plateau, joueur, x, y);

            // Assert
            Assert.False(resultat);
        }

        [Fact]
        public void VerifierVictoire_RetourneTrue_SiJoueurAGagne()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            // Simulez un plateau où le joueur a gagné
            plateau.GetCase(0, 0).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(1, 0).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(2, 0).Empiler(new Gobelet(2, joueur.Couleur));
            plateau.GetCase(3, 0).Empiler(new Gobelet(2, joueur.Couleur));
            var verif = new VerificateurVictoire();

            // Act
            bool resultat = verif.VerifierVictoire(plateau, joueur);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void VerifierVictoire_RetourneFalse_SiJoueurNAPasGagne()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Bob", false);
            // Simulez un plateau où le joueur n'a pas gagné
            var verif = new VerificateurVictoire();

            // Act
            bool resultat = verif.VerifierVictoire(plateau, joueur);

            // Assert
            Assert.False(resultat);
        }


        [Fact]
        public void VerifierVictoire_RetourneTrue_SiVictoireDiagonalePrincipale()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            var verif = new VerificateurVictoire();

            // Act
            for (int i = 0; i < 4; i++)
                plateau.GetCase(i, i).Empiler(new Gobelet(2, joueur.Couleur));

            // Assert
            Assert.True(verif.VerifierVictoire(plateau, joueur));
        }

        [Fact]
        public void VerifierVictoire_RetourneTrue_SiVictoireDiagonaleInverse()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            var verif = new VerificateurVictoire();

            // Act
            for (int i = 0; i < 4; i++)
                plateau.GetCase(i, 3 - i).Empiler(new Gobelet(2, joueur.Couleur));

            // Assert
            Assert.True(verif.VerifierVictoire(plateau, joueur));
        }


        [Fact]
        public void VerifierVictoire_RetourneTrue_SiVictoireColonne()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            var verif = new VerificateurVictoire();


            // Act
            for (int i = 0; i < 4; i++)
                plateau.GetCase(2, i).Empiler(new Gobelet(2, joueur.Couleur));

            // Assert
            Assert.True(verif.VerifierVictoire(plateau, joueur));
        }

        [Fact]
        public void VerifierVictoire_RetourneTrue_SiVictoireLigne()
        {
            // Arrange
            var plateau = new Plateau();
            var joueur = new Humain("Alice", true);
            var verif = new VerificateurVictoire();

            // Act
            for (int i = 0; i < 4; i++)
                plateau.GetCase(i, 2).Empiler(new Gobelet(2, joueur.Couleur));

            // Assert
            Assert.True(verif.VerifierVictoire(plateau, joueur));
        }




    }
}