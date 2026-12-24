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

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using GalacticShrine.Configuration;
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Configuration.Securite.GsC;
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCRobustesseTests {

  [Fact(DisplayName = "GsC Robustesse | Unicode | Lit Accents Emojis Et Commentaires")]
  public void GsCRobustesse_Unicode_LitAccentsEmojisEtCommentaires() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
# Commentaire été 🌙
<{Métadonnées}>
Clé-Accentuée ~> "Été français 🌙";
Message ~> "Bonjour 👋";
"Nom affiché" ~> "Galactic-Shrine";
""");

    Assert.Contains("Commentaire été 🌙", donnees["Métadonnées"].Commentaire);
    Assert.Equal("Été français 🌙", donnees["Métadonnées"].ObtenirValeur("Clé-Accentuée").Chaine);
    Assert.Equal("Bonjour 👋", donnees["Métadonnées"].ObtenirValeur("Message").Chaine);
    Assert.Equal("Galactic-Shrine", donnees["Métadonnées"].ObtenirValeur("Nom affiché").Chaine);
  }

  [Fact(DisplayName = "GsC Robustesse | Culture FR | Analyse Et Formate Les Decimaux En Invariant")]
  public void GsCRobustesse_CultureFr_AnalyseEtFormateLesDecimauxEnInvariant() {
    CultureInfo cultureInitiale = CultureInfo.CurrentCulture;
    CultureInfo cultureUiInitiale = CultureInfo.CurrentUICulture;

    try {
      CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
      CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
      var configuration = new GsCConfiguration();

      DonneesGsC donnees = configuration.Analyse("Ratio ~> 3.14;");
      string texte = configuration.Formater(donnees);

      Assert.Equal(3.14m, donnees.ProprieteGlobales.ObtenirValeur("Ratio").Decimal);
      Assert.Contains("Ratio ~> 3.14;", texte);
      Assert.DoesNotContain("3,14", texte);
    }
    finally {
      CultureInfo.CurrentCulture = cultureInitiale;
      CultureInfo.CurrentUICulture = cultureUiInitiale;
    }
  }

  [Fact(DisplayName = "GsC Robustesse | Culture FR | Refuse Virgule Decimale")]
  public void GsCRobustesse_CultureFr_RefuseVirguleDecimale() {
    CultureInfo cultureInitiale = CultureInfo.CurrentCulture;
    CultureInfo cultureUiInitiale = CultureInfo.CurrentUICulture;

    try {
      CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
      CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
      var configuration = new GsCConfiguration();

      Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Ratio ~> 3,14;"));
    }
    finally {
      CultureInfo.CurrentCulture = cultureInitiale;
      CultureInfo.CurrentUICulture = cultureUiInitiale;
    }
  }

  [Fact(DisplayName = "GsC Robustesse | Gros Fichier | Analyse Beaucoup De Sections Et Proprietes")]
  public void GsCRobustesse_GrosFichier_AnalyseBeaucoupDeSectionsEtProprietes() {
    var configuration = new GsCConfiguration();
    StringBuilder source = new();

    for(int sectionIndex = 0; sectionIndex < 250; sectionIndex++) {
      source.AppendLine($"<{{Section{sectionIndex}}}>");

      for(int proprieteIndex = 0; proprieteIndex < 8; proprieteIndex++) {
        source.AppendLine($"Cle{proprieteIndex} ~> {sectionIndex * 1000 + proprieteIndex};");
      }
    }

    DonneesGsC donnees = configuration.Analyse(source.ToString());

    Assert.Equal(250, donnees.Sections.Count);
    Assert.Equal(0, donnees["Section0"].ObtenirValeur("Cle0").Entier);
    Assert.Equal(249007, donnees["Section249"].ObtenirValeur("Cle7").Entier);
  }

  [Fact(DisplayName = "GsC Robustesse | Round Trip Avance | Conserve Valeurs Structurees")]
  public void GsCRobustesse_RoundTripAvance_ConserveValeursStructurees() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
# Version globale
Version ~> 2;

# Section application
<{Application}>
Nom ~> "Galactic-Shrine\nConfiguration";
Actif ~> true;
Langues ~> { "fr", "en", "ja" };
Resolution ~> [ 1920, 1080 ];
Fenetre ~> <
  Titre ~> "Fenêtre \"Principale\"";
  Taille ~> [ 1280, 720 ];
  Options ~> <
    Redimensionnable ~> true;
    Opacite ~> 0.95;
  >;
>;
""");

    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Equal(2, relu.ProprieteGlobales.ObtenirValeur("Version").Entier);
    Assert.Equal("Galactic-Shrine\nConfiguration", relu["Application"]["Nom"].Chaine);
    Assert.Equal("ja", relu["Application"]["Langues"][2].Chaine);
    Assert.Equal(1080, relu["Application"]["Resolution"][1].Entier);
    Assert.Equal("Fenêtre \"Principale\"", relu["Application"]["Fenetre"]["Titre"].Chaine);
    Assert.Equal(720, relu["Application"]["Fenetre"]["Taille"][1].Entier);
    Assert.True(relu["Application"]["Fenetre"]["Options"]["Redimensionnable"].Booleen);
    Assert.Equal(0.95m, Assert.IsType<ObjetGsC>(relu["Application"]["Fenetre"]["Options"].Objet).ObtenirValeur("Opacite").Decimal);
  }

  [Fact(DisplayName = "GsC Robustesse | Round Trip | Conserve Sections Et Cles Quotees")]
  public void GsCRobustesse_RoundTrip_ConserveSectionsEtClesQuotees() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
