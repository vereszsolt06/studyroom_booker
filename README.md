# Study Room Booker
 
Tanulószoba-foglaló, ahol a diákok Neptun-kóddal és jelszóval lépnek be, órás sávokra foglalhatnak tanulószobát, az admin pedig mindenki foglalását kezelheti.
 
## Funkciók
 
- Belépés és regisztráció Neptun-kóddal (cookie alapú hitelesítés)
- Napi foglalási táblázat termenként, 8:00–20:00 között
- Foglalás létrehozása, módosítása és törlése
- Közelgő foglalások listája
- Admin: bárki nevében foglalhat, mindenki foglalását módosíthatja és törölheti
- Statisztika oldal: kihasználtság termenként, óránkénti terhelés, nap × óra hőtérkép

## Foglalási szabályok
 
- 8:00 és 20:00 között, egész órákra
- Egyszerre legfeljebb 3 óra
- Legfeljebb 30 nappal előre, múltbeli időpontra nem
- A létszám nem lehet nagyobb a terem kapacitásánál
- Egy terem egy időben csak egyszer foglalható, és egy diáknak sem lehet egyszerre két foglalása
- Normál felhasználó csak a saját foglalását módosíthatja
- Admin bármelyik foglalást módosíthatja

## Technológiák
 
- Backend: ASP.NET Core 10 Web API, Entity Framework Core, SQLite
- Frontend: HTML, CSS, JavaScript, Bootstrap 5, Chart.js
- A frontendet a backend szolgálja ki a `wwwroot` mappából, így nincs szükség külön szerverre

## Futtatás parancssorból
 
```bash
cd studyroom_booker
dotnet run
```
 
Ezután böngészőben: http://localhost:5131
 
Az adatbázis (`studyroom.db`) első indításkor magától létrejön, és feltöltődik demo adatokkal. Ha alaphelyzetbe szeretnéd állítani, állítsd le az alkalmazást, töröld a `studyroom.db*` fájlokat, és indítsd újra.
 
## Demo fiókok
 
| Neptun-kód | Jelszó    | Szerep |
|------------|-----------|--------|
| ADMIN1     | admin123  | Admin  |
| ABC123     | jelszo123 | Diák   |
| DEF456     | jelszo123 | Diák   |
 
## Csapat
 
- **Veres Zsolt**: backend (API, adatbázis, hitelesítés, jogosultságok)
- **Zagyi Krisztián Zsolt**: frontend (belépés, foglalási táblázat, foglalás kezelése)
- **Moldoványi-Kelemen László**: statisztika (végpont, diagramok, hőtérkép, demo adatok)
 