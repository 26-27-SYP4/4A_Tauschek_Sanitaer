-- Testdaten fuer den Heizungskonfigurator (nur fiktive Daten)
-- Reihenfolge: Users, Components, CatalogVersion, Questions, AnswerOptions, Rules, Conditions, Leads, LeadAnswers, LeadRuleHits, LeadComponents, LeadStatusChanges, NotificationAttempts

-- ============================================================
-- USERS (Passwort-Hashes sind Platzhalter, kein echtes Hashing)
-- ============================================================
INSERT INTO "USERS" ("Name", "Email", "PasswordHash", "Role", "NotificationsEnabled")
VALUES ('Stefan Tauschek', 'stefan@beispiel.at', '$PLACEHOLDER_HASH_1', 'Geschaeftsfuehrer', 1);

INSERT INTO "USERS" ("Name", "Email", "PasswordHash", "Role", "NotificationsEnabled")
VALUES ('Maria Gruber', 'maria@beispiel.at', '$PLACEHOLDER_HASH_2', 'Mitarbeiter', 1);

INSERT INTO "USERS" ("Name", "Email", "PasswordHash", "Role", "NotificationsEnabled")
VALUES ('Felix Admin', 'felix@beispiel.at', '$PLACEHOLDER_HASH_3', 'Administrator', 0);

-- ============================================================
-- COMPONENTS (Bausteine aus der Firmendatenbank)
-- ============================================================
INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('PK-5020', 'Pelletkessel 20kW', 'Automatischer Pelletkessel fuer Einfamilienhaeuser', 12500.00, 1);

INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('WP-8012', 'Waermepumpe Luft/Wasser 12kW', 'Luft-Wasser-Waermepumpe mit Invertertechnologie', 18500.00, 1);

INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('PS-0800', 'Pufferspeicher 800L', 'Schichtladespeicher fuer Biomassekessel', 2200.00, 1);

INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('WW-0300', 'Warmwasserspeicher 300L', 'Edelstahl-Warmwasserspeicher', 1800.00, 1);

INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('HK-0001', 'Heizkreisgruppe', 'Heizkreisgruppe mit Mischer und Pumpe', 650.00, 1);

INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('DM-0001', 'Demontage Altanlage', 'Demontage und Entsorgung der bestehenden Heizanlage', 1500.00, 1);

INSERT INTO "COMPONENTS" ("ArticleNumber", "Name", "Text", "Price", "IsActive")
VALUES ('FB-2000', 'Fussbodenheizung Nachruestung', 'Nachruestung Fussbodenheizung pro Stockwerk', 4500.00, 0);

-- ============================================================
-- CATALOG VERSION (eine veroeffentlichte + ein Entwurf)
-- ============================================================
INSERT INTO "CATALOG_VERSIONS" ("VersionNumber", "Status", "PublishedAt", "PublishedByUserId", "Comment")
VALUES (1, 'Published', TIMESTAMP '2026-12-01 10:00:00', 1, 'Erste veroeffentlichte Version');

INSERT INTO "CATALOG_VERSIONS" ("VersionNumber", "Status", "PublishedAt", "PublishedByUserId", "Comment")
VALUES (NULL, 'Draft', NULL, NULL, 'Entwurf mit neuer Frage zu Kuehlung');

-- ============================================================
-- QUESTIONS (Version 1 — 7 Fragen auf 4 Seiten)
-- ============================================================
-- Seite 1: Bestehende Heizung
INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('A1B2C3D4E5F647889900AABBCCDDEEF0'), 'bestehende_heizung', 'Welche Heizung haben Sie derzeit?', 'Auswahl', 'Waehlen Sie die Art Ihrer aktuellen Heizung.', 0, NULL, NULL, NULL, NULL, 1, 1);

INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('B2C3D4E5F6A748899900AABBCCDDEEF1'), 'alter_heizung', 'Wie alt ist Ihre bestehende Heizung?', 'Zahl', 'Ungefaehres Alter in Jahren genuegt.', 1, '15', 'Jahre', 0, 50, 2, 1);

-- Seite 2: Gebaeude
INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('C3D4E5F6A7B848999900AABBCCDDEEF2'), 'wohnflaeche', 'Wie gross ist die beheizte Wohnflaeche?', 'Zahl', NULL, 1, '120', 'm2', 20, 1000, 3, 1);

INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('D4E5F6A7B8C949009900AABBCCDDEEF3'), 'baujahr', 'Wann wurde das Gebaeude errichtet?', 'Zahl', NULL, 1, '1990', NULL, 1900, 2026, 4, 1);

