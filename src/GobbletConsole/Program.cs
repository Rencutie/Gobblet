using System.Threading;
using Gobblet.Model;
using Gobblet.Model.Evenements;
using GobbletPersistance.PersistanceReelle;

void main()
{
    Afficheur afficheur = new Afficheur();
    int choix;
    try
    {
        choix = afficheur.AfficherMenu();
    }
    catch (FormatException e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(e.Message);
        Thread.Sleep(1000);
        main();
        return;
    }
    switch (choix)
    {
        case 1:

            Saisisseur saisisseur = new Saisisseur();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("CHOIX DES JOUEURS");
            Console.ResetColor();

            Joueur joueur1 = saisisseur.SaisirJoueur(1, true);
            Joueur joueur2 = saisisseur.SaisirJoueur(2, false);

            Banc banc1 = new Banc(joueur1);
            Banc banc2 = new Banc(joueur2);

            Plateau plateau = new Plateau();

            Partie partie = new Partie(joueur1, joueur2, banc1, banc2, plateau);

            GestionnaireDePartie gestionnairePartie = new GestionnaireDePartie(partie);
            GestionnaireDeTour gestionnaireDeTour = new GestionnaireDeTour(joueur1, joueur2, banc1, banc2, plateau);

            gestionnairePartie.AfficheurTexte += afficheur.AfficherTexte;
            gestionnairePartie.LanceurDeTour += gestionnaireDeTour.LancerTour;
            gestionnairePartie.DeclancheurVictoire += afficheur.AfficherVictoire;
            try
            {
                gestionnairePartie.JouerPartie();
            }
            catch (Exception e)
            {
                if (e.Message == "sauvegadePls")
                {
                    sauvegarderPartie(partie, gestionnaireDeTour.GetJoueurCourant());
                }
            }
            break;

        case 2:
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("CHARGEMENT D'UNE PARTIE SAUVEGARDEE");
            Console.ResetColor();
            try
            {
                Partie partieChargee = chargerPartie();
                gestionnairePartie = new GestionnaireDePartie(partieChargee);

                banc1 = partieChargee.Bancs[0];
                banc2 = partieChargee.Bancs[1];
                plateau = partieChargee.Plateau;
                joueur1 = partieChargee.Joueurs[0];
                joueur2 = partieChargee.Joueurs[1];
                gestionnaireDeTour = new GestionnaireDeTour(joueur1, joueur2, banc1, banc2, plateau);

                
                Afficheur afficheurCharge = new Afficheur();

                gestionnairePartie.AfficheurTexte += afficheurCharge.AfficherTexte;
                gestionnairePartie.LanceurDeTour += gestionnaireDeTour.LancerTour;
                gestionnairePartie.DeclancheurVictoire += afficheurCharge.AfficherVictoire;
                try
                {
                    if (gestionnaireDeTour.GetJoueurCourant() != partieChargee.JoueurCourant)
                        gestionnaireDeTour.ChangerJoueur(); // A faire dans le code behind aussi après l'initialisation du gestionaireTour
                    gestionnairePartie.JouerPartie();
                }
                catch (Exception e)
                {
                    if (e.Message == "sauvegadePls")
                    {
                        sauvegarderPartie(partieChargee, gestionnaireDeTour.GetJoueurCourant());
                    }
                }

            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
                Thread.Sleep(1000);
                main();
            }
            break;
        case 3:
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Voici les règles du jeu...");
            afficheur.AfficherRegles();
            Console.Clear();
            main();
            break;

        case 4:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Au revoir !");
            break;
        case 5:
            SupprimerPartieSauvegardee();
            main();
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Choix invalide. Veuillez entrer 1, 2 ou 3.");
            main();
            break;
    }
}
void sauvegarderPartie(Partie partie, Joueur joueurCourant)
{
    Console.WriteLine("Fin de la partie");
    Console.WriteLine("Sauvegarde de la partie en cours...");

    Joueur j1 = partie.Joueurs[0];
    Joueur j2 = partie.Joueurs[1];

    string timeString = DateTime.Now.ToString("yyyy-MM-dd");
    timeString += DateTime.Now.ToString("-HH-mm-ss");

    string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    string dossierGobblet = Path.Combine(appData, "Gobblet");

    Directory.CreateDirectory(dossierGobblet);


    PartiePersistence sauveur = new PartiePersistence(dossierGobblet);
    sauveur.SauvegarderPartie(partie, $"({joueurCourant.Pseudo})_{timeString}_{j1.Pseudo}_{j2.Pseudo}.xml");

    Console.Clear();
    Console.WriteLine("Partie sauvegardée.");
    Thread.Sleep(1000);
    Environment.Exit(0);
}
string ChoixPartieSauvgarder()
{
    string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    string dossierGobblet = Path.Combine(appData, "Gobblet");

    List<string> fichiersParties = new List<string>();

    foreach (string fichier in Directory.GetFiles(dossierGobblet, "*.xml"))
    {
        fichiersParties.Add(Path.GetFileName(fichier));
    }

    if (fichiersParties.Count == 0)
    {
        Console.WriteLine("Aucune partie sauvegardée trouvée.");
        return "0";
    }

    Console.WriteLine("Parties sauvegardées :");
    for (int i = 0; i < fichiersParties.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {fichiersParties[i]}");
    }

    Console.WriteLine("Entrez le numéro de la partie à charger ou 0 pour revenir au menu principal :");
    while (true)
    {
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int choix) && choix >= 0 && choix <= fichiersParties.Count)
        {
            if (choix == 0)
            {
                return "0";
            }
            return fichiersParties[choix - 1]; // retourne juste le nom du fichier
        }
        else
        {
            Console.WriteLine("Choix invalide. Veuillez entrer un numéro valide.");
        }
    }
}
Partie chargerPartie()
{
    string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    string dossierGobblet = Path.Combine(appData, "Gobblet");

    string nomFichier = ChoixPartieSauvgarder();
    if (nomFichier == "0")
    {
        Console.Clear();
        throw new Exception("Retour au menu principal");
    }

    PartiePersistence chargeur = new PartiePersistence(dossierGobblet);
    Partie? partieChargee = chargeur.ChargerPartie(nomFichier);

    if (partieChargee != null)
    {
        Console.WriteLine("Partie chargée avec succès.");
        return partieChargee;
    }
    else
    {
        Console.WriteLine("Aucune partie sauvegardée trouvée.");
        Console.WriteLine("Veuillez commencer une nouvelle partie.");
        throw new Exception("Aucune partie sauvegardée trouvée");
    }
}


main();
void SupprimerPartieSauvegardee()
{
    string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    string dossierGobblet = Path.Combine(appData, "Gobblet");

    PartiePersistence persistence = new PartiePersistence(dossierGobblet);

    List<string> fichiersParties = persistence.GetListParties();

    if (fichiersParties.Count == 0)
    {
        Console.WriteLine("Aucune partie sauvegardée à supprimer.");
        Thread.Sleep(1000);
        return;
    }

    Console.WriteLine("Parties sauvegardées :");
    for (int i = 0; i < fichiersParties.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {fichiersParties[i]}");
    }
    Console.WriteLine("Entrez le numéro de la partie à supprimer ou 0 pour annuler :");

    while (true)
    {
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int choix) && choix >= 0 && choix <= fichiersParties.Count)
        {
            if (choix == 0)
            {
                Console.WriteLine("Suppression annulée.");
                Thread.Sleep(1000);
                return;
            }
            string nomFichier = fichiersParties[choix - 1];
            persistence.SupprimerPartie(nomFichier);
            Console.WriteLine("Partie supprimée.");
            Thread.Sleep(1000);
            return;
        }
        else
        {
            Console.WriteLine("Choix invalide. Veuillez entrer un numéro valide.");
        }
    }
}


