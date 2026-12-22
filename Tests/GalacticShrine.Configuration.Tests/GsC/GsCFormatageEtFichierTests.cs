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

using GalacticShrine.Configuration;
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCFormatageEtFichierTests {

  [Fact(DisplayName = "GsC | Formatage | Produit Une Syntaxe Relisible")]
  public void GsC_Formatage_ProduitUneSyntaxeRelisible() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();
    donnees.ProprieteGlobales.Ajouter("Version", ValeurGsC.DepuisEntier(1));
    SectionGsC section = new("Application");
    section.Ajouter("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));
    section.Ajouter("Actif", ValeurGsC.DepuisBooleen(true));
    donnees.AjouterSection(section);

    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Contains("Version ~> 1;", texte);
    Assert.Contains("<{Application}>", texte);
    Assert.Equal("Galactic-Shrine", relu["Application"]["Nom"].Chaine);
    Assert.True(relu["Application"]["Actif"].Booleen);
  }

  [Fact(DisplayName = "GsC | Formatage | Ecrit Commentaires Sections Et Proprietes")]
  public void GsC_Formatage_EcritCommentairesSectionsEtProprietes() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();
    SectionGsC section = new("Application");
    section.Commentaire.Add("Commentaire section");
    ProprieteGsC propriete = new("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));
    propriete.Commentaire.Add("Commentaire propriete");
    section.Ajouter(propriete);
    donnees.AjouterSection(section);

    string texte = configuration.Formater(donnees);

    Assert.Contains("# Commentaire section", texte);
    Assert.Contains("# Commentaire propriete", texte);
    Assert.Contains("Nom ~> \"Galactic-Shrine\";", texte);
  }

  [Fact(DisplayName = "GsC | Formatage | Echappe Les Chaines")]
  public void GsC_Formatage_EchappeLesChaines() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();
    donnees.ProprieteGlobales.Ajouter("Texte", ValeurGsC.DepuisChaine("Ligne1\nLigne2\t\"OK\"\\Fin"));

    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Contains("\\n", texte);
    Assert.Contains("\\t", texte);
    Assert.Contains("\\\"OK\\\"", texte);
    Assert.Contains("\\\\Fin", texte);
    Assert.Equal("Ligne1\nLigne2\t\"OK\"\\Fin", relu.ProprieteGlobales.ObtenirValeur("Texte").Chaine);
  }

  [Fact(DisplayName = "GsC | Formatage | Ecrit Listes Tableaux Et Objets")]
  public void GsC_Formatage_EcritListesTableauxEtObjets() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();
    SectionGsC section = new("Application");
    ListeGsC langues = new() { ValeurGsC.DepuisChaine("fr"), ValeurGsC.DepuisChaine("en") };
    TableauGsC resolution = new() { ValeurGsC.DepuisEntier(1920), ValeurGsC.DepuisEntier(1080) };
    ObjetGsC fenetre = new();
    fenetre.Ajouter("Largeur", ValeurGsC.DepuisEntier(1280));
    fenetre.Ajouter("PleinEcran", ValeurGsC.DepuisBooleen(false));
    section.Ajouter("Langues", ValeurGsC.DepuisListe(langues));
    section.Ajouter("Resolution", ValeurGsC.DepuisTableau(resolution));
    section.Ajouter("Fenetre", ValeurGsC.DepuisObjet(fenetre));
    donnees.AjouterSection(section);

    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Contains("Langues ~> { \"fr\", \"en\" };", texte);
    Assert.Contains("Resolution ~> [ 1920, 1080 ];", texte);
    Assert.Contains("Fenetre ~> <", texte);
    Assert.Equal("en", relu["Application"]["Langues"][1].Chaine);
    Assert.Equal(1080, relu["Application"]["Resolution"][1].Entier);
    Assert.False(relu["Application"]["Fenetre"]["PleinEcran"].Booleen);
  }

  [Fact(DisplayName = "GsC | API Courte | Lit Valeurs Avec Indexeurs Et Proprietes")]
  public void GsC_ApiCourte_LitValeursAvecIndexeursEtProprietes() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Galactic-Shrine";
Langues ~> { "fr", "en" };
Resolution ~> [ 1920, 1080 ];
Fenetre ~> <
  Largeur ~> 1280;
  Hauteur ~> 720;
  PleinEcran ~> false;
