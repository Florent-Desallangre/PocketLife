# Guide de build

Les sorties vont dans `Builds/Android` et `Builds/iOS`, dossiers ignorés par Git. Ne jamais committer un keystore ni son mot de passe.

Le 17 décembre 2026, un APK Development ARM64 a été produit : `Builds/Android/LifeSimulation-dev.apk` (85 Mo). Il est installé sur l'ASUS ROG Phone `ASUS_I005DA` (Android 11, arm64). Le journal du build est `Builds/Android/unity-build.log`. La commande de menu est `Life Simulation/Build Android Development`. La signature est celle de debug, pas un keystore de publication.

## Éditeur

- Chemin : `/Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app`
- Version : 6000.3.23f1 (`09d2ecc7fb28`)
- Android : `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer`
- SDK, NDK et OpenJDK : ceux de ce module, pas une installation séparée
- iOS : `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/iOSSupport`. Xcode 26.5 est présent.

## Identité provisoire

- Produit : `LifeSimulation`
- Bundle : `com.studio.lifesimulation.game`
- Orientation : paysage uniquement
- Android : ARM64, IL2CPP

## Android, quand la licence sera active

1. Build Profiles : ajouter Android.
2. Premier build : Development, appareil en débogage USB.
3. Release ensuite, sans cocher Development.
4. Conserver l'APK et le journal joueur dans `Builds/Android/`.
5. L'AAB et le keystore attendent la publication. Ils restent hors du dépôt.

## iOS, quand le module sera installé

1. Exporter le projet Xcode dans `Builds/iOS/`.
2. La signature Apple (Team, certificat, appareil) se fait dans Xcode. Elle n'est pas inventée ici.
