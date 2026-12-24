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
using GalacticShrine.Configuration.Analyseur;
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Enumeration.Configuration;
using GalacticShrine.Exceptions.Configuration;
using GalacticShrine.Modele.Configuration.Ini;

namespace GalacticShrine.Configuration.Tests.Ini;

public sealed class IniModeleTests {

  [Fact(DisplayName = "Ini Modele | Ini | Analyse Section Et Proprietes")]
  public void Ini_AnalyseSectionEtProprietes() {
    var ini = new IniConfiguration();
    var donnees = ini.Analyse("Globale=Oui\n[General]\nNom=Galactic\nVersion=1.0\n");
    Assert.Equal("Oui", donnees.ProprieteGlobales["Globale"]);
    Assert.True(donnees.Sections.Contient("General"));
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
    Assert.Equal("1.0", Assert.IsType<ProprieteCollection>(donnees["General"])["Version"]);
  }

  [Fact(DisplayName = "Ini | Avec Insensible ALa Casse | Autorise La Recherche Sans La Meme Casse")]
  public void Ini_AvecInsensibleALaCasse_AutoriseLaRechercheSansLaMemeCasse() {
    var ini = new IniConfiguration();
    ini.Configuration.InsensibleA_LaCasse = true;
    var donnees = ini.Analyse("[General]\nNom=Galactic\n");
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["general"])["nom"]);
  }

  [Fact(DisplayName = "Ini | Avec Ligne Invalide Et Exception Desactivee | Expose Erreur")]
  public void Ini_AvecLigneInvalideEtExceptionDesactivee_ExposeErreur() {
    var ini = new IniConfiguration();
    ini.Configuration.LancerDesExceptionsEnCasDerreur = false;
    ini.Configuration.SauterLesLignesInvalides = false;
    ini.Analyse("LigneSansAffectation\n");
    Assert.True(ini.A_DesErreurs);
    Assert.NotEmpty(ini.Erreur);
  }

  [Fact(DisplayName = "Propriete | Constructeur Et Clone | Copient Les Valeurs")]
  public void Propriete_ConstructeurEtClone_CopientLesValeurs() {
    var propriete = new Propriete("Cle", "Valeur");
    propriete.Commentaire.Add("Commentaire");
    var clone = propriete.CloneEnProfondeur();
    clone.Valeur = "Autre";
    clone.Commentaire.Add("Clone");
    Assert.Equal("Cle", propriete.Cle);
    Assert.Equal("Valeur", propriete.Valeur);
    Assert.Single(propriete.Commentaire);
  }

	[Fact(DisplayName = "Propriete | Avec Cle Vide | Leve Argument Exception")]
	public void Propriete_AvecCleVide_LeveArgumentException() => Assert.Throws<ArgumentException>(() => new Propriete(""));

	[Fact(DisplayName = "Propriete Collection | Ajouter Indexer Rechercher Effacer | Fonctionne")]
  public void ProprieteCollection_AjouterIndexerRechercherEffacer_Fonctionne() {
    var collection = new ProprieteCollection();
    Assert.True(collection.Ajouter("Nom", "Galactic"));
    Assert.False(collection.Ajouter("Nom", "Autre"));
    Assert.True(collection.Contient("Nom"));
    Assert.Equal("Galactic", collection["Nom"]);
    collection["Nom"] = "Shrine";
    Assert.Equal("Shrine", Assert.IsType<Propriete>(collection.RechercheParCle("Nom")).Valeur);
    Assert.True(collection.Effacer("Nom"));
    Assert.False(collection.Contient("Nom"));
  }

  [Fact(DisplayName = "Propriete Collection | Fusionner | Remplace Les Valeurs Et Ajoute Les Commentaires")]
  public void ProprieteCollection_Fusionner_RemplaceLesValeursEtAjouteLesCommentaires() {
    var cible = new ProprieteCollection();
    cible.Ajouter("Nom", "Ancien");
    var source = new ProprieteCollection();
    source.Ajouter("Nom", "Nouveau");
    Assert.IsType<Propriete>(source.RechercheParCle("Nom")).Commentaire.Add("Commentaire");
    cible.Fusionner(source);
    Assert.Equal("Nouveau", cible["Nom"]);
    Assert.Contains("Commentaire", Assert.IsType<Propriete>(cible.RechercheParCle("Nom")).Commentaire);
  }

  [Fact(DisplayName = "Section | Constructeur Et Effacer | Fonctionnent")]
  public void Section_ConstructeurEtEffacer_Fonctionnent() {
    var section = new Section("General");
    section.Commentaire.Add("Commentaire");
    section.Proprietes.Ajouter("Nom", "Valeur");
    section.Effacer(Effacement.Commentaires);
    Assert.Empty(section.Commentaire);
    Assert.Equal(1, section.Proprietes.Compter);
    section.Effacer(Effacement.Proprietes);
    Assert.Equal(0, section.Proprietes.Compter);
  }

  /**
   * <summary>
   *   [EN] Verifies that consecutive section clones retain case-insensitive lookup.
   *   [FR] Vérifie que les copies successives d’une section gardent la recherche insensible à la casse.
   * </summary>
   **/
  [Fact(DisplayName = "Section | Clones Successifs | Conservent Le Comparateur")]
  public void Section_ClonesSuccessifs_ConserventLeComparateur() {
    var Original = new Section("General", StringComparer.OrdinalIgnoreCase);
    Original.Proprietes.Ajouter("Nom", "Galactic");

    Section Copie = Original.CloneEnProfondeur().CloneEnProfondeur();

    Assert.Equal("Galactic", Copie.Proprietes["nom"]);
  }

  [Fact(DisplayName = "Section Collection | Ajouter Rechercher Effacer | Fonctionne")]
  public void SectionCollection_AjouterRechercherEffacer_Fonctionne() {
    var sections = new SectionCollection();
    Assert.True(sections.Ajouter("General"));
    Assert.False(sections.Ajouter("General"));
    Assert.True(sections.Contient("General"));
    Assert.NotNull(sections.RechercheParNom("General"));
    Assert.True(sections.Effacer("General"));
    Assert.False(sections.Contient("General"));
  }

  [Fact(DisplayName = "Donnees Ini | Indexeur | Peut Creer Une Section")]
  public void DonneesIni_Indexeur_PeutCreerUneSection() {
    var donnees = new DonneesIni { CreerDesSectionsSilsNexistentPas = true };
    Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"] = "Galactic";
    Assert.True(donnees.Sections.Contient("General"));
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
  }

  [Fact(DisplayName = "Donnees Ini | Fusionner | Fusionne Globales Et Sections")]
  public void DonneesIni_Fusionner_FusionneGlobalesEtSections() {
    var cible = new DonneesIni { CreerDesSectionsSilsNexistentPas = true };
    cible.ProprieteGlobales.Ajouter("Global", "A");
    var source = new DonneesIni { CreerDesSectionsSilsNexistentPas = true };
    source.ProprieteGlobales.Ajouter("Global", "B");
    Assert.IsType<ProprieteCollection>(source["General"])["Nom"] = "Galactic";
    cible.Fusionner(source);
    Assert.Equal("B", cible.ProprieteGlobales["Global"]);
    Assert.Equal("Galactic", Assert.IsType<ProprieteCollection>(cible["General"])["Nom"]);
  }

  [Fact(DisplayName = "Donnees Ini | Clone En Profondeur | Ne Partage Pas Les Collections")]
  public void DonneesIni_CloneEnProfondeur_NePartagePasLesCollections() {
    var donnees = new DonneesIni { CreerDesSectionsSilsNexistentPas = true };
    Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"] = "Original";
    var clone = donnees.CloneEnProfondeur();
    Assert.IsType<ProprieteCollection>(clone["General"])["Nom"] = "Clone";
    Assert.Equal("Original", Assert.IsType<ProprieteCollection>(donnees["General"])["Nom"]);
    Assert.Equal("Clone", Assert.IsType<ProprieteCollection>(clone["General"])["Nom"]);
  }

  [Fact(DisplayName = "Schema Ini | Valeurs Vides | Retombent Sur Les Valeurs Par Defaut")]
  public void SchemaIni_ValeursVides_RetombentSurLesValeursParDefaut() {
    var schema = new SchemaIni {
      DebutDeSection = " ",
      FinDeSection = " ",
      AttributionDePropriete = " ",
      AttributionDuCommentaire = " "
    };
    Assert.Equal("[", schema.DebutDeSection);
    Assert.Equal("]", schema.FinDeSection);
    Assert.Equal("=", schema.AttributionDePropriete);
    Assert.Equal(";", schema.AttributionDuCommentaire);
  }

  [Fact(DisplayName = "Tampon De Chaine | Ligne De Lecture | Lit Les Lignes")]
  public void TamponDeChaine_LigneDeLecture_LitLesLignes() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader(" Alpha \nBeta"));
    Assert.True(tampon.LigneDeLecture());
    Assert.Equal(" Alpha ", tampon.ToString());
    tampon.Garniture();
    Assert.Equal("Alpha", tampon.ToString());
    Assert.True(tampon.LigneDeLecture());
    Assert.Equal("Beta", tampon.ToString());
  }

  [Fact(DisplayName = "Tampon De Chaine | Plage | Retourne La Sous Chaine")]
  public void TamponDeChaine_Plage_RetourneLaSousChaine() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("ABCDEFG"));
    Assert.True(tampon.LigneDeLecture());
    var plage = TamponDeChaine.Plage.AvecIndex(1, 3);
    Assert.Equal("BCD", tampon.ToString(plage));
    Assert.Equal("BCD", tampon.SousChaine(plage).ToString());
  }

  [Fact(DisplayName = "Ini Modele | Analyse Exception | Expose Les Informations")]
  public void AnalyseException_ExposeLesInformations() {
    var interne = new InvalidOperationException("Interne");
    var exception = new AnalyseException("Erreur", 12, "Contenu", interne);
    Assert.Equal((uint)12, exception.NumeroDeLaLigne);
    Assert.Equal("Contenu", exception.ContenuDeLaLigne);
    Assert.Same(interne, exception.InnerException);
  }
}
