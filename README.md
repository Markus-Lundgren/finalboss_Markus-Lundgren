# Auktion

Last project in course OOP1
The intention was to create an auction system console application with accounts, auction creation and bidding capabilities.

[![SQL Visualizer](/DB_SCHEMA.png)](/DB_SCHEMA.png)

## Short description
This is a school project where I have created an auction system for the console.

## Features
- User creation
- User login
- - Password character replace with *
- Menu flow
- Auction creation, bidding, and removal
- Live notification update
- Live set auction status when sold or cancelled

## Timmy's Noter om Markus projekt
### Visa inte slutanvändaren om det är lösen eller username som failar vid inlosgg. 
CWE-204
https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html#incorrect-and-correct-response-examples

### Tillåter minus som reserveringspris och publiceringsdatum
SQL constraint för extra säkerhet plus en bra check i C#.

### Snyggt att aktioner ligger som draft innan de publiceras
Nice att man kan ändra och fixa delar av den innan publikation! 

### Borttagningsflöde
Bud på auktion som tas bort bör inte rensas.
Istället bör användarna informeras om att aktionen avbröts av säljaren.
Säljaren bör behöva skapa om aktionen, inte kunna återuppladda den originella.

### Timmy's tankar om Markus som projektpartner
Väl insatt i sitt flöde. Kan resonera för sina val samt för- och nackdelarna för dessa. 
Tar emot feedback graciöst och resonerar för- och nackdelar med feedbacken istället för att varken implementera eller avvärja i blindo. 

## Timmy går igenom kod

### Live update
Verkade vara svårt att följa flödet
Frågor om användaren är inloggad checken jag har
Mitt svar: Man kan ha loggat ut och ändrat användare när tråden sover
Föreslag: Splitra up så man sparar tidigare värde i klassen över while loopen och använda thread sleep längst end
Implementerade: 

### Menyflöde

Positiv respons till separation av concerns
Feedback: hade döpt om Description till Label, och fixa så att notification abar bryr sig om sina grejer
Implementerar det

### Dataflöde
Timmy finner att det är bra uppdelat.
Namnet på Helper tycker han var missvisande, han föreslår UIHelper


## Tankar
### Vad var den viktigaste feedbacken du fick?
Tänka på separation och redundans mer
### Vad såg du i den andras kod som du vill ta med dig?
Utvecklande Response metod jämtemot den jag har, samt väldigt bra separation
### Vad var svårt med att granska någon annans kod?
Sätta sig in i den andra personens tankeflöde
### Vad skulle du ändra först i ditt eget projekt, och varför?
Småfel och tankemissar som leder till buggar
### Vad har varit svårast med projektet och vad har du lärt dig?
Svårast har varit att hålla projektet rent samtidigt som man utforskar något nytt
