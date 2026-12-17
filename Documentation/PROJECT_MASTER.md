# LIFE SIMULATION --- Document maître de conception et de développement

**Version : 1.0 --- 17 décembre 2026**\
**Plateforme de développement : macOS**\
**Moteur : Unity 6.3 LTS --- C# --- URP**\
**Outil de création 3D : Blender 5.2 LTS**\
**Cibles : Android et iOS, architecture mobile-first**

> Ce document constitue la référence produit et technique du projet.
> Toute IA, développeur ou prestataire qui reprend le projet doit le
> lire intégralement et le traiter comme source de vérité. Les choix
> sont fixés ci-dessous pour éviter les décisions arbitraires. Une
> évolution n'est autorisée que si un blocage technique vérifié l'impose
> ; dans ce cas, documenter le problème, proposer la solution la moins
> disruptive et mettre à jour ce document.

------------------------------------------------------------------------

# 0. Mandat d'exécution pour l'IA

Tu es le développeur principal, architecte technique, intégrateur
d'assets et responsable qualité du jeu **Life Simulation**. Tu dois
mener le projet de l'installation à une version jouable, testée sur
appareils réels, en minimisant les sollicitations de l'utilisateur.

## 0.1 Règles impératives

1.  Lis ce document avant toute action et conserve-le dans
    `Documentation/PROJECT_MASTER.md`.
2.  Travaille par petites étapes vérifiables. Ne génère jamais
    l'intégralité du jeu en une seule réponse ou un seul gros script.
3.  Avant de coder, inspecte le projet, les versions, les scènes, les
    packages et les erreurs existantes.
4.  Utilise les versions fixées dans ce document. N'upgrade jamais
    Unity, les packages ou Blender en cours de production sans raison
    technique démontrée.
5.  N'invente jamais un résultat de compilation, un test, une licence,
    une fonctionnalité ou un fichier. Exécute les vérifications et
    rapporte leurs résultats.
6.  Si un outil, un compte, une signature ou une action physique
    nécessite l'utilisateur, regroupe les demandes en une seule
    intervention concise. Continue tout le travail indépendant en
    attendant.
7.  N'efface et ne remplace jamais un fichier utilisateur sans
    sauvegarde et validation. Utilise Git et des commits fréquents.
8.  Privilégie des systèmes simples, testables, data-driven et
    compatibles mobile. Pas de microservices, backend, multijoueur ou IA
    générative en runtime pour la V1.
9.  Toute fonctionnalité est « terminée » uniquement si son critère
    d'acceptation est satisfait et qu'une preuve existe (test
    automatisé, capture, vidéo ou build).
10. À chaque fin de session, mets à jour `Documentation/STATUS.md`,
    `Documentation/DECISIONS.md` et `Documentation/CHANGELOG.md`. Donne
    une synthèse : réalisé, testé, problèmes, prochaine tâche.
11. Ne demande pas à l'utilisateur de choisir des détails que ce
    document tranche déjà.
12. En cas d'ambiguïté non bloquante, applique la solution la plus
    simple compatible avec le présent document et consigne-la. En cas de
    blocage réel, pose une seule question groupée avec les éléments
    strictement nécessaires.

## 0.2 Autonomie attendue

L'IA doit : - créer et organiser le projet Unity ; -
installer/configurer les packages disponibles et vérifier les
dépendances ; - créer les scènes, prefabs, scripts, ScriptableObjects et
tests ; - produire des modèles simples dans Blender si aucun asset
adapté et correctement licencié n'existe ; - intégrer les assets
externes après vérification de leur licence et de leur compatibilité ; -
exécuter les tests EditMode/PlayMode, analyser les logs et corriger les
régressions ; - créer les builds Android et iOS quand l'environnement le
permet ; - fournir les instructions exactes pour installer les builds
sur appareils ; - maintenir une documentation reproductible.

L'IA ne peut pas contourner les permissions macOS, les connexions de
comptes, les signatures de certificats, les appareils non connectés, les
validations humaines ou les règles des stores. Elle doit préparer tout
ce qui peut l'être avant de demander une intervention.

------------------------------------------------------------------------

# 1. Vision du produit

## 1.1 Concept

Créer un jeu de simulation de vie 3D en solo, chaleureux et cartoon,
dans lequel le joueur crée un personnage, aménage son logement,
développe ses compétences et ses relations, travaille, gagne de l'argent
et évolue dans un quartier vivant peuplé de personnages non-joueurs
autonomes.

Le jeu doit favoriser les histoires émergentes : les personnages ont des
besoins, des routines, des préférences, des relations et des réactions
aux événements. L'expérience doit être ouverte, sans objectif final
obligatoire.

## 1.2 Références d'intention

-   Liberté de simulation et interactions sociales à la manière des jeux
    de simulation de vie.
-   Vie de quartier, activités accessibles, collection et ambiance
    chaleureuse évoquant les jeux de vie insulaire.
-   Identité originale obligatoire : ne pas reproduire personnages,
    noms, interfaces, musiques, logos, modèles, animations ou éléments
    protégés d'une franchise existante.

## 1.3 Public et plateformes

-   Cibles initiales : Android et iOS.
-   Orientation paysage obligatoire.
-   Téléphones milieu de gamme comme référence de performance.
-   Solo hors ligne en V1. Aucune connexion obligatoire pour jouer.
-   Architecture suffisamment propre pour envisager PC ultérieurement,
    sans le développer en V1.

## 1.4 Direction artistique

-   3D cartoon stylisée, formes simples et lisibles.
-   Proportions légèrement exagérées, silhouettes immédiatement
    identifiables.
-   Palette chaude, lumineuse, couleurs douces et contrastes suffisants.
-   Matériaux mats, détails de surface limités, ombres douces.
-   Cohérence stricte entre personnages, bâtiments, végétation, mobilier
    et UI.
-   Éviter les textures photoréalistes, les shaders coûteux et les
    détails invisibles sur petit écran.

## 1.5 Caméra

-   Caméra perspective à la troisième personne, éloignée et surélevée,
    dans l'esprit d'un jeu de vie 3D.
-   Suivi amorti du personnage.
-   Rotation tactile horizontale et verticale limitée ; zoom dans une
    plage contrôlée.
-   Caméra qui évite les murs et obstacles, sans traverser les
    bâtiments.
-   Caméra intérieure adaptée : distance et angle réduits, murs proches
    masqués ou transparents selon un système déterministe.
-   Pas de caméra isométrique fixe.

## 1.6 Monde

-   Monde composé de zones distinctes : quartier résidentiel en premier,
    centre-ville et autres zones ultérieurement.
-   Chargement/déchargement par scènes additives ou Addressables, après
    validation du besoin.
-   Une seule zone active détaillée à la fois ; simulation abstraite des
    zones non chargées.
