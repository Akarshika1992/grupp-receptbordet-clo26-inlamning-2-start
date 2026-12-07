# Granskningsnotis (F4)

**Grupp:** Receptbordet
**Datum:** 2026-12-07

---

Välj ett område i er egen kod som ni tycker är svagt. Skriv om det här, och länka från README.

## Vilket område?

`Services/MealPlanService.cs`, främst metoden `CheckCategoryLimit` och hjälpmetoden `AddWarningOnce`.

> Klassen planerar måltider, hämtar veckoplanen, bygger inköpslistan och räknar ut och sparar varningar för kategorigränserna.

## Vad är svagt?

Klassen har flera ansvar, vilket bryter mot SRP. Regeln för varningarna (80 % och 100 %) ligger tillsammans med hanteringen av veckoplanen. Varningstexterna står också inne i tjänsten, så texter och regler är blandade. Procentnivåerna är konstanter i klassen, så de går inte att återanvända eller ändra på ett ställe utan att öppna hela filen. Klassen är också svårare att testa, eftersom en enda metod både räknar, frågar databasen och sparar.

## Vad skulle behöva ändras?

1. Skriva ner de manuella testfallen för Story 3 (80 %, 100 % och ingen upprepning), så att vi kan köra om dem efter ändringen.
2. Flytta varningsreglerna till en egen klass, till exempel `CategoryLimitChecker`, bakom ett interface. `MealPlanService` anropar den efter att en måltid har sparats.
3. Låta klassen returnera en liten resultattyp (kategori, nivå, antal, gräns) och låta menyn skapa texten, så att texten ligger i UI-lagret.
4. Köra om testfallen och bygga om med 0 varningar.

## Varför har ni inte ändrat det än?

Story 3 fungerar och är testad för hand, och vi hade begränsad tid inför inlämningen. En omstrukturering av en fungerande regel så nära inlämning riskerar att bryta varningarna eller upprepningsskyddet (önskemål 4), som är svåra att testa om. Vi valde därför att dokumentera svagheten i stället för att ändra koden.