-- Seite 3: Warmwasser
INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('E5F6A7B8C9DA50119900AABBCCDDEEF4'), 'warmwasser', 'Soll die neue Heizung auch das Warmwasser bereiten?', 'JaNein', NULL, 0, NULL, NULL, NULL, NULL, 5, 1);

-- Seite 4: Gewuenschtes Heizsystem
INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('F6A7B8C9DAEB61229900AABBCCDDEEF5'), 'heizsystem', 'Welches Heizsystem wuenschen Sie sich?', 'Auswahl', 'Bei Unsicherheit koennen Sie auch Ich weiss nicht waehlen.', 1, 'Waermepumpe', NULL, NULL, NULL, 6, 1);

INSERT INTO "QUESTIONS" ("CatalogVersionId", "QuestionId", "Key", "Text", "AnswerType", "HelpText", "AllowUnknown", "DefaultValue", "Unit", "Min", "Max", "Position", "IsActive")
VALUES (1, HEXTORAW('A7B8C9DAEBFC72339900AABBCCDDEEF6'), 'heizkreise', 'Wie viele Heizkreise hat Ihr Gebaeude?', 'Zahl', 'Ein Heizkreis pro Stockwerk ist ueblich.', 1, '2', 'Stueck', 1, 10, 7, 1);

-- ============================================================
-- ANSWER OPTIONS
-- ============================================================
-- bestehende_heizung (Frage 1)
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (1, 'Oelheizung', 1);
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (1, 'Gasheizung', 2);
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (1, 'Pelletheizung', 3);
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (1, 'Waermepumpe', 4);
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (1, 'Andere', 5);

-- heizsystem (Frage 6)
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (6, 'Waermepumpe', 1);
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (6, 'Pellets', 2);
INSERT INTO "ANSWER_OPTIONS" ("QuestionRowId", "Text", "Position") VALUES (6, 'Biomasse', 3);

-- ============================================================
-- RULES (Version 1)
-- ============================================================
-- Regel 1: Pellets -> Pelletkessel (1 Stueck)
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('11111111111111111111111111111111'), 'Pelletkessel bei Pellets', 1, 'AddComponentFixed', 1, 1, NULL, NULL);

-- Regel 2: Waermepumpe -> Waermepumpe (1 Stueck)
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('22222222222222222222222222222222'), 'Waermepumpe bei Waermepumpe', 1, 'AddComponentFixed', 2, 1, NULL, NULL);

-- Regel 3: Pellets oder Biomasse -> Pufferspeicher (1 Stueck)
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('33333333333333333333333333333333'), 'Pufferspeicher bei Biomasse', 1, 'AddComponentFixed', 3, 1, NULL, NULL);

-- Regel 4: Warmwasser ja -> Warmwasserspeicher (1 Stueck)
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('44444444444444444444444444444444'), 'Warmwasserspeicher bei Warmwasser', 1, 'AddComponentFixed', 4, 1, NULL, NULL);

-- Regel 5: Bestehende Heizung vorhanden -> Demontage (1 Stueck)
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('55555555555555555555555555555555'), 'Demontage bei bestehender Heizung', 1, 'AddComponentFixed', 6, 1, NULL, NULL);

-- Regel 6: ShowQuestion — Heizkreise nur bei Waermepumpe einblenden
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('66666666666666666666666666666666'), 'Heizkreise bei Waermepumpe einblenden', 1, 'ShowQuestion', NULL, NULL, HEXTORAW('A7B8C9DAEBFC72339900AABBCCDDEEF6'), NULL);

-- Regel 7: Hinweis — Oelheizung + Waermepumpe = Hinweis auf Heizkoerper
INSERT INTO "RULES" ("CatalogVersionId", "RuleId", "Name", "IsActive", "ActionType", "ComponentId", "FixedQuantity", "TargetQuestionId", "HintText")
VALUES (1, HEXTORAW('77777777777777777777777777777777'), 'Hinweis Heizkoerper bei Waermepumpe', 1, 'ShowHint', NULL, NULL, NULL, 'Waermepumpen arbeiten mit Heizkoerpern weniger effizient als mit Fussbodenheizung. Pruefen Sie, ob eine Nachruestung moeglich ist.');

-- ============================================================
-- CONDITIONS
-- ============================================================
-- Regel 1: heizsystem = Pellets
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (1, 1, 'heizsystem', 'gleich', 'Pellets');

-- Regel 2: heizsystem = Waermepumpe
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (2, 1, 'heizsystem', 'gleich', 'Waermepumpe');

-- Regel 3: heizsystem = Pellets ODER heizsystem = Biomasse (2 Gruppen)
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (3, 1, 'heizsystem', 'gleich', 'Pellets');
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (3, 2, 'heizsystem', 'gleich', 'Biomasse');