-   Transitions discrètes (fondu, déplacement, porte, trajet court).
-   Le premier prototype ne contient qu'un quartier et une maison
    accessible.

## 1.7 Temps et vieillissement

-   Temps de jeu accéléré : valeur de base **1 minute réelle = 1 heure
    de jeu** (24 minutes réelles pour une journée de jeu).
-   Vitesses réglables : pause, x1, x2, x3 ; x1 correspond à la règle
    ci-dessus.
-   Horloge indépendante de `Time.timeScale` et de la fréquence
    d'images.
-   Sauvegarde/restauration de la date et de l'heure du jeu.
-   Vieillissement séparé de l'horloge quotidienne : paramètres de durée
    des étapes de vie indépendants, désactivés dans le MVP et activables
    dans une version ultérieure.
-   Étapes envisagées : bébé, enfant, adolescent, jeune adulte, adulte,
    senior. Les étapes non encore jouables ne doivent pas être simulées
    artificiellement dans le MVP.

------------------------------------------------------------------------

# 2. Périmètre fonctionnel

## 2.1 Systèmes du jeu

1.  Création et personnalisation de personnage.
2.  Contrôle du personnage et caméra.
3.  Besoins : faim, énergie, hygiène, sommeil, humeur.
4.  Inventaire et objets utilisables.
5.  Logement, achat/location et personnalisation.
6.  Construction modulaire : murs, sols, portes, fenêtres ; placement de
    meubles sur grille ou libre avec aimantation.
7.  Relations sociales : connaissance, amitié, rivalité, romance.
8.  Dialogues contextuels pilotés par données.
9.  PNJ autonomes : besoins, routines, déplacements et décisions.
10. Travail, compétences, expérience, progression et salaire.
11. Économie : monnaie, achats, ventes, factures et épargne.
12. Monde : météo, cycle jour/nuit, événements et zones.
13. Sauvegarde et chargement.
14. Interface mobile et accessibilité.

## 2.2 MVP --- définition non négociable

Le MVP est un vertical slice complet, jouable sur téléphone, et pas une
simple scène de démonstration. Il inclut : - un écran titre et une
nouvelle partie ; - une création de personnage simple (nom, genre de
présentation optionnel, teinte de peau, cheveux, tenue parmi quelques
choix) ; - un quartier extérieur compact ; - une maison visitable avec
intérieur ; - déplacement tactile et caméra tactile ; - au moins 3 PNJ
avec identité, personnalité simple et routine ; - interactions
contextuelles : saluer, discuter, examiner ; - relation d'amitié avec
valeur persistante ; - besoins faim et énergie au minimum, avec
indicateurs UI ; - au moins une activité rémunérée simple ou mission de
travail ; - monnaie et une boutique simple avec achat d'objets ; -
placement de quelques meubles dans la maison ; - horloge, cycle
jour/nuit ; - sauvegarde automatique et manuelle ; - pause et paramètres
graphiques simples ; - build Android installé et testé sur un appareil
réel ; - projet iOS compilable, puis testé sur appareil réel lorsque
certificat/provisionnement et appareil sont disponibles.

**Hors MVP** : multijoueur, chat en ligne, backend, génération IA en
runtime, romance avancée, mariage, enfants, arbre généalogique complet,
vieillissement jouable, plusieurs quartiers, météo complexe, saisons,
économie complexe, carrière avec nombreuses branches, construction
avancée, animaux domestiques, événements live, monétisation et achats
intégrés.

## 2.3 Création du personnage --- version complète ultérieure

-   Morphologie et visage avec paramètres bornés.
-   Teinte de peau, yeux, coiffures, couleurs de cheveux.
-   Hauts, bas, chaussures, accessoires.
-   Personnalité définie par traits combinables.
-   Inventaire de vêtements et changement de tenue.
-   Apparence sauvegardée par identifiants d'assets et valeurs de
    paramètres, jamais par copie de GameObjects.

## 2.4 Besoins

Chaque besoin est une valeur normalisée de 0 à 100 : - Faim : diminue
dans le temps ; repas et aliments l'augmentent. - Énergie : diminue avec
l'activité ; dormir ou se reposer la restaure. - Hygiène : diminue selon
durée et actions ; douche/bain la restaure. - Social : diminue sans
interactions ; conversations et activités sociales l'augmentent. -
Amusement : diminue sans activités plaisantes ; loisirs l'augmentent. -
Humeur : valeur calculée à partir des besoins, traits et événements,
avec lissage. Les besoins ne doivent jamais rendre le jeu punitif :
seuils d'effets progressifs, retour visuel clair, aucune mort ou perte
irréversible dans le MVP.

## 2.5 Relations

-   Chaque paire de personnages possède une relation persistante.
-   Valeur d'affinité bornée de -100 à +100.
-   Niveau relationnel dérivé : inconnu, connaissance, ami, meilleur
    ami, conflit ; romance plus tard.
-   Les interactions modifient l'affinité selon contexte, humeur, traits
    et répétition.
-   Éviter les gains abusifs en répétant la même action : rendement
    décroissant et cooldown.
-   Les relations doivent survivre au changement de zone et au
    redémarrage.

## 2.6 Dialogues

-   Système local, déterministe, piloté par ScriptableObjects ou données
    sérialisées.
-   Pas d'appel à une API IA externe en V1.
-   Chaque réplique possède tags de contexte, personnalité, humeur,
    relation, moment et conditions.
-   Sélection pondérée parmi les répliques valides ; fallback toujours
    présent.
-   Textes localisables, première langue : français ; architecture prête
    pour anglais.
-   Ne pas produire de texte incohérent ni bloquer une interaction si
    aucun dialogue contextuel n'est disponible.

## 2.7 PNJ et routines

-   Chaque PNJ possède identifiant stable, nom, apparence, traits,
    besoins, relation, domicile, horaires et destinations.
-   Machine à états simple : Idle, Travel, Work, Eat, Socialize, Sleep,
    Interact.
-   NavMesh pour déplacement dans la zone chargée.
-   Simulation distante abstraite par progression des besoins et
    événements temporels.
-   Priorités : sécurité/navigation, besoins critiques, emploi/routine,
    interactions sociales, loisirs.
-   Pas de calcul d'IA coûteux à chaque frame ; décisions à intervalles
    configurables.
-   Les PNJ ne doivent pas rester bloqués silencieusement : timeout,
    recalcul de chemin, fallback et journalisation.

## 2.8 Travail et économie

-   Une activité rémunérée dans le MVP : tâche courte et répétable,
    clairement présentée.
-   Récompense en monnaie, progression de compétence simple.
-   Transactions centralisées et journalisées.
-   Interdire les modifications directes du solde depuis les interfaces.
-   Prix et récompenses définis dans des données, pas dispersés dans le
    code.
-   Boutiques avec inventaire limité et stock déterministe dans le MVP.

