using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gobblet.Model.Evenements;


namespace Gobblet.Model
{
    public class Afficheur
    {
        public event EventHandler<TexteAfficheEventArgs>? AffichageTexte;



        public void Afficher(string msg,ConsoleColor color=ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        public void AfficherTexte(object? sender, TexteAfficheEventArgs arg)
        {
            Console.ForegroundColor = arg.Couleur;
            Console.WriteLine($"{arg.Texte}");
            Console.ResetColor();
        }

        private void AfficherPlateauCommun(Plateau plateau)
        {
            int lignes = 5;
            int colonnes = 5;

            Console.WriteLine("\nÉtat actuel du plateau :\n");

            // En-tête des colonnes (avec deux chiffres pour l’alignement)
            Console.Write("   ");
            for (int col = 1; col < colonnes; col++)
            {
                Console.Write($"  {col:D2}  ");
            }
            Console.WriteLine();

            // Ligne du haut
            Console.Write("   ┌");
            for (int col = 1; col < colonnes; col++)
            {
                Console.Write("─────");
                Console.Write(col == colonnes - 1 ? "┐" : "┬");
            }
            Console.WriteLine();

            for (int i = 1; i < lignes; i++)
            {
                // Ligne avec contenu + numéro de ligne
                Console.Write($"{i:D2} │");

                for (int j = 1; j < colonnes; j++)
                {
                    string contenu = "     "; // case vide

                    if (plateau.GetCase(i - 1, j - 1).NbGobelet() > 0)
                    {
                        var gobelet = plateau.GetCase(i - 1, j - 1).PremierElement();

                        string symbole = gobelet.Couleur switch
                        {
                            true => " \u001b[38;2;255;255;255m▄ ",
                            false => " \u001b[38;2;50;50;50m▄ ",

                        };

                        Console.ForegroundColor = gobelet.Couleur switch
                        {
                            true => ConsoleColor.White,
                            false => ConsoleColor.DarkGray,

                        };

                        contenu = $"{gobelet.Taille}{symbole} ".PadRight(5);
                    }

                    Console.Write(contenu);
                    Console.ResetColor();
                    Console.Write("│");
                }

                Console.WriteLine();

                // Bordures entre les lignes (sauf à la fin)
                if (i < lignes - 1)
                {
                    Console.Write("   ├");
                    for (int col = 1; col < colonnes; col++)
                    {
                        Console.Write("─────");
                        Console.Write(col == colonnes - 1 ? "┤" : "┼");
                    }
                    Console.WriteLine();
                }
                else
                {
                    Console.Write("   └");
                    for (int col = 1; col < colonnes; col++)
                    {
                        Console.Write("─────");
                        Console.Write(col == colonnes - 1 ? "┘" : "┴");
                    }
                    Console.WriteLine();
                }
            }

            Console.WriteLine();
        }

        public void AfficherPlateau(Plateau plateau) => AfficherPlateauCommun(plateau);

        public void AffichePlateau(object sender, PlateauAfficheEventArgs arg) => AfficherPlateauCommun(arg.Plateau);

        private void AfficherBancCommun(Banc banc, Joueur joueur)
        {
            Console.WriteLine($"\n{joueur.Pseudo} ({joueur.NbVictoire} victoires ) :\n");

            int colonnes = 3;

            // Numerotation en haut
            Console.Write("   ");
            for (int col = 0; col < colonnes; col++)
            {
                Console.Write($" {col:D2}  ");
            }
            Console.WriteLine();

            // Ligne du haut
            Console.Write("  ┌");
            for (int col = 0; col < colonnes; col++)
            {
                Console.Write("─────");
                Console.Write(col == colonnes - 1 ? "┐" : "┬");
            }
            Console.WriteLine();

            // Les gobelets 
            Console.Write("  │");
            for (int i = 0; i < colonnes; i++)
            {
                string contenu = "     ";

                if (banc.Gobelets[i].NbGobelet() > 0)
                {
                    var gobelet = banc.Gobelets[i].PremierElement();

                    string symbole = gobelet.Couleur switch
                    {
                        true => "\u001b[38;2;255;255;255m▄",
                        false => "\u001b[38;2;50;50;50m▄",
                    };

                    Console.ForegroundColor = gobelet.Couleur switch
                    {
                        true => ConsoleColor.White,
                        false => ConsoleColor.DarkGray,
                    };

                    contenu = $"{gobelet.Taille}{symbole}   ".PadRight(4);
                }

                Console.Write(contenu);
                Console.ResetColor();
                Console.Write("│");
            }
            Console.WriteLine();

            // Ligne du bas
            Console.Write("  └");
            for (int col = 0; col < colonnes; col++)
            {
                Console.Write("─────");
                Console.Write(col == colonnes - 1 ? "┘" : "┴");
            }
            Console.WriteLine();
        }

        public void AfficherBanc(Banc banc, Joueur joueur) => AfficherBancCommun(banc, joueur);

        public void AfficheBanc(object sender, BancAfficheEventArgs arg) => AfficherBancCommun(arg.Banc, arg.Joueur);

        public void AfficherVictoire(object? sender, PartieGagneeEventArgs e)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{e.Joueur.Pseudo} a gagné ! ");
            e.Joueur.NbVictoire++;
            Console.WriteLine($"Nombre de victoires : {e.Joueur.NbVictoire}");
            Console.ResetColor();
            AfficherPlateau(e.Plateau);
        }
        public void AfficherRegles()
        {
            string[] pages = new string[]
            {
        "Page 1 :\nBut du jeu :\n\nAligner 4 Gobblets de sa couleur verticalement, horizontalement ou en diagonale.",
        "Page 2 :\nDéroulement d’une partie :\n\nChaque joueur, à son tour, peut :\n\nMettre en jeu un nouveau Gobblet\n\n Déplacer un Gobblet déjà en jeu \n\n Règles supplémentaires \n- Les Gobblets empilés doivent être joués dans l’ordre (du plus gros au plus petit).\n- Un nouveau Gobblet mis en jeu doit être *placé sur une case vide, sauf si l’adversaire a 3 Gobblets alignés, auquel cas il est possible de gober une de ces pièces.\n- Une fois posé, un Gobblet ne peut pas être retiré du jeu.\n- Un Gobblet peut être déplacé même si toutes les pièces ne sont pas encore sur le plateau.\n Tout Gobblet plus petit peut être gobé \n Un joueur peut gober ses propres pièces \n\n Attention !\n- Si un joueur soulève un Gobblet et découvre une pièce adverse qui complète une ligne gagnante, il perd la partie immédiatement, à moins qu'il ne puisse reposer son Gobblet sur une des 3 autres pièces de la ligne.",
        "Page 3 :\nFin de la partie :\n\nUn joueur gagne dès qu’il aligne **4 Gobblets** de sa couleur ! \n\n Bonne partie !  "
            };

            int pageIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(" RÈGLES DU JEU");
                Console.WriteLine("──────────────────────────\n");
                Console.ResetColor();

                Console.WriteLine(pages[pageIndex]);
                Console.WriteLine($"\nPage {pageIndex + 1}/{pages.Length}");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n Flèche gauche : Page précédente");
                Console.WriteLine(" Flèche droite : Page suivante");
                Console.WriteLine("Échap : Retour au menu");
                Console.ResetColor();

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.RightArrow && pageIndex < pages.Length - 1)
                    pageIndex++;
                else if (key == ConsoleKey.LeftArrow && pageIndex > 0)
                    pageIndex--;
            }
            while (key != ConsoleKey.Escape);
        }

        public int AfficherMenu()
        {
            Saisisseur saisisseur = new Saisisseur();
            int choix = 0;
            Afficheur afficheur = new Afficheur();
            AffichageTexte += afficheur.AfficherTexte!;

            Console.Clear();
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("=========================================", ConsoleColor.Yellow));
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("            MENU PRINCIPAL          ", ConsoleColor.Yellow));
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("=========================================\n", ConsoleColor.Yellow));

            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("1)  Lancer une partie", ConsoleColor.Cyan));
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("2) Charger une partien", ConsoleColor.Cyan));
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("3)  Accéder aux règles", ConsoleColor.Cyan));
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("4)  Quitter", ConsoleColor.Cyan));
            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("5)  Supprimer une Sauvgarde", ConsoleColor.Cyan));

            AffichageTexte?.Invoke(this, new TexteAfficheEventArgs("\nVotre choix : ", ConsoleColor.Cyan));
            choix = saisisseur.SaisirInt();
            return choix;
        }
    }
}
