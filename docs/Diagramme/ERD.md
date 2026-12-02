# ERD: Heizungskonfigurator
Version: 0.3.0  
Datum: 02.12.2026  
Autor(en): Geßwagner David, Tauschek Stefan, Weißenhofer Moritz, Wiesner Felix  
Auftraggeber: Tauschek Sanitär Heizung GmbH  
Grundlage: `Solution_Design.md` v0.6.0, `Anforderungen.md` v0.6.2, `Fachliches_Konzept.md` v0.8.0

Heizungskonfigurator und Verwaltungsapp verwenden ein gemeinsames Backend mit einer Datenbank.

```mermaid
erDiagram
    CatalogVersion ||--o{ Question : "enthält"
    CatalogVersion ||--o{ Rule : "enthält"
    Question ||--o{ AnswerOption : "hat"
    Rule ||--|{ Condition : "hat"
    Component |o--o{ Rule : "wird hinzugefügt durch"
    User |o--o{ CatalogVersion : "veröffentlicht"
    CatalogVersion ||--o{ Lead : "Grundlage für"
    Lead ||--o{ LeadAnswer : "hat"
    Question ||--o{ LeadAnswer : "beantwortet in"
    Lead ||--o{ LeadRuleHit : "hat"
    Rule ||--o{ LeadRuleHit : "zugetroffen in"
    Lead ||--o{ LeadComponent : "hat"
    Component ||--o{ LeadComponent : "verwendet in"
    Lead ||--o{ LeadStatusChange : "hat"
    Lead ||--o{ NotificationAttempt : "hat"
    User |o--o{ Lead : "ist zuständig für"
    User ||--o{ LeadStatusChange : "ändert"
    User ||--o{ NotificationAttempt : "empfängt"

    CatalogVersion {
        int Id PK
        int VersionNumber "leer beim Entwurf"
        string Status "Draft, Published"
        datetime PublishedAt
        int PublishedByUserId FK "leer beim Entwurf"
        string Comment
    }
    Question {
        int Id PK
        int CatalogVersionId FK
        guid QuestionId "stabil, je Version eindeutig"
        string Key "je Version eindeutig"
        string Text
        string AnswerType "Enum, Number, Boolean"
        string HelpText
        bool AllowUnknown
        string DefaultValue
        string Unit
        decimal Min
        decimal Max
        int Position
        bool IsActive
    }
    AnswerOption {
        int Id PK
        int QuestionRowId FK
        string Text
        int Position
    }
    Rule {
        int Id PK
        int CatalogVersionId FK
        guid RuleId "stabil"
        string Name
        bool IsActive
        string ActionType
        int ComponentId FK "nur bei AddComponentFixed"
        int FixedQuantity
        guid TargetQuestionId
        string HintText
    }
    Condition {
        int Id PK
        int RuleRowId FK
        int GroupNumber "gleiche Nummer UND, verschiedene ODER"
        string Key
        string Operator
        string Value
    }
    Component {
        int Id PK
        string ArticleNumber UK "id in der Firmendatenbank"
        string Name "aus der Firmendatenbank"
        string Text "aus der Firmendatenbank"
        decimal Price "aus der Firmendatenbank"
        bool IsActive
    }
    Lead {
        int Id PK
        int CatalogVersionId FK
        datetime CreatedAt
        string FirstName
        string LastName
        string Email
        string Phone
        string Street
        string PostalCode
        string City
        datetime PrivacyConsentAt
        string Remarks
        string HeatingSystem "Antwort auf Key heizsystem"
        bool NeedsConsultation
        decimal CostMin
        decimal CostMax
        string Status
        string Priority "hoch, mittel, niedrig"
        string LostReason
        int AssignedUserId FK "leer bis zur Zuweisung"
        string ExistingCustomerId "Treffer in der Firmendatenbank"
    }
    LeadAnswer {
        int Id PK
        int LeadId FK
        int QuestionRowId FK
        string Value "leer bei Ich weiß nicht"
        bool IsUnknown
    }
    LeadRuleHit {
        int Id PK
        int LeadId FK
        int RuleRowId FK
    }
    LeadComponent {
        int Id PK
        int LeadId FK
        int ComponentId FK
        string Name
        int Quantity
        decimal Price
    }
    LeadStatusChange {
        int Id PK
        int LeadId FK
        string NewStatus
        datetime ChangedAt
        int ChangedByUserId FK
    }
    NotificationAttempt {
        int Id PK
        int LeadId FK
        int RecipientUserId FK
        string Channel
        datetime AttemptedAt
        bool Succeeded
        string Error
    }
    User {
        int Id PK
        string Name
        string Email UK
        string PasswordHash
        string Role "Administrator, Geschäftsführer, Mitarbeiter"
        bool NotificationsEnabled
    }
```

- `Condition.Key` und `Rule.TargetQuestionId` werden beim Prüfen kontrolliert, nicht über Fremdschlüssel.
- `LeadAnswer` und `LeadRuleHit` verweisen auf Fragen und Regeln der unveränderlichen Version des Leads. Name und Preis in `LeadComponent` sind Kopien, weil der Abgleich mit der Firmendatenbank sie ändern kann.
- Nicht eingeblendete Fragen haben keinen Eintrag in `LeadAnswer`. Bei `IsUnknown` gilt `Question.DefaultValue` als Annahme.
- Die Änderungsliste einer Version wird durch Vergleich mit der vorherigen Version berechnet.
- Verwendete Bausteine werden nur deaktiviert, nicht gelöscht. Versionen, auf die Leads verweisen, werden nicht gelöscht.
- Das PDF wird nicht gespeichert, sondern bei Bedarf aus den Daten des Leads erzeugt.
- Die Status-Werte sind vorläufig (siehe `Fachliches_Konzept.md`, „Leadverwaltung“).
