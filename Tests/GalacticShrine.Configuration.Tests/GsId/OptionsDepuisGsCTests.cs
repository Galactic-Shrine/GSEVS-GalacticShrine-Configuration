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
using GalacticShrine.Configuration.GsId;
using GalacticShrine.Enumeration.GsId;
using GalacticShrine.GsId;
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsId;

public sealed class OptionsDepuisGsCTests {

  [Fact(DisplayName = "Options Depuis GsC | Configurer | Applique La Section Par Defaut")]
  public void OptionsDepuisGsC_Configurer_AppliqueLaSectionParDefaut() {
    using var _ = new OptionsGsIdScope();

    DonneesGsC donnees = Analyser("""
      <{GsId}>
      Casse ~> "Minuscules";
      Format ~> <
        Texte ~> "N";
        Json ~> "N";
        BaseDeDonnees ~> "D";
      >;
      Verrouiller ~> false;
      """);

    OptionsDepuisGsC.Configurer(donnees);

    Assert.Equal(CasseDIdentifiant.Minuscules, Options.CasseParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatBaseDeDonneesParDefaut);
    Assert.False(Options.EstVerrouille);
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer | Applique Une Section Nommee")]
  public void OptionsDepuisGsC_Configurer_AppliqueUneSectionNommee() {
    using var _ = new OptionsGsIdScope();

    DonneesGsC donnees = Analyser("""
      <{Identifiants}>
      Casse ~> "upper";
      Format ~> <
        Texte ~> "D";
        Json ~> "N";
        BaseDeDonnees ~> "N";
      >;
      """);

    OptionsDepuisGsC.Configurer(donnees, "Identifiants");

    Assert.Equal(CasseDIdentifiant.Majuscules, Options.CasseParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatBaseDeDonneesParDefaut);
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer | Avec Section Minimale Conserve Les Defauts")]
  public void OptionsDepuisGsC_Configurer_AvecSectionMinimale_ConserveLesDefauts() {
    using var _ = new OptionsGsIdScope();

    Options.Configurer(
      Casse: CasseDIdentifiant.Minuscules,
      FormatTexte: FormatDIdentifiant.N,
      FormatJson: FormatDIdentifiant.N,
      FormatBaseDeDonnees: FormatDIdentifiant.D);

    DonneesGsC donnees = Analyser("""
      <{GsId}>
      """);

    OptionsDepuisGsC.Configurer(donnees);

    Assert.Equal(CasseDIdentifiant.Minuscules, Options.CasseParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatBaseDeDonneesParDefaut);
    Assert.False(Options.EstVerrouille);
  }

  [Theory(DisplayName = "Options Depuis GsC | Configurer | Verrouiller Vrai Verrouille Les Options")]
  [InlineData("true")]
  [InlineData("vrai")]
  public void OptionsDepuisGsC_Configurer_VerrouillerVrai_VerrouilleLesOptions(string valeur) {
    using var _ = new OptionsGsIdScope();

    DonneesGsC donnees = Analyser($$"""
      <{GsId}>
      Verrouiller ~> {{valeur}};
      """);

    OptionsDepuisGsC.Configurer(donnees);

    Assert.True(Options.EstVerrouille);
    Assert.Throws<InvalidOperationException>(() => Options.CasseParDefaut = CasseDIdentifiant.Minuscules);
  }

  [Theory(DisplayName = "Options Depuis GsC | Configurer | Verrouiller Faux Ne Verrouille Pas Les Options")]
  [InlineData("false")]
  [InlineData("faux")]
  public void OptionsDepuisGsC_Configurer_VerrouillerFaux_NeVerrouillePasLesOptions(string valeur) {
    using var _ = new OptionsGsIdScope();

    DonneesGsC donnees = Analyser($$"""
      <{GsId}>
      Verrouiller ~> {{valeur}};
      """);

    OptionsDepuisGsC.Configurer(donnees);

    Assert.False(Options.EstVerrouille);
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer | Avec Casse Invalide Leve Format Exception")]
  public void OptionsDepuisGsC_Configurer_AvecCasseInvalide_LeveFormatException() {
    using var _ = new OptionsGsIdScope();

    DonneesGsC donnees = Analyser("""
      <{GsId}>
      Casse ~> "Invalide";
      """);

    Assert.Throws<FormatException>(() => OptionsDepuisGsC.Configurer(donnees));
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer | Avec Format Invalide Leve Format Exception")]
  public void OptionsDepuisGsC_Configurer_AvecFormatInvalide_LeveFormatException() {
    using var _ = new OptionsGsIdScope();

    DonneesGsC donnees = Analyser("""
      <{GsId}>
      Format ~> <
        Texte ~> "X";
      >;
      """);

    Assert.Throws<FormatException>(() => OptionsDepuisGsC.Configurer(donnees));
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer | Avec Donnees Null Leve Argument Null Exception")]
  public void OptionsDepuisGsC_Configurer_AvecDonneesNull_LeveArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => OptionsDepuisGsC.Configurer(null!));
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer Depuis Fichier | Lit Un Fichier GsC")]
  public void OptionsDepuisGsC_ConfigurerDepuisFichier_LitUnFichierGsC() {
    using var _ = new OptionsGsIdScope();
    using RepertoireTemporaire repertoire = new();
    string chemin = Path.Combine(repertoire.Chemin, "config.GsC");

    File.WriteAllText(chemin, """
      <{GsId}>
      Casse ~> "Minuscules";
      Format ~> <
        Texte ~> "N";
        Json ~> "D";
        BaseDeDonnees ~> "N";
      >;
      """);

    OptionsDepuisGsC.ConfigurerDepuisFichier(chemin);

    Assert.Equal(CasseDIdentifiant.Minuscules, Options.CasseParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatBaseDeDonneesParDefaut);
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer Depuis Fichier | Avec Instance GsC Lit Le Fichier")]
  public void OptionsDepuisGsC_ConfigurerDepuisFichier_AvecInstanceGsC_LitLeFichier() {
    using var _ = new OptionsGsIdScope();
    using RepertoireTemporaire repertoire = new();
    string chemin = Path.Combine(repertoire.Chemin, "config.GsC");
    GsCConfiguration configuration = new();

    File.WriteAllText(chemin, """
      <{GsId}>
      Format ~> <
        Texte ~> "N";
      >;
      """);

    OptionsDepuisGsC.ConfigurerDepuisFichier(configuration, chemin);

    Assert.Equal(FormatDIdentifiant.N, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatBaseDeDonneesParDefaut);
  }

  [Fact(DisplayName = "Options Depuis GsC | Configurer Depuis Fichier | Avec Instance GsC Null Leve Argument Null Exception")]
  public void OptionsDepuisGsC_ConfigurerDepuisFichier_AvecInstanceGsCNull_LeveArgumentNullException() {

    GsCConfiguration GsC = null!;

    Assert.Throws<ArgumentNullException>(() =>
      OptionsDepuisGsC.ConfigurerDepuisFichier(GsC, "config.GsC")
    );
  }

  private static DonneesGsC Analyser(string contenu) {
    GsCConfiguration configuration = new();
    return configuration.Analyse(contenu);
  }

  private sealed class OptionsGsIdScope : IDisposable {

    private const BindingFlags Drapeaux = BindingFlags.Static | BindingFlags.NonPublic;

    public OptionsGsIdScope() => ReinitialiserFortement();

    public void Dispose() => ReinitialiserFortement();

    private static void ReinitialiserFortement() {
      Type typeOptions = typeof(Options);

      typeOptions.GetField("_EstVerrouille", Drapeaux)?.SetValue(null, false);
      typeOptions.GetField("_CasseParDefaut", Drapeaux)?.SetValue(null, CasseDIdentifiant.Majuscules);
      typeOptions.GetField("_FormatTexteParDefaut", Drapeaux)?.SetValue(null, FormatDIdentifiant.D);
      typeOptions.GetField("_FormatJsonParDefaut", Drapeaux)?.SetValue(null, FormatDIdentifiant.D);
      typeOptions.GetField("_FormatBaseDeDonneesParDefaut", Drapeaux)?.SetValue(null, FormatDIdentifiant.N);
    }
  }

  private sealed class RepertoireTemporaire : IDisposable {

    public string Chemin { get; } = Path.Combine(Path.GetTempPath(), "GalacticShrine.Tests", Guid.NewGuid().ToString("N"));

    public RepertoireTemporaire() => Directory.CreateDirectory(Chemin);

    public void Dispose() {
      if(Directory.Exists(Chemin)) {
        Directory.Delete(Chemin, recursive: true);
      }
    }
  }
}
