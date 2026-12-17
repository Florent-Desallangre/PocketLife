# Changelog

## 2026-12-17

- Création du projet Unity 6.3 URP `LifeSimulation` dans le dépôt PocketLife.
- Verrouillage de l'éditeur 6000.3.23f1.
- Orientation paysage, identifiant de bundle provisoire, packages du document maître.
- Documentation initiale. Aucune fonctionnalité de jeu.
- Installation de Blender 5.2.6 LTS.
- Installation du module iOS Build Support pour Unity 6000.3.23f1.
- Ouverture du projet sous licence Unity Personal.
- Input System passé de 1.12.0 à 1.20.2 pour compiler sur 6000.3.23f1.
- URP et Test Framework alignés sur les versions intégrées à l'éditeur : 17.3.0 et 1.6.0.
- Scènes Bootstrap et Neighborhood, personnage placeholder, caméra troisième personne et contrôles tactiles.
- Tests EditMode de la locomotion et du pitch, test PlayMode de déplacement.
- Matériaux URP alignés sur la version 10 attendue par l'éditeur 6000.3. Les trois matériaux du quartier n'ont pas changé d'apparence.
- Le joueur et la caméra du quartier reçoivent leurs réglages. Sans eux, le déplacement ignorait le clavier et le joystick.
- En marchant, la caméra se replace seule derrière le personnage. Le glisser manuel reste prioritaire.
- Horloge de jeu : une minute réelle vaut une heure. Le HUD affiche le jour et l'heure, et les contrôles respectent la zone sûre de l'écran.
- Plan Willow Creek enregistré et posé en volumes : quartier, centre-ville, rues, maisons, mobilier et silhouettes de PNJ.
- Caméra reculée à 18 m. Maisons basses à toit débordant, personnages ronds, décor plus épais.
- Emprises des bâtiments ramenées au gabarit du personnage : la maison du joueur fait cinq largeurs. Sa porte ouvre une pièce, les autres entrées affichent Fermé.
- Horloge en pause, x1, x2 et x3. La lumière suit l'heure. Faim et énergie s'affichent. Dans la maison, Dormir et Manger agissent sur ces jauges.
- Premier APK Android Development installé et lancé sur l'ASUS ROG Phone `ASUS_I005DA`.
- Marche et course plus rapides. Caméra un peu plus basse, et suivi qui termine son placement derrière le personnage.
- Chemin devant la maison, arbres le long de la rue et dans le parc, tapis et fenêtre dans la pièce.
- Saluer un voisin, ramasser une pièce, acheter un encas à l'épicerie, lire une boîte aux lettres vide. Sauvegarde automatique et bouton Sauver.
- Prénoms des voisins, carnet Voisins, ampoules de rue la nuit, pièce dans le parc.
- Bancs : s'asseoir rend un peu d'énergie. Le panneau de la place se lit. Au café, un café coûte 20 pièces.
- Le ciel suit l'heure. Les fenêtres de la maison s'allument la nuit.
- La boîte de la maison donne 25 pièces, une fois par jour.
- Les fenêtres restent bleu pâle le jour, et jaunes la nuit.