## 2.9 Construction et logement

-   Un logement attribué au joueur dans le MVP.
-   Placement de meubles sur grille avec rotation par incréments de 90
    degrés.
-   Vérification de collision/zone valide avant placement.
-   Déplacement, rotation, suppression et aperçu fantôme.
-   Les meubles possèdent un identifiant d'instance persistant, un
    identifiant de définition, une position locale, une rotation et un
    état.
-   Construction avancée, terrain libre, étage et toit éditable après
    MVP.

------------------------------------------------------------------------

# 3. Architecture technique imposée

## 3.1 Versions

-   Unity Editor : **Unity 6.3 LTS**, branche 6000.3 ; installer le
    dernier correctif stable 6000.3.x proposé par Unity Hub le jour de
    l'installation et verrouiller précisément le numéro dans
    `ProjectVersion.txt`.
-   Pipeline : URP.
-   Langage : C# avec API .NET compatible avec la version Unity.
-   Blender : **5.2 LTS** pour la production d'assets.
-   Contrôle de version : Git.
-   IDE : JetBrains Rider ou Visual Studio Code avec extensions C# et
    Unity ; choisir l'un et documenter la configuration.
-   Ne pas utiliser de packages expérimentaux ou preview en production.

## 3.2 Packages Unity

Installer via Package Manager et verrouiller les versions effectivement
résolues dans `Packages/packages-lock.json` : - Universal Render
Pipeline (URP) ; - Input System ; - Cinemachine ; - AI Navigation ; -
Test Framework ; - Localization avant release ; - Addressables seulement
lorsque le chargement de contenu le justifie. Ne pas installer un
package uniquement « au cas où ». Vérifier compatibilité avec Unity 6.3
LTS avant ajout.

## 3.3 Principes d'architecture

-   Architecture modulaire orientée composants.
-   Les données du jeu sont indépendantes des objets de scène.
-   Les GameObjects représentent les éléments présents dans la scène ;
    les données persistantes sont des classes/structures sérialisables.
-   ScriptableObjects pour définitions statiques : objets, aliments,
    métiers, dialogues, traits, meubles, PNJ modèles.
-   Données runtime séparées des ScriptableObjects (ne pas modifier les
    assets de définition pendant le jeu).
-   Identifiants stables pour personnages, objets et zones.
-   Services explicites initialisés dans Bootstrap ; éviter les
    singletons globaux excessifs.
-   Communication via interfaces, événements C# ou signaux typés.
-   Pas de dépendances circulaires entre domaines.
-   Le code UI appelle des cas d'utilisation/services, jamais des
    modifications directes de données internes.
-   Pas de logique gameplay dans `Update()` si elle peut être pilotée
    par événements, timers ou ticks contrôlés.

## 3.4 Domaines et responsabilités

-   Core : bootstrap, configuration, événements, horloge.
-   World : zones, transitions, météo et jour/nuit.
-   Characters : identité, apparence, déplacement et animation.
-   Needs : simulation et effets des besoins.
-   Social : relations, interactions, dialogues.
-   AI : routines, planification et navigation PNJ.
-   Housing : propriétés, pièces et occupants.
-   Building : grille, placement, validation et construction.
-   Inventory : objets, piles et équipements.
-   Economy : portefeuille, transactions, boutique.
-   Careers : activités, compétences, expérience et salaire.
-   UI : HUD, menus, fenêtres et navigation.
-   Input : abstraction des commandes tactiles et clavier de
    développement.
-   SaveSystem : sérialisation, migration et sauvegardes.
-   Audio : musique, sons et mixage.

## 3.5 Horloge

-   Utiliser un accumulateur de temps basé sur `Time.unscaledDeltaTime`
    ou un service d'horloge monotone, pas `Time.timeScale`.
-   Émettre événements minute/heure/jour ; éviter les événements
    inutiles par frame.
-   Supporter pause, vitesses x1/x2/x3 et reprise.
-   Définir les règles de changement de jour/mois/année et calendrier.
-   Les systèmes de simulation s'abonnent aux ticks appropriés.
-   Tester les longues pauses, changement de vitesse et restauration
    après sauvegarde.

## 3.6 Sauvegarde

-   Format JSON versionné ou binaire documenté ; choix initial : JSON
    versionné pour faciliter le diagnostic.
-   Sauvegarde atomique : écrire un fichier temporaire, valider, puis
    remplacer le fichier principal.
-   Deux emplacements : autosave et sauvegarde manuelle.
-   Sauvegarder : version de schéma, date de jeu, personnage, besoins,
    relations, inventaire, monnaie, logement, meubles, état des PNJ et
    progression.
-   Identifiants stables, pas de références Unity sérialisées.
-   Prévoir migrations de schéma et sauvegarde de secours.
-   Autosave à des moments sûrs (transition de zone, intervalle défini,
    retour menu) ; jamais pendant un état transactionnel incomplet.

## 3.7 Performance et budget

Objectif : 30 FPS stables minimum sur téléphone milieu de gamme de
référence ; 60 FPS souhaitables sur appareils récents. - Profil
graphique Low / Balanced / High. - URP mobile ; éclairage
majoritairement baked. - Limiter les lumières temps réel, transparences
et ombres. - LOD pour végétation et bâtiments. - Occlusion culling
seulement après mesure. - GPU instancing et atlases lorsque
pertinents. - Pooling des effets et objets récurrents. - Réduire
fréquence de décision des PNJ lointains. - Zones non chargées simulées
abstraitement. - Compression textures adaptée aux plateformes : ASTC si
supporté, ETC2 en fallback à vérifier. - Cibles initiales : textures
décor 512--1024 px, props 256--512 px, personnage 512--1024 px ; réviser
par profilage. - Profiler sur appareil réel ; ne jamais conclure à la
performance sur l'éditeur seul. - Mesurer CPU, GPU, mémoire, taille du
build, temps de chargement, draw calls et nombre de PNJ.

------------------------------------------------------------------------

# 4. Arborescence du projet

