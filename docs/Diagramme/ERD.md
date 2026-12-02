# ERD: Heizungskonfigurator
Version: 0.2.0  
Datum: 02.12.2026  
Autor(en): Geßwagner David, Tauschek Stefan, Weißenhofer Moritz, Wiesner Felix  
Auftraggeber: Tauschek Sanitär Heizung GmbH  
Grundlage: `Solution_Design.md` v0.5.0, `Anforderungen.md` v0.6.1, `Fachliches_Konzept.md` v0.7.0

Heizungskonfigurator und Verwaltungsapp verwenden ein gemeinsames Backend mit einer Datenbank.

```mermaid
erDiagram
    CatalogVersion ||--o{ Question : "enthält"
    CatalogVersion ||--o{ Rule : "enthält"
    Question ||--o{ AnswerOption : "hat"
    Rule ||--|{ ConditionGroup : "hat"
    ConditionGroup ||--|{ Condition : "hat"
    Component |o--o{ Rule : "wird hinzugefügt durch"
    User |o--o{ CatalogVersion : "veröffentlicht"
    CatalogVersion ||--o{ Lead : "Grundlage für"
    Lead ||--o{ LeadAnswer : "hat"
    Lead ||--o{ LeadRuleHit : "hat"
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
        string ChangeLog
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
    ConditionGroup {
        int Id PK
        int RuleRowId FK
        int Position
    }
    Condition {
        int Id PK
        int ConditionGroupId FK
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
        guid QuestionId
        string Key
        string QuestionText
        string AnswerType
        int Position
        bool WasShown
        string Value
        bool IsUnknown
        string AssumedValue
    }
    LeadRuleHit {
        int Id PK
        int LeadId FK
        guid RuleId
        string RuleName
        string ConditionText
        string MatchedValues
        string ActionType
        string Result
    }
    LeadComponent {
        int Id PK
        int LeadId FK
        int ComponentId FK
        string ArticleNumber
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
- `LeadAnswer.QuestionId` und `LeadRuleHit.RuleId` sind Kopien der stabilen IDs und keine Fremdschlüssel.
- Verwendete Bausteine werden nur deaktiviert, nicht gelöscht. Versionen, auf die Leads verweisen, werden nicht gelöscht.
- Das PDF wird nicht gespeichert, sondern bei Bedarf aus den Daten des Leads erzeugt.
- Die Status-Werte sind vorläufig (siehe `Fachliches_Konzept.md`, „Leadverwaltung“).

## Zu entscheiden
- **Kopien im Lead:** Weil veröffentlichte Versionen unveränderlich sind, könnten `LeadAnswer` und `LeadRuleHit` auf `Question` und `Rule` verweisen, statt Texte zu kopieren. `AGENTS.md` verlangt derzeit die Kopien. Der Preis muss in jedem Fall kopiert werden.
