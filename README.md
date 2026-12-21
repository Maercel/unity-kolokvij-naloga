# Unity: lokalni in svetovni premik, vrtenje ter merilo


**Tema:** Unity -> Geometrija in sredstva -> Transformacije – Primerjaj lokalni in svetovni premik, vrtenje ter merilo.

Raziskal sem, kako Unity računa lokalne in svetovne transformacije v hierarhiji objektov. Na tanku sem preizkusil premik, vrtenje in merilo ter ugotovil, da se vrtenja seštevajo, merila pa množijo.

Demonstracija je majhna igra s tankom.

![Zaslonski posnetek](docs/tank.png)

Hierarhija v sceni: `Turret` je otrok objekta `Tank`, `Barrel` pa otrok objekta `Turret`.

![Hierarhija](docs/hierarchy.png)

**Na zaslonu:**
- **HUD** (levo zgoraj) za izbrani del kaže lokalne in svetovne vrednosti drugo ob drugi: *Position*, *Rotation* (v stopinjah) in *Scale*.
- **Osi:** svetle črte (X rdeča, Y zelena, Z modra) na vsakem delu (object) tanka, kažejo, kam je ta del obrnjen (lokalne osi). Na izbranem delu so še blede črte, ki kažejo **svetovne osi**, ki so vedno enake (se ne spreminjajo).

---

## UTEMELJITEV IZBIRE

V Unityju sem za maturo že razvil igro za Android, zato mi je igralni pogon znan.
Transformacije se mi zdijo zanimive, ker jih uporablja vsak objekt v igri.

---

## DEMONSTRACIJA

### 1. PREMIK (position)

![Premik](docs/position.gif)

- **Lokalno (`Space.Self`):** tipka W premakne tank v smeri, kamor je obrnjen.
- **Svetovno (`Space.World`):** tipka W premakne tank vedno v smeri svetovne osi +Z, ne glede na to, kam je tank obrnjen.

> **Opomba:** tanke blede črte predstavljajo svetovni koordinatni sistem. Na posnetku je os Z skrita za tankom, vidita pa se osi X in Y (zadaj desno pri turret).

V kodi je to isti klic, razlika je le v prostoru:

```csharp
transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime, space); // Space.Self ali Space.World
```

### 2. VRTENJE (rotation)

![Vrtenje](docs/rotation.gif)

- **Lokalno:** vrtenje turret se **prišteje** vrtenju tanka. Ko se tank obrne, se turret obrne skupaj z njim.
  Primer iz posnetka: turret lokalno 39° + tank 92° = turret v svetu gleda pod kotom 131°.
- **Svetovno:** **turret ignorira svojega starša** in drži smer v svetu. Tank se lahko obrača pod njim, turret pa ves čas gleda v isto točko. Lokalna vrednost se zato spreminja sama, da izniči vrtenje tanka (tank se obrne v eno smer, turret se glede na tank obrne v obratno smer).

Na kratko: rotacija se nastavi glede na starša ali glede na svet.

```csharp
transform.localRotation = ...; // glede na starša (tank)
transform.rotation      = ...; // glede na svet
```

V demonstraciji (`TurretController.cs`):

```csharp
// LOCAL: vrtenje turret se prišteje vrtenju starša (tanka)
transform.Rotate(0f, yawInput * yawSpeed * dt, 0f, Space.Self);

// WORLD: turret nastavimo smer v svetu, vrtenje tanka nanj ne vpliva
transform.rotation = Quaternion.Euler(0f, worldYaw, 0f);
```

- `yawInput` je −1, 0 ali 1 (puščica ←, nič ali →).
- `yawSpeed` je hitrost vrtenja v stopinjah na sekundo (90).
- `dt` je `Time.deltaTime`.
- `worldYaw` je smer turret v stopinjah.

### 3. MERILO (scale)

![Merilo](docs/scale.gif)

- **Lokalno merilo (`localScale`):** velikost objekta **glede na starša**. To je vrednost *Scale* v Inspectorju.
- **Svetovno merilo (`lossyScale`):** dejanska velikost v svetu = lastno merilo * merilo vseh staršev. Izračuna ga Unity.

Primer iz demonstracije (vsak pritisk PgUp poveča za * 1,1, 7 pritiskov * 1,95):

| Korak                       | barrel lokalno | turret lokalno | barrel svetovno |
|-----------------------------|---|---|---|
| Začetek (tank ima merilo 5) | 1 | 1 | 1 * 1 * 5 = 5 |
| barrel (3) + 7 * PgUp       | **1,95** | 1 | 1,95 * 1 * 5 = 9,74 |
| turret (2) + 7 * PgUp       | 1,95 | **1,95** | 1,95 * 1,95 * 5 = **18,99** |

V zadnjem koraku barrel ni bil spremenjen (lokalno ostane 1,95), njegovo svetovno merilo pa se je skoraj podvojilo z 9,74 na 18,99, ker se je povečal njegov starš - turret.

---

## NAVODILA ZA UPORABO

1. Odpri projekt v **Unity 6000.3.11f1** (Unity 6.3 LTS).
2. Odpri sceno `Assets/Scenes/TankGame.unity`.
3. Pritisni **Play**.

| Tipka | Dejanje |
|---|---|
| **W / S** | vožnja naprej / nazaj |
| **A / D** | obračanje tanka |
| **← / →** | vrtenje turret |
| **↑ / ↓** | dvigovanje / spuščanje barrel |
| **Tab** | preklop **LOCAL ↔ WORLD** za premik in vrtenje |
| **1 / 2 / 3** | izbira dela (tank, turret, barrel) za prikaz in merilo |
| **PgUp / PgDn** | povečanje / pomanjšanje izbranega dela |
| **C** | kamera: fiksna stran sveta ↔ za tankom |
| **R** | ponastavitev |

---

## SCENARIJI UPORABE

1. **Vožnja vozila ali hoja igralca:** premik naprej v lokalnem prostoru (kamor je obrnjen).
2. **Turret tanka:** ostane obrnjen proti cilju v svetu, tudi ko se tank ali objekt, na katerem je, premika ali obrača.
3. **Gravitacija, veter:** sila vedno v isti svetovni smeri.
4. **Orožje v roki ali čelada na glavi:** otrok lika, ki se premika in vrti skupaj z njim.
5. **Sončni sistem:** luna kroži okoli planeta, planet okoli sonca, vrtenja se seštevajo po hierarhiji.
6. **Spreminjanje velikosti skupine objektov:** povečamo starša in vsi otroci se sorazmerno povečajo.

---

## KRITIČNA OCENA

V Unityju lokalni in svetovni prostor pri premiku in vrtenju delujeta brez težav. 
Edina omejitev je pri merilu: svetovnega merila (`lossyScale`) ni mogoče nastaviti posebej za vsak objekt, ker ga Unity dovoli samo brati. 
Nastaviti je mogoče le lokalno merilo (`localScale`), svetovno pa je vedno odvisno od merila staršev.
