# Décisions

Les choix du document maître ne sont pas redécrits ici. Ce fichier ne contient que les écarts ou les précisions prises parce que l'environnement l'imposait.

## 2026-12-17 — Emplacement et nom

- Le dépôt demandé est `PocketLife` : `/Users/florent/Developer/PocketLife`, remote `https://github.com/Florent-Desallangre/PocketLife.git`.
- Le produit Unity, le nom affiché et l'identifiant de bundle restent ceux du document : `LifeSimulation`, `com.studio.lifesimulation.game`.
- `companyName` provisoire : `Studio`, pour rester aligné avec le bundle. À remplacer avant toute distribution.

## 2026-12-17 — Version Unity verrouillée

- Éditeur déjà installé : **6000.3.23f1** (`09d2ecc7fb28`), dernier correctif 6000.3 présent sur la machine.
- Écrit dans `ProjectSettings/ProjectVersion.txt`. Ne pas changer d'éditeur sans raison technique démontrée.

## 2026-12-17 — Modèle de projet

- Le modèle Hub « Universal 3D » de Unity 6.3 s'appelle `com.unity.template.urp-blank` 17.0.14, paquet `com.unity.template.3d-cross-platform`.
- C'est le modèle URP retenu. Le modèle `3d-high-end` n'est pas utilisé.

## 2026-12-17 — Packages

Conservés, car exigés ou nécessaires au modèle mobile :

- `com.unity.render-pipelines.universal` 17.3.0
- `com.unity.inputsystem` 1.20.2 (voir la décision de compilation ci-dessous)
- `com.unity.ai.navigation` 2.0.0
- `com.unity.test-framework` 1.6.0
- `com.unity.ugui` 2.0.0
- `com.unity.ide.rider` 3.0.27 et `com.unity.ide.visualstudio` 2.0.22 (intégration éditeur, pas du gameplay)

Ajouté :

- `com.unity.cinemachine` **3.1.8**, dernière version stable publiée sur `packages.unity.com` le 17 décembre 2026. Dépendance Unity déclarée : 2022.3. Aucune dépendance URP directe. Pas une version preview.

Retirés du modèle, car hors périmètre V1 :

