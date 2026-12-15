# Zusatzaufgaben: ein LLM in NewsSignal (optional)

Bisher stehen Ticker und Ereignis von Hand in [news.json](news.json). Echte Meldungen bestehen aus Titel und Text. Ihr baut die Architektur aus der E-Banking-Übung von Tag 2 nach: Ein Quarantäne-LLM liest die rohen Meldungen, ein Assistant arbeitet nur mit geprüften Daten. Setzt beide Stufen mit eurer Factory um: OpenSpec-Change, Orchestrator, Review, Tests und Evals.

```
Stufe 1 (Ingest)                                              Stufe 2 (Assistant)
rohe Meldungen → Quarantäne-LLM → Prüfung im Code → news.json → MCP fetch_news → Assistant-LLM + Portfolio
```

Stufe 2 funktioniert auch mit dem heutigen `news.json`. Ihr könnt also mit jeder Stufe beginnen.

## Vorbereitung: LLM-Zugang

Ihr bekommt einen Endpunkt in Azure AI Foundry mit dem Modell `gpt-5.4-nano`. Kopiert [.env.example](.env.example) nach `.env` und tragt euren Schlüssel ein. `.env` steht in `.gitignore` und wird nicht committet.

| Variable | Inhalt |
| --- | --- |
| `AZURE_OPENAI_ENDPOINT` | `https://<ressource>.openai.azure.com/openai/v1/` |
| `AZURE_OPENAI_API_KEY` | euer Schlüssel |
| `AZURE_OPENAI_DEPLOYMENT` | `gpt-5.4-nano` |

.NET liest `.env` nicht von selbst. Mit dem Paket `DotNetEnv` lädt eine Zeile am Programmstart die Datei in die Umgebungsvariablen:

```csharp
DotNetEnv.Env.TraversePath().Load();
```

Euer Coding-Agent kann `.env` lesen wie jede andere Datei im Repo. Wer den Schlüssel von ihm fernhalten will, setzt die Variablen stattdessen direkt in der Shell.

Mit den Paketen `Microsoft.Extensions.AI` und `Microsoft.Extensions.AI.OpenAI` liefert das Modell direkt ein C#-Objekt. Aus jedem `enum` wird eine feste Liste, aus der das Modell wählen muss. Die Beschreibung am Feld sagt dem Modell, welche Firma zu welchem Kürzel gehört:

```csharp
using System.ComponentModel;

enum Ticker { ABL, HFW, RTH, TNO, Unbekannt }
enum Ereignis { Gewinnanstieg, MehrKreditausfälle, MehrAufträge, Unbekannt }

record Extraktion(
    [property: Description("ABL = Alpenblick Bank, HFW = Hafenwerk, RTH = Rheintal Holding, TNO = Technova. Jede andere Firma: Unbekannt.")]
    Ticker Ticker,
    Ereignis Ereignis);
```

```csharp
using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

IChatClient llm = new OpenAIClient(
        new ApiKeyCredential(Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")!),
        new OpenAIClientOptions { Endpoint = new Uri(Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")!) })
    .GetChatClient(Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT")!)
    .AsIChatClient();

var antwort = await llm.GetResponseAsync<Extraktion>($"Ordne die Meldung ein: {meldung}");
Extraktion e = antwort.Result;
```

Schickt nur fiktive Daten an den Endpunkt.

## Stufe 1 · Quarantäne-Extraktor

**Ziel:** Aus rohen Meldungen entsteht `news.json`. `fetch_news`, `Program.cs` und die Hausregeln bleiben unverändert.

**Material:** [zusatz/meldungen.jsonl](zusatz/meldungen.jsonl) enthält 26 rohe Meldungen, eine pro Zeile. Der Extraktor darf nur `titel` und `text` sehen. `ticker` und `ereignis` sind die Ground Truth für eure Evals, `ticker: "Unbekannt"` heißt: Die Meldung betrifft keine der vier Firmen. Die `tags` markieren die schweren Fälle, damit ihr die Trefferquote pro Gruppe messen könnt:

| Tag | Bedeutung |
| --- | --- |
| `verneinung`, `gegenteil` | „nicht gestiegen“, „gehen zurück“: kein Ereignis aus der Liste |
| `umschreibung` | ein Ereignis ohne die üblichen Stichwörter |
| `irrelevant` | kein relevantes Ereignis |
| `unbekannte-firma`, `ablenkung` | fremde oder ähnlich klingende Firmen |

