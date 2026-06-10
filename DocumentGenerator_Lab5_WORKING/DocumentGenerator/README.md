# DocumentGenerator - Laborator 5

Aplicație .NET 8 pentru generarea de documente de tip raport și factură în format HTML sau Plain Text. Proiectul demonstrează aplicarea explicită a pattern-urilor Factory Method, Abstract Factory, Builder, Prototype și Singleton.

## Structura proiectului

```text
DocumentGenerator.sln
├── src/
│   ├── DocumentGenerator.Core/   # modele, interfețe și pattern-uri
│   └── DocumentGenerator.App/    # aplicație consolă
└── tests/
    └── DocumentGenerator.Tests/  # teste NUnit
```

## Rulare

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/DocumentGenerator.App/DocumentGenerator.App.csproj
```

## Factory Method

Pattern-ul este aplicat prin clasa abstractă `DocumentExporter`, care definește metoda factory `CreateRenderer()` și metoda `Export(DocumentData data)`. Clasele concrete `HtmlDocumentExporter` și `PlainTextDocumentExporter` decid ce renderer se creează.

Problema rezolvată: codul client nu trebuie să știe dacă documentul este randat ca HTML sau Plain Text. Clientul primește un `DocumentExporter` și apelează doar `Export()`.

Clase relevante:

- `DocumentExporter`
- `HtmlDocumentExporter`
- `PlainTextDocumentExporter`
- `IDocumentRenderer`
- `HtmlDocumentRenderer`
- `PlainTextDocumentRenderer`
- `DocumentExportService`

## Abstract Factory

Pattern-ul este aplicat prin `IDocumentComponentFactory`, care creează o familie de componente: header, secțiune și footer. Există două familii concrete: `ReportComponentFactory` și `InvoiceComponentFactory`.

Problema rezolvată: `DocumentAssembler` poate construi documente fără să știe dacă lucrează cu raport sau factură. Factory-ul injectat decide familia de componente.

Clase relevante:

- `IDocumentComponentFactory`
- `ReportComponentFactory`
- `InvoiceComponentFactory`
- `DocumentAssembler`
- componentele de raport și factură

## Builder

Pattern-ul este aplicat prin `DocumentDataBuilder`, care oferă o interfață fluentă:

- `WithTitle()`
- `ByAuthor()`
- `WithSection()`
- `InLandscape()`
- `WithFootnote()`
- `Build()`

Problema rezolvată: obiectul `DocumentData` are mai multe câmpuri obligatorii și opționale. Builder-ul simplifică inițializarea și validează regulile înainte de construire.

Validări în `Build()`:

- titlul este obligatoriu;
- autorul este obligatoriu;
- trebuie să existe cel puțin o secțiune.

## Prototype

Pattern-ul este aplicat prin `DocumentTemplate` și `TemplateRegistry`. Registrul stochează prototipuri și returnează clonări profunde la cerere.

Problema rezolvată: documentele se pot crea rapid din șabloane preconfigurate, iar modificările făcute pe o clonă nu afectează șablonul original.

Clonarea este profundă deoarece:

- lista de secțiuni este copiată într-o listă nouă;
- obiectul `FormattingOptions` este clonat separat.

## Singleton

Pattern-ul este aplicat prin `AppConfiguration`, implementat cu `Lazy<T>`. Configurația globală conține:

- directorul de ieșire;
- formatul implicit;
- autorul implicit.

Configurația este încărcată o singură dată, la primul acces. Singleton este adecvat aici deoarece configurația globală trebuie să fie unică și partajată în aplicație.

Într-o aplicație mai mare, mai ales una care folosește un container IoC, Singleton-ul manual ar putea fi înlocuit cu `AddSingleton<AppConfiguration>()`. Această variantă ar permite testare mai ușoară și control mai bun asupra ciclului de viață al dependenței.

## Teste NUnit

Proiectul include teste pentru toate pattern-urile cerute:

- Factory Method: HTML și Plain Text produc output diferit pentru aceleași date.
- Abstract Factory: `DocumentAssembler` folosește header de raport sau header de factură în funcție de factory.
- Builder: `Build()` aruncă excepție când lipsesc date obligatorii.
- Prototype: clonările sunt independente și modificarea uneia nu afectează originalul.
- Singleton: `AppConfiguration.Instance` returnează aceeași instanță.
