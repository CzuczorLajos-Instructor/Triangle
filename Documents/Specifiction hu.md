# Specifikáció

Írj konzolos programot C#-ban az alábbi specifikáció szerint! A Git repó neve, valamint benne az egyetlen IDE projekt neve legyen egyaránt **Triangle**.

Készítsd el az alábbi osztálydefiníciókat!

 - a Triangle1 és a Triangle2 osztályok háromszöget modelleznek. Mindkettőnek egyetlen konstruktora van, ezek a három oldalhosszat kapják meg. Ezekből aztán az osztályok képesek a háromszög kerületének, valamint területének kiszámítására (és publikálására). Maguk az osztályok nem kezelnek hibákat (azaz nincs bennük try utasítás)
	
 - a Triangle1 objektumok oldalai a példányosítást követően nem módosíthatók, azaz az objektumok immutábilisak, így maga az osztály is az
	
 - a Triangle2 objektumok oldalai a példányosítást követően setter metódusokkal módosíthatóak, azaz az objektumok mutábilisak, így maga az osztály is az

 - a Main osztály tartalmazza a főprogramot - ld. alább

 - a TriangleException specifikus kivételosztály az alábbi kétféle hibaeset jelzésére szolgál:

	- a három megadott oldalhosszból legalább az egyik nulla vagy negatív

	- a megadott hosszúságú szakaszok nem alkotnak háromszöget

A főprogram az alábbi négy Triangle1 objektumot készíti el - vagy legalábbis próbálja azokat elkészíteni:

- egy általános háromszöget

- egy derékszögű háromszöget

- olyan oldalhosszakból próbál háromszöget készíteni, amelyekből legalább egy nulla vagy negatív

- olyan oldalhosszakból próbál háromszöget készíteni, amelyekből nem szerkeszthető háromszög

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
