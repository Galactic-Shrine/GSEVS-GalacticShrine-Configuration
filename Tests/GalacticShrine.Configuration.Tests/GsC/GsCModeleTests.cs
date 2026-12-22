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
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Enumeration.Configuration;
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCModeleTests {

  [Fact(DisplayName = "Donnees GsC | Constructeur | Initialise Collections Schema Et Configuration")]
  public void DonneesGsC_Constructeur_InitialiseCollectionsSchemaEtConfiguration() {
    DonneesGsC donnees = new();

    Assert.NotNull(donnees.Schema);
    Assert.NotNull(donnees.Configuration);
    Assert.NotNull(donnees.ProprieteGlobales);
    Assert.Empty(donnees.Sections);
  }

  [Fact(DisplayName = "Donnees GsC | Ajouter Section | Ajoute Et Recherche Une Section")]
  public void DonneesGsC_AjouterSection_AjouteEtRechercheUneSection() {
    DonneesGsC donnees = new();
    SectionGsC section = new("Application");
    section.Ajouter("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));

    donnees.AjouterSection(section);

    Assert.True(donnees.ContientSection("Application"));
    Assert.Same(section, donnees.ObtenirSection("Application"));
    Assert.Equal("Galactic-Shrine", donnees["Application"].ObtenirValeur("Nom").Chaine);
  }

  [Fact(DisplayName = "Donnees GsC | Ajouter Section Sans Remplacer | Leve Invalid Operation Exception")]
  public void DonneesGsC_AjouterSectionSansRemplacer_LeveInvalidOperationException() {
    DonneesGsC donnees = new();
    donnees.AjouterSection(new SectionGsC("Application"));

    Assert.Throws<InvalidOperationException>(() => donnees.AjouterSection(new SectionGsC("Application"), Remplacer: false));
  }

  [Fact(DisplayName = "Donnees GsC | Ajouter Section Avec Remplacement | Remplace La Section")]
  public void DonneesGsC_AjouterSectionAvecRemplacement_RemplaceLaSection() {
    DonneesGsC donnees = new();
    SectionGsC premiere = new("Application");
    premiere.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));
    SectionGsC seconde = new("Application");
    seconde.Ajouter("Nom", ValeurGsC.DepuisChaine("B"));

    donnees.AjouterSection(premiere);
    donnees.AjouterSection(seconde, Remplacer: true);

    Assert.Single(donnees.Sections);
    Assert.Equal("B", donnees.ObtenirSection("Application").ObtenirValeur("Nom").Chaine);
  }

  [Fact(DisplayName = "Donnees GsC | Effacer | Vide Globales Et Sections")]
  public void DonneesGsC_Effacer_VideGlobalesEtSections() {
    DonneesGsC donnees = new();
    donnees.ProprieteGlobales.Ajouter("Version", ValeurGsC.DepuisEntier(1));
    donnees.AjouterSection(new SectionGsC("Application"));

    donnees.Effacer();

    Assert.Empty(donnees.ProprieteGlobales.Proprietes);
    Assert.Empty(donnees.Sections);
  }



  [Fact(DisplayName = "Donnees GsC | Effacer Commentaires | Conserve Les Donnees")]
  public void DonneesGsC_EffacerCommentaires_ConserveLesDonnees() {
    DonneesGsC donnees = new();
    ProprieteGsC globale = new("Version", ValeurGsC.DepuisEntier(1));
    globale.Commentaire.Add("Commentaire global");
    donnees.ProprieteGlobales.Ajouter(globale);

    SectionGsC section = new("Application");
    section.Commentaire.Add("Commentaire section");
    ProprieteGsC propriete = new("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));
    propriete.Commentaire.Add("Commentaire propriete");
    section.Ajouter(propriete);
    donnees.AjouterSection(section);

    donnees.Effacer(Effacement.Commentaires);

    Assert.Single(donnees.ProprieteGlobales.Proprietes);
    Assert.Single(donnees.Sections);
    Assert.Empty(donnees.ProprieteGlobales.ObtenirPropriete("Version").Commentaire);
    Assert.Empty(donnees["Application"].Commentaire);
    Assert.Empty(donnees["Application"].ObtenirPropriete("Nom").Commentaire);
    Assert.Equal("Galactic-Shrine", donnees["Application"]["Nom"].Chaine);
  }

  [Fact(DisplayName = "Section GsC | Effacer Proprietes | Conserve Commentaire Et Vide Donnees")]
  public void SectionGsC_EffacerProprietes_ConserveCommentaireEtVideDonnees() {
    SectionGsC section = new("Application");
    section.Commentaire.Add("Commentaire section");
    section.Ajouter("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));
    section.AjouterSection(new SectionGsC("Params"));

    section.Effacer(Effacement.Proprietes);

    Assert.Single(section.Commentaire);
    Assert.Empty(section.Proprietes);
    Assert.Empty(section.SousSections);
    Assert.False(section.ContientSection("Params"));
  }

  [Fact(DisplayName = "Donnees GsC | Clone En Profondeur | Ne Partage Pas Les Collections")]
  public void DonneesGsC_CloneEnProfondeur_NePartagePasLesCollections() {
    DonneesGsC donnees = new();
    donnees.ProprieteGlobales.Ajouter("Version", ValeurGsC.DepuisEntier(1));
    SectionGsC section = new("Application");
    section.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));
    donnees.AjouterSection(section);

    DonneesGsC clone = donnees.CloneEnProfondeur();
    clone.ProprieteGlobales["Version"] = ValeurGsC.DepuisEntier(2);
    clone["Application"]["Nom"] = ValeurGsC.DepuisChaine("B");

    Assert.Equal(1, donnees.ProprieteGlobales.ObtenirValeur("Version").Entier);
    Assert.Equal("A", donnees["Application"].ObtenirValeur("Nom").Chaine);
    Assert.Equal(2, clone.ProprieteGlobales.ObtenirValeur("Version").Entier);
    Assert.Equal("B", clone["Application"].ObtenirValeur("Nom").Chaine);
  }

  [Fact(DisplayName = "Objet GsC | Ajouter Obtenir Et Remplacer | Fonctionne")]
  public void ObjetGsC_AjouterObtenirEtRemplacer_Fonctionne() {
    ObjetGsC objet = new();

    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));
    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("B"));

    Assert.True(objet.Contient("Nom"));
    Assert.Equal("B", objet.ObtenirValeur("Nom").Chaine);
    Assert.Equal("B", objet["Nom"].Chaine);
  }

  [Fact(DisplayName = "Objet GsC | Ajouter Sans Remplacer | Leve Invalid Operation Exception")]
  public void ObjetGsC_AjouterSansRemplacer_LeveInvalidOperationException() {
    ObjetGsC objet = new();
    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));

    Assert.Throws<InvalidOperationException>(() => objet.Ajouter("Nom", ValeurGsC.DepuisChaine("B"), Remplacer: false));
  }

  [Fact(DisplayName = "Objet GsC | Clone En Profondeur | Clone Les Proprietes")]
  public void ObjetGsC_CloneEnProfondeur_CloneLesProprietes() {
    ObjetGsC objet = new();
    ObjetGsC enfant = new();
    enfant.Ajouter("Largeur", ValeurGsC.DepuisEntier(1280));
    objet.Ajouter("Fenetre", ValeurGsC.DepuisObjet(enfant));

    ObjetGsC clone = objet.CloneEnProfondeur();
    clone["Fenetre"]["Largeur"] = ValeurGsC.DepuisEntier(1600);

    Assert.Equal(1280, objet["Fenetre"]["Largeur"].Entier);
    Assert.Equal(1600, clone["Fenetre"]["Largeur"].Entier);
  }

  [Fact(DisplayName = "Objet GsC | Comparer Insensible ALa Casse | Recherche Sans Respecter La Casse")]
  public void ObjetGsC_ComparerInsensibleALaCasse_RechercheSansRespecterLaCasse() {
    ObjetGsC objet = new(StringComparer.OrdinalIgnoreCase);

    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("Galactic-Shrine"));

    Assert.True(objet.Contient("nom"));
    Assert.Equal("Galactic-Shrine", objet.ObtenirValeur("NOM").Chaine);
  }

  [Fact(DisplayName = "Propriete GsC | Clone En Profondeur | Copie La Valeur Et Les Commentaires")]
  public void ProprieteGsC_CloneEnProfondeur_CopieLaValeurEtLesCommentaires() {
    ProprieteGsC propriete = new("Nom", ValeurGsC.DepuisChaine("A"));
    propriete.Commentaire.Add("Commentaire");

    ProprieteGsC clone = propriete.CloneEnProfondeur();
    clone.Valeur = ValeurGsC.DepuisChaine("B");
    clone.Commentaire.Add("Clone");

    Assert.Equal("Nom", clone.Cle);
    Assert.Equal("A", propriete.Valeur.Chaine);
    Assert.Single(propriete.Commentaire);
    Assert.Equal(2, clone.Commentaire.Count);
  }

  [Fact(DisplayName = "Section GsC | Constructeur | Refuse Un Nom Vide")]
  public void SectionGsC_Constructeur_RefuseUnNomVide() {
    Assert.Throws<ArgumentException>(() => new SectionGsC(""));
    Assert.Throws<ArgumentException>(() => new SectionGsC("   "));
  }

  [Fact(DisplayName = "Liste GsC | Clone En Profondeur | Ne Partage Pas Les Valeurs")]
  public void ListeGsC_CloneEnProfondeur_NePartagePasLesValeurs() {
    ObjetGsC objet = new();
    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));
    ListeGsC liste = new() { ValeurGsC.DepuisObjet(objet) };

    ListeGsC clone = liste.CloneEnProfondeur();
    clone[0]["Nom"] = ValeurGsC.DepuisChaine("B");

    Assert.Equal("A", liste[0]["Nom"].Chaine);
    Assert.Equal("B", clone[0]["Nom"].Chaine);
  }

  [Fact(DisplayName = "Tableau GsC | Clone En Profondeur | Ne Partage Pas Les Valeurs")]
  public void TableauGsC_CloneEnProfondeur_NePartagePasLesValeurs() {
    ObjetGsC objet = new();
    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));
    TableauGsC tableau = new() { ValeurGsC.DepuisObjet(objet) };

    TableauGsC clone = tableau.CloneEnProfondeur();
    clone[0]["Nom"] = ValeurGsC.DepuisChaine("B");

    Assert.Equal("A", tableau[0]["Nom"].Chaine);
    Assert.Equal("B", clone[0]["Nom"].Chaine);
  }

  [Fact(DisplayName = "Donnees GsC | Constructeur Avec Options | Clone Schema Et Configuration")]
  public void DonneesGsC_ConstructeurAvecOptions_CloneSchemaEtConfiguration() {
    SchemaGsC schema = new();
    AnalyseurGsC analyseur = new() { InsensibleA_LaCasse = true, AutoriserLesClesSansSection = false };

    DonneesGsC donnees = new(schema, analyseur);
    analyseur.InsensibleA_LaCasse = false;

    Assert.NotSame(schema, donnees.Schema);
    Assert.NotSame(analyseur, donnees.Configuration);
    Assert.True(donnees.Configuration.InsensibleA_LaCasse);
    Assert.False(donnees.Configuration.AutoriserLesClesSansSection);
  }

  [Fact(DisplayName = "Donnees GsC | Ajouter Section Par Chemin | Ajoute Une Sous Section")]
  public void DonneesGsC_AjouterSectionParChemin_AjouteUneSousSection() {
    DonneesGsC donnees = new();
    SectionGsC paramsSection = new("Params");
    paramsSection.Ajouter("Theme", ValeurGsC.DepuisChaine("Sombre"));

    donnees.AjouterSectionParChemin("Application::Params", paramsSection);

    Assert.True(donnees.ContientSection("Application"));
    Assert.True(donnees.ContientSection("Application::Params"));
    Assert.Equal("Sombre", donnees.ObtenirSection("Application").ObtenirSection("Params").ObtenirValeur("Theme").Chaine);
  }

  [Fact(DisplayName = "Section GsC | Sous Sections | Ajoute Recherche Et Clone")]
  public void SectionGsC_SousSections_AjouteRechercheEtClone() {
    SectionGsC section = new("Application");
    SectionGsC paramsSection = new("Params");
    paramsSection.Ajouter("Theme", ValeurGsC.DepuisChaine("Sombre"));
    section.AjouterSection(paramsSection);

    SectionGsC clone = new(section);
    clone.ObtenirSection("Params").Ajouter("Theme", ValeurGsC.DepuisChaine("Lumineux"));

    Assert.True(section.ContientSection("Params"));
    Assert.Equal("Sombre", section.ObtenirSection("Params").ObtenirValeur("Theme").Chaine);
    Assert.Equal("Lumineux", clone.ObtenirSection("Params").ObtenirValeur("Theme").Chaine);
  }
}
