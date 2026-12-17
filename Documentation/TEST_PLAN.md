# Plan de tests

Cette liste reprend la section 10 du document maître. Un test n'est coché que lorsqu'il a été exécuté et que le résultat est conservé. Les tests d'horloge, de besoins, de lumière du jour, d'affinité, de portefeuille et de sauvegarde sont écrits. Ils n'ont pas été relancés dans l'éditeur pendant cette session.

## EditMode à créer

- [ ] Horloge, changement de jour, pause, vitesses x1/x2/x3
- [ ] Besoins : bornes 0–100 et décroissance
- [ ] Relations : bornes et seuils
- [ ] Portefeuille et transactions
- [ ] Sauvegarde, chargement, fichier invalide, migration
- [ ] Placement de meuble : collision et rotation de 90°
- [ ] Dialogue : sélection et fallback
- [ ] Horloge : minute réelle, heure de jeu, passage au jour suivant
- [ ] Plan Willow Creek : zones, maison du joueur, façade du café, douze PNJ
- [ ] Routines PNJ

## PlayMode à créer

- [ ] Bootstrap
- [ ] Changement de zone
- [x] Déplacement horizontal du joueur (PlayMode, pas de temps 1/30 s)
- [ ] Interaction
- [ ] Pause et reprise
- [ ] Autosave et restauration

## Manuel

- [ ] Premier lancement et nouvelle partie
- [ ] Reprise après fermeture
- [ ] Perte de focus
- [ ] Portrait refusé
- [ ] Encoche et ratios 16:9, 19.5:9, 20:9
- [ ] Build Android sur appareil réel
- [ ] Build iOS lorsque le module, le certificat et un appareil sont disponibles
