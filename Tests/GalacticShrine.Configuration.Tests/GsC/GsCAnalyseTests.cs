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

public sealed class GsCAnalyseTests {

  [Fact(DisplayName = "GsC | Analyse | Lit Proprietes Globales Sections Listes Tableaux Et Objets")]
  public void GsC_Analyse_LitProprietesGlobalesSectionsListesTableauxEtObjets() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
Version ~> 1;

<{Application}>
Nom ~> "Galactic-Shrine";
Theme ~> "Sombre";
Langues ~> { "fr", "en" };
Resolution ~> [ 1920, 1080 ];
Fenetre ~> <
  Largeur ~> 1280;
  Hauteur ~> 720;
  PleinEcran ~> false;
>;
""");

    Assert.Equal(1, donnees.ProprieteGlobales.ObtenirValeur("Version").EnEntier());
    Assert.True(donnees.ContientSection("Application"));

    SectionGsC section = donnees.ObtenirSection("Application");
    Assert.Equal("Galactic-Shrine", section.ObtenirValeur("Nom").EnChaine());
    Assert.Equal("Sombre", section.ObtenirValeur("Theme").EnChaine());
    Assert.Equal(2, Assert.IsType<ListeGsC>(section.ObtenirValeur("Langues").EnListe()).Count);
    Assert.Equal(2, Assert.IsType<TableauGsC>(section.ObtenirValeur("Resolution").EnTableau()).Count);
    Assert.Equal(1920, Assert.IsType<TableauGsC>(section.ObtenirValeur("Resolution").EnTableau())[0].EnEntier());
    Assert.Equal(1280, Assert.IsType<ObjetGsC>(section.ObtenirValeur("Fenetre").EnObjet()).ObtenirValeur("Largeur").EnEntier());
    Assert.False(Assert.IsType<ObjetGsC>(section.ObtenirValeur("Fenetre").EnObjet()).ObtenirValeur("PleinEcran").EnBooleen());
  }

  [Fact(DisplayName = "GsC | Analyse TextReader | Lit Le Contenu")]
  public void GsC_AnalyseTextReader_LitLeContenu() {
    var configuration = new GsCConfiguration();

    using StringReader lecteur = new("<{Application}>\nNom ~> \"Galactic-Shrine\";\n");
    DonneesGsC donnees = configuration.Analyse(lecteur);

    Assert.Equal("Galactic-Shrine", donnees["Application"].ObtenirValeur("Nom").EnChaine());
  }

  [Fact(DisplayName = "GsC | Analyse TextReader Null | Leve Argument Null Exception")]
  public void GsC_AnalyseTextReaderNull_LeveArgumentNullException() {
    var configuration = new GsCConfiguration();

    Assert.Throws<ArgumentNullException>(() => configuration.Analyse((TextReader)null!));
  }

  [Fact(DisplayName = "GsC | Analyse Vide | Retourne Des Donnees Vides")]
  public void GsC_AnalyseVide_RetourneDesDonneesVides() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse(string.Empty);

    Assert.Empty(donnees.ProprieteGlobales.Proprietes);
    Assert.Empty(donnees.Sections);
  }

  [Fact(DisplayName = "GsC | Avec Commentaires | Attache Les Commentaires Aux Sections Et Proprietes")]
  public void GsC_AvecCommentaires_AttacheLesCommentairesAuxSectionsEtProprietes() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
# Commentaire globale
Version ~> 1;
# Commentaire section
<{Application}>
# Commentaire propriete
Nom ~> "Galactic-Shrine";
""");

    Assert.Contains("Commentaire globale", donnees.ProprieteGlobales.ObtenirPropriete("Version").Commentaire);
    Assert.Contains("Commentaire section", donnees.ObtenirSection("Application").Commentaire);
    Assert.Contains("Commentaire propriete", donnees.ObtenirSection("Application").ObtenirPropriete("Nom").Commentaire);
  }

  [Fact(DisplayName = "GsC | Avec Analyse Commentaires Desactivee | Ne Stocke Pas Les Commentaires")]
  public void GsC_AvecAnalyseCommentairesDesactivee_NeStockePasLesCommentaires() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.AnalyseDesCommentaires = false;

    DonneesGsC donnees = configuration.Analyse("""
# Commentaire globale
Version ~> 1;
# Commentaire section
<{Application}>
# Commentaire propriete
Nom ~> "Galactic-Shrine";
""");

    Assert.Empty(donnees.ProprieteGlobales.ObtenirPropriete("Version").Commentaire);
    Assert.Empty(donnees.ObtenirSection("Application").Commentaire);
    Assert.Empty(donnees.ObtenirSection("Application").ObtenirPropriete("Nom").Commentaire);
  }

  [Fact(DisplayName = "GsC | Avec Section Dupliquee Et Configuration Par Defaut | Leve Invalid Operation Exception")]
  public void GsC_AvecSectionDupliqueeEtConfigurationParDefaut_LeveInvalidOperationException() {
    var configuration = new GsCConfiguration();

    Assert.Throws<InvalidOperationException>(() => configuration.Analyse("""
<{Application}>
Nom ~> "A";
<{Application}>
Nom ~> "B";
"""));
  }

  [Fact(DisplayName = "GsC | Avec Section Dupliquee Autorisee | Conserve La Derniere Section")]
  public void GsC_AvecSectionDupliqueeAutorisee_ConserveLaDerniereSection() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.AutoriserLesSectionsDupliquees = true;

    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "A";