``` text
LifeSimulation/
├── Assets/
│   └── _Project/
│       ├── Art/
│       │   ├── Characters/{Models,Materials,Textures,Animations}
│       │   ├── Environments/{Vegetation,Terrain,Props}
│       │   ├── Buildings/
│       │   ├── Furniture/{Interior,Exterior}
│       │   ├── Objects/{Food,Everyday}
│       │   ├── Materials/
│       │   └── UI/
│       ├── Audio/{Music,SFX,Ambience}
│       ├── Prefabs/{Characters,Buildings,Props,UI}
│       ├── Scenes/{Bootstrap,MainMenu,CharacterCreation,Neighborhood,Interiors}
│       ├── Scripts/
│       │   ├── Core/{Bootstrap,Events,Time,Utilities}
│       │   ├── Characters/{Data,Appearance,Movement,Animation}
│       │   ├── Camera/
│       │   ├── Input/
│       │   ├── Needs/
│       │   ├── Social/{Relationships,Interactions,Dialogue}
│       │   ├── AI/{Planning,Routines,Navigation}
│       │   ├── World/{Zones,TimeOfDay,Weather}
│       │   ├── Housing/
│       │   ├── Building/
│       │   ├── Inventory/
│       │   ├── Economy/
│       │   ├── Careers/
│       │   ├── UI/
│       │   ├── SaveSystem/
│       │   └── Audio/
│       ├── Data/{Characters,Items,Dialogues,Careers,Furniture,World}
│       ├── UI/{Fonts,Icons,Sprites,Themes}
│       └── Settings/
├── Packages/
├── ProjectSettings/
├── Documentation/
│   ├── PROJECT_MASTER.md
│   ├── STATUS.md
│   ├── DECISIONS.md
│   ├── CHANGELOG.md
│   ├── ASSET_LICENSES.md
│   ├── TEST_PLAN.md
│   └── BUILD_GUIDE.md
├── Blender/
│   ├── Source/
│   ├── Exports/
│   └── README.md
├── Builds/{Android,iOS}/
├── .gitignore
└── README.md
```

Ne pas créer des centaines de dossiers vides. Les créer au fur et à
mesure de l'implémentation.

------------------------------------------------------------------------

# 5. Installation et configuration sur macOS

## 5.1 Préparation du Mac

1.  Mettre macOS à jour vers une version compatible avec Unity 6.3 et
    Xcode choisi.
2.  Vérifier le type de processeur dans Menu Apple \> À propos de ce Mac
    (Apple Silicon ou Intel). Unity 6.3 prend en charge Apple Silicon ;
    privilégier l'éditeur natif Apple Silicon.
3.  Prévoir idéalement 16 Go de RAM ou plus et 30--50 Go d'espace libre
    au minimum pour outils, caches et projet. Un projet riche
    nécessitera davantage.
4.  Créer un dossier de travail, par exemple
    `~/Developer/LifeSimulation`.
5.  Installer Git (Xcode Command Line Tools ou package officiel), puis
    configurer identité et clés si nécessaire.
6.  Ne jamais placer le projet actif uniquement dans iCloud Drive ou un
    dossier synchronisé qui peut verrouiller les fichiers.

## 5.2 Installer Xcode

1.  Ouvrir le Mac App Store et rechercher Xcode, ou utiliser la page
    Apple Developer officielle.

2.  Installer la version stable compatible avec la version macOS
    installée et la version Unity retenue. Ne pas installer une bêta
    pour la production.

3.  Lancer Xcode une première fois et accepter les licences.

4.  Installer les composants additionnels proposés.

5.  Ouvrir Terminal et exécuter :

    ``` bash
    xcode-select --install
    sudo xcode-select -s /Applications/Xcode.app/Contents/Developer
    xcodebuild -version
    ```

6.  Si `xcode-select --install` indique que les outils sont déjà
    présents, poursuivre.

7.  Vérifier le chemin avec `xcode-select -p`.

8.  La compilation et l'installation sur un appareil iOS peuvent
    nécessiter un Apple ID, un certificat, un profil de provisioning et
    l'activation du mode développeur sur l'appareil. Ne jamais inventer
    ces éléments ; demander à l'utilisateur uniquement au moment
    nécessaire.

9.  Xcode et le SDK iOS doivent être compatibles avec la version Unity
    et la cible iOS choisies. Vérifier la matrice officielle Unity/Apple
    avant le premier build.

## 5.3 Installer Unity Hub et Unity 6.3 LTS

1.  Télécharger Unity Hub depuis `https://unity.com/download`.
2.  Installer l'application macOS et se connecter avec un compte Unity.
3.  Dans Installs, sélectionner Install Editor.
4.  Choisir la branche **Unity 6.3 LTS (6000.3.x)**, dernier correctif
    stable disponible.
5.  Ajouter les modules :
    -   Android Build Support ;
    -   Android SDK & NDK Tools ;
    -   OpenJDK ;
    -   iOS Build Support.
6.  Sur Mac, iOS Build Support produit un projet Xcode ; Xcode reste
    installé séparément.
7.  Vérifier dans Unity Hub que les modules sont installés.
8.  Noter le numéro exact du patch dans `Documentation/STATUS.md` et le
    verrouiller dans `ProjectSettings/ProjectVersion.txt`.
9.  Ne pas ajouter WebGL, Windows ou Linux Build Support pour la V1.

## 5.4 Installer Blender

1.  Télécharger **Blender 5.2 LTS** depuis
    `https://www.blender.org/download/`.
2.  Choisir l'archive macOS Apple Silicon si le Mac possède une puce
    M-series ; choisir Intel seulement si le Mac est Intel et que la
    version est compatible.
3.  Ouvrir le `.dmg`, glisser Blender dans Applications.
4.  Lancer Blender et autoriser l'application si macOS le demande.
5.  Dans Blender, ouvrir Edit \> Preferences et configurer les
    raccourcis par défaut ; activer l'add-on glTF uniquement si
    nécessaire.
6.  Conserver les fichiers `.blend` sources dans `Blender/Source/`, les
    exports dans `Blender/Exports/`.
7.  Utiliser Blender 5.2 LTS pendant la production ; ne pas passer à
    Blender 5.3 ou une version expérimentale sans test d'import Unity.

## 5.5 IDE et outils

-   Installer JetBrains Rider (option recommandée) ou Visual Studio
    Code.
-   VS Code : installer les extensions C# recommandées par Microsoft et
    les extensions Unity disponibles/maintenues ; ne pas multiplier les
    extensions redondantes.
-   Dans Unity : Preferences \> External Tools \> External Script
    Editor, sélectionner l'IDE.
-   Installer GitHub Desktop si l'utilisateur préfère une interface
    graphique, sinon utiliser Git en ligne de commande.
-   Facultatif : Blender add-ons uniquement après justification,
    vérification de licence et compatibilité.

## 5.6 Créer le projet Unity

1.  Unity Hub \> New Project.
2.  Template : **Universal 3D (URP)**.
3.  Nom : `LifeSimulation`.
4.  Emplacement : `~/Developer/LifeSimulation`.
5.  Version : Unity 6.3 LTS verrouillée.
6.  Ouvrir le projet et attendre l'import initial.
7.  Régler l'orientation par défaut sur Landscape dans Player Settings.
8.  Vérifier le Color Space Linear ; conserver le réglage URP par défaut
    puis tester les matériaux.
9.  Configurer le package Input System et activer le nouveau système
    d'entrée. Si Unity demande de redémarrer l'éditeur, le faire.
10. Installer Cinemachine, AI Navigation et Test Framework depuis
    Package Manager.
