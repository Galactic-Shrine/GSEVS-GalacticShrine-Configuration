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

namespace GalacticShrine.Configuration.Tests.Ini;

public sealed class IniSchemaEtPlageTests {

  [Fact(DisplayName = "Donnees Ini | Schema | Setter Clone Le Schema")]
  public void DonneesIni_Schema_SetterCloneLeSchema() {
    var schema = new SchemaIni { DebutDeSection = "<", FinDeSection = ">" };
    var donnees = new DonneesIni { Schema = schema };

    schema.DebutDeSection = "[";
    schema.FinDeSection = "]";

    Assert.Equal("<", donnees.Schema.DebutDeSection);
    Assert.Equal(">", donnees.Schema.FinDeSection);
  }

  [Fact(DisplayName = "Ini | Schema | Setter Clone Le Schema")]
  public void Ini_Schema_SetterCloneLeSchema() {
    var schema = new SchemaIni { DebutDeSection = "<", FinDeSection = ">" };
    var ini = new IniTestable();

    ini.DefinirSchema(schema);
    schema.DebutDeSection = "[";
    schema.FinDeSection = "]";

    Assert.Equal("<", ini.Schema.DebutDeSection);
    Assert.Equal(">", ini.Schema.FinDeSection);
  }

  [Fact(DisplayName = "Tampon De Chaine | Trouver Sous Chaine | Retourne Plage Vide Quand Absent")]
  public void TamponDeChaine_TrouverSousChaine_RetournePlageVideQuandAbsent() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("Alpha=Beta"));
    Assert.True(tampon.LigneDeLecture());

    TamponDeChaine.Plage plage = tampon.TrouverSousChaine("Gamma");

    Assert.True(plage.EstVide);
    Assert.Equal(0, plage.Demarrage);
    Assert.Equal(0, plage.Taille);
  }

  [Fact(DisplayName = "Tampon De Chaine | Redimensionner | Avec Valeurs Invalides Ne Modifie Pas Le Tampon")]
  public void TamponDeChaine_Redimensionner_AvecValeursInvalides_NeModifiePasLeTampon() {
    var tampon = new TamponDeChaine();
    tampon.Reinitialiser(new StringReader("ABCDEFG"));
    Assert.True(tampon.LigneDeLecture());
    tampon.Redimensionner(1, 3);
    Assert.Equal("BCD", tampon.ToString());

    tampon.Redimensionner(-1, 2);
    Assert.Equal("BCD", tampon.ToString());

    tampon.Redimensionner(0, -1);
    Assert.Equal("BCD", tampon.ToString());

    tampon.Redimensionner(0, 100);
    Assert.Equal("BCD", tampon.ToString());
  }

  [Fact(DisplayName = "Plage | De L Index ALa Taille | Avec Valeurs Invalides Retourne Plage Vide")]
  public void Plage_DeLIndexALaTaille_AvecValeursInvalides_RetournePlageVide() {
    Assert.True(TamponDeChaine.Plage.DeL_IndexA_LaTaille(-1, 2).EstVide);
    Assert.True(TamponDeChaine.Plage.DeL_IndexA_LaTaille(0, 0).EstVide);
    Assert.True(TamponDeChaine.Plage.DeL_IndexA_LaTaille(0, -1).EstVide);
  }

  [Fact(DisplayName = "Plage | Avec Index | Avec Index Fin Avant Debut Retourne Plage Vide")]
  public void Plage_AvecIndex_AvecIndexFinAvantDebut_RetournePlageVide() {
    TamponDeChaine.Plage plage = TamponDeChaine.Plage.AvecIndex(5, 3);

    Assert.True(plage.EstVide);
    Assert.Equal(0, plage.Demarrage);
    Assert.Equal(0, plage.Taille);
  }

  private sealed class IniTestable : global::GalacticShrine.Configuration.Ini {

    public void DefinirSchema(SchemaIni schema) {
      Schema = schema;
    }
  }
}
