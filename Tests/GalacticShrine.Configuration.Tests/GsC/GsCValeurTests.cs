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

using GalacticShrine.Enumeration.Configuration.GsC;
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCValeurTests {

  /**
   * <summary>
   *   [EN] Verifies that converting an absent GsC value returns no structure.
   *   [FR] Vérifie que convertir une valeur GsC absente ne renvoie aucune structure.
   * </summary>
   **/
  [Fact(DisplayName = "Valeur GsC | Nul | Les conversions structurées retournent null")]
  public void ValeurGsC_Nul_ConversionsStructureesRetournentNull() {
    ValeurGsC Valeur = ValeurGsC.Nul;

    Assert.Null(Valeur.EnListe());
    Assert.Null(Valeur.EnTableau());
    Assert.Null(Valeur.EnObjet());
  }

  [Fact(DisplayName = "GsC Valeurs | Chaines | Supporte Guillemets Simples Doubles Et Echappements")]
  public void GsCValeurs_Chaines_SupporteGuillemetsSimplesDoublesEtEchappements() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
<{Application}>
Nom ~> 'Galactic-Shrine';
Chemin ~> "C:\\Galactic\\Shrine";
Texte ~> "Ligne1\nLigne2\tFin";
Citation ~> "Il a dit \"OK\"";
""");

    Assert.Equal("Galactic-Shrine", donnees["Application"]["Nom"].Chaine);
    Assert.Equal("C:\\Galactic\\Shrine", donnees["Application"]["Chemin"].Chaine);
    Assert.Equal("Ligne1\nLigne2\tFin", donnees["Application"]["Texte"].Chaine);
    Assert.Equal("Il a dit \"OK\"", donnees["Application"]["Citation"].Chaine);
  }

  [Fact(DisplayName = "GsC Valeurs | Nombres | Lit Entiers Decimaux Et Negatifs")]
  public void GsCValeurs_Nombres_LitEntiersDecimauxEtNegatifs() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
<{Numerique}>
Entier ~> 42;
Negatif ~> -7;
Decimal ~> 3.14;
DecimalNegatif ~> -1.5;
""");

    Assert.Equal(42, donnees["Numerique"]["Entier"].Entier);
    Assert.Equal(-7, donnees["Numerique"]["Negatif"].Entier);
    Assert.Equal(3.14m, donnees["Numerique"]["Decimal"].Decimal);
    Assert.Equal(-1.5m, donnees["Numerique"]["DecimalNegatif"].Decimal);
  }

  [Theory(DisplayName = "GsC Valeurs | Booleens | Lit Les Alias")]
  [InlineData("true", true)]
  [InlineData("TRUE", true)]
  [InlineData("vrai", true)]
  [InlineData("false", false)]
  [InlineData("FALSE", false)]
  [InlineData("faux", false)]
  public void GsCValeurs_Booleens_LitLesAlias(string texte, bool valeurAttendue) {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse($"Valeur ~> {texte};");

    Assert.Equal(valeurAttendue, donnees.ProprieteGlobales.ObtenirValeur("Valeur").Booleen);
  }

  [Theory(DisplayName = "GsC Valeurs | Null | Lit Les Alias")]
  [InlineData("null")]
  [InlineData("NULL")]
  [InlineData("nul")]
  public void GsCValeurs_Null_LitLesAlias(string texte) {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse($"Valeur ~> {texte};");

    Assert.Equal(TypeValeurGsC.Nul, donnees.ProprieteGlobales.ObtenirValeur("Valeur").Type);
    Assert.Null(donnees.ProprieteGlobales.ObtenirValeur("Valeur").Valeur);
  }

  [Fact(DisplayName = "GsC Valeurs | Listes Et Tableaux Vides | Retourne Collections Vides")]
  public void GsCValeurs_ListesEtTableauxVides_RetourneCollectionsVides() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
<{Application}>
Langues ~> {};
Resolution ~> [];
""");

    Assert.Empty(Assert.IsType<ListeGsC>(donnees["Application"]["Langues"].Liste));
    Assert.Empty(Assert.IsType<TableauGsC>(donnees["Application"]["Resolution"].Tableau));
  }

  [Fact(DisplayName = "GsC Valeurs | Collections Imbriquees | Lit Listes Tableaux Et Objets")]
  public void GsCValeurs_CollectionsImbriquees_LitListesTableauxEtObjets() {
    var configuration = new GsCConfiguration();

    var donnees = configuration.Analyse("""
