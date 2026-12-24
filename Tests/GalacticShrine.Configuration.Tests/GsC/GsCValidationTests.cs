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
using GalacticShrine.Configuration.Validation.GsC;
using GalacticShrine.Enumeration.Configuration.GsC;
using GalacticShrine.Modele.Configuration.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCValidationTests {

  [Fact(DisplayName = "GsC Validation | Schema Valide | Retourne Resultat Valide")]
  public void GsCValidation_SchemaValide_RetourneResultatValide() {
    GsCConfiguration configuration = new();
    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Galactic-Shrine";
Version ~> 1;
Actif ~> true;
""");

    SchemaValidationGsC schema = new SchemaValidationGsC()
      .AjouterSectionObligatoire("Application")
      .Ajouter("Application", "Nom", TypeValeurGsC.Chaine)
      .Ajouter("Application", "Version", TypeValeurGsC.Entier)
      .Ajouter("Application", "Actif", TypeValeurGsC.Booleen);

    ResultatValidationGsC resultat = configuration.Valider(donnees, schema);

    Assert.True(resultat.EstValide);
    Assert.Empty(resultat.Erreurs);
  }

  [Fact(DisplayName = "GsC Validation | Type Invalide | Retourne Erreur")]
  public void GsCValidation_TypeInvalide_RetourneErreur() {
    GsCConfiguration configuration = new();
    DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Version ~> "1";
""");

    SchemaValidationGsC schema = new SchemaValidationGsC()
      .Ajouter("Application", "Version", TypeValeurGsC.Entier);

    ResultatValidationGsC resultat = configuration.Valider(donnees, schema);

    Assert.False(resultat.EstValide);
    Assert.Equal(ValidateurGsC.CodeTypeInvalide, Assert.IsType<ErreurValidationGsC>(resultat.PremiereErreur).Code);
    Assert.Equal(TypeValeurGsC.Entier, Assert.IsType<ErreurValidationGsC>(resultat.PremiereErreur).TypeAttendu);
    Assert.Equal(TypeValeurGsC.Chaine, Assert.IsType<ErreurValidationGsC>(resultat.PremiereErreur).TypeActuel);
  }
}