11. Enregistrer et fermer/réouvrir le projet pour vérifier qu'il se
    recharge sans erreur.
12. Faire un premier commit Git avant d'ajouter des assets.

## 5.7 Android

1.  Installer les modules Android via Unity Hub, jamais des versions
    SDK/NDK arbitraires.
2.  Unity \> Settings/Preferences \> External Tools : utiliser les SDK,
    NDK et OpenJDK installés avec Unity sauf raison documentée.
3.  Dans Build Profiles, ajouter Android.
4.  Définir l'identifiant de package, par exemple
    `com.studio.lifesimulation.game` (à remplacer par un identifiant
    réellement détenu avant publication).
5.  Architecture : ARM64 ; backend IL2CPP pour la release.
6.  Définir orientation Landscape.
7.  Développer d'abord avec un build Development sur appareil connecté,
    puis produire un build Release.
8.  Pour tester : activer les options développeur et le débogage USB sur
    le téléphone, connecter le câble, autoriser l'ordinateur et utiliser
    Build And Run.
9.  Conserver les builds et logs dans `Builds/Android/`.
10. Pour Google Play, préparer ultérieurement un Android App Bundle
    (AAB), keystore de signature et politique de confidentialité. Ne
    jamais committer le keystore ni ses mots de passe.

## 5.8 iOS

1.  Dans Unity Build Profiles, ajouter iOS.
2.  Vérifier le Bundle Identifier, l'orientation, les capacités et la
    version minimale iOS.
3.  Exporter le projet Xcode dans `Builds/iOS/`.
4.  Ouvrir le `.xcodeproj` dans Xcode.
5.  Sélectionner la Team Apple et configurer Signing & Capabilities.
6.  Connecter un iPhone, le sélectionner comme destination et lancer le
    build.
7.  Pour simulateur, choisir un simulateur compatible ; cela ne remplace
    pas un test sur appareil physique.
8.  L'App Store nécessite compte Apple Developer payant,
    certificats/profils, captures, métadonnées et validation Apple.
    Préparer les éléments mais ne pas publier sans autorisation
    explicite.

------------------------------------------------------------------------

# 6. Guide Blender --- pipeline de création d'assets

## 6.1 Réglages de scène

-   Unités : Metric.
-   Échelle : 1 unité Blender = 1 mètre Unity.
-   Orientation d'export : glTF 2.0 ou FBX selon le type d'asset ;
    préférer glTF pour les objets statiques lorsque le pipeline le
    supporte sans perte.
-   Appliquer transformations : rotation et échelle avant export
    (`Ctrl+A > Rotation & Scale`).
-   Origine : placer le pivot de manière logique (sol/centre de
    rotation).
-   Nommage : `SM_` statique, `SK_` personnage riggé, `MAT_` matériau,
    `T_` texture.
-   Meshes propres, normales vérifiées, géométrie non-manifold évitée.
-   Matériaux simples ; limiter le nombre de matériaux par objet.
-   Pas de détails minuscules impossibles à lire sur téléphone.

## 6.2 Workflow objet statique

1.  Créer le mesh avec volumes simples.
2.  Modéliser low-poly, bevels modérés.
3.  Appliquer échelle et rotation.
4.  Vérifier les normales.
5.  Créer un matériau simple et une palette cohérente.
6.  Définir le pivot.
7.  Donner un nom stable.
8.  Exporter en FBX ou glTF dans `Blender/Exports/`.
9.  Importer dans `Assets/_Project/Art/`.
10. Régler scale factor, normals, materials et compression dans Unity.
11. Créer un prefab avec collider simple adapté.
12. Tester taille, pivot, collisions et rendu mobile.
13. Conserver `.blend` source et noter la provenance.

## 6.3 Personnage riggé

-   Utiliser un rig Humanoid compatible Unity.
-   Convention de pose de référence : T-pose ou A-pose documentée.
-   Vérifier hiérarchie du squelette, noms et orientation.
-   Définir l'armature comme rig Humanoid dans l'importeur Unity.
-   Vérifier Avatar Definition et mapping des os.
-   Éviter les os inutiles et les poids d'influence excessifs.
-   Séparer vêtements/accessoires seulement si la personnalisation
    l'exige.
-   Tester retargeting de marche, course et idle avant d'investir dans
    une personnalisation complexe.

## 6.4 Animations

-   Clips séparés : Idle, Walk, Run, Sit, Sleep si disponibles.
-   Définir Loop Time pour idle/walk/run.
-   Vérifier continuité de la boucle et absence de translation
    involontaire.
-   Pour un personnage contrôlé par CharacterController, privilégier
    in-place animations ; le déplacement est piloté par le code.
-   Animator Controller avec états et transitions explicites.
-   Paramètres recommandés : `Speed` float, `IsGrounded` bool, `Action`
    int ou trigger.
-   Ne pas multiplier les layers et blend trees sans besoin.
-   Tester sur le personnage final et sur un appareil.

## 6.5 Export et intégration

-   Ne pas exporter caméra, lumière ou objets temporaires sauf besoin.
-   Appliquer les transforms.
-   Définir le bon forward/up et tester un asset témoin avant d'exporter
    en masse.
-   Éviter de réimporter des fichiers renommés de manière aléatoire :
    conserver les GUID Unity autant que possible.
-   Utiliser des colliders primitifs lorsque possible.
-   Garder les fichiers sources et exports distincts.

------------------------------------------------------------------------

# 7. Politique d'assets et licences

## 7.1 Sources prioritaires

-   Kenney : `https://kenney.nl/assets` --- nombreux packs CC0, UI,
    objets, nature et bâtiments.
-   Quaternius : `https://quaternius.com/` --- personnages, nature,
    mobilier et animations ; vérifier la licence de chaque pack,
    certains contenus peuvent être sous QAL et non CC0.
-   KayKit : `https://kaylousberg.com/game-assets` --- packs stylisés
    cohérents ; vérifier la licence et les conditions du pack exact.
-   Poly Haven : `https://polyhaven.com/` --- textures et modèles CC0,
    esthétique parfois trop réaliste.
-   ambientCG : `https://ambientcg.com/` --- textures CC0,
    principalement PBR réalistes.
-   Mixamo : `https://www.mixamo.com/` --- animations humanoïdes ;
    vérifier les conditions Adobe en vigueur et les conditions de
    distribution des assets intégrés au jeu.
-   Unity Asset Store : `https://assetstore.unity.com/` --- vérifier la
    licence standard et les restrictions propres à chaque asset.

## 7.2 Procédure obligatoire

