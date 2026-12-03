# Häufige Fragen zum Minecraft Server Helfer

## Wo kann ich das Tool herunterladen?

Öffne die [aktuelle Version auf GitHub](https://github.com/philipgamer/Minecraft-Server-helfer/releases/latest) und lade unter **Assets** die Datei `MinecraftServerHelferWPF.exe` herunter. Den Quellcode brauchst du dafür nicht.

## Wie erstelle und starte ich einen Server?

1. Öffne das Tool unter Windows. Gib deinem Server einen Namen und wähle die Minecraft-Version und den Arbeitsspeicher aus.
2. Lass das Tool den Server erstellen. Es lädt Paper herunter und legt auf deinem Desktop einen Ordner mit deinem Servernamen an.
3. Öffne den Ordner und starte `start.bat`. Sobald in der Konsole `Done` steht, kannst du in Minecraft Java unter **Mehrspieler → Direkt verbinden** die Adresse `localhost` eingeben, wenn du am selben PC spielst.

Lies vor dem Erstellen die [Minecraft-EULA](https://www.minecraft.net/eula): Das Tool setzt in `eula.txt` automatisch `eula=true`.

## Warum startet der Server nicht?

Der Server braucht Java. Gib in der Windows-Eingabeaufforderung `java -version` ein. Wird der Befehl nicht erkannt, ist Java entweder nicht installiert oder Windows findet es nicht. Welche Java-Version du für deine Minecraft-Version brauchst, steht in der [Paper-Anleitung](https://docs.papermc.io/paper/getting-started/#requirements).

## Kann ich damit einen Fabric- oder Forge-Server erstellen?

Nein, diese Version des Tools erstellt Paper-Server für Minecraft Java. Fabric und Forge werden nicht unterstützt.

[Zurück zur README](README.md)
