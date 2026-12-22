# MoneySpeak Lite

**Bernardo Murillo | Mesa Community College | CIS 262AD | Fall 2025**

A Windows desktop financial literacy application that explains complex financial terminology in plain language.

## Features

- Searchable glossary with eight built-in financial terms.
- Category and keyword filtering.
- Favorites management.
- Personalized notes.
- Persistent local JSON storage.
- Personalized glossary export to a text file.

## Technology Stack

- C#
- .NET 8
- Windows Forms
- LINQ
- JSON serialization
- Object-oriented programming
- Data binding

## Run Locally

Requires Windows and the .NET 8 SDK.

    dotnet build MoneySpeakLite.sln
    dotnet run --project MoneySpeakLite.csproj

Alternatively, open MoneySpeakLite.sln in Visual Studio and press F5.

## Data Storage

Application data is stored locally in:

    %APPDATA%\MoneySpeakLite\glossary.json

No external database or API is required.

## Limitations

This is an educational financial literacy application, not a financial advisory service.

## Provenance

Original Fall 2025 academic final project by Bernardo Murillo.
ChatGPT assisted with portfolio documentation and repository preparation.
