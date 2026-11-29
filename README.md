# Angle dièdre v2.2

![Capture d'écran de l'application](<Capture d'écran 2026-11-29 221404.png>)


Application Windows Forms (.NET Framework 4.8) pour calculer l’angle de pliage (angle dièdre) à partir de 3 vecteurs 3D :
- **AB** (pivot)
- **AC**
- **AD**

L’application calcule aussi les normes des vecteurs AB, AC et AD.

## Fonctionnalités

- Saisie des composantes **X, Y, Z** des vecteurs AB, AC, AD
- Calcul des **normes** : \|AB\|, \|AC\|, \|AD\|
- Calcul de l’**angle de pliage** (en degrés)
- Bouton **Remise à 0** pour vider tous les champs

## Stack technique

- **C#**
- **Windows Forms**
- **.NET Framework 4.8**
- Projet Visual Studio : `Angle diedre.sln`

## Prérequis

- Visual Studio 2022/2026 avec la charge de travail **Développement .NET Desktop**
- .NET Framework 4.8 Developer Pack

## Utilisation

1. Renseigner les 9 valeurs (X/Y/Z pour AB, AC et AD).
2. Cliquer sur **Calculer l'angle de pliage et les normes**.
3. Lire :
   - les normes des vecteurs,
   - l’angle (en °).

> Si un champ est vide, l’application affiche : **« Remplir toutes les cases ! »**

Aucune licence n’est définie pour le moment.

## Auteur

Mention UI : **Romu pour Steco Ind.**