-- Regel 4: warmwasser = Ja
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (4, 1, 'warmwasser', 'ist Ja', 'true');

-- Regel 5: bestehende_heizung ungleich Andere (d.h. es gibt eine konkrete Altanlage)
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (5, 1, 'bestehende_heizung', 'ungleich', 'Andere');

-- Regel 6: heizsystem = Waermepumpe (ShowQuestion)
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (6, 1, 'heizsystem', 'gleich', 'Waermepumpe');

-- Regel 7: bestehende_heizung = Oelheizung UND heizsystem = Waermepumpe (ShowHint)
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (7, 1, 'bestehende_heizung', 'gleich', 'Oelheizung');
INSERT INTO "CONDITIONS" ("RuleRowId", "GroupNumber", "Key", "Operator", "Value") VALUES (7, 1, 'heizsystem', 'gleich', 'Waermepumpe');

-- ============================================================
-- LEADS (2 abgeschlossene Konfigurationen)
-- ============================================================
-- Lead 1: Waermepumpe, normale Anfrage
INSERT INTO "LEADS" ("CatalogVersionId", "CreatedAt", "FirstName", "LastName", "Email", "Phone", "Street", "PostalCode", "City", "PrivacyConsentAt", "Remarks", "HeatingSystem", "NeedsConsultation", "CostMin", "CostMax", "Status", "Priority", "LostReason", "AssignedUserId", "ExistingCustomerId")
VALUES (1, TIMESTAMP '2026-12-10 14:30:00', 'Anna', 'Muster', 'anna.muster@beispiel.at', '+43 660 1234567', 'Hauptstrasse 12', '4020', 'Linz', TIMESTAMP '2026-12-10 14:29:00', NULL, 'Waermepumpe', 0, 19380.00, 23660.00, 'Neu', 'hoch', NULL, NULL, NULL);

-- Lead 2: Pellets mit Warmwasser, zugewiesen
INSERT INTO "LEADS" ("CatalogVersionId", "CreatedAt", "FirstName", "LastName", "Email", "Phone", "Street", "PostalCode", "City", "PrivacyConsentAt", "Remarks", "HeatingSystem", "NeedsConsultation", "CostMin", "CostMax", "Status", "Priority", "LostReason", "AssignedUserId", "ExistingCustomerId")
VALUES (1, TIMESTAMP '2026-12-12 09:15:00', 'Thomas', 'Huber', 'thomas.huber@beispiel.at', '+43 664 9876543', 'Dorfweg 5', '4600', 'Wels', TIMESTAMP '2026-12-12 09:14:00', 'Dachgeschoss ist nicht beheizt', 'Pellets', 0, 15300.00, 18700.00, 'In Bearbeitung', 'mittel', NULL, 2, NULL);

-- Lead 3: Persoenliche Beratung noetig
INSERT INTO "LEADS" ("CatalogVersionId", "CreatedAt", "FirstName", "LastName", "Email", "Phone", "Street", "PostalCode", "City", "PrivacyConsentAt", "Remarks", "HeatingSystem", "NeedsConsultation", "CostMin", "CostMax", "Status", "Priority", "LostReason", "AssignedUserId", "ExistingCustomerId")
VALUES (1, TIMESTAMP '2026-12-14 16:00:00', 'Eva', 'Berger', 'eva.berger@beispiel.at', NULL, 'Waldgasse 8', '4040', 'Linz', TIMESTAMP '2026-12-14 15:59:00', 'Gewerbegebaeude mit Sonderanforderungen', NULL, 1, NULL, NULL, 'Neu', 'hoch', NULL, NULL, NULL);

-- ============================================================
-- LEAD ANSWERS
-- ============================================================
-- Lead 1 (Anna Muster — Waermepumpe)
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 1, 'Oelheizung', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 2, '25', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 3, '150', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 4, '1985', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 5, 'true', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 6, 'Waermepumpe', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (1, 7, '2', 0);