<{Application}>
Profils ~> {
  < Nom ~> "Dev"; Actif ~> true; >,
  < Nom ~> "Prod"; Actif ~> false; >
};
Matrices ~> [ [ 1, 2 ], [ 3, 4 ] ];
""");

    Assert.Equal("Dev", donnees["Application"]["Profils"][0]["Nom"].Chaine);
    Assert.True(donnees["Application"]["Profils"][0]["Actif"].Booleen);
    Assert.Equal("Prod", donnees["Application"]["Profils"][1]["Nom"].Chaine);
    Assert.Equal(4, donnees["Application"]["Matrices"][1][1].Entier);
  }

  [Fact(DisplayName = "GsC Valeurs | Depuis Methodes | Cree Les Types Attendus")]
  public void GsCValeurs_DepuisMethodes_CreeLesTypesAttendus() {
    ListeGsC liste = new();
    TableauGsC tableau = new();
    ObjetGsC objet = new();

    Assert.Equal(TypeValeurGsC.Chaine, ValeurGsC.DepuisChaine("A").Type);
    Assert.Equal(TypeValeurGsC.Entier, ValeurGsC.DepuisEntier(1).Type);
    Assert.Equal(TypeValeurGsC.Decimal, ValeurGsC.DepuisDecimal(1.5m).Type);
    Assert.Equal(TypeValeurGsC.Booleen, ValeurGsC.DepuisBooleen(true).Type);
    Assert.Equal(TypeValeurGsC.Liste, ValeurGsC.DepuisListe(liste).Type);
    Assert.Equal(TypeValeurGsC.Tableau, ValeurGsC.DepuisTableau(tableau).Type);
    Assert.Equal(TypeValeurGsC.Objet, ValeurGsC.DepuisObjet(objet).Type);
  }

  [Fact(DisplayName = "GsC Valeurs | Indexeur Objet | Lit Et Modifie Une Propriete")]
  public void GsCValeurs_IndexeurObjet_LitEtModifieUnePropriete() {
    ObjetGsC objet = new();
    objet.Ajouter("Nom", ValeurGsC.DepuisChaine("A"));
    ValeurGsC valeur = ValeurGsC.DepuisObjet(objet);

    valeur["Nom"] = ValeurGsC.DepuisChaine("B");

    Assert.Equal("B", valeur["Nom"].Chaine);
  }

  [Fact(DisplayName = "GsC Valeurs | Indexeur Collection | Lit Et Modifie Liste Et Tableau")]
  public void GsCValeurs_IndexeurCollection_LitEtModifieListeEtTableau() {
    ListeGsC liste = new() { ValeurGsC.DepuisChaine("fr"), ValeurGsC.DepuisChaine("en") };
    TableauGsC tableau = new() { ValeurGsC.DepuisEntier(1920), ValeurGsC.DepuisEntier(1080) };
    ValeurGsC valeurListe = ValeurGsC.DepuisListe(liste);
    ValeurGsC valeurTableau = ValeurGsC.DepuisTableau(tableau);

    valeurListe[1] = ValeurGsC.DepuisChaine("de");
    valeurTableau[0] = ValeurGsC.DepuisEntier(2560);

    Assert.Equal("de", valeurListe[1].Chaine);
    Assert.Equal(2560, valeurTableau[0].Entier);
  }

  [Fact(DisplayName = "GsC Valeurs | Indexeur Invalide | Leve Invalid Operation Exception")]
  public void GsCValeurs_IndexeurInvalide_LeveInvalidOperationException() {
    ValeurGsC chaine = ValeurGsC.DepuisChaine("A");

    Assert.Throws<InvalidOperationException>(() => { _ = chaine["Nom"]; });
    Assert.Throws<InvalidOperationException>(() => chaine["Nom"] = ValeurGsC.DepuisChaine("B"));
    Assert.Throws<InvalidOperationException>(() => { _ = chaine[0]; });
    Assert.Throws<InvalidOperationException>(() => chaine[0] = ValeurGsC.DepuisChaine("B"));
  }
}