Avant d'intégrer chaque pack : 1. Identifier le créateur et la page
d'origine. 2. Lire la licence du pack exact, pas seulement la page
d'accueil. 3. Vérifier usage commercial, modification, redistribution
dans un jeu compilé et obligations d'attribution. 4. Refuser les
licences NC pour le jeu commercial, les licences inconnues et les
contenus copiés depuis une autre bibliothèque. 5. Enregistrer dans
`Documentation/ASSET_LICENSES.md` : nom, auteur, URL, date
d'acquisition, licence, obligations, fichiers concernés. 6. Garder une
copie locale du texte de licence ou une capture. 7. Ne jamais
redistribuer les sources brutes d'un pack comme bibliothèque d'assets.
8. Harmoniser palette, proportions, matériaux et échelle.

## 7.3 Priorité artistique

1.  KayKit et Quaternius pour les environnements stylisés.
2.  Kenney pour UI et objets complémentaires.
3.  Poly Haven/ambientCG uniquement pour les surfaces qui peuvent être
    stylisées.
4.  Si aucun asset ne convient, créer un modèle simple dans Blender
    plutôt que mélanger un asset incohérent.

------------------------------------------------------------------------

# 8. Interface et contrôles mobiles

## 8.1 HUD paysage

-   Haut gauche : heure et jour.
-   Haut droit : monnaie, météo éventuelle.
-   Bas gauche : joystick virtuel.
-   Bas droit : bouton d'action contextuelle.
-   Côté droit : zone tactile caméra, sans interférer avec boutons UI.
-   Accès rapide : inventaire, téléphone/menu, besoins.
-   Menus adaptés aux pouces, zones tactiles confortables et textes
    lisibles.
-   UI responsive aux ratios d'écran et safe areas iOS/Android.

## 8.2 Contrôles

-   Input System uniquement.
-   Joystick virtuel pour mouvement.
-   Glissement sur zone droite pour rotation caméra.
-   Bouton contextuel dynamique : Entrer, Discuter, Utiliser, Ramasser.
-   Boutons distincts pour interaction et menus.
-   Contrôles abstraits afin de permettre clavier/souris plus tard.
-   Le PlayerController ne doit pas référencer directement les
    composants UI.
-   Prévoir navigation UI au clavier en mode développement et tests.

## 8.3 Accessibilité

-   Réglage sensibilité caméra.
-   Réglage volume musique/effets.
-   Taille de texte suffisante.
-   Contraste des indicateurs de besoins.
-   Possibilité de désactiver les vibrations.
-   Aucun élément essentiel uniquement indiqué par une couleur.

------------------------------------------------------------------------

# 9. Plan de développement et critères de sortie

Chaque phase commence par un état Git propre, une liste de tâches et une
définition de fini. Ne pas commencer la phase suivante si les critères
bloquants ne sont pas satisfaits.

## Phase 0 --- Environnement reproductible

Tâches : - installer Unity Hub, Unity 6.3 LTS, Blender 5.2 LTS, Xcode,
IDE, Git ; - créer projet URP ; - installer packages ; - créer structure
de dossiers et documentation ; - initialiser Git et `.gitignore` Unity
; - vérifier ouverture du projet sans erreur. Critères : - projet
s'ouvre après fermeture/réouverture ; - aucun package manquant ; -
commit initial ; - versions et chemins documentés.

## Phase 1 --- Prototype technique

Tâches : - scène Bootstrap ; - scène Neighborhood ; - terrain test et
lumière ; - personnage placeholder ; - caméra Cinemachine ; -
déplacement CharacterController ; - Input System tactile ; - joystick et
rotation caméra ; - build Android de test. Critères : - mouvement fluide
; - caméra sans oscillation ni clipping majeur ; - commandes tactiles
fonctionnelles ; - build installé sur un téléphone ; - cible 30 FPS
minimum sur appareil de référence.

## Phase 2 --- Vertical slice visuel

Tâches : - intégrer végétation, chemin, maison, mobilier ; - créer
matériaux et éclairage stylisés ; - créer intérieur ; - transitions
extérieur/intérieur ; - ajouter LOD/colliders. Critères : - cohérence
visuelle ; - navigation sans traversée de murs ; - intérieur jouable ; -
performances mesurées.

## Phase 3 --- Personnage et simulation

Tâches : - personnage riggé ; - animations idle/walk/run ; - besoins
faim/énergie ; - horloge et cycle jour/nuit ; - HUD besoins et temps.
Critères : - animation pilotée par vitesse ; - besoins changent selon
temps et actions ; - horloge stable en pause et accélération ; - état
sauvegardable.

## Phase 4 --- Social et PNJ

Tâches : - trois PNJ identifiés ; - NavMesh ; - routines de base ; -
interaction et dialogues ; - relation d'amitié ; - simulation distante
simplifiée. Critères : - PNJ se déplacent et évitent les obstacles ; -
dialogue contextuel avec fallback ; - relation persistante ; - aucune
boucle CPU excessive.

## Phase 5 --- Logement, objets et économie

Tâches : - inventaire ; - boutique ; - portefeuille et transactions ; -
achat d'objet ; - placement/rotation/suppression meuble ; - activité
rémunérée simple. Critères : - aucun solde négatif non autorisé ; -
objets persistants ; - placement valide sans chevauchement ; -
récompense attribuée une seule fois par action.

## Phase 6 --- Sauvegarde et robustesse

Tâches : - autosave ; - sauvegarde manuelle ; - chargement ; -
versionnement et migration ; - reprise après fermeture forcée ; - tests
de corruption. Critères : - progression restaurée ; - sauvegarde
atomique ; - fichier invalide géré avec message et backup ; - migration
testée.

## Phase 7 --- Préparation bêta mobile

Tâches : - optimisation ; - profils graphiques ; - tests Android
multiples ; - build iOS et tests appareil si accès ; - localisation ; -
accessibilité ; - analytics locaux de debug uniquement ; - documentation
et checklist release. Critères : - 30 FPS minimum cible ; - crashs
bloquants corrigés ; - sauvegardes fiables ; - commandes adaptées aux
ratios d'écran ; - build reproductible.

## Après MVP

Développer dans cet ordre : 1. personnalisation avancée ; 2. métiers et
compétences plus riches ; 3. relations avancées et romance ; 4. famille,
enfants et arbre généalogique ; 5. vieillissement/générations ; 6.
construction avancée et plusieurs logements ; 7. nouvelles zones ; 8.
météo et saisons ; 9. animaux ; 10. économie étendue et événements. Le
multijoueur et l'IA générative runtime restent hors périmètre tant
qu'une nouvelle décision produit ne les autorise pas.

------------------------------------------------------------------------

# 10. Tests et qualité

## 10.1 Tests automatisés

Créer des tests EditMode pour : - horloge et changements de date ; -
calcul des besoins ; - bornes et évolution des relations ; -
transactions et portefeuille ; - sauvegarde/chargement ; - validation du
placement de meubles ; - sélection de dialogue et fallback ; - calcul
des routines PNJ.

Créer des tests PlayMode pour : - bootstrap ; - changement de scène/zone
; - déplacement et collision ; - interaction ; - pause/reprise ; -
autosave et restauration.