-- Lead 2 (Thomas Huber — Pellets)
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (2, 1, 'Gasheizung', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (2, 2, '10', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (2, 3, '120', 1);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (2, 4, '1990', 1);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (2, 5, 'true', 0);
INSERT INTO "LEAD_ANSWERS" ("LeadId", "QuestionRowId", "Value", "IsUnknown") VALUES (2, 6, 'Pellets', 0);

-- ============================================================
-- LEAD RULE HITS
-- ============================================================
-- Lead 1: Waermepumpe + Warmwasser + Demontage + ShowQuestion Heizkreise + Hinweis Heizkoerper
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (1, 2);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (1, 4);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (1, 5);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (1, 6);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (1, 7);

-- Lead 2: Pelletkessel + Pufferspeicher + Warmwasser + Demontage
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (2, 1);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (2, 3);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (2, 4);
INSERT INTO "LEAD_RULE_HITS" ("LeadId", "RuleRowId") VALUES (2, 5);

-- ============================================================
-- LEAD COMPONENTS (Bausteine zum Zeitpunkt der Anfrage kopiert)
-- ============================================================
-- Lead 1: Waermepumpe + Warmwasserspeicher + Demontage
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (1, 2, 'Waermepumpe Luft/Wasser 12kW', 1, 18500.00);
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (1, 4, 'Warmwasserspeicher 300L', 1, 1800.00);
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (1, 6, 'Demontage Altanlage', 1, 1500.00);

-- Lead 2: Pelletkessel + Pufferspeicher + Warmwasserspeicher + Demontage
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (2, 1, 'Pelletkessel 20kW', 1, 12500.00);
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (2, 3, 'Pufferspeicher 800L', 1, 2200.00);
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (2, 4, 'Warmwasserspeicher 300L', 1, 1800.00);
INSERT INTO "LEAD_COMPONENTS" ("LeadId", "ComponentId", "Name", "Quantity", "Price") VALUES (2, 6, 'Demontage Altanlage', 1, 1500.00);

-- ============================================================
-- LEAD STATUS CHANGES
-- ============================================================
-- Lead 1: nur Erstellung (Status Neu)
INSERT INTO "LEAD_STATUS_CHANGES" ("LeadId", "NewStatus", "ChangedAt", "ChangedByUserId")
VALUES (1, 'Neu', TIMESTAMP '2026-12-10 14:30:00', 1);

-- Lead 2: Neu -> In Bearbeitung
INSERT INTO "LEAD_STATUS_CHANGES" ("LeadId", "NewStatus", "ChangedAt", "ChangedByUserId")
VALUES (2, 'Neu', TIMESTAMP '2026-12-12 09:15:00', 1);
INSERT INTO "LEAD_STATUS_CHANGES" ("LeadId", "NewStatus", "ChangedAt", "ChangedByUserId")
VALUES (2, 'In Bearbeitung', TIMESTAMP '2026-12-13 08:00:00', 2);

-- Lead 3: nur Erstellung
INSERT INTO "LEAD_STATUS_CHANGES" ("LeadId", "NewStatus", "ChangedAt", "ChangedByUserId")
VALUES (3, 'Neu', TIMESTAMP '2026-12-14 16:00:00', 1);

-- ============================================================
-- NOTIFICATION ATTEMPTS
-- ============================================================
-- Lead 1: alle Benutzer mit Benachrichtigung informiert
INSERT INTO "NOTIFICATION_ATTEMPTS" ("LeadId", "RecipientUserId", "Channel", "AttemptedAt", "Succeeded", "Error")
VALUES (1, 1, 'Email', TIMESTAMP '2026-12-10 14:30:05', 1, NULL);
INSERT INTO "NOTIFICATION_ATTEMPTS" ("LeadId", "RecipientUserId", "Channel", "AttemptedAt", "Succeeded", "Error")
VALUES (1, 2, 'Email', TIMESTAMP '2026-12-10 14:30:06', 1, NULL);

-- Lead 2: erfolgreich
INSERT INTO "NOTIFICATION_ATTEMPTS" ("LeadId", "RecipientUserId", "Channel", "AttemptedAt", "Succeeded", "Error")
VALUES (2, 1, 'Email', TIMESTAMP '2026-12-12 09:15:04', 1, NULL);
INSERT INTO "NOTIFICATION_ATTEMPTS" ("LeadId", "RecipientUserId", "Channel", "AttemptedAt", "Succeeded", "Error")
VALUES (2, 2, 'Email', TIMESTAMP '2026-12-12 09:15:05', 0, 'SMTP-Timeout nach 30 Sekunden');

-- Lead 3: erfolgreich
INSERT INTO "NOTIFICATION_ATTEMPTS" ("LeadId", "RecipientUserId", "Channel", "AttemptedAt", "Succeeded", "Error")
VALUES (3, 1, 'Email', TIMESTAMP '2026-12-14 16:00:03', 1, NULL);
INSERT INTO "NOTIFICATION_ATTEMPTS" ("LeadId", "RecipientUserId", "Channel", "AttemptedAt", "Succeeded", "Error")
VALUES (3, 2, 'Email', TIMESTAMP '2026-12-14 16:00:04', 1, NULL);

COMMIT;