>;
""");

    string nom = donnees["Application"]["Nom"].Chaine;
    string premiereLangue = donnees["Application"]["Langues"][0].Chaine;
    long largeurResolution = donnees["Application"]["Resolution"][0].Entier;
    long hauteurResolution = donnees["Application"]["Resolution"][1].Entier;
    long largeurFenetre = donnees["Application"]["Fenetre"]["Largeur"].Entier;
    bool pleinEcran = donnees["Application"]["Fenetre"]["PleinEcran"].Booleen;

    Assert.Equal("Galactic-Shrine", nom);
    Assert.Equal("fr", premiereLangue);
    Assert.Equal(1920, largeurResolution);
    Assert.Equal(1080, hauteurResolution);
    Assert.Equal(1280, largeurFenetre);
    Assert.False(pleinEcran);
  }

  [Fact(DisplayName = "GsC | API Courte | Modifie Valeurs Avec Indexeurs")]
  public void GsC_ApiCourte_ModifieValeursAvecIndexeurs() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Galactic-Shrine";
Langues ~> { "fr", "en" };
Resolution ~> [ 1920, 1080 ];
Fenetre ~> <
  Largeur ~> 1280;
  Hauteur ~> 720;
>;
""");

    donnees["Application"]["Nom"] = ValeurGsC.DepuisChaine("Galactic-Shrine Configuration");
    donnees["Application"]["Langues"][1] = ValeurGsC.DepuisChaine("de");
    donnees["Application"]["Resolution"][0] = ValeurGsC.DepuisEntier(2560);
    donnees["Application"]["Fenetre"]["Largeur"] = ValeurGsC.DepuisEntier(1600);

    Assert.Equal("Galactic-Shrine Configuration", donnees["Application"]["Nom"].Chaine);
    Assert.Equal("de", donnees["Application"]["Langues"][1].Chaine);
    Assert.Equal(2560, donnees["Application"]["Resolution"][0].Entier);
    Assert.Equal(1600, donnees["Application"]["Fenetre"]["Largeur"].Entier);
  }

  [Fact(DisplayName = "GsC | Ouvrir | Lit Un Fichier Clair")]
  public void GsC_Ouvrir_LitUnFichierClair() {
    var configuration = new GsCConfiguration();
    string repertoire = Path.Combine(Path.GetTempPath(), "GsCOpen_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(repertoire);
    string chemin = Path.Combine(repertoire, "config.GsC");

    try {
      File.WriteAllText(chemin, "<{Application}>\nNom ~> \"Galactic-Shrine\";\n");

      DonneesGsC donnees = configuration.Ouvrir(chemin);

      Assert.Equal("Galactic-Shrine", donnees["Application"]["Nom"].Chaine);
    }
    finally {
      if(Directory.Exists(repertoire)) {
        Directory.Delete(repertoire, true);
      }
    }
  }

  [Fact(DisplayName = "GsC | Sauvegarder | Cree Les Dossiers Et Relit Un Fichier Clair")]
  public void GsC_Sauvegarder_CreeLesDossiersEtRelitUnFichierClair() {
    var configuration = new GsCConfiguration();
    string repertoire = Path.Combine(Path.GetTempPath(), "GsCSave_" + Guid.NewGuid().ToString("N"));
    string chemin = Path.Combine(repertoire, "SousDossier", "config.GsC");

    try {
      DonneesGsC donnees = configuration.Analyse("<{Application}>\nNom ~> \"Galactic-Shrine\";\n");

      configuration.Sauvegarder(chemin, donnees);
      DonneesGsC relu = configuration.Ouvrir(chemin);

      Assert.True(File.Exists(chemin));
      Assert.Equal("Galactic-Shrine", relu["Application"]["Nom"].Chaine);
    }
    finally {
      if(Directory.Exists(repertoire)) {
        Directory.Delete(repertoire, true);
      }
    }
  }

  [Fact(DisplayName = "GsC | Ouvrir | Avec Chemin Vide Leve Argument Exception")]
  public void GsC_Ouvrir_AvecCheminVide_LeveArgumentException() {
    var configuration = new GsCConfiguration();

    Assert.Throws<ArgumentException>(() => configuration.Ouvrir(""));
    Assert.Throws<ArgumentException>(() => configuration.Ouvrir("   "));
  }

  [Fact(DisplayName = "GsC | Sauvegarder | Avec Chemin Vide Leve Argument Exception")]
  public void GsC_Sauvegarder_AvecCheminVide_LeveArgumentException() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();

    Assert.Throws<ArgumentException>(() => configuration.Sauvegarder("", donnees));
    Assert.Throws<ArgumentException>(() => configuration.Sauvegarder("   ", donnees));
  }

  [Fact(DisplayName = "GsC | Sauvegarder | Avec Donnees Null Leve Argument Null Exception")]
  public void GsC_Sauvegarder_AvecDonneesNull_LeveArgumentNullException() {
    var configuration = new GsCConfiguration();

    Assert.Throws<ArgumentNullException>(() => configuration.Sauvegarder("config.GsC", null!));
  }

  [Fact(DisplayName = "GsC | Formater | Avec Donnees Null Leve Argument Null Exception")]
  public void GsC_Formater_AvecDonneesNull_LeveArgumentNullException() {
    var configuration = new GsCConfiguration();

    Assert.Throws<ArgumentNullException>(() => configuration.Formater(null!));
  }

  [Fact(DisplayName = "GsC | Formatage | Ecrit Et Relit Les Sous Sections")]
  public void GsC_Formatage_EcritEtRelitLesSousSections() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();
    SectionGsC application = new("Application");
    application.Ajouter("Nom", ValeurGsC.DepuisChaine("Mon Application"));
    SectionGsC paramsSection = new("Params");
    paramsSection.Ajouter("Theme", ValeurGsC.DepuisChaine("Sombre"));
    application.AjouterSection(paramsSection);
    donnees.AjouterSection(application);

    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Contains("<{Application}>", texte);
    Assert.Contains("  <{Params}>", texte);
    Assert.True(relu.ContientSection("Application::Params"));
    Assert.Equal("Sombre", relu.ObtenirSection("Application::Params").ObtenirValeur("Theme").Chaine);
  }
}
