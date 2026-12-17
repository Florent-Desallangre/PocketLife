# Statut

Dernière mise à jour : 17 décembre 2026.

## Environnement vérifié

| Outil | Attendu | Constat |
| --- | --- | --- |
| macOS | compatible Unity 6.3 | 26.2 (25C56), Apple M1 Pro, 16 Go de RAM |
| Disque libre | 30–50 Go | 28 Go après installation de Blender et du module iOS. Marge juste pour les caches Unity et les builds. |
| Git | installé | 2.50.1 (Apple Git-155) |
| Xcode | stable, pas une bêta | 26.5 (17F42), `xcode-select` pointe vers `/Applications/Xcode.app` |
| Unity Hub | installé | présent dans `/Applications/Unity Hub.app` |
| Unity Editor | 6000.3.x LTS | **6000.3.23f1** (`09d2ecc7fb28`), natif arm64 |
| Android Build Support | installé | présent, avec OpenJDK, SDK et NDK du module Unity |
| iOS Build Support | installé | présent : `PlaybackEngines/iOSSupport` (installé le 17 décembre 2026 via Unity Hub) |
| Blender | 5.2 LTS | **5.2.6 LTS** installé dans `/Applications/Blender.app` (build du 15 décembre 2026, hash `7ff2de0bb2c1`). Somme SHA-256 du DMG vérifiée. |
| Rider / VS Code | l'un des deux | absents de `/Applications` |
| IDE utilisé | documenté | Cursor |
| Licence Unity | active | **Unity Personal**, groupe `9072440673335-UnityPersXXXX`, expiration illimitée |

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

- Licence Personal reconnue après redémarrage du Hub. Le jeton cloud reste indisponible, sans bloquer l'ouverture.
- Première ouverture : échec de compilation, Input System 1.12.0, `BuildTarget.ReservedCFE`. Journal : `~/Developer/unity-reopen-pocketlife.log`.
- Seconde ouverture après passage à Input System 1.20.2 : `Exiting batchmode successfully`, code **0**. Journal : `~/Developer/unity-reopen-pocketlife-2.log`.
- `Packages/packages-lock.json` régénéré. URP 17.3.0, Cinemachine 3.1.8, Input System 1.20.2, AI Navigation 2.0.0, Test Framework 1.6.0.
- Aucun test EditMode/PlayMode n'a été exécuté.
- Aucun build Android ou iOS n'a été produit.
- Le module iOS est installé. Aucun export Xcode n'a encore été fait.

## À résoudre

- Phase 0 est ouverte dans l'éditeur. Il reste les scènes Bootstrap et Neighborhood, le déplacement et la caméra (Phase 1), puis un build Android sur appareil.

## Prochaine étape

Créer les scènes Bootstrap et Neighborhood, un personnage placeholder, la caméra Cinemachine et le déplacement tactile.

## Intervention utilisateur

Aucune pour continuer dans l'éditeur. Un téléphone Android branché sera nécessaire seulement pour le build de test de la Phase 1.
