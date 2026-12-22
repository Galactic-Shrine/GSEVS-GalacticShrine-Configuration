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
using GalacticShrine.Configuration.GsP;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.Configuration.Tests.GsP;

public sealed class ManifesteGsPDepuisGsCTests {

	[Fact(DisplayName = "GsP + GsC | Manifeste | Convertit En GsC")]
	public void Manifeste_ConvertitEnGsC() {

		ManifesteGsP Manifeste = CreerManifeste();

		string GsC = ManifesteGsPDepuisGsC.ConvertirEnGsC(Manifeste: Manifeste);

		Assert.Contains("<{Package}>", GsC);
		Assert.Contains("Nom ~> \"GalacticShrine.Plugin.Configuration\";", GsC);
		Assert.Contains("Version ~> \"1.0.0\";", GsC);
		Assert.Contains("Type ~> \"Plugin\";", GsC);
		Assert.Contains("Galactic-Shrine", GsC);
		Assert.Contains("Canal", GsC);
		Assert.Contains("Stable", GsC);
		Assert.Contains("Plateforme", GsC);
		Assert.Contains("Windows", GsC);
	}

	[Fact(DisplayName = "GsP + GsC | Manifeste | Reconstruit Depuis GsC")]
	public void Manifeste_ReconstruitDepuisGsC() {

		string Contenu = """
			<{Package}>
			Format ~> "GSP";
			VersionFormat ~> 1;
			Nom ~> "GalacticShrine.Plugin.Configuration";
			Version ~> "1.0.0";
			Type ~> "Plugin";
			Description ~> "Plugin de configuration.";
			DateCreationUtc ~> "2026-06-09T00:00:00.0000000Z";

			<{Package::Auteur}>
			Nom ~> "Galactic-Shrine";

			<{Package::Metadonnees}>
			Canal ~> "Stable";
			Plateforme ~> "Windows";
			""";

		ManifesteGsP Manifeste = ManifesteGsPDepuisGsC.DepuisGsC(ContenuGsC: Contenu);

		Assert.Equal("GalacticShrine.Plugin.Configuration", Manifeste.Nom);
		Assert.Equal("1.0.0", Manifeste.Version);
		Assert.Equal("Plugin", Manifeste.Type);
		Assert.Equal("Galactic-Shrine", Manifeste.Auteur);
		Assert.Equal("Plugin de configuration.", Manifeste.Description);
		Assert.Equal("Stable", Manifeste.Metadonnees["Canal"]);
		Assert.Equal("Windows", Manifeste.Metadonnees["Plateforme"]);
	}

	[Fact(DisplayName = "GsP + GsC | Manifeste | Roundtrip Conserve Les Donnees")]
	public void Manifeste_RoundtripConserveLesDonnees() {

		ManifesteGsP Source = CreerManifeste();
		string GsC = ManifesteGsPDepuisGsC.ConvertirEnGsC(Manifeste: Source);

		ManifesteGsP Recharge = ManifesteGsPDepuisGsC.DepuisGsC(ContenuGsC: GsC);

		Assert.Equal(Source.Nom, Recharge.Nom);
		Assert.Equal(Source.Version, Recharge.Version);
		Assert.Equal(Source.Type, Recharge.Type);
		Assert.Equal(Source.Auteur, Recharge.Auteur);
		Assert.Equal(Source.Description, Recharge.Description);
		Assert.Equal(Source.Metadonnees["Canal"], Recharge.Metadonnees["Canal"]);
	}

	private static ManifesteGsP CreerManifeste() {

		ManifesteGsP Manifeste = new() {
			Nom = "GalacticShrine.Plugin.Configuration",
			Version = "1.0.0",
			Type = "Plugin",
			Auteur = "Galactic-Shrine",
			Description = "Plugin de configuration.",
			DateCreationUtc = new DateTime(2026, 06, 09, 0, 0, 0, DateTimeKind.Utc)
		};

		Manifeste.Metadonnees["Canal"] = "Stable";
		Manifeste.Metadonnees["Plateforme"] = "Windows";
		return Manifeste;
	}
}
