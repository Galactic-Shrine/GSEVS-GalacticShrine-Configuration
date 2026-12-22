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

using System.Security.Cryptography;
using GalacticShrine.Configuration;
using GalacticShrine.Configuration.Configuration;
using GalacticShrine.Configuration.Securite.GsC;

namespace GalacticShrine.Configuration.Tests.GsC;

public sealed class GsCCryptageTests {

  [Fact(DisplayName = "Cryptage GsC | Est Un Contenu Crypte | Reconnait Entete")]
  public void CryptageGsC_EstUnContenuCrypte_ReconnaitEntete() {
    Assert.True(CryptageGsC.EstUnContenuCrypte("GSCC:1\nAAAA"));
    Assert.False(CryptageGsC.EstUnContenuCrypte("<{Application}>"));
    Assert.False(CryptageGsC.EstUnContenuCrypte(null!));
  }

  [Fact(DisplayName = "Cryptage GsC | Chiffrer Dechiffrer | Retourne Le Contenu Clair")]
  public void CryptageGsC_ChiffrerDechiffrer_RetourneLeContenuClair() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test", Iterations = 1000 };
    string contenu = "<{Application}>\nNom ~> \"Galactic-Shrine\";\n";

    string chiffre = CryptageGsC.Chiffrer(contenu, options);
    string clair = CryptageGsC.Dechiffrer(chiffre, options);

