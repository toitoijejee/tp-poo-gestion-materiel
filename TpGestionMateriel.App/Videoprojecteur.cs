namespace TpGestionMateriel.App
{
	public class Videoprojecteur : Materiel
	{
		protected int luminositeLumens;
		protected bool cableHDMIInclus;

		public Videoprojecteur(string reference, string marque, string modele, string etat, int luminositeLumens, bool cableHDMIInclus)
			: base(reference, marque, modele, etat)
		{
			this.luminositeLumens = luminositeLumens;
			this.cableHDMIInclus = cableHDMIInclus;
		}

		public int GetLuminositeLumens() { return luminositeLumens; }
		public void SetLuminositeLumens(int value) { luminositeLumens = value; }

		public bool GetCableHDMIInclus() { return cableHDMIInclus; }
		public void SetCableHDMIInclus(bool value) { cableHDMIInclus = value; }

		public override int CalculerDureeMoyenneUtilisation()
		{
			if (cableHDMIInclus)
				return 5;
			else
				return 3;
		}

		public override void AfficherInformations()
		{
			Console.WriteLine("Vidéoprojecteur : " + reference + ", " + marque + ", " + modele + ", " + etat + ", Luminosité : " + luminositeLumens + " lumens, HDMI : " + (cableHDMIInclus ? "Oui" : "Non") + ", Disponible : " + (disponible ? "Oui" : "Non"));
		}
	}
}
