namespace TpGestionMateriel.App
{
    public enum EtatMateriel
    {
        Bon,
        AVerifier,
        HorsService
    }
    public abstract class Materiel
    {
        protected string reference;
        protected string marque;
        protected string modele;
        protected EtatMateriel etat;
        protected bool disponible;

        protected Materiel(string reference, string marque, string modele, EtatMateriel etat)
        {
            this.reference = reference;
            this.marque = marque;
            this.modele = modele;
            this.etat = etat;
            this.disponible = true;
        }

        public string GetReference() { return reference; }
        public void SetReference(string value) { reference = value; }

        public string GetMarque() { return marque; }
        public void SetMarque(string value) { marque = value; }

        public string GetModele() { return modele; }
        public void SetModele(string value) { modele = value; }

        public EtatMateriel GetEtat() { return etat; }
        public void SetEtat(EtatMateriel value) { etat = value; }

        public bool GetDisponible() { return disponible; }
        public void SetDisponible(bool value) { disponible = value; }

        public abstract int CalculerDureeMaximaleEmprunt();
        public abstract void AfficherInformations();
    }
}