    Assert.StartsWith("GSCC:1", chiffre);
    Assert.Contains("KDF:PBKDF2-SHA256", chiffre);
    Assert.Contains("ITERATIONS:1000", chiffre);
    Assert.Contains("CIPHER:AES-256-GCM", chiffre);
    Assert.Contains("SALT:", chiffre);
    Assert.Contains("NONCE:", chiffre);
    Assert.Contains("TAG-SIZE:", chiffre);
    Assert.Contains("TAG:", chiffre);
    Assert.Contains("DATA:", chiffre);
    Assert.DoesNotContain("Galactic-Shrine", chiffre);
    Assert.Equal(contenu, clair);
  }

  [Fact(DisplayName = "Cryptage GsC | Chiffrer | Avec Options Null Leve Argument Null Exception")]
  public void CryptageGsC_Chiffrer_AvecOptionsNull_LeveArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => CryptageGsC.Chiffrer("Contenu", null!));
  }

  [Fact(DisplayName = "Cryptage GsC | Chiffrer | Sans Mot De Passe Leve Invalid Operation Exception")]
  public void CryptageGsC_Chiffrer_SansMotDePasse_LeveInvalidOperationException() {
    OptionsCryptageGsC options = new();

    Assert.Throws<InvalidOperationException>(() => CryptageGsC.Chiffrer("Contenu", options));
  }

  [Fact(DisplayName = "Cryptage GsC | Dechiffrer | Sans Entete Leve Invalid Operation Exception")]
  public void CryptageGsC_Dechiffrer_SansEntete_LeveInvalidOperationException() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test" };

    Assert.Throws<InvalidOperationException>(() => CryptageGsC.Dechiffrer("Contenu", options));
  }

  [Fact(DisplayName = "Cryptage GsC | Dechiffrer | Avec Paquet Incomplet Leve Format Exception")]
  public void CryptageGsC_Dechiffrer_AvecPaquetIncomplet_LeveFormatException() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test" };
    string contenu = "GSCC:1\n" + Convert.ToBase64String(new byte[] { 1, 2, 3 });

    Assert.ThrowsAny<FormatException>(() => CryptageGsC.Dechiffrer(contenu, options));
  }

  [Fact(DisplayName = "GsC | Cryptage | Sauvegarde Et Relit Un Fichier GsCc")]
  public void GsC_Cryptage_SauvegardeEtRelitUnFichierGsCc() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.Cryptage.EstActif = true;
    configuration.Configuration.Cryptage.MotDePasse = "Mot-De-Passe-Test";
    configuration.Configuration.Cryptage.Iterations = 1000;
    string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + Fichier.Extension["Gs"][1]);

    try {
      DonneesGsC donnees = configuration.Analyse("""
<{Application}>
Nom ~> "Galactic-Shrine";
""");

      configuration.Sauvegarder(chemin, donnees);
      string contenu = File.ReadAllText(chemin);

      Assert.StartsWith("GSCC:1", contenu);
      Assert.Contains("KDF:PBKDF2-SHA256", contenu);
      Assert.Contains("DATA:", contenu);
      Assert.DoesNotContain("Galactic-Shrine", contenu);

      DonneesGsC relu = configuration.Ouvrir(chemin);
      Assert.Equal("Galactic-Shrine", relu.ObtenirSection("Application").ObtenirValeur("Nom").EnChaine());
    }
    finally {
      if(File.Exists(chemin)) {
        File.Delete(chemin);
      }
    }
  }

  [Fact(DisplayName = "GsC | Cryptage | Extension GsCc Force Le Chiffrement")]
  public void GsC_Cryptage_ExtensionGsCcForceLeChiffrement() {
    var configuration = new GsCConfiguration();
    configuration.Configuration.Cryptage.EstActif = false;
    configuration.Configuration.Cryptage.MotDePasse = "Mot-De-Passe-Test";
    configuration.Configuration.Cryptage.Iterations = 1000;
    string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + Fichier.Extension["Gs"][1]);

    try {
      DonneesGsC donnees = configuration.Analyse("Nom ~> \"Galactic-Shrine\";");

      configuration.Sauvegarder(chemin, donnees);
      string contenu = File.ReadAllText(chemin);

      Assert.StartsWith("GSCC:1", contenu);
      Assert.Contains("DATA:", contenu);
      Assert.DoesNotContain("Galactic-Shrine", contenu);
    }
    finally {
      if(File.Exists(chemin)) {
        File.Delete(chemin);
      }
    }
  }

  [Fact(DisplayName = "GsC | Cryptage | Sauvegarder GsCc Sans Mot De Passe Leve Invalid Operation Exception")]
  public void GsC_Cryptage_SauvegarderGsCcSansMotDePasse_LeveInvalidOperationException() {
    var configuration = new GsCConfiguration();
    DonneesGsC donnees = configuration.Analyse("Nom ~> \"Galactic-Shrine\";");
    string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + Fichier.Extension["Gs"][1]);

    Assert.Throws<InvalidOperationException>(() => configuration.Sauvegarder(chemin, donnees));
  }

  [Fact(DisplayName = "GsC | Cryptage | Ouvrir GsCc Avec Mauvais Mot De Passe Leve Cryptographic Exception")]
  public void GsC_Cryptage_OuvrirGsCcAvecMauvaisMotDePasse_LeveCryptographicException() {
    var configurationEcriture = new GsCConfiguration();
    configurationEcriture.Configuration.Cryptage.MotDePasse = "Mot-De-Passe-Test";
    configurationEcriture.Configuration.Cryptage.Iterations = 1000;
    var configurationLecture = new GsCConfiguration();
    configurationLecture.Configuration.Cryptage.MotDePasse = "Mauvais-Mot-De-Passe";
    configurationLecture.Configuration.Cryptage.Iterations = 1000;
    string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + Fichier.Extension["Gs"][1]);

    try {
      DonneesGsC donnees = configurationEcriture.Analyse("Nom ~> \"Galactic-Shrine\";");
      configurationEcriture.Sauvegarder(chemin, donnees);

      Assert.ThrowsAny<CryptographicException>(() => configurationLecture.Ouvrir(chemin));
    }
    finally {
      if(File.Exists(chemin)) {
        File.Delete(chemin);
      }
    }
  }

  [Fact(DisplayName = "Cryptage GsC | Dechiffrer | Refuse Ancienne Enveloppe")]
  public void CryptageGsC_Dechiffrer_RefuseAncienneEnveloppe() {
    OptionsCryptageGsC options = new() { MotDePasse = "Mot-De-Passe-Test", Iterations = 1000 };
    string ancienneEnveloppe = "GSCC:1\n" + Convert.ToBase64String(new byte[] { 1, 2, 3, 4 });

    Assert.ThrowsAny<FormatException>(() => CryptageGsC.Dechiffrer(ancienneEnveloppe, options));
  }

  private static string LireChamp(string Contenu, string Nom) {
    foreach(string ligne in Contenu.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n')) {
      if(ligne.StartsWith(Nom + ":", StringComparison.OrdinalIgnoreCase)) {
        return ligne[(Nom.Length + 1)..].Trim();
      }
    }

    throw new InvalidOperationException("Champ absent : " + Nom);
  }


}