<{Application}>
Nom ~> "B";
""");

    Assert.Single(donnees.Sections);
    Assert.Equal("B", donnees.ObtenirSection("Application").ObtenirValeur("Nom").EnChaine());
  }

  [Fact(DisplayName = "GsC | Avec Propriete Dupliquee Et Configuration Par Defaut | Leve Invalid Operation Exception")]
  public void GsC_AvecProprieteDupliqueeEtConfigurationParDefaut_LeveInvalidOperationException() {
    var configuration = new GsCConfiguration();

    Assert.Throws<InvalidOperationException>(() => configuration.Analyse("""
<{Application}>
Nom ~> "A";
Nom ~> "B";
"""));
  }

  [Fact(DisplayName = "GsC | Avec Propriete Dupliquee Autorisee | Conserve La Derniere Valeur")]
  public void GsC_AvecProprieteDupliqueeAutorisee_ConserveLaDerniereValeur() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.AutoriserLesProprietesDupliquees = true;

    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "A";
Nom ~> "B";
""");

    Assert.Equal("B", donnees.ObtenirSection("Application").ObtenirValeur("Nom").EnChaine());
  }

  [Fact(DisplayName = "GsC | Avec Cle Sans Section Interdite | Leve Format Exception")]
  public void GsC_AvecCleSansSectionInterdite_LeveFormatException() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.AutoriserLesClesSansSection = false;

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("Version ~> 1;\n"));
  }

  [Fact(DisplayName = "GsC | Avec Insensible ALa Casse | Recherche Sections Proprietes Et Objets Sans Meme Casse")]
  public void GsC_AvecInsensibleALaCasse_RechercheSectionsProprietesEtObjetsSansMemeCasse() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.InsensibleA_LaCasse = true;

    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Galactic-Shrine";
Fenetre ~> <
  Largeur ~> 1280;
>;
""");

    Assert.True(donnees.ContientSection("application"));
    Assert.Equal("Galactic-Shrine", donnees["application"].ObtenirValeur("nom").EnChaine());
    Assert.Equal(1280, Assert.IsType<ObjetGsC>(donnees["APPLICATION"].ObtenirValeur("FENETRE").EnObjet()).ObtenirValeur("largeur").EnEntier());
  }

  [Fact(DisplayName = "GsC | Analyse | Refuse Ancienne Syntaxe Objet Avec Section")]
  public void GsC_Analyse_RefuseAncienneSyntaxeObjetAvecSection() {
    var configuration = new GsCConfiguration();

    Assert.ThrowsAny<FormatException>(() => configuration.Analyse("""