<{"Application Principale"}>
"Nom Complet" ~> "Galactic-Shrine";
"Chemin Windows" ~> "C:\\Galactic\\Shrine";
""");

    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Contains("<{\"Application Principale\"}>", texte);
    Assert.Contains("\"Nom Complet\" ~>", texte);
    Assert.Contains("\"Chemin Windows\" ~>", texte);
    Assert.Equal("Galactic-Shrine", relu["Application Principale"].ObtenirValeur("Nom Complet").Chaine);
    Assert.Equal("C:\\Galactic\\Shrine", relu["Application Principale"].ObtenirValeur("Chemin Windows").Chaine);
  }

  [Fact(DisplayName = "GsC Robustesse | Erreurs | Message Contient Ligne Et Colonne LF")]
  public void GsCRobustesse_Erreurs_MessageContientLigneEtColonneLf() {
    var configuration = new GsCConfiguration();

    FormatException exception = Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Nom ~> \"OK\";\n\n@"));

    Assert.Contains("Ligne 3, colonne 1", exception.Message);
  }

  [Fact(DisplayName = "GsC Robustesse | Erreurs | Message Contient Ligne Et Colonne CRLF")]
  public void GsCRobustesse_Erreurs_MessageContientLigneEtColonneCrlf() {
    var configuration = new GsCConfiguration();

    FormatException exception = Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Nom ~> \"OK\";\r\n@"));

    Assert.Contains("Ligne 2, colonne 1", exception.Message);
  }

  [Fact(DisplayName = "GsC Robustesse | Parseur | Refuse Nombre Invalide")]
  public void GsCRobustesse_Parseur_RefuseNombreInvalide() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Valeur ~> -;"));
  }

  [Fact(DisplayName = "GsC Robustesse | Parseur | Refuse Virgule Finale Dans Liste")]
  public void GsCRobustesse_Parseur_RefuseVirguleFinaleDansListe() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Langues ~> { \"fr\", };"));
  }

  [Fact(DisplayName = "GsC Robustesse | Parseur | Refuse Virgule Finale Dans Tableau")]
  public void GsCRobustesse_Parseur_RefuseVirguleFinaleDansTableau() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Resolution ~> [ 1920, ];"));
  }

  [Fact(DisplayName = "GsC Robustesse | Parseur | Refuse Valeurs Sans Virgule Dans Liste")]
  public void GsCRobustesse_Parseur_RefuseValeursSansVirguleDansListe() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Langues ~> { \"fr\" \"en\" };"));
  }

  [Fact(DisplayName = "GsC Robustesse | Objets Vides | Analyse Et Formate")]
  public void GsCRobustesse_ObjetsVides_AnalyseEtFormate() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("Options ~> <>;");
    string texte = configuration.Formater(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Empty(Assert.IsType<ObjetGsC>(donnees.ProprieteGlobales.ObtenirValeur("Options").Objet).Proprietes);
    Assert.Empty(Assert.IsType<ObjetGsC>(relu.ProprieteGlobales.ObtenirValeur("Options").Objet).Proprietes);
  }

  [Fact(DisplayName = "GsC Robustesse | Echappements | Supporte Retour Chariot Et Apostrophe")]
  public void GsCRobustesse_Echappements_SupporteRetourChariotEtApostrophe() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("Texte ~> 'Ligne1\\rLigne2\\\'Fin';");

    Assert.Equal("Ligne1\rLigne2'Fin", donnees.ProprieteGlobales.ObtenirValeur("Texte").Chaine);
  }

  [Fact(DisplayName = "GsC Robustesse | Clone Section | Copie Les Commentaires")]
  public void GsCRobustesse_CloneSection_CopieLesCommentaires() {
    SectionGsC section = new("Application");
    section.Commentaire.Add("Commentaire section");
    section.Ajouter("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));

    SectionGsC clone = new(section);
    clone.Commentaire.Add("Commentaire clone");
    clone["Nom"] = ValeurGsC.DepuisChaine("Clone");

    Assert.Single(section.Commentaire);
    Assert.Equal(2, clone.Commentaire.Count);
    Assert.Contains("Commentaire section", clone.Commentaire);
    Assert.Equal("Galactic-Shrine", section["Nom"].Chaine);
    Assert.Equal("Clone", clone["Nom"].Chaine);
  }

  [Fact(DisplayName = "GsC Robustesse | Clone Donnees | Conserve Les Commentaires De Section")]
  public void GsCRobustesse_CloneDonnees_ConserveLesCommentairesDeSection() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
# Commentaire section
<{Application}>
Nom ~> "Galactic-Shrine";
""");

    DonneesGsC clone = donnees.CloneEnProfondeur();

    Assert.Contains("Commentaire section", clone["Application"].Commentaire);
    Assert.NotSame(donnees["Application"].Commentaire, clone["Application"].Commentaire);
  }

  [Fact(DisplayName = "GsC Robustesse | Cryptage | Dechiffre Contenu Chiffre Avec Extension Claire")]
  public void GsCRobustesse_Cryptage_DechiffreContenuChiffreAvecExtensionClaire() {
    var configurationEcriture = new GsCConfiguration();
    configurationEcriture.Configuration.Cryptage.EstActif = true;
    configurationEcriture.Configuration.Cryptage.MotDePasse = "Mot-De-Passe-Test";
    configurationEcriture.Configuration.Cryptage.Iterations = 1000;

    var configurationLecture = new GsCConfiguration();
    configurationLecture.Configuration.Cryptage.MotDePasse = "Mot-De-Passe-Test";
    configurationLecture.Configuration.Cryptage.Iterations = 1000;

    string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + Fichier.Extension["Gs"][0]);

    try {
      DonneesGsC donnees = configurationEcriture.Analyse("Nom ~> \"Galactic-Shrine\";");
      configurationEcriture.Sauvegarder(chemin, donnees);

      DonneesGsC relu = configurationLecture.Ouvrir(chemin);

      Assert.StartsWith("GSCC:1", File.ReadAllText(chemin));
      Assert.Equal("Galactic-Shrine", relu.ProprieteGlobales.ObtenirValeur("Nom").Chaine);
    }
    finally {
      if(File.Exists(chemin)) {
        File.Delete(chemin);
      }
    }
  }

  [Fact(DisplayName = "GsC Robustesse | Cryptage | Dechiffrer Base64 Invalide Leve Format Exception")]
  public void GsCRobustesse_Cryptage_DechiffrerBase64Invalide_LeveFormatException() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test" };

    Assert.ThrowsAny<FormatException>(() => CryptageGsC.Dechiffrer("GSCC:1\n!!!!", options));
  }

  [Fact(DisplayName = "GsC Robustesse | Cryptage | Dechiffrer Paquet Modifie Leve Cryptographic Exception")]
  public void GsCRobustesse_Cryptage_DechiffrerPaquetModifie_LeveCryptographicException() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test", Iterations = 1000 };
    string contenuChiffre = CryptageGsC.Chiffrer("Nom ~> \"Galactic-Shrine\";", options);
    string data = LireChampGsCc(Contenu: contenuChiffre, Nom: "DATA");
    byte[] paquet = Convert.FromBase64String(data);
    paquet[^1] ^= 0xFF;
    string contenuCorrompu = RemplacerChampGsCc(Contenu: contenuChiffre, Nom: "DATA", Valeur: Convert.ToBase64String(paquet));

    Assert.ThrowsAny<CryptographicException>(() => CryptageGsC.Dechiffrer(contenuCorrompu, options));
  }

  [Fact(DisplayName = "GsC Robustesse | Cryptage | Chiffrer Null Revient A Chaine Vide")]
  public void GsCRobustesse_Cryptage_ChiffrerNull_RevientAChaineVide() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test", Iterations = 1000 };

    string contenuChiffre = CryptageGsC.Chiffrer(null!, options);
    string contenuClair = CryptageGsC.Dechiffrer(contenuChiffre, options);

    Assert.Equal(string.Empty, contenuClair);
  }

  [Fact(DisplayName = "GsC Robustesse | Options Cryptage | Extension Cryptee Personnalisee")]
  public void GsCRobustesse_OptionsCryptage_ExtensionCrypteePersonnalisee() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.Cryptage.ExtensionCryptee = ".gscx";

    Assert.True(configuration.EstUnFichierCrypte("config.gscx"));
    Assert.True(configuration.EstUnFichierCrypte("config.GSCX"));
    Assert.False(configuration.EstUnFichierCrypte("config.GsCc"));
  }

  [Fact(DisplayName = "GsC Robustesse | Fichier | Ouvrir Fichier Inexistant Leve File Not Found Exception")]
  public void GsCRobustesse_Fichier_OuvrirFichierInexistant_LeveFileNotFoundException() {
    var configuration = new GsCConfiguration();
    string dossier = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    string chemin = Path.Combine(dossier, "config.GsC");

    try {
      Directory.CreateDirectory(dossier);

      Assert.Throws<FileNotFoundException>(() => configuration.Ouvrir(chemin));
    }
    finally {
      if(Directory.Exists(dossier)) {
        Directory.Delete(dossier, recursive: true);
      }
    }
  }

  [Fact(DisplayName = "GsC Robustesse | Fichier | Ouvrir Dossier Inexistant Leve Directory Not Found Exception")]
  public void GsCRobustesse_Fichier_OuvrirDossierInexistant_LeveDirectoryNotFoundException() {
    var configuration = new GsCConfiguration();
    string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "config.GsC");

    Assert.Throws<DirectoryNotFoundException>(() => configuration.Ouvrir(chemin));
  }


  private static string LireChampGsCc(string Contenu, string Nom) {
    foreach(string ligne in Contenu.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n')) {
      if(ligne.StartsWith(Nom + ":", StringComparison.OrdinalIgnoreCase)) {
        return ligne[(Nom.Length + 1)..].Trim();
      }
    }

    throw new InvalidOperationException("Champ absent : " + Nom);
  }

  private static string RemplacerChampGsCc(string Contenu, string Nom, string Valeur) {
    string[] lignes = Contenu.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');

    for(int i = 0; i < lignes.Length; i++) {
      if(lignes[i].StartsWith(Nom + ":", StringComparison.OrdinalIgnoreCase)) {
        lignes[i] = Nom + ":" + Valeur;
      }
    }

    return string.Join("\n", lignes);
  }

}
