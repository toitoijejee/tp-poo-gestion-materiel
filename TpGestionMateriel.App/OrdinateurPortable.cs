namespace TpGestionMateriel.App
{
	public class OrdinateurPortable : Materiel
	{
		protected int ramGo;
		protected bool possedeChargeur;

		public OrdinateurPortable(string reference, string marque, string modele, string etat, int ramGo, bool possedeChargeur)
			: base(reference, marque, modele, etat)
		{
			this.ramGo = ramGo;
			this.possedeChargeur = possedeChargeur;
		}

		public int GetRamGo() { return ramGo; }
		public void SetRamGo(int value) { ramGo = value; }

		public bool GetPossedeChargeur() { return possedeChargeur; }
		public void SetPossedeChargeur(bool value) { possedeChargeur = value; }

		public override int CalculerDureeMoyenneUtilisation()
		{
			if (ramGo >= 8)
				return 10;
			else
				return 7;
		}

		public override void AfficherInformations()
		{
			Console.WriteLine("Ordinateur Portable : " + reference + ", " + marque + ", " + modele + ", " + etat + ", RAM : " + ramGo + "Go, Chargeur : " + (possedeChargeur ? "Oui" : "Non") + ", Disponible : " + (disponible ? "Oui" : "Non"));
		}
	}
}
