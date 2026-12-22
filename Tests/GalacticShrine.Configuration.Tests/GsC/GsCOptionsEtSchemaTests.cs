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
using GalacticShrine.Configuration.Configuration;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCOptionsEtSchemaTests {

  [Fact(DisplayName = "GsC | Constructeur | Initialise Schema Configuration Et Cryptage")]
  public void GsC_Constructeur_InitialiseSchemaConfigurationEtCryptage() {
    var configuration = new GsCConfiguration();

    Assert.NotNull(configuration.Schema);
    Assert.IsType<SchemaGsC>(configuration.Schema);
    Assert.NotNull(configuration.Configuration);
    Assert.NotNull(configuration.Configuration.Cryptage);
  }

  [Fact(DisplayName = "Schema GsC | Constructeur | Definit Les Chaines Officielles")]
  public void SchemaGsC_Constructeur_DefinitLesChainesOfficielles() {
    SchemaGsC schema = new();

    Assert.Equal("<{", schema.ChaineDeDebutDeSectionOfficielle);
    Assert.Equal("}>", schema.ChaineDeFinDeSectionOfficielle);
    Assert.Equal("<", schema.ChaineDeDebutDObjetOfficielle);
    Assert.Equal(">", schema.ChaineDeFinDObjetOfficielle);
    Assert.Equal("~>", schema.ChaineDattributionDesProprietesOfficielle);
    Assert.Equal(";", schema.ChaineDeFinDesProprietesOfficielle);
    Assert.Equal("{", schema.ChaineDeDebutDeListeOfficielle);
    Assert.Equal("}", schema.ChaineDeFinDeListeOfficielle);
    Assert.Equal("[", schema.ChaineDeDebutDeTableauOfficielle);
    Assert.Equal("]", schema.ChaineDeFinDeTableauOfficielle);
    Assert.Equal("#", schema.ChaineDattributionDuCommentaireOfficielle);
    Assert.Equal("::", schema.ChaineDeSeparateurDeSousSectionOfficielle);
  }

  [Fact(DisplayName = "Schema GsC | Clone En Profondeur | Copie Les Chaines Sans Partager L Instance")]
  public void SchemaGsC_CloneEnProfondeur_CopieLesChainesSansPartagerLInstance() {
    SchemaGsC schema = new();

    SchemaGsC clone = schema.CloneEnProfondeur();
    ModifierChampPrive(clone, "ChaineDattributionDesProprietes", "=");

    Assert.NotSame(schema, clone);
    Assert.Equal("~>", schema.ChaineDattributionDesProprietesOfficielle);
    Assert.Equal("=", clone.ChaineDattributionDesProprietesOfficielle);
  }

  [Fact(DisplayName = "Analyseur GsC | Clone En Profondeur | Copie Les Options Sans Partager Cryptage")]
  public void AnalyseurGsC_CloneEnProfondeur_CopieLesOptionsSansPartagerCryptage() {
    AnalyseurGsC analyseur = new() {
      InsensibleA_LaCasse = true,
      AnalyseDesCommentaires = false,
      LancerDesExceptionsEnCasDerreur = false,
      AutoriserLesClesSansSection = false,
      AutoriserLesSectionsDupliquees = true,
      AutoriserLesProprietesDupliquees = true
    };
    analyseur.Cryptage.EstActif = true;
    analyseur.Cryptage.MotDePasse = "Mot-De-Passe";
    analyseur.Cryptage.ExtensionCryptee = ".crypt";

    AnalyseurGsC clone = analyseur.CloneEnProfondeur();
    clone.Cryptage.MotDePasse = "Autre";

    Assert.True(clone.InsensibleA_LaCasse);
    Assert.False(clone.AnalyseDesCommentaires);
    Assert.False(clone.LancerDesExceptionsEnCasDerreur);
    Assert.False(clone.AutoriserLesClesSansSection);
    Assert.True(clone.AutoriserLesSectionsDupliquees);
    Assert.True(clone.AutoriserLesProprietesDupliquees);
    Assert.True(clone.Cryptage.EstActif);
    Assert.Equal("Mot-De-Passe", analyseur.Cryptage.MotDePasse);
    Assert.Equal("Autre", clone.Cryptage.MotDePasse);
    Assert.NotSame(analyseur.Cryptage, clone.Cryptage);
  }

  [Fact(DisplayName = "Analyseur GsC | Fichier Crypte | Synchronise Est Actif")]
  public void AnalyseurGsC_FichierCrypte_SynchroniseEstActif() {
    AnalyseurGsC analyseur = new();

    analyseur.FichierCrypte = true;

    Assert.True(analyseur.Cryptage.EstActif);
    Assert.True(analyseur.FichierCrypte);
  }

  [Fact(DisplayName = "Options Cryptage GsC | Constructeur | Definit Les Valeurs Par Defaut")]
  public void OptionsCryptageGsC_Constructeur_DefinitLesValeursParDefaut() {
    OptionsCryptageGsC options = new();

    Assert.False(options.EstActif);
    Assert.Equal(Fichier.Extension["Gs"][0], options.ExtensionClaire);
    Assert.Equal(Fichier.Extension["Gs"][1], options.ExtensionCryptee);
    Assert.Equal(200000, options.Iterations);
    Assert.Equal(16, options.TailleDuSel);
    Assert.Equal(12, options.TailleDuNonce);
    Assert.Equal(16, options.TailleDuTag);
  }

  [Fact(DisplayName = "Options Cryptage GsC | Clone En Profondeur | Copie Les Valeurs")]
  public void OptionsCryptageGsC_CloneEnProfondeur_CopieLesValeurs() {
    OptionsCryptageGsC options = new() {
      EstActif = true,
      MotDePasse = "Mot-De-Passe",
      ExtensionClaire = ".clair",
      ExtensionCryptee = ".crypte",
      Iterations = 1000,
      TailleDuSel = 8,
      TailleDuNonce = 12,
      TailleDuTag = 16
    };

    OptionsCryptageGsC clone = options.CloneEnProfondeur();
    clone.MotDePasse = "Autre";

    Assert.True(clone.EstActif);
    Assert.Equal("Mot-De-Passe", options.MotDePasse);
    Assert.Equal("Autre", clone.MotDePasse);
    Assert.Equal(".clair", clone.ExtensionClaire);
    Assert.Equal(".crypte", clone.ExtensionCryptee);
    Assert.Equal(1000, clone.Iterations);
    Assert.Equal(8, clone.TailleDuSel);
    Assert.Equal(12, clone.TailleDuNonce);
    Assert.Equal(16, clone.TailleDuTag);
  }

  [Theory(DisplayName = "GsC | Est Un Fichier Crypte | Reconnait Extension GsCc Sans Respecter La Casse")]
  [InlineData("config.GsCc", true)]
  [InlineData("config.gscc", true)]
  [InlineData("config.GSC", false)]
  [InlineData("config.txt", false)]
  public void GsC_EstUnFichierCrypte_ReconnaitExtensionGsCcSansRespecterLaCasse(string chemin, bool attendu) {
    var configuration = new GsCConfiguration();

    Assert.Equal(attendu, configuration.EstUnFichierCrypte(chemin));
  }

  private static void ModifierChampPrive(SchemaGsC schema, string nomDuChamp, string valeur) {
    FieldInfo? champ = typeof(SchemaGsC).GetField(nomDuChamp, BindingFlags.Instance | BindingFlags.NonPublic);

    Assert.NotNull(champ);
    champ!.SetValue(schema, valeur);
  }
}
