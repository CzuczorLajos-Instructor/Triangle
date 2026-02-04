# Specifikáció

Írj konzolos programot C#-ban az alábbi specifikáció szerint! A Git
repó neve, valamint benne az egyetlen IDE projekt neve legyen egyaránt
**Triangle**.

Készítsd el az alábbi osztálydefiníciókat!

- a ``Triangle1`` és a ``Triangle2`` osztályok egymáshoz hasonlóan
  háromszöget modelleznek, mégpedig az alábbi jellemzőkkel:
     
     - mindkettőnek egyetlen konstruktora van, ezek a három oldal
       hosszát kapják meg

	 - az osztályok az oldalhosszakból kiszámítják és publikálják a
	   háromszög kerületét és területét
	 
	 - az osztályok úgy őrzik **tárolt adataik konzisztenciáját**, hogy
	   konstruktoruk és metódusaik kivételt dobnak érvénytelen adatok
	   bejuttatási kísérlete esetén. (Ezeket természetesen a hívónak
	   kell lekezelnie.) A dobott kivételek specifikus kivételek, ld.
	   alább. A következő két esetben beszélünk érvénytelen adatokról:

	   - a megadott oldalhosszak valamelyike nulla vagy negatív

       - a megadott oldalhosszak nem alkotnak háromszöget, azaz nem
         teljesülnek a háromszög-egyenlőtlenségek
	
     - a ``Triangle1`` objektumok oldalai a példányosítást követően nem
       módosíthatók, azaz az objektumok **immutábilisak** (így maga az
	   osztály is az)
	
     - a ``Triangle2`` objektumok oldalai a példányosítást követően
       setter metódusokkal módosíthatóak, azaz az objektumok
	   **mutábilisak** (így maga az osztály is az)

 - a ``Program`` osztály tartalmazza a főprogramot, ld. alább

 - a ``TriangleException`` specifikus kivételtípus szolgál a fent
   említett két hibaeset jelzésére
   
   - gondolkodj el azon, hogy az oldalhossz adatok érvényes voltának
     (validitásának) ellenőrzését esetleg itt, a kivételosztályban
	 lenne-e célszerű-e elvégezni, vagy inkább a háromszög osztályokban

A főprogram az alábbi négy ``Triangle1`` objektumot készíti el (vagy
legalábbis próbálja azokat elkészíteni):

- egy általános (nem derékszögű) háromszöget

- egy derékszögű háromszöget

- olyan oldalhosszakból próbál háromszöget készíteni, amelyekből
  legalább egy nulla vagy negatív

- olyan oldalhosszakból próbál háromszöget készíteni, amelyek nem
  teljesítik a háromszög-egyenlőtlenségeket

A megírt kód alapján válaszolj az alábbi kérdésekre!

- Hol és miben érhető tetten az **egységbezárás** (*encapsulation*)
  elve?

- Mi a kapcsolat az egységbezárás és az adatkonzisztencia közt?

- Hogyan célszerű felülírni a ``ToString()`` metódust a háromszög
  osztályokban, hogy az érdemben egyszerűsítse a főprogramot?

## Példafuttatás

A program futtatása során a konzol a következő képet mutatja.

```
Általános háromszög
Háromszög: a=4,0000, b=5,0000, c=7,0000
A háromszög kerülete: 16,0000
A háromszög területe: 9,7980

Derékszögű háromszög
Háromszög: a=4,0000, b=3,0000, c=5,0000
A háromszög kerülete: 12,0000
A háromszög területe: 6,0000

Háromszög rossz adatokkal
Az oldalakból nem szerkeszthető háromszög (a=10,0000; b=3,0000; c=5,0000)

Háromszög negatív oldalhosszal
Nulla vagy negatív oldalhossz (a=-4,0000; b=3,0000; c=5,0000)
```
