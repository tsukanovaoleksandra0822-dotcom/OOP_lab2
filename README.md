# Робота з файлами XML — Лабораторна робота №2

**Автор:** Цуканова Олександра, група К-26  
**Мова:** C#  
**Платформа:** .NET 8  
**Тема:** Кафедральна бібліотека

## Вимоги

- XML-файл з різною кількістю атрибутів у головного вузла та мінімум 2-рівневою структурою
- Аналіз вмісту трьома способами: SAX API, DOM API, LINQ to XML
- Трансформація XML → HTML через XSL
- Шаблон **Strategy** для вибору способу аналізу
- Підтвердження при виході, кнопка Clear, підгрузка атрибутів

## Структура проєкту
OOP_lab2/
├── XmlLab/
│ ├── Program.cs — основний код (Strategy + 3 аналізатори)
│ ├── XmlLab.csproj
│ ├── library.xml — вхідний XML
│ └── transform.xsl — XSL-трансформація
├── .gitignore
└── README.md

## Класи (ООП + Strategy)

| Клас | Роль |
|------|------|
| `IXmlAnalyzer` | інтерфейс стратегії |
| `SaxAnalyzer` | стратегія 1: XmlReader (SAX) |
| `DomAnalyzer` | стратегія 2: XmlDocument (DOM) |
| `LinqAnalyzer` | стратегія 3: XDocument (LINQ) |
| `AnalyzerContext` | контекст, використовує стратегію |
| `Program` | UI + точка входу |

## Як запустити

```bash
cd XmlLab
dotnet run