# Statut

Dernière mise à jour : 17 décembre 2026.

## Environnement vérifié

| Outil | Attendu | Constat |
| --- | --- | --- |
| macOS | compatible Unity 6.3 | 26.2 (25C56), Apple M1 Pro, 16 Go de RAM |
| Disque libre | 30–50 Go | environ 33 Go sur le volume de données |
| Git | installé | 2.50.1 (Apple Git-155) |
| Xcode | stable, pas une bêta | 26.5 (17F42), `xcode-select` pointe vers `/Applications/Xcode.app` |
| Unity Hub | installé | présent dans `/Applications/Unity Hub.app` |
| Unity Editor | 6000.3.x LTS | **6000.3.23f1** (`09d2ecc7fb28`), natif arm64 |
| Android Build Support | installé | présent, avec OpenJDK, SDK et NDK du module Unity |
| iOS Build Support | installé | **absent** (`modules.json` : `selected: false`) |
| Blender | 5.2 LTS | **5.2.6 LTS** installé dans `/Applications/Blender.app` (build du 15 décembre 2026, hash `7ff2de0bb2c1`). Somme SHA-256 du DMG vérifiée. |
| Rider / VS Code | l'un des deux | absents de `/Applications` |
| IDE utilisé | documenté | Cursor |
| Licence Unity | active | **absente** : jeton d'accès Hub indisponible |

## Projet

- Emplacement : `/Users/florent/Developer/PocketLife`
- Dépôt : https://github.com/Florent-Desallangre/PocketLife
- Création : modèle Unity `com.unity.template.urp-blank` 17.0.14 (affichage Hub : 3D URP), fichier `com.unity.template.3d-cross-platform-17.0.14.tgz`
- Color space déjà Linear (`m_ActiveColorSpace: 1`)
- Input System déjà actif (`activeInputHandler: 1`, nouveau système seul)
- Android : IL2CPP (`scriptingBackend.Android: 1`), architecture ARM64 (`AndroidTargetArchitectures: 2`)
- Orientation : autorotation conservée, portraits désactivés
- Identifiant provisoire : `com.studio.lifesimulation.game`

## Vérifié

- L'éditeur 6000.3.23f1 démarre en batchmode et clone le modèle URP (dossiers `Assets`, `Packages`, `ProjectSettings` présents).
- Il s'arrête ensuite : `No valid Unity Editor license found`, code de sortie **198**.
- Journal : `/Users/florent/Developer/unity-create-pocketlife.log`
- Aucun test EditMode/PlayMode n'a été exécuté.
- Aucun build Android ou iOS n'a été produit.
- Le projet n'a pas été rouvert après fermeture : la licence bloque cette preuve.

## À résoudre

- Activer une licence Unity dans le Hub, connecté au compte qui possède l'éditeur.
- Rouvrir le projet et confirmer l'absence d'erreur de compilation et de package manquant.
- Régénérer `Packages/packages-lock.json` (le verrou du modèle était incohérent avec le manifeste, il a été retiré).
- Installer le module iOS Build Support de 6000.3.23f1.

## Prochaine étape

Dès que la licence est active : ouvrir le projet, résoudre les packages (URP, Input System, Cinemachine 3.1.8, AI Navigation, Test Framework, uGUI), puis créer les scènes Bootstrap et Neighborhood (Phase 1).

## Intervention utilisateur

Une seule action est bloquante :

1. Ouvrir **Unity Hub**, se connecter, et activer une licence (Personal ou autre) pour Unity **6000.3.23f1**.
2. Dans ce même Hub, ajouter le module **iOS Build Support** à cet éditeur.
