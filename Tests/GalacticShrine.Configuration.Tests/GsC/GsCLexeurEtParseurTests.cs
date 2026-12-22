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

using GalacticShrine.Configuration.Analyseur.GsC;
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Enumeration.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCLexeurEtParseurTests {

  [Fact(DisplayName = "Lexeur GsC | Analyser | Produit Les Jetons D Une Section")]
  public void LexeurGsC_Analyser_ProduitLesJetonsDUneSection() {
    LexeurGsC lexeur = new("<{Application}>\nNom ~> \"Galactic-Shrine\";\n", new SchemaGsC());

    List<JetonGsC> jetons = lexeur.Analyser();

    Assert.Equal(TypeJetonGsC.DebutSection, jetons[0].Type);
    Assert.Equal(TypeJetonGsC.Identifiant, jetons[1].Type);
    Assert.Equal("Application", jetons[1].Texte);
    Assert.Equal(TypeJetonGsC.FinSection, jetons[2].Type);
    Assert.Equal(TypeJetonGsC.Identifiant, jetons[3].Type);
    Assert.Equal(TypeJetonGsC.Attribution, jetons[4].Type);
    Assert.Equal(TypeJetonGsC.Chaine, jetons[5].Type);
    Assert.Equal("Galactic-Shrine", jetons[5].Texte);
    Assert.Equal(TypeJetonGsC.FinInstruction, jetons[6].Type);
    Assert.Equal(TypeJetonGsC.FinDeFichier, jetons[^1].Type);
  }

  [Fact(DisplayName = "Lexeur GsC | Analyser | Produit Les Jetons De Valeurs Speciales")]
  public void LexeurGsC_Analyser_ProduitLesJetonsDeValeursSpeciales() {
    LexeurGsC lexeur = new("A ~> true; B ~> faux; C ~> null; D ~> 1.5;", new SchemaGsC());

    List<JetonGsC> jetons = lexeur.Analyser();

    Assert.Contains(jetons, jeton => jeton.Type == TypeJetonGsC.Booleen && jeton.Texte == "true");
    Assert.Contains(jetons, jeton => jeton.Type == TypeJetonGsC.Booleen && jeton.Texte == "false");
    Assert.Contains(jetons, jeton => jeton.Type == TypeJetonGsC.Nul && jeton.Texte == "null");
    Assert.Contains(jetons, jeton => jeton.Type == TypeJetonGsC.Nombre && jeton.Texte == "1.5");
  }

  [Fact(DisplayName = "Lexeur GsC | Commentaire | Produit Un Jeton Commentaire")]
  public void LexeurGsC_Commentaire_ProduitUnJetonCommentaire() {
    LexeurGsC lexeur = new("# Commentaire\nNom ~> \"Galactic\";", new SchemaGsC());

    List<JetonGsC> jetons = lexeur.Analyser();

    Assert.Equal(TypeJetonGsC.Commentaire, jetons[0].Type);
    Assert.Equal("Commentaire", jetons[0].Texte);
    Assert.Equal(1, jetons[0].Ligne);
    Assert.Equal(1, jetons[0].Colonne);
  }

  [Fact(DisplayName = "Lexeur GsC | Identifiant | Accepte Caracteres Officiels")]
  public void LexeurGsC_Identifiant_AccepteCaracteresOfficiels() {
    LexeurGsC lexeur = new("Cle-1.Test:/Chemin ~> 1;", new SchemaGsC());

    List<JetonGsC> jetons = lexeur.Analyser();

    Assert.Equal("Cle-1.Test:/Chemin", jetons[0].Texte);
  }

  [Fact(DisplayName = "Lexeur GsC | Caractere Inattendu | Leve Format Exception")]
  public void LexeurGsC_CaractereInattendu_LeveFormatException() {
    LexeurGsC lexeur = new("@", new SchemaGsC());

    Assert.ThrowsAny<FormatException>(() => lexeur.Analyser());
  }

  [Fact(DisplayName = "Lexeur GsC | Chaine Non Terminee | Leve Format Exception")]
  public void LexeurGsC_ChaineNonTerminee_LeveFormatException() {
    LexeurGsC lexeur = new("Nom ~> \"Galactic", new SchemaGsC());

    Assert.ThrowsAny<FormatException>(() => lexeur.Analyser());
  }

  [Fact(DisplayName = "Parseur GsC | Attribution Manquante | Leve Format Exception")]
  public void ParseurGsC_AttributionManquante_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Nom \"Galactic\";"));
  }

  [Fact(DisplayName = "Parseur GsC | Fin Instruction Manquante | Leve Format Exception")]
  public void ParseurGsC_FinInstructionManquante_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Nom ~> \"Galactic\""));
  }

  [Fact(DisplayName = "Parseur GsC | Valeur Manquante | Leve Format Exception")]
  public void ParseurGsC_ValeurManquante_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Nom ~> ;"));
  }

  [Fact(DisplayName = "Parseur GsC | Fin Liste Manquante | Leve Format Exception")]
  public void ParseurGsC_FinListeManquante_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Langues ~> { \"fr\", \"en\";"));
  }

  [Fact(DisplayName = "Parseur GsC | Fin Tableau Manquante | Leve Format Exception")]
  public void ParseurGsC_FinTableauManquante_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Resolution ~> [ 1920, 1080;"));
  }

  [Fact(DisplayName = "Parseur GsC | Fin Objet Manquante | Leve Format Exception")]
  public void ParseurGsC_FinObjetManquante_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Fenetre ~> < Largeur ~> 1280; ;"));
  }

  [Fact(DisplayName = "Parseur GsC | Nom Section Manquant | Leve Format Exception")]
  public void ParseurGsC_NomSectionManquant_LeveFormatException() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("<{}>"));
  }

  [Fact(DisplayName = "Parseur GsC | Commentaires Dans Liste Et Tableau | Ignore Les Commentaires")]
  public void ParseurGsC_CommentairesDansListeEtTableau_IgnoreLesCommentaires() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
Langues ~> {
  # Commentaire
  "fr",
  "en"
};
Resolution ~> [
  # Commentaire
  1920,
  1080
];
""");

    Assert.Equal("fr", donnees.ProprieteGlobales["Langues"][0].Chaine);
    Assert.Equal("en", donnees.ProprieteGlobales["Langues"][1].Chaine);
    Assert.Equal(1920, donnees.ProprieteGlobales["Resolution"][0].Entier);
    Assert.Equal(1080, donnees.ProprieteGlobales["Resolution"][1].Entier);
  }
}
