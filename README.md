[README.md](https://github.com/user-attachments/files/36807106/README.md)
# SCRCPY GUI & Installer

Une interface graphique Windows pour [scrcpy](https://github.com/Genymobile/scrcpy), et un installateur qui télécharge la dernière version de scrcpy depuis GitHub.

scrcpy permet d’afficher et de contrôler un téléphone Android depuis un PC. Ce projet évite d’avoir à taper les options en ligne de commande.

## Aperçu

| Affichage | Nouvel écran | Contrôles |
|---|---|---|
| ![Onglet Affichage](Images/affichage.png) | ![Onglet Nouvel écran](Images/nouvel-ecran.png) | ![Onglet Contrôles](Images/controles.png) |

## Fonctionnalités

### SCRCPY GUI

- **Affichage :** débit vidéo, FPS max, codec (H.264, H.265, AV1), plein écran, premier plan, son coupé.
- **Nouvel écran :** duplication ou écran virtuel, avec résolution, ratio (16:9, 16:10, 5:3, 21:9, 4:3), orientation et DPI.
- **Contrôles :** manettes (UHID ou AOA), écran du téléphone éteint, maintien en éveil, affichage des touches, mode affichage seul.
- **Enregistrement :** sauvegarde de la vidéo en MP4 ou MKV.
- **Terminal :** commandes adb sans taper `adb`, et un journal par instance de scrcpy.
- **Préréglages :** enregistrement, chargement et suppression de tes configurations.

### Installateur

- Télécharge la dernière version 64 bits de scrcpy depuis son dépôt officiel.
- Installe ou met à jour, avec ou sans SCRCPY GUI.
- Deux emplacements possibles :
  - utilisateur actuel : `%LOCALAPPDATA%\SCRCPY`
  - tous les utilisateurs : `C:\Program Files\SCRCPY` (droits administrateur)
- Crée en option un dossier `SCRCPY` dans le menu Démarrer.
- Désinstalle scrcpy.

## Prérequis

- Windows 10 ou 11 (64 bits) avec .NET Framework 4.x.
- Un téléphone Android avec le **débogage USB** activé.
- Une connexion Internet pour l’installateur.
- scrcpy 3.0 ou plus pour le mode **Nouvel écran** (de préférence avec Android 11 ou plus).

## Installation

1. Lance `SCRCPY Installer/ScrcpyInstaller.exe`.
2. Choisis **Installer ou mettre à jour SCRCPY**, l’emplacement et les options.
3. Active le débogage USB sur le téléphone, branche-le et accepte l’autorisation.
4. Ouvre **Scrcpy GUI** depuis le menu Démarrer.

Les exécutables ne sont pas signés : Windows SmartScreen peut afficher un avertissement. Vérifie que le fichier vient bien de ce dépôt, ou compile-le toi-même.

> [!WARNING]
> Pour une mise à jour, l’installateur **supprime le dossier SCRCPY existant** à l’emplacement choisi avant de télécharger la nouvelle version. La désinstallation le supprime aussi. N’y garde aucun fichier personnel, comme des enregistrements vidéo.

## Utilisation

1. Vérifie que l’en-tête affiche **Connecté**. Sinon, clique sur **Actualiser**.
2. Règle les options dans les onglets. Un champ vide garde la valeur par défaut de scrcpy.
3. Clique sur **Lancer**.

Si `scrcpy.exe` n’est pas trouvé, clique sur **Parcourir** et sélectionne-le.

### Terminal

Tape une commande adb sans le préfixe, puis **Entrée** :

```
devices
shell
logcat
install "C:\chemin\monapp.apk"
```

Les flèches haut et bas rappellent les commandes précédentes. Utilise **Arrêter la commande** pour stopper `logcat`, et `exit` pour quitter `shell`.

### Préréglages

Tape un nom dans **Préréglage**, puis clique sur **Enregistrer**. Les préréglages sont stockés dans `%APPDATA%\ScrcpyGui`.

## Compilation

Aucun Visual Studio n’est nécessaire : les scripts utilisent le compilateur C# fourni avec Windows.

**Interface :** lance `SCRCPY Gui/compiler.bat`. Ferme d’abord l’application si elle est ouverte.

**Installateur :** copie le `ScrcpyGui.exe` compilé dans `SCRCPY Installer`, puis lance le `compiler.bat` de ce dossier.

## Structure du projet

```
SCRCPY Gui/          code source, icône, logo et exécutable de l’interface
SCRCPY Installer/    code source, manifeste, icône et exécutable de l’installateur
*.png                captures d’écran
LICENSE
README.md
```

## Dépannage

| Problème | Solution |
|---|---|
| Aucun téléphone détecté | Vérifie le câble et le débogage USB, puis clique sur **Actualiser**. |
| `unauthorized` dans `devices` | Accepte l’autorisation sur le téléphone. |
| Les manettes ne répondent pas | Essaie `uhid`. `aoa` fonctionne seulement en USB. |
| scrcpy se ferme aussitôt | Consulte son journal dans l’onglet **Terminal**. |

## Crédits et licence

[scrcpy](https://github.com/Genymobile/scrcpy) est développé par Genymobile. Ce projet n’est pas affilié à Genymobile.

Distribué sous licence MIT. Voir [LICENSE](LICENSE).
