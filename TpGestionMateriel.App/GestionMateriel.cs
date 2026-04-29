using System;
using System.Collections.Generic;
using System.Linq;

namespace TpGestionMateriel.App
{
	public class GestionMateriel
	{
		private List<Materiel> materiels;

		public List<Materiel> GetMateriels()
		{
			return materiels;
		}

		public void SetMateriels(List<Materiel> liste)
		{
			materiels = liste;
		}

		public GestionMateriel()
		{
			materiels = new List<Materiel>();
		}

		public void AjouterMateriel(Materiel m)
		{
			materiels.Add(m);
		}

		public Materiel RechercherMateriel(string reference)
		{
			foreach (Materiel m in materiels)
			{
				if (m.GetReference() == reference)
				{
					return m;
				}
			}
			return null;
		}

		public bool EmprunterMateriel(string reference, string nouvelEtat)
		{
			Materiel m = RechercherMateriel(reference);
			if (m != null && m.GetDisponible())
			{
				m.SetDisponible(false);
				m.SetEtat(nouvelEtat);
				return true;
			}
			return false;
		}

		public bool RetournerMateriel(string reference, string nouvelEtat)
		{
			Materiel m = RechercherMateriel(reference);
			if (m != null && !m.GetDisponible())
			{
				m.SetDisponible(true);
				m.SetEtat(nouvelEtat);
				return true;
			}
			return false;
		}

		public void AfficherMaterielsDisponibles()
		{
			foreach (Materiel m in materiels)
			{
				if (m.GetDisponible())
				{
					m.AfficherInformations();
				}
			}
		}

		public void AfficherTousLesMateriels()
		{
			foreach (Materiel m in materiels)
			{
				m.AfficherInformations();
			}
		}

		public int CalculerDureeMaximaleTotale()
		{
			int somme = 0;
			foreach (Materiel m in materiels)
			{
				somme += m.CalculerDureeMoyenneUtilisation();
			}
			return somme;
		}
	}
}
