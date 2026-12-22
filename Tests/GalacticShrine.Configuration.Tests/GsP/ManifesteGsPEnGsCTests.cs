/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using System;
using System.IO;
using System.Text;

using GalacticShrine.Configuration.GsP;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Configuration.Tests.GsP;

public sealed class ManifesteGsPEnGsCTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP + GsC | Manifeste Optionnel | Expose Le Nom Interne Officiel")]
	public void ManifesteGsC_ExposeLeNomInterneOfficiel() {

		Assert.Equal("manifest.GsP.GsC", ManifesteGsPEnGsC.NomInterneParDefaut);
		Assert.Equal("GsP Manifest GsC", ManifesteGsPEnGsC.MetaParDefaut);
	}

	[Fact(DisplayName = "GsP + GsC | Manifeste Optionnel | Ajoute Lit Et Reconstruit Depuis Paquet")]
	public void ManifesteGsC_AjouteLitEtReconstruitDepuisPaquet() {

		var (CheminSource, CheminPaquet, Contenu) = CreerFichierSource("Injection");
		ManifesteGsP Manifeste = CreerManifeste();

		using(GsPFacade Createur = new()) {

			Createur.Parametres.Version = VersionPack.V2;

			Createur.AjouterFichier(CheminSource, "Docs/README.txt");

			using ManifesteGsPEnGsCTemporaire ManifesteTemporaire = ManifesteGsPEnGsC.AjouterAuPaquet(
				Paquet: Createur,
				Manifeste: Manifeste
			);

			Assert.True(File.Exists(ManifesteTemporaire.CheminTemporaire));
			Assert.Equal(ManifesteGsPEnGsC.NomInterneParDefaut, ManifesteTemporaire.NomInterne);

			Createur.Enregistrer(CheminPaquet, "Package.Manifest.GsC", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.Equal(Contenu, Lecteur.LireTexte("Docs/README.txt", EncodageUtf8SansBom));
		Assert.True(ManifesteGsPEnGsC.Contient(Paquet: Lecteur));

		string ContenuGsC = ManifesteGsPEnGsC.LireGsC(Paquet: Lecteur);
		Assert.Contains("Package.Manifest.GsC", ContenuGsC);
		Assert.Contains("Galactic-Shrine", ContenuGsC);
		Assert.Contains("Canal", ContenuGsC);

		ManifesteGsP Recharge = ManifesteGsPEnGsC.LireDepuisPaquet(Paquet: Lecteur);
		Assert.Equal(Manifeste.Nom, Recharge.Nom);
		Assert.Equal(Manifeste.Version, Recharge.Version);
		Assert.Equal(Manifeste.Type, Recharge.Type);
		Assert.Equal(Manifeste.Auteur, Recharge.Auteur);
		Assert.Equal("Stable", Recharge.Metadonnees["Canal"]);
	}

	[Fact(DisplayName = "GsP + GsC | Manifeste Optionnel | Peut Etre Synchronise Depuis Les Parametres")]
	public void ManifesteGsC_PeutEtreSynchroniseDepuisLesParametres() {

		var (CheminSource, CheminPaquet, _) = CreerFichierSource("Parametres");
		var Parametres = GsPFacade.CreerParametresAvecManifeste("2.0.0", "Plugin", "Plugin avec manifeste GsC.");
		Parametres.Version = VersionPack.V2;
		Parametres.Manifeste.Nom = "Package.Manifest.Parametres";
		Parametres.Manifeste.Auteur = "Galactic-Shrine";
		Parametres.Manifeste.DateCreationUtc = new DateTime(2026, 06, 09, 12, 0, 0, DateTimeKind.Utc);
		Parametres.Manifeste.Metadonnees["Canal"] = "Preview";

		using(GsPFacade Createur = new(Parametres)) {

			Createur.AjouterFichier(CheminSource, "Docs/README.txt");

			using ManifesteGsPEnGsCTemporaire _ = ManifesteGsPEnGsC.AjouterAuPaquetDepuisParametres(
				Paquet: Createur,
				NomDuPaquet: "Package.Manifest.Parametres",
				Createur: "Galactic-Shrine"
			);

			Createur.Enregistrer(CheminPaquet, "Package.Manifest.Parametres", "Galactic-Shrine");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.True(Lecteur.ContientManifeste());
		Assert.True(ManifesteGsPEnGsC.Contient(Paquet: Lecteur));

		ManifesteGsP Json = Lecteur.LireManifeste();
		ManifesteGsP GsC = ManifesteGsPEnGsC.LireDepuisPaquet(Paquet: Lecteur);

		Assert.Equal(Json.Nom, GsC.Nom);
		Assert.Equal(Json.Version, GsC.Version);
		Assert.Equal(Json.Type, GsC.Type);
		Assert.Equal(Json.Auteur, GsC.Auteur);
		Assert.Equal(Json.Metadonnees["Canal"], GsC.Metadonnees["Canal"]);
	}

	private static (string CheminSource, string CheminPaquet, string Contenu) CreerFichierSource(string Scenario) {

		string Racine = Path.Combine(Path.GetTempPath(), "ManifesteGsPEnGsCTests", Guid.NewGuid().ToString("N"));
		string CheminSource = Path.Combine(Racine, "README.txt");
		string CheminPaquet = Path.Combine(Racine, $"Package.Manifest.GsC.{Scenario}.GsP");

		Directory.CreateDirectory(Racine);

		string Contenu = $"Galactic-Shrine Manifest GsC - {Scenario}";
		File.WriteAllText(CheminSource, Contenu, EncodageUtf8SansBom);
		return (CheminSource, CheminPaquet, Contenu);
	}

	private static ManifesteGsP CreerManifeste() {

		ManifesteGsP Manifeste = new() {
			Nom = "Package.Manifest.GsC",
			Version = "1.0.0",
			Type = "Plugin",
			Auteur = "Galactic-Shrine",
			Description = "Manifest optionnel GsC.",
			DateCreationUtc = new DateTime(2026, 06, 09, 12, 0, 0, DateTimeKind.Utc)
		};

		Manifeste.Metadonnees["Canal"] = "Stable";
		return Manifeste;
	}
}
