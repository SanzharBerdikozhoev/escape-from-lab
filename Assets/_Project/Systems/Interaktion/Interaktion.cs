using UnityEngine; //Unity-Instrumente verbinden. Ohne> Script does not know about the Camer, Strahl oder Obj.
using UnityEngine.InputSystem; //InputSzs verbinden. Von hier nehmen wir die Keyboard for "E".

public class Interaktion : MonoBehaviour //class based on MonoBeh / Script for Components. Diese Script/Component kann man auf z.b Camera haengen
{
    [Header("Zielen")] //Attribute - HInweis f[r Unitz]
    public float reichweite = 2.5f; //Meter
    IBenutzbar ziel;   // worauf der Spieler gerade schaut (null = auf nichts Benutzbares)

    void Update()
    {
        // Jeden Frame neu suchen: erst mal "nichts"
        ziel = null;

        // Strahl aus der Kamera nach vorne
        Ray strahl = new Ray(transform.position, transform.forward);

        if(Physics.Raycast(strahl, out RaycastHit treffer, reichweite, ~0, QueryTriggerInteraction.Ignore)) 
        {
            // Hat das getroffene Objekt (oder sein Parent) IBenutzbar?
            ziel = treffer.collider.GetComponentInParent<IBenutzbar>();
        }  

        var tastatur = Keyboard.current;
        if (ziel != null && tastatur != null && tastatur.eKey.wasPressedThisFrame)
        {
            ziel.Benutzen();
        }
    }

    // ANZEIGE: Text etwas unter der Bildschirmmitte
    void OnGUI()
    {
        if (ziel == null) return;   // auf nichts Benutzbares geschaut -> nichts zeichnen

        var stil = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22
        };

        Rect bereich = new Rect(0f, Screen.height / 2f + 40f, Screen.width, 40f);
        GUI.Label(bereich, "[E] " + ziel.Hinweis, stil);
    }
}

// =====================================================================
// INTERAKTIONSSYSTEM 
//
// Was es macht:
//   Der Spieler schaut auf ein Objekt. Ist es "benutzbar", erscheint
//   unten "[E] <Hinweis>". Mit E wird Benutzen() am Objekt aufgerufen.
//   Strahl und Anzeige macht Interaktion.cs (liegt im Player-Prefab
//   auf der Main Camera). Daran muss niemand etwas ändern.
//
// Eigenes Objekt benutzbar machen:
//   1. Eigenes Skript schreiben mit ": MonoBehaviour, IBenutzbar"
//   2. Hinweis = Text für die Anzeige, z. B. "Öffnen", "Lesen"
//   3. Benutzen() = was bei E passieren soll
//   4. Skript auf das Objekt ziehen. Es braucht einen normalen
//      Collider (KEIN Trigger), Reichweite 2,5 m.
//
// Beispiel:
//   public class MeineTuer : MonoBehaviour, IBenutzbar
//   {
//       public string Hinweis => "Öffnen";
//       public void Benutzen() { 
//            gameObject.SetActive(false); 
//       }
//   }
// =====================================================================
