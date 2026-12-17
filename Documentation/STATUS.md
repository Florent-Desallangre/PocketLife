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

## Phase 1 en cours

- Scènes `Bootstrap` et `Neighborhood` dans le build. Bootstrap charge le quartier.
- Personnage capsule, CharacterController 1,8 m / rayon 0,3 m, marche 5,2 m/s, course 7,6 m/s.
- Caméra Cinemachine : distance 18 m, pitch 24–48° (départ 34°), FOV 40°. En marchant, elle se place derrière le personnage et finit son mouvement même si le stick est relâché.
- Contrôles : clavier/souris via Input System, joystick virtuel en bas à gauche, zone de regard à droite, bouton Courir.
- Horloge : une minute réelle = une heure de jeu, indépendante de `timeScale`. Le quartier commence au jour 1, 08:00. Le bouton Temps en haut à gauche passe par x1, x2, x3 et Pause.
- Besoins : faim 80 et énergie 90 au départ, affichées sous l'heure. Elles baissent avec le temps. Dans la maison, Dormir avance de 8 heures et remplit l'énergie. Manger rend 40 de faim. La lumière du soleil suit l'heure.
- Portefeuille : 500 pièces en haut à droite. Une pièce dans le jardin en ajoute 20, une seule fois. À l'épicerie, Acheter dépense 15 pièces pour un encas.
- Voisins : Saluer à moins de 3 m. L'affinité monte moins à chaque salut, avec un court délai. La réplique donne le prénom. Le bouton Voisins liste les niveaux. La boîte aux lettres dit qu'elle est vide.
- Avenue : les ampoules jaunissent quand le jour baisse. Une pièce est aussi dans le parc.
- Bancs : S'asseoir rend 12 d'énergie, avec un délai. Le panneau de la place se lit. Au café, Boire coûte 20 pièces et rend 15 d'énergie.
- Le ciel passe du bleu au bleu nuit avec l'heure. Les deux fenêtres de la façade s'allument en même temps que les réverbères.
- La boîte aux lettres de la maison donne 25 pièces, une fois par jour de jeu. Les autres sont vides.
- Sauvegarde : automatique toutes les 30 secondes, et bouton Sauver. Heure, besoins, pièces, affinités et objet ramassé reviennent au prochain Play.
- Monde Willow Creek : le plan est dans `Assets/_Project/Resources/World/world_definition.json`. Au Play, les deux zones (résidentiel 800–1200, centre-ville 400–800) apparaissent en volumes. Le joueur apparaît devant sa maison, au point (920, 1015.53). La maison fait 5,75 m de large, cinq largeurs de personnage. Un chemin mène à l'avenue, avec des arbres le long de la rue et dans le parc. Le bouton Entrer (touche E) ouvre une pièce avec un lit, une table, un tapis et une fenêtre ; Sortir ramène devant la porte.
- Pour essayer : ouvrir le projet et lancer la scène Bootstrap.

## Vérifié

- Licence Personal reconnue après redémarrage du Hub. Le jeton cloud reste indisponible, sans bloquer l'ouverture.
- Première ouverture : échec de compilation, Input System 1.12.0, `BuildTarget.ReservedCFE`. Journal : `~/Developer/unity-reopen-pocketlife.log`.
- Seconde ouverture après passage à Input System 1.20.2 : `Exiting batchmode successfully`, code **0**. Journal : `~/Developer/unity-reopen-pocketlife-2.log`.
- `Packages/packages-lock.json` régénéré. URP 17.3.0, Cinemachine 3.1.8, Input System 1.20.2, AI Navigation 2.0.0, Test Framework 1.6.0.
- EditMode : 6 tests passés (`/tmp/pocketlife-editmode.xml`, 17 décembre 2026).
- PlayMode : `PlayerMovesWhenInputIsHeld` passé (`/tmp/pocketlife-playmode.xml`). Le pas de temps a été fixé à 1/30 s, parce que le mode batch enchaîne des images trop courtes pour le CharacterController.
- Build Android Development installé et lancé sur l'ASUS ROG Phone `ASUS_I005DA` (Android 11, ARM64), le 17 décembre 2026. APK : `Builds/Android/LifeSimulation-dev.apk`. L'application était au premier plan après le lancement. Les 30 FPS, le tactile et la fluidité n'ont pas encore été mesurés sur l'appareil.
- Le module iOS est installé. Aucun export Xcode n'a encore été fait.

## À résoudre

- L'essai sur le ROG Phone a trouvé la marche et la caméra nettement mieux. Les 30 FPS ne sont pas mesurés. Pas de nouveau build téléphone pour l'instant.
- Pas encore de NavMesh ni de passage entre scènes. Les deux zones sont dans Neighborhood. Seule la maison du joueur a un intérieur, une pièce unique. L'épicerie vend un encas. Les autres portes affichent Fermé.

## Prochaine étape

Jouer depuis Bootstrap : saluer un voisin, ouvrir le carnet, ramasser les pièces, lire la boîte, s'asseoir, acheter à l'épicerie, boire au café, accélérer jusqu'à la nuit pour voir le ciel et les fenêtres, puis Sauver et relancer. Les tests EditMode de ces tours sont écrits, pas encore lancés dans Unity. La mesure des 30 FPS attend un prochain build.

## Intervention utilisateur

Garder le ROG Phone branché si un nouveau build est nécessaire. Pour rejouer tout de suite, l'application LifeSimulation est déjà installée.
