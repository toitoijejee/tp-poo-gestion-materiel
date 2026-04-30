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

		public bool AjouterMateriel(Materiel m)
		{
			if (m == null)
				return false;
			foreach (Materiel mat in materiels)
			{
				if (mat.GetReference() == m.GetReference())
					return false;
			}
			materiels.Add(m);
			return true;
		}

		public Materiel? RechercherMateriel(string reference)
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
			Materiel? m = RechercherMateriel(reference);
			if (m == null || !m.GetDisponible() || m.GetEtat() == EtatMateriel.HorsService)
			{
				return false;
			}

			if (m is OrdinateurPortable op && !op.GetPossedeChargeur())
			{
				return false;
			}
			if (m is Videoprojecteur vp && !vp.GetCableHDMIInclus())
			{
				return false;
			}

			m.SetDisponible(false);
			if (Enum.TryParse<EtatMateriel>(nouvelEtat, out var etatConv))
				m.SetEtat(etatConv);
			return true;
		}

		public bool RetournerMateriel(string reference, string nouvelEtat)
		{
			Materiel? m = RechercherMateriel(reference);
			if (m != null && !m.GetDisponible())
			{
				m.SetDisponible(true);
				if (Enum.TryParse<EtatMateriel>(nouvelEtat, out var etatConv))
					m.SetEtat(etatConv);
				return true;
			}
			return false;
		}

		public void AfficherMaterielsDisponibles()
		{
			foreach (Materiel m in materiels)
			{
				if (m.GetDisponible() && m.GetEtat() != EtatMateriel.HorsService)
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
				somme += m.CalculerDureeMaximaleEmprunt();
			}
			return somme;
		}
	}
}
