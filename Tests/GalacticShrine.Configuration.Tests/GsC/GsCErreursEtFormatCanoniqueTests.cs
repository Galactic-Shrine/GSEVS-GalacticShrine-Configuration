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
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCErreursEtFormatCanoniqueTests {

  [Fact(DisplayName = "GsC | Erreur Riche | Exception Contient Code Ligne Colonne Et Extrait")]
  public void GsC_ErreurRiche_ExceptionContientCodeLigneColonneEtExtrait() {
    var configuration = new GsCConfiguration();

    AnalyseGsCException exception = Assert.Throws<AnalyseGsCException>(() => configuration.Analyse("Nom ~> \"OK\";\n@"));

    Assert.Equal(CodeErreurGsC.CaractereInattendu, exception.Code);
    Assert.Equal("GSC1001", exception.CodeTexte);
    Assert.Equal(2, exception.Ligne);
    Assert.Equal(1, exception.Colonne);
    Assert.Equal("@", exception.Extrait);
  }

  [Fact(DisplayName = "GsC | Erreur Riche | Essayer Analyser Retourne Resultat Sans Exception")]
  public void GsC_ErreurRiche_EssayerAnalyserRetourneResultatSansException() {
    var configuration = new GsCConfiguration();

    ResultatAnalyseGsC resultat = configuration.EssayerAnalyser("Nom ~> ;");

    Assert.False(resultat.EstValide);
    Assert.Single(resultat.Erreurs);
    Assert.Equal(CodeErreurGsC.ValeurAttendue, Assert.IsType<ErreurGsC>(resultat.PremiereErreur).Code);
    Assert.Equal(1, Assert.IsType<ErreurGsC>(resultat.PremiereErreur).Ligne);
    Assert.Equal("Nom ~> ;", Assert.IsType<ErreurGsC>(resultat.PremiereErreur).Extrait);
  }

  [Fact(DisplayName = "GsC | Format Canonique | Produit LF Indentation Et Texte Relisible")]
  public void GsC_FormatCanonique_ProduitLfIndentationEtTexteRelisible() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = new();
    donnees.ProprieteGlobales.Ajouter("Version", ValeurGsC.DepuisEntier(1));

    SectionGsC section = new("Application");
    section.Commentaire.Add("Commentaire section");
    section.Ajouter("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));

    ObjetGsC objet = new();
    objet.Ajouter("Largeur", ValeurGsC.DepuisEntier(1280));
    objet.Ajouter("Hauteur", ValeurGsC.DepuisEntier(720));
    section.Ajouter("Fenetre", ValeurGsC.DepuisObjet(objet));
    donnees.AjouterSection(section);

    string texte = configuration.FormaterCanonique(donnees);
    DonneesGsC relu = configuration.Analyse(texte);

    Assert.Contains("\n\n# Commentaire section\n<{Application}>\n", texte);
    Assert.Contains("Fenetre ~> <\n  Largeur ~> 1280;\n  Hauteur ~> 720;\n>;\n", texte);
    Assert.DoesNotContain("\r\n", texte);
    Assert.Equal("Galactic-Shrine", relu["Application"]["Nom"].Chaine);
  }

  [Fact(DisplayName = "GsC | Format Canonique | Accepte Indentation Par Tabulation")]
  public void GsC_FormatCanonique_AccepteIndentationParTabulation() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.UtiliserTabulationPourIndentationCanonique();

    DonneesGsC donnees = new();
    SectionGsC section = new("Application");
    ObjetGsC objet = new();
    objet.Ajouter("Largeur", ValeurGsC.DepuisEntier(1920));
    objet.Ajouter("Hauteur", ValeurGsC.DepuisEntier(1080));
    section.Ajouter("Fenetre", ValeurGsC.DepuisObjet(objet));
    donnees.AjouterSection(section);

    string texte = configuration.FormaterCanonique(donnees);

    Assert.Contains("Fenetre ~> <\n\tLargeur ~> 1920;\n\tHauteur ~> 1080;\n>;\n", texte);
    Assert.DoesNotContain("\r\n", texte);
  }

  [Fact(DisplayName = "GsC | Format Canonique | Refuse Indentation Non Espace Non Tabulation")]
  public void GsC_FormatCanonique_RefuseIndentationNonEspaceNonTabulation() {
    var configuration = new GsCConfiguration();

    Assert.Throws<ArgumentException>(() => configuration.Configuration.IndentationCanonique = "--");
  }


  [Fact(DisplayName = "GsC | Erreur Riche | Analyse Respecte Option Sans Exception")]
  public void GsC_ErreurRiche_AnalyseRespecteOptionSansException() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.LancerDesExceptionsEnCasDerreur = false;

    DonneesGsC donnees = configuration.Analyse("Nom ~> ;");
    ResultatAnalyseGsC resultat = configuration.EssayerAnalyser("Nom ~> ;");

    Assert.Empty(donnees.Sections);
    Assert.False(resultat.EstValide);
    Assert.Equal(CodeErreurGsC.ValeurAttendue, Assert.IsType<ErreurGsC>(resultat.PremiereErreur).Code);
  }

}
