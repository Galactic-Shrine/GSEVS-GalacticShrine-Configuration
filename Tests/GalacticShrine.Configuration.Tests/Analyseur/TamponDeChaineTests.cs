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

using GalacticShrine.Configuration.Analyseur;
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Enumeration.Configuration;

namespace GalacticShrine.Configuration.Tests.Analyseur;

public sealed class TamponDeChaineTests {

  [Fact(DisplayName = "Analyseur Ini | Clone En Profondeur | Copie Toutes Les Options Completes")]
  public void AnalyseurIni_CloneEnProfondeur_CopieToutesLesOptionsCompletes() {
    var analyseur = new AnalyseurIni {
      InsensibleA_LaCasse = true,
      AnalyseDesCommentaires = false,
      LancerDesExceptionsEnCasDerreur = false,
      SauterLesLignesInvalides = true,
      HabillagePropriete = false,
      HabillageSections = false,
      HabillageCommentaires = false,
      AutoriserLesSectionsDupliquees = true,
      AutoriserLesClesSansSection = false,
      ComportementDesProprietesDupliquees = ComportementDesProprietesDupliquees.AutoriserEtConcatenerLesValeurs,
      ConcatenerLesChainesDeProprietesDupliquees = "|"
    };

    AnalyseurIni clone = analyseur.CloneEnProfondeur();

    Assert.NotSame(analyseur, clone);
    Assert.True(clone.InsensibleA_LaCasse);
    Assert.False(clone.AnalyseDesCommentaires);
    Assert.False(clone.LancerDesExceptionsEnCasDerreur);
    Assert.True(clone.SauterLesLignesInvalides);
    Assert.False(clone.HabillagePropriete);
    Assert.False(clone.HabillageSections);
    Assert.False(clone.HabillageCommentaires);
    Assert.True(clone.AutoriserLesSectionsDupliquees);
    Assert.False(clone.AutoriserLesClesSansSection);
    Assert.Equal(ComportementDesProprietesDupliquees.AutoriserEtConcatenerLesValeurs, clone.ComportementDesProprietesDupliquees);
    Assert.Equal("|", clone.ConcatenerLesChainesDeProprietesDupliquees);
  }

  [Fact(DisplayName = "Tampon De Chaine | Demarrage Avec | Avec Chaine Vide Retourne False")]
  public void TamponDeChaine_DemarrageAvec_AvecChaineVide_RetourneFalse() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("Alpha"));
    Assert.True(tampon.LigneDeLecture());

    Assert.False(tampon.DemarrageAvec(string.Empty));
  }

  [Fact(DisplayName = "Tampon De Chaine | Demarrage Avec | Avec Prefixe Valide Retourne True")]
  public void TamponDeChaine_DemarrageAvec_AvecPrefixeValide_RetourneTrue() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("Alpha"));
    Assert.True(tampon.LigneDeLecture());

    Assert.True(tampon.DemarrageAvec("Al"));
  }

  [Fact(DisplayName = "Tampon De Chaine | Demarrage Avec | Avec Prefixe Plus Long Retourne False")]
  public void TamponDeChaine_DemarrageAvec_AvecPrefixePlusLong_RetourneFalse() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("Alpha"));
    Assert.True(tampon.LigneDeLecture());

    Assert.False(tampon.DemarrageAvec("Alphabet"));
  }

  [Fact(DisplayName = "Tampon De Chaine | Changements Dans Les Rejets | Restaure Toute La Ligne")]
  public void TamponDeChaine_ChangementsDansLesRejets_RestaureTouteLaLigne() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("ABCDEFG"));
    Assert.True(tampon.LigneDeLecture());
    tampon.Redimensionner(2, 3);
    Assert.Equal("CDE", tampon.ToString());

    tampon.ChangementsDansLesRejets();

    Assert.Equal("ABCDEFG", tampon.ToString());
  }

  [Fact(DisplayName = "Tampon De Chaine | Avalez Copie | Garde Une Plage Independante")]
  public void TamponDeChaine_AvalezCopie_GardeUnePlageIndependante() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("ABCDEFG"));
    Assert.True(tampon.LigneDeLecture());
    tampon.Redimensionner(1, 3);

    TamponDeChaine copie = tampon.AvalezCopie();
    copie.Redimensionner(1, 1);

    Assert.Equal("BCD", tampon.ToString());
    Assert.Equal("C", copie.ToString());
  }

  [Fact(DisplayName = "Tampon De Chaine | Redimensionner Entre Les Index | Retourne La Bonne Plage")]
  public void TamponDeChaine_RedimensionnerEntreLesIndex_RetourneLaBonnePlage() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("ABCDEFG"));
    Assert.True(tampon.LigneDeLecture());

    tampon.RedimensionnerEntreLesIndex(2, 4);

    Assert.Equal("CDE", tampon.ToString());
  }

  [Fact(DisplayName = "Tampon De Chaine | To String | Avec Plage Invalide Retourne Chaine Vide")]
  public void TamponDeChaine_ToString_AvecPlageInvalide_RetourneChaineVide() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("ABCDEFG"));
    Assert.True(tampon.LigneDeLecture());

    string resultat = tampon.ToString(TamponDeChaine.Plage.DeL_IndexA_LaTaille(99, 1));

    Assert.Equal(string.Empty, resultat);
  }
}