- `com.unity.collab-proxy` (le contrôle de version est Git)
- `com.unity.visualscripting` (logique en C#)
- `com.unity.timeline` (aucun besoin identifié)

Localization et Addressables ne sont pas installés.

`Packages/packages-lock.json` livré par le modèle indiquait Input System 1.8.1 alors que le manifeste demande 1.12.0. Ce verrou n'a pas été régénéré par l'éditeur (arrêt licence). Il est supprimé jusqu'à la première ouverture sous licence, qui devra le réécrire. Ne pas le réintroduire à la main.

## 2026-12-17 — Joueur

- Autorotation laissée active, portraits désactivés. Le téléphone peut passer de paysage gauche à paysage droit. Le portrait est refusé.
- Résolution par défaut de la vue Game : 1920×1080, pour coller au paysage 16:9.
- Android déjà IL2CPP et ARM64 dans le modèle. Ces valeurs sont conservées.
- `productGUID` du modèle était nul. Une valeur fixe a été écrite pour que le projet ait un identifiant stable avant la première ouverture : `7c4e9a2b18d64f0e9b6c3a51d8e07f24`.

## 2026-12-17 — IDE

- Rider et Visual Studio Code ne sont pas installés.
- L'IDE de travail est Cursor. Le champ External Script Editor sera pointé vers Cursor à la première ouverture sous licence.

## 2026-12-17 — Input System 1.20.2

Le modèle URP demandait `com.unity.inputsystem` 1.12.0. À la première ouverture sous licence, la compilation s'arrête :

`InputSystemPluginControl.cs(47,25): error CS0117: 'BuildTarget' does not contain a definition for 'ReservedCFE'`

`BuildTarget.ReservedCFE` n'existe plus dans Unity 6000.3.23f1. Le correctif le moins large est la branche Input System dont le minimum déclaré est Unity 6000.0 : **1.20.2**, dernière version stable le 17 décembre 2026. Elle remplace cet identifiant par une valeur numérique. Les versions 1.14 à 1.19 visent Unity 2021.3 ou 2022.3.

L'éditeur a résolu deux paquets intégrés au-dessus des versions du modèle : URP **17.3.0** (demandé 17.0.1) et Test Framework **1.6.0** (demandé 1.4.2), source `builtin`. Le manifeste est aligné sur ces versions réellement chargées. Cinemachine 3.1.8 a tiré Splines 2.9.0, dépendance directe du paquet, pas un ajout séparé.

## 2026-12-17 — Module iOS

- Installé avec Unity Hub en ligne de commande sur l'éditeur déjà présent : `install-modules --version 6000.3.23f1 -m ios`.
- Résultat Hub : `installed successfully`. Dossier vérifié : `PlaybackEngines/iOSSupport`.
- Aucun build iOS n'a été lancé.

## 2026-12-17 — Blender

- Correctif retenu : **5.2.6 LTS**, dernier fichier `blender-5.2.6-macos-arm64.dmg` publié dans `Blender5.2/` le jour de l'installation.
- SHA-256 du DMG : `443a85db32d012141f7420a656f6eea6199a93e29fa32d306de087bb4b48abde`, identique au fichier `blender-5.2.6.sha256`.
- `Blender --version` confirme `Blender 5.2.6 LTS`, branche `blender-v5.2-release`.
- Blender 5.3 n'est pas installé.

## 2026-12-17 — Version des matériaux URP

- Le modèle de projet enregistrait `m_LastMaterialVersion: 9`. L'URP intégré à Unity 6000.3 a dix étapes de mise à niveau, donc l'éditeur affiche la fenêtre « URP Material upgrade » à l'ouverture.
- L'étape 10 ne concerne que l'émission. Les matériaux du quartier ont le drapeau « emission noire », donc leur fichier ne change pas. Seul `ProjectSettings/URPProjectSettings.asset` passe à la version 10, ce qui empêche la fenêtre de revenir.

## 2026-12-17 — Salutations, pièces et sauvegarde

- Approcher un voisin propose Saluer. La première fois rapporte 8 d'affinité, puis 4, 2 et 1. Un nouveau salut avant 0,1 heure de jeu ne rapporte rien. L'affinité reste entre -100 et 100. En dessous de -20, le niveau est Conflit. À partir de 10, Connaissance, de 40 Ami, de 75 Meilleur ami.
- Chaque profil a une réplique en français. S'il n'y a pas de texte prévu, la ligne est « Bonjour. »
- Le portefeuille commence à 500 pièces, affiché en haut à droite. Une pièce au bord du chemin en donne 20, une seule fois. L'épicerie vend un encas à 15 pièces, qui rend 40 de faim. Un achat qui passerait sous zéro est refusé.
- La partie s'écrit en JSON, d'abord dans un fichier temporaire, puis à la place de l'enregistrement. Autosave toutes les 30 secondes, et bouton Sauver pour la copie manuelle. Au chargement, le fichier le plus récent gagne. Un JSON illisible est mis de côté.
- Les boîtes aux lettres se regardent. Elles sont vides. Les voisins oscillent légèrement sur place.
- Chaque voisin a un prénom. Le bouton Voisins liste le niveau d'affinité. Les ampoules de l'avenue s'allument quand le jour baisse, sans lumière temps réel supplémentaire. Une seconde pièce est dans le parc.
- S'asseoir sur un banc rend 12 d'énergie, au plus une fois par quart d'heure de jeu, et seulement si l'énergie n'est pas déjà pleine. Le panneau de la place affiche « Marché le matin, sur la place. »
- Au café, Boire coûte 20 pièces et rend 15 d'énergie. Rien n'est débité si l'énergie est déjà pleine.
- Le ciel et la lumière ambiante suivent l'heure. Les deux fenêtres de la façade s'allument avec les réverbères.
- La boîte aux lettres de la maison contient une lettre de 25 pièces, une fois par jour. Les autres boîtes restent vides.

## 2026-12-17 — Végétation du quartier

- Le vertical slice visuel commence par ce qui se voit devant la maison : un chemin jusqu'à l'avenue, des arbres le long de la rue et trois arbres dans le parc.
- Un arbre fait environ 3,2 m, deux hauteurs de personnage. Le tronc a un collider, le feuillage non, pour ne pas pousser la caméra.
- Le chemin laisse un passage libre devant la porte. Les arbres de la rangée restent à au moins 3,2 m de cet axe.
- La pièce gagne un tapis et une fenêtre. Pas de nouveau build téléphone : l'essai se fait dans l'éditeur.

## 2026-12-17 — Vitesse et caméra après essai sur le ROG Phone

- La marche passe de 3,5 à 5,2 m/s, la course de 5,2 à 7,6 m/s. L'essai sur le téléphone trouvait le déplacement trop lent pour la taille des maisons.
- Le pitch de départ passe de 42° à 34°. Le personnage est recentré dans l'image. L'essai trouvait la caméra un peu trop haute.
- Le suivi ne s'arrête plus au milieu d'un virage quand le stick revient au centre. Le cadrage n'ajoute plus une demi-seconde de retard par-dessus l'orbite.

## 2026-12-17 — Premier build Android

- Build Development, ARM64, IL2CPP, signature debug. Pas d'AAB et pas de keystore de publication.
- L'APK est `Builds/Android/LifeSimulation-dev.apk`. Il reste hors de Git.
- L'activité lancée est `com.unity3d.player.UnityPlayerGameActivity`.
- Le build a écrit le batching statique Android et complété les overrides du profil de volume URP, pour éviter l'avertissement au prochain build.

## 2026-12-17 — Horloge, jour/nuit, faim et énergie

- Le build Android reste bloqué : pas de téléphone, l'éditeur tient le projet. La suite indépendante est l'horloge du document maître, puis les deux besoins du MVP.
- L'horloge avance avec `Time.unscaledDeltaTime`. Le bouton Temps passe par x1, x2, x3 et Pause. Pause fige l'heure et les besoins. Le personnage continue de marcher.
- À 8:00 la lumière reste celle du matin. Elle baisse vers le soir et reste faible la nuit. Une seule lumière directionnelle, celle déjà nommée Sun.
- Faim de départ 80, énergie 90, sur 100. La faim perd 4 points par heure de jeu, l'énergie 5, et 11 en courant. Un repas rend 40 de faim. Dormir avance de 8 heures, remplit l'énergie et laisse la faim baisser pendant ce sommeil. En dessous de 25, le libellé ajoute « basse ». Aucune jauge ne passe sous 0 ni au-dessus de 100, et aucune ne tue le personnage.
- Dans la maison, le lit propose Dormir et la table propose Manger, à 1,8 m. La porte reste Sortir à 2,2 m. L'action la plus proche l'emporte.

## 2026-12-17 — Emprises au gabarit du personnage

- Le personnage mesure 1,15 m de large. La maison du joueur fait 5,75 m, soit cinq largeurs de personnage, le rapport visé pour une maison d'Animal Crossing.
- Le même coefficient (5,75 / 14) s'applique à tous les bâtiments, à la fontaine et aux abris bus. La mairie, deux fois plus large qu'une maison dans le plan, reste deux fois plus large : 11,5 m.
- Les centres ne bougent pas. La porte est recalculée au milieu de la façade, et le point d'apparition est à 2 m devant cette porte. La boîte aux lettres est à une largeur de personnage à l'est de la porte. Les jardins sont juste à l'est de la maison.
- Les routes, le parc (60 × 50 m), la place et l'aire de jeux gardent leur taille.
- La maison du joueur s'ouvre : un bouton Entrer (ou la touche E) à moins de 2,2 m de la porte emmène dans une pièce au nord de la carte, avec un lit et une porte Sortir. Les autres bâtiments qui ont une entrée affichent Fermé.

## 2026-12-17 — Cadrage façon Animal Crossing

- La caméra du bloc était à 5 m et presque à hauteur d'homme. Elle passe à 18 m, avec un pitch de 42° et un champ de 40°, pour montrer la maison et la rue. Elle ne se rapproche pas en dessous de 12 m.
- Les empreintes du plan ne bougent pas. L'affichage, lui, est ramassé : murs bas, toit débordant, porte à taille de personnage. Le joueur et les PNJ ont un corps large et une grosse tête. Boîtes aux lettres, bancs et lampadaires sont plus épais pour rester lisibles à cette distance.

## 2026-12-17 — Plan Willow Creek

- L'origine est le coin sud-ouest. X va vers l'est, Z vers le nord, le sol est à Y = 0. Un mètre vaut une unité.
- L'emprise d'un bâtiment reste alignée sur le monde : `sizeX` est est-ouest, `sizeZ` est nord-sud. `rotY` dit où est la façade. 0° regarde le sud. Une rotation positive tourne cette façade vers l'est. Les coordonnées du plan le confirment : la porte du café est à 8 m à l'est du centre, soit la moitié des 16 m, sans échanger les axes.
- Les positions d'entrée et de spawn du tableau sont conservées telles quelles, même quand l'écart n'est pas exactement 2 m.
- Z01 et Z02 tiennent dans la même scène pour ce bloc. Le lien entre elles est une route de 12 m sur X = 800, de Z = 960 à Z = 670. Le NavMesh, les intérieurs et le chargement additif viendront quand les zones seront lourdes.

## 2026-12-17 — Horloge et zone sûre

- Une minute réelle avance d'une heure de jeu, et une journée dure 24 minutes réelles. Le prototype commence au jour 1 à 08:00, heure de matinée, plutôt qu'à minuit.
- L'heure est un libellé en haut à gauche. Les contrôles tactiles sont replacés dans la zone sûre de l'écran : sur un ordinateur, cette zone couvre tout l'écran, donc la disposition ne change pas.

## 2026-12-17 — Caméra qui se place derrière le personnage

- Le glisser pour tourner la vue reste disponible, sur la zone droite et à la souris.
- Tant que le personnage marche et que le joueur ne tient pas la caméra, l'orbite rejoint en douceur le cap du personnage, en une demi-seconde. La vue se replace donc derrière lui, comme dans Animal Crossing. À l'arrêt, elle reste où elle est.

## 2026-12-17 — Réglages manquants dans Neighborhood

- La scène enregistrée laissait `PlayerMotor.settings` et `OrbitCameraDriver.settings` vides. Le moteur quittait `Update` immédiatement, donc ni le clavier ni le joystick ne déplaçaient le personnage. La caméra restait en place parce que sa pose initiale est écrite sur le composant Cinemachine.
- Les deux références pointent maintenant vers `LocomotionSettings` et `CameraSettings`. Si une référence manque encore, le composant crée une instance avec les valeurs par défaut et écrit une erreur dans la console.

## 2026-12-17 — Prototype de déplacement

- La scène d'exemple du modèle n'est plus dans les Build Settings. L'entrée est Bootstrap, qui charge Neighborhood.
- Le joueur est une capsule. Le collider est sur le parent à l'échelle 1 : hauteur 1,8 m, rayon 0,3 m. Le mesh est un enfant mis à l'échelle.
- La caméra est une `CinemachineCamera` avec Orbital Follow, Rotation Composer et Deoccluder. Le pitch est borné à 25–55°.
- Le moteur lit `GameplayInput` et ne référence aucun widget. Le joystick, la zone de regard et le bouton Courir écrivent dans cet objet.
- Le test PlayMode fixe `Time.captureDeltaTime` à 1/30 s. Sans ça, le batchmode produit des pas plus petits que `CharacterController.minMoveDistance` et le déplacement est ignoré.

## 2026-12-17 — Scène du modèle

- `Assets/Scenes/SampleScene.unity` reste dans les Build Settings tant que Bootstrap et Neighborhood n'existent pas. Elle sera retirée à ce moment-là.
