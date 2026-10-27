// Vertrag für alles, was der Spieler mit [E] benutzen kann:
// Knöpfe, Terminals, Spiegel, Hebel ...
// Jedes Skript, das IBenutzbar hat, muss diese zwei Methoden haben.
public interface IBenutzbar
{
    // Text für die Anzeige, z. B. "Benutzen", "Lesen", "Drehen".
    // Auf dem Bildschirm steht dann: "[E] Benutzen"
    string Hinweis { get; }

    // Wird aufgerufen, wenn der Spieler "E" drückt.
    void Benutzen();
}