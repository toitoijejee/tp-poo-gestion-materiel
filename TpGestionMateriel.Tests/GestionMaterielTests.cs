using Microsoft.VisualStudio.TestTools.UnitTesting;
using TpGestionMateriel.App;

namespace TpGestionMateriel.Tests;

[TestClass]
public class GestionMaterielTests
{
    [TestMethod]
    public void AjouterMateriel_RetournTrue_QuandMaterielValide()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);

        bool resultat = gestion.AjouterMateriel(pc);

        Assert.IsTrue(resultat);
    }

    [TestMethod]
    public void AjouterMateriel_RetournFalse_QuandMaterielNull()
    {
        GestionMateriel gestion = new GestionMateriel();

        bool resultat = gestion.AjouterMateriel(null!);

        Assert.IsFalse(resultat);
    }

    [TestMethod]
    public void AjouterMateriel_RetournFalse_QuandMaterielDoublon()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);
        gestion.AjouterMateriel(pc);

        bool resultat = gestion.AjouterMateriel(pc);

        Assert.IsFalse(resultat);
    }

    [TestMethod]
    public void RechercherMateriel_RetournMateriel_QuandMaterielExiste()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);
        gestion.AjouterMateriel(pc);

        Materiel? resultat = gestion.RechercherMateriel("PC-001");

        Assert.IsNotNull(resultat);
        Assert.AreEqual("PC-001", resultat.GetReference());
    }

    [TestMethod]
    public void RechercherMateriel_RetournNull_QuandMaterielInexistant()
    {
        GestionMateriel gestion = new GestionMateriel();

        Materiel? resultat = gestion.RechercherMateriel("PC-999");

        Assert.IsNull(resultat);
    }

    [TestMethod]
    public void EmprunterMateriel_RetournTrue_QuandMaterielDisponible()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);
        gestion.AjouterMateriel(pc);

        bool resultat = gestion.EmprunterMateriel("PC-001", "Bon");

        Assert.IsTrue(resultat);
        Materiel? materielRetourne = gestion.RechercherMateriel("PC-001");
        Assert.IsNotNull(materielRetourne);
        Assert.IsFalse(materielRetourne.GetDisponible());
    }

    [TestMethod]
    public void EmprunterMateriel_RetournFalse_QuandMaterielSansChargeur()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-002", "HP", "ProBook 450", EtatMateriel.Bon, 8, false);
        gestion.AjouterMateriel(pc);

        bool resultat = gestion.EmprunterMateriel("PC-002", "Bon");

        Assert.IsFalse(resultat);
    }

    [TestMethod]
    public void EmprunterMateriel_RetournFalse_QuandVideoSansCableHDMI()
    {
        GestionMateriel gestion = new GestionMateriel();
        Videoprojecteur vid = new Videoprojecteur("VID-002", "BenQ", "MS560", EtatMateriel.Bon, 4000, false);
        gestion.AjouterMateriel(vid);

        bool resultat = gestion.EmprunterMateriel("VID-002", "Bon");

        Assert.IsFalse(resultat);
    }

    [TestMethod]
    public void RetournerMateriel_RetournTrue_QuandMaterielEmprunte()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);
        gestion.AjouterMateriel(pc);
        gestion.EmprunterMateriel("PC-001", "Bon");

        bool resultat = gestion.RetournerMateriel("PC-001", "Bon");

        Assert.IsTrue(resultat);
        Materiel? materielRetourne = gestion.RechercherMateriel("PC-001");
        Assert.IsNotNull(materielRetourne);
        Assert.IsTrue(materielRetourne.GetDisponible());
    }

    [TestMethod]
    public void RetournerMateriel_RetournFalse_QuandMaterielDejaDisponible()
    {
        GestionMateriel gestion = new GestionMateriel();
        Tablette tab = new Tablette("TAB-001", "Samsung", "Galaxy Tab A8", EtatMateriel.Bon, 10.5, true);
        gestion.AjouterMateriel(tab);

        bool resultat = gestion.RetournerMateriel("TAB-001", "Bon");

        Assert.IsFalse(resultat);
    }

    [TestMethod]
    public void CalculerDureeMaximaleTotale_Retourne24_AvecTroisMaterialuxExemple()
    {
        GestionMateriel gestion = new GestionMateriel();
        OrdinateurPortable pc = new OrdinateurPortable("PC-001", "Dell", "Latitude 5420", EtatMateriel.Bon, 16, true);
        Tablette tab = new Tablette("TAB-001", "Samsung", "Galaxy Tab A8", EtatMateriel.Bon, 10.5, true);
        Videoprojecteur vid = new Videoprojecteur("VID-001", "Epson", "EB-X49", EtatMateriel.Bon, 3600, true);
        gestion.AjouterMateriel(pc);
        gestion.AjouterMateriel(tab);
        gestion.AjouterMateriel(vid);

        int resultat = gestion.CalculerDureeMaximaleTotale();

        Assert.AreEqual(24, resultat);
    }
}
