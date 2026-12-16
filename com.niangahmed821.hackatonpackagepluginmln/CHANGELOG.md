# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-12-15

### Modifié (incompatible avec 1.x)
- **Un seul composant** : le `FeedbackPlayer` contient désormais la liste des feedbacks. Les feedbacks ne sont plus des composants séparés : ce sont des classes `[Serializable]` qui héritent de `Feedback`.
- Pour un feedback personnalisé : ajouter `[Serializable]`. `transform` désigne toujours l'objet animé.
- Supprimé : l'option `includeChildren`, et le réglage `colorProperty` de Color Flash (la couleur du matériau est trouvée automatiquement).
- Nouveau nom affiché : **MLN-AH Feedbacks** (Package Manager, et menu Add Component > MLN-AH Feedbacks > Feedback Player).

### Ajouté
- Inspector du Feedback Player : une case à cocher par type de feedback, groupées par famille, avec les réglages de chaque feedback coché juste en dessous (annulable avec Ctrl+Z).
- La liste se remplit toute seule avec tous les types qui héritent de `Feedback`, y compris ceux créés par un développeur. `[FeedbackName]` donne leur nom et leur famille.
- Les feedbacks se lancent quand on clique sur l'objet, sans aucun script et sans rien régler. Par code, `Play()` les lance aussi.
- `FeedbackPlayer.Get<T>()` et `FeedbackPlayer.Add<T>()` pour régler ou ajouter un feedback par code.
- L'Inspector signale ce qui manque (Collider pour le clic, Renderer pour Color Flash).
- Deux nouveaux tests (`Stop` et désactivation du composant) : 8 tests en tout.

### Démo
- Chaque cible n'a plus qu'un seul composant, le Feedback Player. Le script `ClickTarget` est supprimé.
- La démo n'a plus aucun script à elle : le score et la touche F (`DemoController`, `DemoInput`) sont supprimés.

## [1.0.1] - 2026-12-06

### Modifié
- Scène de démonstration : matériaux du comptoir et couleurs des confettis retouchés.
- Liens de la documentation et du package vers le dépôt `hackaton-package-MLN-AH`.

## [1.0.0] - 2026-11-24

### Ajouté
- Classe de base `Feedback` : délai, durée, intensité, courbe et retour automatique à l'état d'origine.
- `FeedbackPlayer` : lance tous les feedbacks d'un objet en une ligne, événement `onPlay`, interrupteur général `FeedbackPlayer.GlobalEnabled`.
- Feedbacks de transforms : `PunchScaleFeedback` et `ShakeFeedback`.
- Feedback de matériau : `ColorFlashFeedback` (sans copier le matériau, compatible URP et pipeline classique).
- Feedback VFX et son : `VfxSoundFeedback`.
- Inspector du `FeedbackPlayer` : liste des feedbacks et boutons « Tester » / « Arrêter ».
- Sample « Demo (stand de tir) » : trois cibles, score, touche F pour activer ou désactiver les feedbacks.
- Tests en mode Play pour chaque feedback.
- Documentation : démarrage rapide et référence des feedbacks.

## [0.3.2] - 2026-11-24

### Ajouté
- Installation par la branche `upm` du dépôt, avec une adresse plus courte : `https://github.com/Ameth10/hackaton-package-mln.git#upm`.
- Tags `upm/vX.Y.Z` pour installer une version précise par cette branche.

### Modifié
- Documentation et README : adresse d'installation `#upm`.

## [0.3.1] - 2026-11-24

### Ajouté
- Documentation utilisateur dans `Documentation~/hackatonpackagepluginmln.md`, conformément à la structure officielle des packages Unity.

### Modifié
- Le README du package devient un résumé avec un lien vers la documentation.
- `Third Party Notices.md` indique qu'aucun composant tiers n'est utilisé.

### Supprimé
- Fichier `.sample.json` en double (le sample est déclaré dans `package.json`).

## [0.3.0] - 2026-11-24

### Ajouté
- Licence open source MIT (`LICENSE.md`).

## [0.2.0] - 2026-11-24

### Modifié
- Nom affiché du package : **MLN Feedbacks**.
- Compatible à partir de Unity 6000.0 (au lieu de 6000.6 uniquement).
- Description et liens (documentation, changelog) mis à jour.
- La documentation est maintenant dans le README du package.

### Supprimé
- Tests d'exemple et dépendance au Test Framework.
- Modèle de documentation `Documentation~`.

## [0.1.0] - 2026-11-24

### Ajouté
- Première version : structure du package UPM (Runtime, Editor, sample).
