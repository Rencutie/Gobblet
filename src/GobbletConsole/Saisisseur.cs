using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Gobblet.Model.Evenements;
using GobbletPersistance.PersistanceReelle;

namespace Gobblet.Model
{
    public class Saisisseur
    {
        public int SaisirInt()
        {
            var choix = Console.ReadLine()?.Trim(); //Trim supprime les espaces inutiles

            if (int.TryParse(choix, out int nb)) // Vérifie que l'entrée sois un entier
            {
                return nb;
            }
            else
            {
                throw new FormatException("Saisi invalide, entier attendu");
            }
            
        }

        public string SaisirStr()
        {
            string? chaine = Console.ReadLine();
            if (chaine == null) return SaisirStr();
            return chaine;
        }

        public (int,int) SaisirAction(Joueur joueur,Plateau plateau, Banc banc)
        {
            int depart=0, arrivee=0;
            int xArr, yArr;
            int xDep, yDep;
            Case caseDep, caseFin;
            VerificateurCoup vCoup = new VerificateurCoup(joueur);
            VerificateurCouleur vCoul = new VerificateurCouleur();

            try
            {
                if (joueur is Humain)
                {
                    string? choix;
                    Console.Write("Case de départ (ex \"xy\" (plateau) ou \"x\" (banc) ) (q pour quitter) : ");
                    choix = Console.ReadLine();
                    if (choix == "q" || choix == "Q")
                    {
                        Console.WriteLine("Cvoulez-vous sauvgarder et quitter la partie? (o/n) : ");
                        string? reponse = Console.ReadLine();
                        if (!(reponse == "o" || reponse == "O"))
                        {
                            SaisirAction(joueur, plateau, banc);
                        }
                        throw new Exception("sauvegadePls");


                    }

                    while (!int.TryParse(choix, out depart) || depart < 0 || depart > 2 && (depart < 11 || depart > 44 || (depart / 10) - 1 > 4 || (depart % 10) - 1 > 4))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Saisi invalide, entier attendu, veuillez recommencer");
                        Console.ResetColor();
                        Console.Write("Case de départ (ex \"xy\" (plateau) ou \"x\" (banc) ) : ");
                        choix = Console.ReadLine();
                    }




                    Console.Write("Case d'arriver (ex \"xy\") : ");
                    choix = Console.ReadLine();
                    Console.WriteLine(arrivee);
                    Console.WriteLine((arrivee / 10) - 1);
                    Console.WriteLine((arrivee % 10) - 1);
                    while (!int.TryParse(choix, out arrivee) || arrivee < 11 || arrivee > 44 || (arrivee / 10) - 1 > 4 || (arrivee % 10) - 1 > 4)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Saisi invalide, entier attendu, veuillez recommencer");
                        Console.ResetColor();
                        Console.Write("Case d'arriver (ex \"xy\") : ");
                        choix = Console.ReadLine();
                    }
                }

                else //Bot
                {

                    int estBanc;
                    estBanc = RandomNumberGenerator.GetInt32(0, 2);

                    if (estBanc == 0)
                    {
                        xDep = RandomNumberGenerator.GetInt32(1, 5);
                        yDep = RandomNumberGenerator.GetInt32(1, 5);
                        depart = xDep * 10 + yDep;
                    }
                    else
                    {
                        depart = RandomNumberGenerator.GetInt32(0, 3);
                    }

                    xArr = RandomNumberGenerator.GetInt32(1, 5);
                    yArr = RandomNumberGenerator.GetInt32(1, 5);
                    arrivee = xArr * 10 + yArr;
                }

                xArr = (arrivee / 10) - 1;
                yArr = (arrivee % 10) - 1;
                caseFin = plateau.GetCase(yArr, xArr);

                if (depart >= 0 && depart <= 2)
                {
                    caseDep = banc.GetCase(depart);
                    vCoup.VerifierCoupValideBanc(plateau, banc, caseDep, yArr, xArr);
                }

                else
                {
                    xDep = (depart / 10) - 1;
                    yDep = (depart % 10) - 1;
                    caseDep = plateau.GetCase(yDep, xDep);
                    vCoup.VerifierCoupValidePlateau(caseDep, caseFin);
                    vCoul.VerifierCouleur(caseDep,joueur);
                }

                return (depart, arrivee);

            }
            catch (PileVideException ex)
            {
                if (joueur is Humain)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                return SaisirAction(joueur, plateau, banc);
            }
            catch (GobeletTropPetitException ex)
            {
                if (joueur is Humain)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                return SaisirAction(joueur, plateau, banc);
            }
            catch (MauvaiseCouleurException ex)
            {
                if (joueur is Humain)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                return SaisirAction(joueur, plateau, banc);
            }
            catch (IndexOutOfRangeException ex)
            {
                if (joueur is Humain)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                return SaisirAction(joueur, plateau, banc);
            }
            

        }

        public Joueur SaisirJoueur(int nb, bool couleur)
        {
            Console.Clear();
            VerificateurNom vNom = new VerificateurNom();
            bool joueurRentre = false;
            int choix = 2;
            string pseudo = "";

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("──────────────────────────\n");
            Console.WriteLine($"CHOIX DU JOUEUR {nb}");
            Console.ResetColor();

            while (!joueurRentre)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Joueur {nb} est-il un joueur(1) ou un bot(2) ?");
                Console.ResetColor();

                try
                {
                    choix = SaisirInt();

                    if (choix == 1 || choix == 2)
                    {
                        if (choix == 1)
                            Console.WriteLine("Rentrer le pseudo du joueur 1 (vide pour le pseudo par defaut) ");
                        else
                            Console.WriteLine("Rentrer le pseudo du bot 1 (vide pour le pseudo par defaut) ");

                        pseudo = SaisirStr();
                        if (vNom.VerifierNomValide(pseudo))
                        {
                            joueurRentre = true;
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Veuillez rentrer une valeur demandée");
                        Console.ResetColor();
                    }
                }
                catch (FormatException msg)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(msg.Message);
                    Console.ResetColor();
                }
            }

            //Creation du Joueur

            Joueur joueur;

            if (choix == 1)
            { // Human
                if (pseudo == "")
                {
                    joueur = new Humain(nb, couleur);
                }
                else
                {
                    joueur = new Humain(pseudo, couleur);
                }
            }
            else
            { // Bot
                if(pseudo == "")
                {
                    joueur = new Bot(nb, couleur);
                }
                else
                {
                    joueur = new Bot(pseudo, couleur);
                }
            }

            // Retourner le joueur demandé selon nb
            return joueur;
        }
    }
}