<{Application}>
Fenetre ~> <{
  Largeur ~> 1280;
}>;
"""));
  }

  [Fact(DisplayName = "GsC | Analyse | Lit Les Sous Sections Avec Chemin Explicite")]
  public void GsC_Analyse_LitLesSousSectionsAvecCheminExplicite() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Mon Application";

<{Application::Params}>
Theme ~> "Sombre";
Langue ~> "fr";

<{Application::Params::Avance}>
Mode ~> "Expert";

<{Application2}>
Nom ~> "Mon Application 2";
""");

    Assert.True(donnees.ContientSection("Application"));
    Assert.True(donnees.ContientSection("Application::Params"));
    Assert.True(donnees.ContientSection("Application::Params::Avance"));
    Assert.True(donnees.ContientSection("Application2"));
    Assert.Equal(2, donnees.Sections.Count);

    SectionGsC application = donnees.ObtenirSection("Application");
    SectionGsC paramsSection = application.ObtenirSection("Params");
    SectionGsC avance = paramsSection.ObtenirSection("Avance");

    Assert.Equal("Mon Application", application.ObtenirValeur("Nom").EnChaine());
    Assert.Equal("Sombre", paramsSection.ObtenirValeur("Theme").EnChaine());
    Assert.Equal("fr", donnees.ObtenirSection("Application::Params").ObtenirValeur("Langue").EnChaine());
    Assert.Equal("Expert", avance.ObtenirValeur("Mode").EnChaine());
    Assert.Equal("Mon Application 2", donnees.ObtenirSection("Application2").ObtenirValeur("Nom").EnChaine());
  }

  [Fact(DisplayName = "GsC | Analyse | Lit Les Sous Sections Avec Indentation")]
  public void GsC_Analyse_LitLesSousSectionsAvecIndentation() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Mon Application";

  <{Params}>
  Theme ~> "Sombre";
  Langue ~> "fr";

    <{Avance}>
    Mode ~> "Expert";

<{Application2}>
Nom ~> "Mon Application 2";
""");

    Assert.True(donnees.ContientSection("Application::Params"));
    Assert.True(donnees.ContientSection("Application::Params::Avance"));
    Assert.True(donnees.ContientSection("Application2"));
    Assert.Equal(2, donnees.Sections.Count);

    Assert.Equal("Sombre", donnees.ObtenirSection("Application").ObtenirSection("Params").ObtenirValeur("Theme").EnChaine());
    Assert.Equal("fr", donnees.ObtenirSection("Application::Params").ObtenirValeur("Langue").EnChaine());
    Assert.Equal("Expert", donnees.ObtenirSection("Application::Params::Avance").ObtenirValeur("Mode").EnChaine());
    Assert.Equal("Mon Application 2", donnees.ObtenirSection("Application2").ObtenirValeur("Nom").EnChaine());
  }

  [Fact(DisplayName = "GsC | Analyse | Sous Sections Explicites Et Indentees Sont Equivalentes")]
  public void GsC_Analyse_SousSectionsExplicitesEtIndenteesSontEquivalentes() {
    var configuration = new GsCConfiguration();

    DonneesGsC explicite = configuration.Analyse("""
<{Application}>
Nom ~> "Mon Application";

<{Application::Params}>
Theme ~> "Sombre";

<{Application::Params::Avance}>
Mode ~> "Expert";
""");

    DonneesGsC indentee = configuration.Analyse("""
<{Application}>
Nom ~> "Mon Application";

  <{Params}>
  Theme ~> "Sombre";

    <{Avance}>
    Mode ~> "Expert";
""");

    Assert.Equal(
      explicite.ObtenirSection("Application::Params").ObtenirValeur("Theme").EnChaine(),
      indentee.ObtenirSection("Application::Params").ObtenirValeur("Theme").EnChaine());

    Assert.Equal(
      explicite.ObtenirSection("Application::Params::Avance").ObtenirValeur("Mode").EnChaine(),
      indentee.ObtenirSection("Application::Params::Avance").ObtenirValeur("Mode").EnChaine());
  }

  [Fact(DisplayName = "GsC | Analyse | Les Proprietes Reviennent Au Parent Avec L Indentation")]
  public void GsC_Analyse_LesProprietesReviennentAuParentAvecLIndentation() {
    var configuration = new GsCConfiguration();

    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Mon Application";

  <{Params}>
  Theme ~> "Sombre";

Langue ~> "fr";
""");

    Assert.Equal("fr", donnees.ObtenirSection("Application").ObtenirValeur("Langue").EnChaine());
    Assert.Equal("Sombre", donnees.ObtenirSection("Application::Params").ObtenirValeur("Theme").EnChaine());
    Assert.False(donnees.ObtenirSection("Application::Params").Contient("Langue"));
  }
}
