namespace TpGestionMateriel.App
{
	public class Tablette : Materiel
	{
		protected double tailleEcran;
		protected bool styletInclus;

		public Tablette(string reference, string marque, string modele, string etat, double tailleEcran, bool styletInclus)
			: base(reference, marque, modele, etat)
		{
			this.tailleEcran = tailleEcran;
			this.styletInclus = styletInclus;
		}

		public double GetTailleEcran() { return tailleEcran; }
		public void SetTailleEcran(double value) { tailleEcran = value; }

		public bool GetStyletInclus() { return styletInclus; }
		public void SetStyletInclus(bool value) { styletInclus = value; }

		public override int CalculerDureeMoyenneUtilisation()
		{
			if (styletInclus)
				return 7;
			else
				return 5;
		}

		public override void AfficherInformations()
		{
			Console.WriteLine("Tablette : " + reference + ", " + marque + ", " + modele + ", " + etat + ", Taille écran : " + tailleEcran + ", Stylet : " + (styletInclus ? "Oui" : "Non") + ", Disponible : " + (disponible ? "Oui" : "Non"));
		}
	}
}