## 10.2 Tests manuels

-   premier lancement ;
-   nouvelle partie ;
-   retour menu ;
-   reprise après fermeture ;
-   perte de focus/app en arrière-plan ;
-   changement d'orientation refusé ou correctement géré ;
-   appareil à faible mémoire ;
-   écran avec encoche et ratio inhabituel ;
-   tactile multi-touch ;
-   batterie/température lors d'une session prolongée ;
-   installation et mise à jour d'un build.

## 10.3 Definition of Done

Une tâche n'est terminée que si : - le code compile ; - les tests
concernés passent ; - aucun nouveau warning critique n'est ignoré ; - la
fonctionnalité fonctionne dans une scène réelle ; - les contrôles
mobiles ont été testés ; - la sauvegarde est couverte si la donnée est
persistante ; - la documentation est à jour ; - un commit Git existe.

------------------------------------------------------------------------

# 11. Gestion du projet par l'IA

## 11.1 Cycle de travail obligatoire

Pour chaque ticket : 1. Lire les fichiers et conventions existantes. 2.
Identifier dépendances et impacts. 3. Décrire brièvement le plan. 4.
Implémenter le plus petit incrément complet. 5. Exécuter
compilation/tests disponibles. 6. Corriger les erreurs introduites. 7.
Vérifier dans Unity Editor ou par tests automatisés. 8. Mettre à jour
documentation et statut. 9. Committer. 10. Passer au ticket suivant sans
demander une approbation intermédiaire, sauf action irréversible ou
authentification.

## 11.2 Gestion des erreurs

-   Lire le log complet et identifier la première erreur racine.
-   Ne pas masquer les erreurs par des `try/catch` génériques.
-   Ne pas supprimer un test pour faire passer la suite.
-   Reproduire, corriger, ajouter un test de non-régression.
-   Si l'erreur dépend d'un appareil non disponible, documenter la
    limite et fournir une procédure reproductible.

## 11.3 Outils et accès

-   Si l'IA dispose d'un terminal, Unity Editor, Blender, Git et accès
    fichiers, elle doit les utiliser réellement.
-   Si elle ne peut pas contrôler l'interface graphique, elle doit
    fournir scripts, fichiers, commandes et étapes manuelles précises,
    sans prétendre avoir installé ou testé quoi que ce soit.
-   Ne pas inventer des plugins MCP ou des commandes Unity non
    disponibles.
-   Les opérations de compte, certificats, signatures, publication et
    paiement exigent une action utilisateur.

## 11.4 Rapport de session

Format obligatoire : - **Terminé :** tâches et fichiers. - **Vérifié :**
tests, builds, appareil, FPS et logs. - **À résoudre :** bugs ou
blocages avec cause. - **Prochaine étape :** ticket concret. -
**Intervention utilisateur :** uniquement si indispensable.

------------------------------------------------------------------------

# 12. Livrables attendus

## À chaque phase

-   Projet Unity mis à jour.
-   Sources C# et assets sources.
-   Tests.
-   Notes de version.
-   Captures ou vidéo de preuve lorsque possible.
-   Rapport de phase et critères de sortie.

## Livraison MVP

-   dépôt Git complet ;
-   projet Unity ouvrable ;
-   fichiers Blender sources utilisés ;
-   registre des licences ;
-   build Android installable ;
-   projet Xcode exporté et build iOS si signature disponible ;
-   guide de démarrage ;
-   procédure de build ;
-   procédure de sauvegarde et restauration ;
-   rapport de performances ;
-   liste des bugs connus ;
-   roadmap post-MVP.

------------------------------------------------------------------------

# 13. Prompt de démarrage à transmettre à l'IA exécutante

Tu es responsable de développer le jeu mobile **Life Simulation**
conformément au document `PROJECT_MASTER.md`. Ce document est la source
de vérité. Tu ne dois pas redemander les choix déjà fixés.

Commence par : 1. vérifier ton accès au Mac, au terminal, aux fichiers
et aux outils graphiques ; 2. vérifier les versions installées de macOS,
Unity Hub, Unity Editor, Blender, Xcode, Git et IDE ; 3. comparer
l'environnement avec la section 5 ; 4. dresser une liste des éléments
installés, absents et nécessitant une intervention humaine ; 5.
installer/configurer automatiquement tout ce qui est possible et
autorisé ; 6. créer le projet Unity URP à la version fixée, la
structure, les packages et le dépôt Git ; 7. mettre en place les scènes
Bootstrap et Neighborhood ; 8. réaliser la Phase 0, puis la Phase 1 sans
attendre une validation intermédiaire ; 9. exécuter les tests et
produire un build Android de test dès que possible ; 10. mettre à jour
`STATUS.md`, `DECISIONS.md`, `CHANGELOG.md` et fournir un rapport
précis.

Ne prétends jamais qu'une étape est faite si tu ne l'as pas vérifiée. Ne
demande une intervention que lorsqu'elle est indispensable. Si tu es
bloqué par une permission, une connexion, un certificat, un appareil ou
une décision réellement absente, continue toutes les tâches
indépendantes et présente une demande d'action unique et précise.

Après chaque phase, poursuis automatiquement avec la suivante si les
critères de sortie sont satisfaits. La priorité est un MVP fonctionnel,
stable et optimisé, pas l'ajout prématuré de fonctionnalités avancées.

------------------------------------------------------------------------

# 14. Liens officiels et références

## Unity

-   Unity Hub : https://unity.com/download
-   Unity 6.3 LTS : https://unity.com/releases/unity-6
-   Documentation Unity 6.3 :
    https://docs.unity.com/en-us/engine/6000.3/manual
-   Configuration système :
    https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements
-   Android build :
    https://docs.unity3d.com/Manual/android-sdksetup.html
-   Documentation packages :
    https://docs.unity3d.com/Manual/Packages.html

## Blender

-   Téléchargement : https://www.blender.org/download/
-   Releases et LTS : https://www.blender.org/releases/
-   Configuration requise :
    https://www.blender.org/download/requirements/

## Apple

-   Xcode : https://developer.apple.com/xcode/
-   Compatibilité Xcode/macOS/SDK :
    https://developer.apple.com/support/xcode/

## Assets

-   Kenney : https://kenney.nl/assets
-   Quaternius : https://quaternius.com/
-   KayKit : https://kaylousberg.com/game-assets
-   Poly Haven : https://polyhaven.com/
-   ambientCG : https://ambientcg.com/
-   Mixamo : https://www.mixamo.com/
-   Unity Asset Store : https://assetstore.unity.com/

## Règle de maintenance

Les versions, exigences système, politiques de licences et conditions de
publication peuvent évoluer. Avant une nouvelle installation ou une
release, l'IA doit vérifier les pages officielles correspondantes. Elle
ne doit pas mettre à jour les versions verrouillées automatiquement au
milieu d'un sprint.

