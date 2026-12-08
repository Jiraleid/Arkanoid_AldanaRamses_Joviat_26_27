# Arkanoid - Pràctica Unity

## Autor

Aldana Ramses Joviat

## Descripció del projecte

Aquest projecte consisteix en una versió del joc Arkanoid desenvolupada amb Unity.

L'objectiu és destruir tots els bricks de la pantalla utilitzant una pilota que rebota contra les parets i la pala del jugador. El joc inclou diferents nivells de dificultat, un sistema de puntuació, vides i diversos power-ups.

---

## Controls

- Moure la pala: tecles A i D
- Llançar la pilota després d'una vida perduda: Barra espaiadora
- Botons de menú amb el ratolí

---

## Sistema de puntuació

Cada brick dona una quantitat de punts en funció de la seva resistència:

- Brick verd (1 impacte): 1 punt
- Brick groc (2 impactes): 2 punts
- Brick vermell (3 impactes): 3 punts

El joc guarda la millor puntuació (Best Score).

---

## Sistema de vides

El jugador comença amb 3 vides.

Quan la pilota cau per sota de la zona de joc es perd una vida.

Quan les vides arriben a 0 es mostra la pantalla de Game Over.

---

## Power-Ups

### Vida Extra

Color: Verd

Augmenta el nombre de vides del jugador en 1.

### Pala Ampliada

Color: Groc

Amplia temporalment la mida de la pala facilitant el control de la pilota.

### Multibola

Color: Blau

Genera dues pilotes addicionals, permetent jugar amb diverses pilotes alhora.

Només es perd una vida quan desapareix l'última pilota activa.

### Pilota Perforant

Color: Vermell

La pilota destrueix instantàniament els següents bricks que impacta.

L'efecte té una durada limitada a dos bricks destruïts.

---

## Nivells

### Nivell 1

Configuració inicial del joc.

### Nivell 2

Presenta una dificultat superior amb més bricks i una distribució més exigent.

En completar el nivell 1 es pot accedir al nivell 2 mitjançant el botó "Next Level".

---

## Menús

### Menú Principal

Permet iniciar una nova partida.

### Pantalla de Victòria

Es mostra quan es destrueixen tots els bricks del nivell.

### Pantalla de Derrota

Es mostra quan el jugador perd totes les vides.

---

## Característiques implementades

- Menú principal.
- Sistema de puntuació.
- Best Score persistent.
- Sistema de vides.
- Bricks amb diverses resistències.
- Rebot modificat segons el moviment de la pala.
- Power-Ups.
- Multibola.
- Pilota perforant.
- Dos nivells de joc.
- Pantalla de victòria.
- Pantalla de derrota.

---

## Tecnologies utilitzades

- Unity 6
- C#