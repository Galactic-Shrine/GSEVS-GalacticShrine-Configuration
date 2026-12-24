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
using GalacticShrine.Exceptions.Configuration;
using GalacticShrine.Modele.Configuration.Ini;

namespace GalacticShrine.Configuration.Tests.Ini;

public sealed class IniAnalyseTests {

  [Fact(DisplayName = "Ini | Ouvrir | Lit Un Fichier Ini")]
  public void Ini_Ouvrir_LitUnFichierIni() {
    string repertoire = Path.Combine(Path.GetTempPath(), "GsConfigOpen_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(repertoire);

    try {
      string chemin = Path.Combine(repertoire, "config.ini");
      File.WriteAllText(chemin, "[General]\nNom=Galactic\n");

      var ini = new IniConfiguration();
      DonneesIni donnees = ini.Ouvrir(chemin);

      Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
    }
    finally {
      if(Directory.Exists(repertoire)) {
        Directory.Delete(repertoire, true);
      }
    }
  }

  [Fact(DisplayName = "Ini | Avec Commentaires | Attache Les Commentaires Aux Sections Et Proprietes")]
  public void Ini_AvecCommentaires_AttacheLesCommentairesAuxSectionsEtProprietes() {
    var ini = new IniConfiguration();

    DonneesIni donnees = ini.Analyse("; Commentaire section\n[General]\n; Commentaire propriete\nNom=Galactic\n");

    Section section = Assert.IsType<Section>(donnees.Sections.RechercheParNom("General"));
    Assert.Contains("Commentaire section", section.Commentaire);
    Assert.Contains("Commentaire propriete", Assert.IsType<Propriete>(section.Proprietes.RechercheParCle("Nom")).Commentaire);
  }

  [Fact(DisplayName = "Ini | Avec Analyse Commentaires Desactivee | Ne Stocke Pas Les Commentaires")]
  public void Ini_AvecAnalyseCommentairesDesactivee_NeStockePasLesCommentaires() {
    var ini = new IniConfiguration();
    ini.Configuration.AnalyseDesCommentaires = false;

    DonneesIni donnees = ini.Analyse("; Commentaire section\n[General]\n; Commentaire propriete\nNom=Galactic\n");

    Section section = Assert.IsType<Section>(donnees.Sections.RechercheParNom("General"));
    Assert.Empty(section.Commentaire);
    Assert.Empty(Assert.IsType<Propriete>(section.Proprietes.RechercheParCle("Nom")).Commentaire);
  }

  [Fact(DisplayName = "Ini | Avec Section Dupliquee Et Configuration Par Defaut | Leve Analyse Exception")]
  public void Ini_AvecSectionDupliqueeEtConfigurationParDefaut_LeveAnalyseException() {
    var ini = new IniConfiguration();

    Assert.Throws<AnalyseException>(() => { ini.Analyse("[General]\nNom=A\n[General]\nNom=B\n"); });
  }

  [Fact(DisplayName = "Ini | Avec Section Dupliquee Autorisee | Conserve Une Seule Section Et Ajoute Les Proprietes")]
  public void Ini_AvecSectionDupliqueeAutorisee_ConserveUneSeuleSectionEtAjouteLesProprietes() {
    var ini = new IniConfiguration();
    ini.Configuration.AutoriserLesSectionsDupliquees = true;

    DonneesIni donnees = ini.Analyse("[General]\nNom=A\n[General]\nVersion=1.0\n");

    Assert.Equal(1, donnees.Sections.Compter);
    Assert.Equal("A", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
    Assert.Equal("1.0", Assert.IsType<ProprieteCollection>(donnees["General"])["Version"]);
  }

  [Fact(DisplayName = "Ini | Avec Cle Sans Section Interdite | Leve Analyse Exception")]
  public void Ini_AvecCleSansSectionInterdite_LeveAnalyseException() {
    var ini = new IniConfiguration();
    ini.Configuration.AutoriserLesClesSansSection = false;

    Assert.Throws<AnalyseException>(() => { ini.Analyse("Nom=Galactic\n"); });
  }

  [Fact(DisplayName = "Ini | Avec Ligne Invalide Ignoree | Continue L Analyse Sans Erreur")]
  public void Ini_AvecLigneInvalideIgnoree_ContinueLAnalyseSansErreur() {
    var ini = new IniConfiguration();
    ini.Configuration.SauterLesLignesInvalides = true;

    DonneesIni donnees = ini.Analyse("[General]\nLigneSansAffectation\nNom=Galactic\n");

    Assert.False(ini.A_DesErreurs);
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
  }

  [Theory(DisplayName = "Ini | Avec Propriete Dupliquee | Respecte Le Comportement Configure")]
  [InlineData(ComportementDesProprietesDupliquees.AutoriserEtConserverLaPremiereValeur, "A")]
  [InlineData(ComportementDesProprietesDupliquees.AutoriserEtConserverLaDerniereValeur, "B")]
  [InlineData(ComportementDesProprietesDupliquees.AutoriserEtConcatenerLesValeurs, "A;B")]
  public void Ini_AvecProprieteDupliquee_RespecteLeComportementConfigure(ComportementDesProprietesDupliquees comportement, string valeurAttendue) {
    var ini = new IniConfiguration();
    ini.Configuration.ComportementDesProprietesDupliquees = comportement;

    DonneesIni donnees = ini.Analyse("[General]\nNom=A\nNom=B\n");

    Assert.Equal(valeurAttendue, Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
  }

  [Fact(DisplayName = "Ini | Avec Propriete Dupliquee Et Configuration Par Defaut | Leve Analyse Exception")]
  public void Ini_AvecProprieteDupliqueeEtConfigurationParDefaut_LeveAnalyseException() {
    var ini = new IniConfiguration();

    Assert.Throws<AnalyseException>(() => { ini.Analyse("[General]\nNom=A\nNom=B\n"); });
  }

  [Fact(DisplayName = "Analyseur Ini | Clone En Profondeur | Copie Les Options Sans Partager L Instance")]
  public void AnalyseurIni_CloneEnProfondeur_CopieLesOptionsSansPartagerLInstance() {
    var analyseur = new AnalyseurIni {
      LancerDesExceptionsEnCasDerreur = false,
      SauterLesLignesInvalides = true,
      HabillagePropriete = false,
      HabillageSections = false,
      AutoriserLesSectionsDupliquees = true,
      AutoriserLesClesSansSection = false,
      ComportementDesProprietesDupliquees = ComportementDesProprietesDupliquees.AutoriserEtConcatenerLesValeurs,
      ConcatenerLesChainesDeProprietesDupliquees = "|"
    };

    AnalyseurIni clone = analyseur.CloneEnProfondeur();
    clone.SauterLesLignesInvalides = false;

    Assert.False(clone.LancerDesExceptionsEnCasDerreur);
    Assert.True(analyseur.SauterLesLignesInvalides);
    Assert.False(clone.HabillagePropriete);
    Assert.False(clone.HabillageSections);
    Assert.True(clone.AutoriserLesSectionsDupliquees);
    Assert.False(clone.AutoriserLesClesSansSection);
    Assert.Equal(ComportementDesProprietesDupliquees.AutoriserEtConcatenerLesValeurs, clone.ComportementDesProprietesDupliquees);
    Assert.Equal("|", clone.ConcatenerLesChainesDeProprietesDupliquees);
  }

  [Fact(DisplayName = "Ini Analyse | Donnees Ini Insensible ALa Casse | Recherche Sections Et Proprietes Sans Respecter La Casse")]
  public void DonneesIniInsensibleALaCasse_RechercheSectionsEtProprietesSansRespecterLaCasse() {
    var donnees = new DonneesIniInsensibleA_LaCasse { CreerDesSectionsSilsNexistentPas = true };

    Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"] = "Galactic";

    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["general"])["nom"]);
    Assert.True(donnees.Sections.Contient("GENERAL"));
  }

  [Fact(DisplayName = "Donnees Ini | Effacer Commentaires | Efface Uniquement Les Commentaires")]
  public void DonneesIni_EffacerCommentaires_EffaceUniquementLesCommentaires() {
    var donnees = new DonneesIni { CreerDesSectionsSilsNexistentPas = true };
    donnees.ProprieteGlobales.Ajouter("Global", "Oui");
    Assert.IsType<Propriete>(donnees.ProprieteGlobales.RechercheParCle("Global")).Commentaire.Add("Commentaire global");
    Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"] = "Galactic";
    Assert.IsType<Section>(donnees.Sections.RechercheParNom("General")).Commentaire.Add("Commentaire section");

    donnees.Effacer(Effacement.Commentaires);

    Assert.Equal("Oui", donnees.ProprieteGlobales["Global"]);
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
    Assert.Empty(Assert.IsType<Propriete>(donnees.ProprieteGlobales.RechercheParCle("Global")).Commentaire);
    Assert.Empty(Assert.IsType<Section>(donnees.Sections.RechercheParNom("General")).Commentaire);
  }
}