------------------------------------------------------------------------

# 15. Valeurs par défaut verrouillées pour éviter les décisions restantes

Ces valeurs constituent le réglage initial obligatoire. Elles doivent
être centralisées dans des fichiers de configuration et ajustables sans
modifier le code. Elles pourront être équilibrées après tests, mais l'IA
ne doit pas bloquer le développement pour les discuter.

## 15.1 Paramètres de contrôle

-   Vitesse de marche : 3,5 m/s.
-   Vitesse de course : 5,2 m/s.
-   Accélération/décélération : interpolation douce, durée cible 0,15 à
    0,25 seconde.
-   Rotation du personnage : interpolation amortie, durée cible 0,12
    seconde.
-   Rayon d'interaction : 2,2 m.
-   Distance d'affichage du bouton contextuel : 3 m.
-   Caméra : distance initiale 7,5 m, pitch initial 35°, zoom min 5 m,
    zoom max 10 m.
-   Rotation verticale autorisée : 25° à 55° de pitch ; rotation
    horizontale libre.
-   Sensibilité caméra initiale : 0,15 (valeur normalisée à calibrer sur
    appareil).
-   FOV initial : 45°.
-   Contrôles paysage uniquement.

## 15.2 Paramètres de simulation

-   Une minute réelle = une heure de jeu à vitesse x1.
-   Un jour de jeu = 24 minutes réelles.
-   Les besoins sont bornés entre 0 et 100.
-   Décroissance initiale par heure de jeu :
    -   faim : -4 ;
    -   énergie : -3 ;
    -   hygiène : -1,5 ;
    -   social : -1,5 ;
    -   amusement : -2.
-   Les valeurs de décroissance doivent être configurées dans des
    données et pourront varier par trait/personnage.
-   Seuils d'alerte : 30 (faible), 15 (critique).
-   Les effets négatifs sont graduels et réversibles.
-   Repos assis : énergie +4 par heure de jeu.
-   Sommeil : énergie +18 par heure de jeu.
-   Repas standard : faim +35 ; collation : faim +15.
-   Douche : hygiène +60.
-   Interaction sociale positive : social +12 ; loisir : amusement +15.
-   Humeur : moyenne pondérée des besoins et modificateurs de
    traits/événements ; lissage sur 10 secondes réelles.

## 15.3 Personnage et PNJ

-   Identifiant unique généré à la création et conservé en sauvegarde.
-   Taille de référence du personnage : 1,70 m ; les variations
    cosmétiques ne changent pas la capsule de collision de base.
-   Capsule de collision initiale : hauteur 1,8 m, rayon 0,3 m, ajustée
    au rig.
-   Maximum de PNJ visibles dans le MVP : 8.
-   Maximum de PNJ en simulation détaillée : 3 autour du joueur.
-   PNJ proches : décision toutes les 1 à 2 secondes.
-   PNJ éloignés dans la zone : décision toutes les 10 secondes.
-   PNJ dans une zone déchargée : simulation abstraite par intervalles
    de temps et événements.
-   Si le chemin d'un PNJ est bloqué plus de 5 secondes, recalcul ;
    après 3 échecs, passer à un point sûr et journaliser le cas.

## 15.4 Relations et dialogues

-   Relation initiale entre inconnus : 0.
-   Valeur relationnelle : -100 à +100.
-   Salutation : +1 à +2 selon contexte.
-   Conversation positive : +3 à +6.
-   Interaction négative : -3 à -8.
-   Cooldown de répétition : 60 secondes réelles pour une interaction
    identique avec le même PNJ.
-   Rendement réduit de 50 % si la même catégorie d'interaction est
    répétée dans les 5 minutes de jeu.
-   Seuils : connaissance à +10, ami à +35, meilleur ami à +70, conflit
    à -35.
-   Les dialogues ont toujours un fallback générique.

## 15.5 Économie du MVP

-   Monnaie : nom provisoire « pièces » ; symbole et nom isolés dans la
    localisation.
-   Solde de départ : 500 pièces.
-   Activité rémunérée MVP : mission/tâche de quartier.
-   Récompense initiale : 75 pièces par tâche réussie.
-   Objet consommable basique : 25 pièces.
-   Petit meuble : 100 pièces.
-   Aucun achat intégré ni publicité dans le MVP.
-   Les prix sont centralisés dans les définitions de données.
-   Toutes les transactions passent par EconomyService et produisent un
    journal d'événements.

## 15.6 Interface et accessibilité

-   HUD conçu pour paysage 16:9 en priorité, adaptable 19.5:9 et 20:9.
-   Zone tactile minimale cible : 48 dp, préférer 56 dp pour les actions
    principales.
-   Texte courant : équivalent 16 sp minimum sur appareil de référence ;
    ne pas descendre sous 14 sp pour les informations secondaires.
-   Safe areas obligatoires.
-   HUD ne doit pas masquer le personnage ni le bouton d'action.
-   Afficher les besoins sous forme de jauges avec icône et valeur/état,
    jamais par couleur seule.
-   Pause accessible depuis un bouton permanent.

## 15.7 Performance et appareils

-   30 FPS minimum sur appareil Android milieu de gamme de référence.
-   60 FPS optionnel sur appareils performants.
-   Budget mémoire et GPU à mesurer sur le premier appareil réel ; ne
    pas déclarer une cible mémoire sans profilage.
-   Limiter le nombre de matériaux actifs et utiliser le
    batching/instancing lorsque bénéfique.
-   8 PNJ maximum visibles dans le MVP, 3 avec simulation complète.
-   Les tests de performance doivent être exécutés en build
    non-Development pour mesurer les résultats représentatifs.

## 15.8 Paramètres de sauvegarde

-   Autosave toutes les 5 minutes réelles, plus aux transitions de zone
    et retour menu.
-   Garder le fichier courant et une sauvegarde de secours précédente.
-   Sauvegarde manuelle disponible depuis le menu pause.
-   En cas d'échec d'écriture, conserver la dernière sauvegarde valide
    et afficher un message discret non bloquant.
-   Ne jamais écraser une sauvegarde valide par un fichier incomplet.

## 15.9 Identité et publication

-   Nom de travail du projet : `LifeSimulation` ; le nom commercial
    définitif sera décidé avant publication, pas avant le MVP.
-   Identifiant de bundle provisoire : `com.studio.lifesimulation.game`,
    à remplacer par un identifiant contrôlé par le propriétaire avant
    distribution.
-   Langue initiale : français.
-   Langue secondaire prévue : anglais.
-   Monétisation : aucune dans le MVP ; modèle économique à définir
    uniquement après validation du prototype auprès de testeurs.
-   Pas de compte utilisateur ni de collecte de données personnelles en
    V1.
