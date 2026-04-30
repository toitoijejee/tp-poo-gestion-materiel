using System;

namespace TpGestionMateriel.App;

class Program
{
    static void Main(string[] args)
    {
        // Création des matériels demandés
        var pc1 = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);
        var pc2 = new OrdinateurPortable("PC-002", "HP", "ProBook 450", EtatMateriel.Bon, 8, false);
        var tab1 = new Tablette("TAB-001", "Samsung", "Galaxy Tab A8", EtatMateriel.Bon, 10.5, true);
        var vid1 = new Videoprojecteur("VID-001", "Epson", "EB-X49", EtatMateriel.Bon, 3600, true);
        var vid2 = new Videoprojecteur("VID-002", "BenQ", "MS560", EtatMateriel.Bon, 4000, false);

        var gestion = new GestionMateriel();

        Console.WriteLine("1. Ajout d'un matériel : " + (gestion.AjouterMateriel(pc1) ? "Réussi" : "Échoué"));
        Console.WriteLine("2. Ajout d'un doublon : " + (gestion.AjouterMateriel(pc1) ? "Réussi" : "Échoué"));

        Console.WriteLine("3. Recherche d'un matériel existant : " + (gestion.RechercherMateriel("PC-001") != null ? "Trouvé" : "Non trouvé"));
        Console.WriteLine("4. Recherche d'un matériel inexistant : " + (gestion.RechercherMateriel("PC-999") != null ? "Trouvé" : "Non trouvé"));

        Console.WriteLine("5. Emprunt d'un matériel disponible : " + (gestion.EmprunterMateriel("PC-001", "Bon") ? "Réussi" : "Échoué"));
        Console.WriteLine("6. Emprunt d'un matériel déjà emprunté : " + (gestion.EmprunterMateriel("PC-001", "Bon") ? "Réussi" : "Échoué"));

        gestion.AjouterMateriel(pc2);
        gestion.AjouterMateriel(tab1);
        gestion.AjouterMateriel(vid1);
        gestion.AjouterMateriel(vid2);

        Console.WriteLine("7. Emprunt d'un ordinateur sans chargeur : " + (gestion.EmprunterMateriel("PC-002", "Bon") ? "Réussi" : "Échoué"));
        Console.WriteLine("8. Emprunt d'un vidéoprojecteur sans câble HDMI : " + (gestion.EmprunterMateriel("VID-002", "Bon") ? "Réussi" : "Échoué"));

        Console.WriteLine("9. Retour d'un matériel emprunté : " + (gestion.RetournerMateriel("PC-001", "Bon") ? "Réussi" : "Échoué"));
        Console.WriteLine("10. Retour d'un matériel déjà disponible : " + (gestion.RetournerMateriel("TAB-001", "Bon") ? "Réussi" : "Échoué"));

        Console.WriteLine();
        Console.WriteLine("11. Matériels disponibles :");
        gestion.AfficherMaterielsDisponibles();

        Console.WriteLine();
        Console.WriteLine("12. Tous les matériels :");
        gestion.AfficherTousLesMateriels();

        Console.WriteLine();
        Console.WriteLine("13. Calcul de la durée maximale totale : " + gestion.CalculerDureeMaximaleTotale() + " jours");
    }
}
