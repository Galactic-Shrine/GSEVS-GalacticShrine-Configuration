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

using System.Reflection;
using GalacticShrine.Configuration;
using GalacticShrine.Configuration.Analyseur;
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Modele.Configuration.Ini;

namespace GalacticShrine.Configuration.Tests.Ini;

public sealed class IniOptionsAvanceesTests {

  [Fact(DisplayName = "Ini | Ouvrir | Avec Fichier Inexistant Leve Argument Exception")]
  public void Ini_Ouvrir_AvecFichierInexistant_LeveArgumentException() {
    string chemin = Path.Combine(Path.GetTempPath(), "GsIniAbsent_" + Guid.NewGuid().ToString("N"), "config.ini");
    var ini = new IniConfiguration();

    Assert.Throws<ArgumentException>(() => { ini.Ouvrir(chemin); });
  }

  [Fact(DisplayName = "Ini | Avec Habillage Propriete False | Conserve Les Espaces Autour Des Cles Et Valeurs")]
  public void Ini_AvecHabillageProprieteFalse_ConserveLesEspacesAutourDesClesEtValeurs() {
    var ini = new IniConfiguration();
    ini.Configuration.HabillagePropriete = false;

    DonneesIni donnees = ini.Analyse("[General]\n Nom = Valeur \n");

    Assert.Equal(" Valeur ", Assert.IsType<ProprieteCollection>(donnees["General"])[" Nom "]);
    Assert.Null(Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
  }

  [Fact(DisplayName = "Ini | Avec Habillage Sections False | Conserve Les Espaces Dans Le Nom De Section")]
  public void Ini_AvecHabillageSectionsFalse_ConserveLesEspacesDansLeNomDeSection() {
    var ini = new IniConfiguration();
    ini.Configuration.HabillageSections = false;

    DonneesIni donnees = ini.Analyse("[ General ]\nNom=Galactic\n");

    Assert.True(donnees.Sections.Contient(" General "));
    Assert.False(donnees.Sections.Contient("General"));
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees[" General "])["Nom"]);
  }

  [Fact(DisplayName = "Ini | Avec Habillage Commentaires False | Conserve Les Espaces Apres Le Delimiteur")]
  public void Ini_AvecHabillageCommentairesFalse_ConserveLesEspacesApresLeDelimiteur() {
    var ini = new IniConfiguration();
    ini.Configuration.HabillageCommentaires = false;

    DonneesIni donnees = ini.Analyse(";  Commentaire\n[General]\nNom=Galactic\n");

    Section section = Assert.IsType<Section>(donnees.Sections.RechercheParNom("General"));
    Assert.Contains("  Commentaire", section.Commentaire);
    Assert.DoesNotContain("Commentaire", section.Commentaire);
  }

  [Fact(DisplayName = "Donnees Ini | Indexeur Sans Creation | Retourne Null")]
  public void DonneesIni_IndexeurSansCreation_RetourneNull() {
    var donnees = new DonneesIni { CreerDesSectionsSilsNexistentPas = false };

    ProprieteCollection? section = donnees["Absente"];

    Assert.Null(section);
    Assert.False(donnees.Sections.Contient("Absente"));
  }

  [Fact(DisplayName = "Tampon De Chaine | Demarrage Garniture | Supprime Les Espaces Au Debut")]
  public void TamponDeChaine_DemarrageGarniture_SupprimeLesEspacesAuDebut() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("  Alpha  "));
    Assert.True(tampon.LigneDeLecture());

    tampon.DemarrageGarniture();

    Assert.Equal("Alpha  ", tampon.ToString());
  }

  [Fact(DisplayName = "Tampon De Chaine | Fin De Garniture | Supprime Les Espaces ALa Fin")]
  public void TamponDeChaine_FinDeGarniture_SupprimeLesEspacesALaFin() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("  Alpha  "));
    Assert.True(tampon.LigneDeLecture());

    tampon.FinDeGarniture();

    Assert.Equal("  Alpha", tampon.ToString());
  }

  [Fact(DisplayName = "Tampon De Chaine | Est Un Espace Blanc | Retourne True Pour Espaces")]
  public void TamponDeChaine_EstUnEspaceBlanc_RetourneTruePourEspaces() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader(" \t  "));
    Assert.True(tampon.LigneDeLecture());

    Assert.True(tampon.EstUnEspaceBlanc);
  }
}
