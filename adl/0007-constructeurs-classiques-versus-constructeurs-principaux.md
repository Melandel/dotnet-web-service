```text
Current Status: Proposal - By: Minh-Tâm - Since: 2023-04-08
```

## 📋 Contexte et énoncé du problème
> **Comment écrire les constructeurs des objets?**

En utilisant des constructeurs classiques partout :
* Les champs peuvent être définis à un emplacement uniforme dans n'importe quelle classe
* Les champs peuvent être en lecture seule (readonly)

## 💡 Options envisagées
* **_Option 1 : utiliser des constructeurs classiques partout_**
* ✅ C'est une syntaxe largement répandue dans de nombreux langages
* 🚫 La déclaration des champs est en doublon avec les paramètres du constructeur
* _Option 2 : utiliser des constructeurs primaires partout_
* ✅ Code moins verbeux
* 🚫🚫 Empêche de définir les champs en lecture seule (readonly)
* _Option 3 : pas de règle, utiliser indifféremment des constructeurs classiques et des constructeurs primaires_
* ✅ Pas besoin de définir de règle
* 🚫 Le code source est moins uniforme
