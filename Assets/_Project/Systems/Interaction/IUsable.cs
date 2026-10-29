// Contract for everything the player can use with [E]:
// buttons, terminals, mirrors, levers ...
// Every script that has IUsable must provide these two members.
public interface IUsable
{
    // Text for the prompt, e.g. "Benutzen", "Lesen", "Drehen".
    // The screen then reads: "[E] Benutzen"
    string Hint { get; }

    // Called when the player presses "E".
    void Use();
}
