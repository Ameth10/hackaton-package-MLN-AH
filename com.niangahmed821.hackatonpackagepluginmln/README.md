# MLN-AH Feedbacks

Package Unity de feedbacks : highlight de transforms, animation de matériaux, combinaison VFX et son.

**Documentation complète (installation, scène de démo, utilisation) : [Documentation~/hackatonpackagepluginmln.md](Documentation~/hackatonpackagepluginmln.md)**

## Installation rapide

Dans Unity : **Window > Package Manager > + > Install package from git URL**, puis colle :

```
https://github.com/Ameth10/hackaton-package-MLN-AH.git#upm
```

Compatible Unity 6 (6000.0) et versions suivantes, sans dépendance.

## Démarrage rapide

1. Sur ton objet, qui doit avoir un **Collider** pour le clic (les cubes, sphères… de Unity en ont déjà un) : **Add Component > MLN-AH Feedbacks > Feedback Player**.
2. Dans son Inspector, **coche les feedbacks voulus** (Punch Scale, Shake, Color Flash, VFX + Sound) et règle-les juste en dessous.
3. En mode Play, **clique sur l'objet**, ou lance-les par code : `GetComponent<MLNFeedbacks.FeedbackPlayer>().Play();`

## Contenu du package

| Élément | Rôle |
|---|---|
| `package.json` | Nom, version, description et sample du package |
| `Runtime/` | Code des feedbacks : le composant `FeedbackPlayer`, la base `Feedback` et les 4 feedbacks |
| `Editor/` | Inspector du Feedback Player : cases à cocher, boutons « Tester » et « Arrêter » |
| `Tests/` | Tests automatiques en mode Play |
| `Samples~/` | Scène de démonstration « stand de tir », importable depuis le Package Manager |
| `Documentation~/` | Documentation utilisateur |
| `CHANGELOG.md` | Historique des versions |
| `LICENSE.md` | Licence MIT |
| `Third Party Notices.md` | Composants tiers utilisés (aucun) |

Les dossiers terminés par `~` sont ignorés par Unity à l'import : ils ne sont pas compilés et n'encombrent pas le projet.

## Modifier le package

Le package se développe sur la branche `main` du [dépôt GitHub](https://github.com/Ameth10/hackaton-package-MLN-AH), dans le projet Unity `HackatonPackage/` qui l'utilise en local : toute modification est visible directement dans Unity. La branche `upm` est générée automatiquement à partir de `main` : ne la modifie pas à la main. Le guide pour publier une nouvelle version est dans le README de la branche `main`.

## Licence

Licence MIT : libre d'utilisation, de modification et de partage, à condition de garder la mention de l'auteur. Voir [LICENSE.md](LICENSE.md).