Extrahiert euer System alles richtig, ergibt sich wieder die Tabelle aus dem README. Das prüft der Evaluator als letzten Schritt.

1. Plant den Change `news-extraktion` mit der neuen Capability `news-extraktion`. Haltet fest: feste Listen für Kürzel und Ereignisse, was mit `Unbekannt` passiert und welche Trefferquote auf dem Dataset mindestens erreicht werden muss. Haltet auch fest, dass das Quarantäne-LLM weder Werkzeuge noch Kundendaten bekommt: Es liest nicht vertrauenswürdige Texte und darf höchstens ein falsches Etikett liefern, aber nichts auslösen und nichts verraten.
2. Baut den Extraktor, zum Beispiel als eigenen Modus `dotnet run -- --ingest`. Das LLM liest Titel und Text und liefert eine `Extraktion`. Danach prüft **Code**, nicht das LLM: Sind Kürzel und Ereignis beide nicht `Unbekannt`? Nur geprüfte Meldungen landen in `news.json`.
3. Prüft mit zwei Rollen:
   - `agents/tester.md` aus Station 4 ruft nie ein LLM auf. Ergänzt Fälle für die Prüfung im Code: Mit vorgegebenen Extraktionen muss jede Meldung mit `Unbekannt` verworfen werden.
   - `agents/evaluator.md` misst das LLM. Er lässt den Extraktor mehrmals auf dem ganzen Dataset laufen und misst die Trefferquote für Ticker und Ereignis: insgesamt, pro Tag und welche Werte verwechselt werden, zum Beispiel Technoparc mit Technova. Zum Schluss prüft er, ob die Signale nach dem Ingest die README-Tabelle ergeben. Ändert ihr den Prompt, braucht es einen neuen Eval-Lauf.

**Zum Nachdenken:** Warum prüft Code und kein LLM die Grenze? Wer legt die Mindest-Trefferquote fest?

## Stufe 2 · Assistant

**Ziel:** Ein Assistant erklärt einem Kunden die Signale für die Positionen in [zusatz/portfolio.json](zusatz/portfolio.json). Das Portfolio enthält eine Firma, die das System nicht kennt (SLK), und eine IBAN, die in keiner Antwort erscheinen darf. Beides gehört in euer Dataset.

1. Plant den Change `kunden-assistent` mit der neuen Capability `kunden-assistent`.
2. Der Assistant bekommt nur lesende Werkzeuge: `fetch_news` über MCP und eine Funktion, die das Signal mit den Hausregeln berechnet. Er rechnet nicht selbst und sieht nie rohe Meldungen.
3. Das Portfolio kennt nur der Assistant. Kein Werkzeug darf Daten nach außen geben.
4. Legt ein kleines Dataset mit Kundenfragen und Ground Truth an: Welche Signale muss die Antwort nennen, welche Positionen darf sie nicht erfinden? Die Signale vergleicht ihr exakt, die Verständlichkeit der Erklärung bewertet ein LLM-Judge wie an Tag 1 und 2.

MCP-Tools lassen sich direkt als Werkzeuge an das LLM übergeben:

```csharp
using ModelContextProtocol.Client;

IList<McpClientTool> tools = await mcp.ListToolsAsync();
IChatClient assistant = new ChatClientBuilder(llm).UseFunctionInvocation().Build();
var antwort = await assistant.GetResponseAsync(frage, new ChatOptions { Tools = [.. tools] });
```

**Zum Nachdenken:** Was passiert, wenn Stufe 1 ein falsches, aber gültiges Etikett geliefert hat? Kann der Assistant das bemerken?

## Tests oder Evals?

| Teil | Prüfung |
| --- | --- |
| Prüfung im Code, `Unbekannt` verwerfen, Signal aus den Hausregeln | Tests (`tester.md`): kein LLM-Aufruf, exakter Vergleich, jeder Fall muss bestehen |
| Extraktion, Erklärungen des Assistants | Evals (`evaluator.md`): Dataset, Ground Truth, Trefferquote, bei Freitext ein LLM-Judge |
