using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace XmlLab
{
    public interface IXmlAnalyzer
    {
        string Analyze(string xmlPath, string attribute, string value);
    }

    public class SaxAnalyzer : IXmlAnalyzer
    {
        public string Analyze(string xmlPath, string attribute, string value)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== SAX API (XmlReader) ===");
            using (var reader = XmlReader.Create(xmlPath))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        bool match = false;
                        if (reader.HasAttributes)
                        {
                            while (reader.MoveToNextAttribute())
                            {
                                if (reader.Name == attribute && reader.Value == value)
                                {
                                    match = true;
                                }
                            }
                            reader.MoveToElement();
                        }
                        if (match)
                        {
                            sb.AppendLine($"Елемент: {reader.Name}");
                            if (reader.HasAttributes)
                            {
                                while (reader.MoveToNextAttribute())
                                    sb.AppendLine($"  @{reader.Name} = {reader.Value}");
                                reader.MoveToElement();
                            }
                            if (!reader.IsEmptyElement)
                            {
                                string content = reader.ReadInnerXml();
                                if (!string.IsNullOrWhiteSpace(content))
                                    sb.AppendLine($"  Вміст: {content}");
                            }
                        }
                    }
                }
            }
            return sb.ToString();
        }
    }

    public class DomAnalyzer : IXmlAnalyzer
    {
        public string Analyze(string xmlPath, string attribute, string value)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== DOM API (XmlDocument) ===");
            var doc = new XmlDocument();
            doc.Load(xmlPath);
            var nodes = doc.SelectNodes($"//*[@{attribute}='{value}']");
            if (nodes == null || nodes.Count == 0)
            {
                sb.AppendLine("Нічого не знайдено.");
                return sb.ToString();
            }
            foreach (XmlNode node in nodes)
            {
                sb.AppendLine($"Елемент: {node.Name}");
                if (node.Attributes != null)
                {
                    foreach (XmlAttribute attr in node.Attributes)
                        sb.AppendLine($"  @{attr.Name} = {attr.Value}");
                }
                if (node.ChildNodes.Count > 0)
                {
                    foreach (XmlNode child in node.ChildNodes)
                    {
                        if (child.NodeType == XmlNodeType.Text)
                            sb.AppendLine($"  {child.ParentNode.Name}: {child.Value}");
                        else if (child.NodeType == XmlNodeType.Element)
                            sb.AppendLine($"  {child.Name}: {child.InnerText}");
                    }
                }
            }
            return sb.ToString();
        }
    }

    public class LinqAnalyzer : IXmlAnalyzer
    {
        public string Analyze(string xmlPath, string attribute, string value)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== LINQ to XML (XDocument) ===");
            var doc = XDocument.Load(xmlPath);
            var elements = doc.Descendants()
                .Where(e => e.Attribute(attribute)?.Value == value);
            bool found = false;
            foreach (var el in elements)
            {
                found = true;
                sb.AppendLine($"Елемент: {el.Name.LocalName}");
                foreach (var attr in el.Attributes())
                    sb.AppendLine($"  @{attr.Name.LocalName} = {attr.Value}");
                foreach (var child in el.Elements())
                    sb.AppendLine($"  {child.Name.LocalName}: {child.Value}");
            }
            if (!found) sb.AppendLine("Нічого не знайдено.");
            return sb.ToString();
        }
    }

    public class AnalyzerContext
    {
        private IXmlAnalyzer _strategy;
        public AnalyzerContext(IXmlAnalyzer strategy) { _strategy = strategy; }
        public void SetStrategy(IXmlAnalyzer strategy) { _strategy = strategy; }
        public string ExecuteStrategy(string xmlPath, string attribute, string value)
        {
            return _strategy.Analyze(xmlPath, attribute, value);
        }
    }

    class Program
    {
        static string XmlPath = "library.xml";
        static string XslPath = "transform.xsl";
        static string HtmlOutput = "output.html";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("===== РОБОТА З XML (Лабораторна №2) =====");
            Console.WriteLine($"XML файл: {XmlPath}");
            Console.WriteLine($"XSL файл: {XslPath}\n");

            if (!File.Exists(XmlPath))
            {
                Console.WriteLine($"Помилка: файл {XmlPath} не знайдено!");
                return;
            }

            var attributes = GetAvailableAttributes(XmlPath);
            Console.WriteLine("Доступні атрибути для пошуку:");
            foreach (var a in attributes) Console.WriteLine($"  - {a}");
            Console.WriteLine();

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                Console.Write("Ваш вибір: ");
                string input = Console.ReadLine()?.Trim();
                switch (input)
                {
                    case "1": SearchXml(attributes); break;
                    case "2": TransformToHtml(); break;
                    case "3": ClearOutput(); break;
                    case "4": ShowHelp(); break;
                    case "5": ShowAbout(); break;
                    case "0":
                        Console.Write("Ви дійсно хочете вийти? (Так/Ні): ");
                        string ans = Console.ReadLine()?.Trim();
                        if (ans?.ToLower() == "так" || ans?.ToLower() == "да" || ans?.ToLower() == "yes" || ans?.ToLower() == "y")
                            exit = true;
                        break;
                    default: Console.WriteLine("Невірний вибір.\n"); break;
                }
            }
            Console.WriteLine("До побачення!");
        }

        static List<string> GetAvailableAttributes(string xmlPath)
        {
            var attrs = new HashSet<string>();
            var doc = XDocument.Load(xmlPath);
            foreach (var el in doc.Descendants())
                foreach (var attr in el.Attributes())
                    attrs.Add(attr.Name.LocalName);
            return attrs.OrderBy(a => a).ToList();
        }

        static void ShowMenu()
        {
            Console.WriteLine("========== МЕНЮ ==========");
            Console.WriteLine("1. Пошук в XML (3 способи)");
            Console.WriteLine("2. Трансформація XML → HTML");
            Console.WriteLine("3. Очистити вивід (Clear)");
            Console.WriteLine("4. Допомога");
            Console.WriteLine("5. Про програму");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("==========================");
        }

        static void SearchXml(List<string> attributes)
        {
            Console.Write("Атрибут для пошуку: ");
            string attr = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(attr) || !attributes.Contains(attr))
            {
                Console.WriteLine($"Невідомий атрибут. Доступні: {string.Join(", ", attributes)}\n");
                return;
            }
            Console.Write("Значення для пошуку: ");
            string value = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Значення не може бути порожнім.\n");
                return;
            }

            var context = new AnalyzerContext(new SaxAnalyzer());
            Console.WriteLine("\n" + context.ExecuteStrategy(XmlPath, attr, value));

            context.SetStrategy(new DomAnalyzer());
            Console.WriteLine(context.ExecuteStrategy(XmlPath, attr, value));

            context.SetStrategy(new LinqAnalyzer());
            Console.WriteLine(context.ExecuteStrategy(XmlPath, attr, value));
        }

        static void TransformToHtml()
        {
            if (!File.Exists(XslPath))
            {
                Console.WriteLine($"XSL файл {XslPath} не знайдено!\n");
                return;
            }
            try
            {
                var xslt = new System.Xml.Xsl.XslCompiledTransform();
                xslt.Load(XslPath);
                xslt.Transform(XmlPath, HtmlOutput);
                Console.WriteLine($"Трансформація завершена! Результат: {HtmlOutput}\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Помилка трансформації: {e.Message}\n");
            }
        }

        static void ClearOutput()
        {
            Console.Clear();
            Console.WriteLine("Вивід очищено.\n");
        }

        static void ShowHelp()
        {
            Console.WriteLine("========== ДОПОМОГА ==========");
            Console.WriteLine("Програма аналізує XML-файл бібліотеки.");
            Console.WriteLine("Пошук виконується трьома способами:");
            Console.WriteLine("  1. SAX API (XmlReader) — потокове читання");
            Console.WriteLine("  2. DOM API (XmlDocument) — дерево в пам'яті");
            Console.WriteLine("  3. LINQ to XML (XDocument) — LINQ-запити");
            Console.WriteLine("Використано шаблон Strategy.");
            Console.WriteLine("Трансформація XML → HTML через XSL.");
            Console.WriteLine("==============================\n");
        }

        static void ShowAbout()
        {
            Console.WriteLine("========== ПРО ПРОГРАМУ ==========");
            Console.WriteLine("Лабораторна робота №2 з ООП");
            Console.WriteLine("Робота з файлами XML");
            Console.WriteLine("Тема: Кафедральна бібліотека");
            Console.WriteLine("Мова: C#");
            Console.WriteLine("==================================\n");
        }
    }
}