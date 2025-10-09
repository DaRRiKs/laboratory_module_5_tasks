//Цель работы (Singleton)
/* using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

public enum LogLevel
{
    INFO = 1,
    WARNING = 2,
    ERROR = 3
}

public sealed class Logger
{
    private static Logger? _instance;
    private static readonly object _lock = new object();

    private readonly object _writeLock = new object();
    private string _filePath = "app.log";
    private LogLevel _currentLevel = LogLevel.INFO;

    private Logger() { }

    public static Logger GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                    _instance = new Logger();
            }
        }
        return _instance;
    }

    public void SetLogLevel(LogLevel level)
    {
        lock (_writeLock)
        {
            _currentLevel = level;
        }
    }

    public void SetLogFilePath(string path)
    {
        lock (_writeLock)
        {
            _filePath = path;
        }
    }

    public void Log(string message, LogLevel level)
    {
        LogLevel current;
        string path;
        lock (_writeLock)
        {
            current = _currentLevel;
            path = _filePath;
        }

        if (level < current) return;

        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] [поток {Environment.CurrentManagedThreadId}] {message}";

        lock (_writeLock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            using var sw = new StreamWriter(path, append: true, Encoding.UTF8);
            sw.WriteLine(line);
        }
    }

    public string ReadAll()
    {
        string path;
        lock (_writeLock)
        {
            path = _filePath;
        }
        if (!File.Exists(path)) return "";
        return File.ReadAllText(path, Encoding.UTF8);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var logger = Logger.GetInstance();

        logger.SetLogFilePath("logs/app.log");
        logger.SetLogLevel(LogLevel.INFO);

        Console.WriteLine("Тест 1: одиночка и базовые записи");
        logger.Log("Приложение запущено", LogLevel.INFO);
        logger.Log("Проверка предупреждения", LogLevel.WARNING);
        logger.Log("Критическая ошибка №42", LogLevel.ERROR);

        Console.WriteLine("Тест 2: уровень логирования = WARNING");
        logger.SetLogLevel(LogLevel.WARNING);
        logger.Log("Это INFO и не должно попасть в лог", LogLevel.INFO);
        logger.Log("Это WARNING и должно попасть", LogLevel.WARNING);
        logger.Log("Это ERROR и должно попасть", LogLevel.ERROR);

        Console.WriteLine("Тест 3: многопоточность — несколько задач пишут в один файл");
        int workers = 8;
        var tasks = new List<Task>();
        for (int i = 0; i < workers; i++)
        {
            int id = i;
            tasks.Add(Task.Run(() =>
            {
                var log = Logger.GetInstance();
                for (int j = 0; j < 50; j++)
                {
                    log.Log($"Поток {id}: сообщение INFO {j}", LogLevel.INFO);
                    log.Log($"Поток {id}: сообщение WARNING {j}", LogLevel.WARNING);
                    log.Log($"Поток {id}: сообщение ERROR {j}", LogLevel.ERROR);
                }
            }));
        }
        Task.WaitAll(tasks.ToArray());
        Console.WriteLine("Многопоточная запись завершена");

        Console.WriteLine("Тест 4: смена файла логов");
        logger.SetLogFilePath("logs/second.log");
        logger.SetLogLevel(LogLevel.INFO);
        logger.Log("Новый файл логов: первая запись", LogLevel.INFO);

        Console.WriteLine("Тест 5: чтение текущего файла логов и вывод на экран");
        var text = logger.ReadAll();
        Console.WriteLine(text.Length == 0 ? "Логи пусты или файл не найден" : text);

        Console.WriteLine("Готово. Нажмите Enter для выхода.");
        Console.ReadLine();
    }
} */




//Цель работы (Builder)
/* using System;

public class Computer
{
    public string CPU { get; set; }
    public string RAM { get; set; }
    public string Storage { get; set; }
    public string GPU { get; set; }
    public string OS { get; set; }

    public override string ToString()
    {
        return $"Компьютер: CPU - {CPU}, RAM - {RAM}, Накопитель - {Storage}, GPU - {GPU}, ОС - {OS}";
    }
}

public interface IComputerBuilder
{
    void SetCPU();
    void SetRAM();
    void SetStorage();
    void SetGPU();
    void SetOS();
    Computer GetComputer();
}

public class OfficeComputerBuilder : IComputerBuilder
{
    private Computer _computer = new Computer();

    public void SetCPU() => _computer.CPU = "Intel i3";
    public void SetRAM() => _computer.RAM = "8GB";
    public void SetStorage() => _computer.Storage = "1TB HDD";
    public void SetGPU() => _computer.GPU = "Integrated";
    public void SetOS() => _computer.OS = "Windows 10";

    public Computer GetComputer() => _computer;
}

public class GamingComputerBuilder : IComputerBuilder
{
    private Computer _computer = new Computer();

    public void SetCPU() => _computer.CPU = "Intel i9";
    public void SetRAM() => _computer.RAM = "32GB";
    public void SetStorage() => _computer.Storage = "1TB SSD";
    public void SetGPU() => _computer.GPU = "NVIDIA RTX 3080";
    public void SetOS() => _computer.OS = "Windows 11";

    public Computer GetComputer() => _computer;
}

public class ComputerDirector
{
    private IComputerBuilder _builder;

    public ComputerDirector(IComputerBuilder builder)
    {
        _builder = builder;
    }

    public void ConstructComputer()
    {
        _builder.SetCPU();
        _builder.SetRAM();
        _builder.SetStorage();
        _builder.SetGPU();
        _builder.SetOS();
    }

    public Computer GetComputer()
    {
        return _builder.GetComputer();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IComputerBuilder officeBuilder = new OfficeComputerBuilder();
        var director = new ComputerDirector(officeBuilder);
        director.ConstructComputer();
        Computer officeComputer = director.GetComputer();
        Console.WriteLine("Офисный компьютер:");
        Console.WriteLine(officeComputer);

        IComputerBuilder gamingBuilder = new GamingComputerBuilder();
        director = new ComputerDirector(gamingBuilder);
        director.ConstructComputer();
        Computer gamingComputer = director.GetComputer();
        Console.WriteLine("Игровой компьютер:");
        Console.WriteLine(gamingComputer);

        Console.WriteLine("Готово. Нажмите Enter для выхода.");
        Console.ReadLine();
    }
} */





//Цель работы (Prototype)
/* using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public interface IPrototype
{
    IPrototype Clone();
}

public class Section : IPrototype
{
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";

    public IPrototype Clone()
    {
        return new Section
        {
            Title = this.Title,
            Text = this.Text
        };
    }

    public override string ToString()
    {
        return $"Раздел: {Title}\n{Text}";
    }
}

public class Image : IPrototype
{
    public string Url { get; set; } = "";

    public IPrototype Clone()
    {
        return new Image
        {
            Url = this.Url
        };
    }

    public override string ToString()
    {
        return $"Изображение: {Url}";
    }
}

public class Document : IPrototype
{
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public List<Section> Sections { get; set; } = new List<Section>();
    public List<Image> Images { get; set; } = new List<Image>();

    public void AddSection(Section s) => Sections.Add(s);
    public void AddImage(Image i) => Images.Add(i);

    public IPrototype Clone()
    {
        var copy = new Document
        {
            Title = this.Title,
            Content = this.Content
        };

        foreach (var s in this.Sections)
            copy.Sections.Add((Section)s.Clone());

        foreach (var img in this.Images)
            copy.Images.Add((Image)img.Clone());

        return copy;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Документ: {Title}");
        sb.AppendLine("Содержимое:");
        sb.AppendLine(Content);
        sb.AppendLine("Разделы:");
        if (Sections.Count == 0) sb.AppendLine("  (нет)");
        for (int i = 0; i < Sections.Count; i++)
        {
            sb.AppendLine($"  [{i + 1}] {Sections[i].Title}");
            if (!string.IsNullOrWhiteSpace(Sections[i].Text))
                sb.AppendLine("      " + Sections[i].Text);
        }
        sb.AppendLine("Изображения:");
        if (Images.Count == 0) sb.AppendLine("  (нет)");
        foreach (var img in Images)
            sb.AppendLine("  - " + img.Url);
        return sb.ToString();
    }
}

public class DocumentManager
{
    public Document CreateDocument(IPrototype prototype)
    {
        return (Document)prototype.Clone();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var proto = new Document
        {
            Title = "Прототип: Руководство пользователя",
            Content = "Это базовый текст документа, который будет копироваться."
        };
        proto.AddSection(new Section { Title = "Введение", Text = "Краткое описание продукта." });
        proto.AddSection(new Section { Title = "Установка", Text = "Шаг 1, Шаг 2, Шаг 3." });
        proto.AddImage(new Image { Url = "example.com/img/cover.png" });

        Console.WriteLine("Исходный прототип документа:");
        Console.WriteLine(proto.ToString());

        var manager = new DocumentManager();
        var doc1 = manager.CreateDocument(proto);
        doc1.Title = "Клон 1: Руководство для новичков";
        doc1.Content += "\nДобавлено: советы для начинающих.";
        doc1.AddSection(new Section { Title = "FAQ", Text = "Ответы на частые вопросы." });
        doc1.AddImage(new Image { Url = "example.com/img/faq.png" });
        if (doc1.Sections.Any())
            doc1.Sections[0].Text = "Обновлённое введение для новичков.";

        var doc2 = (Document)proto.Clone();
        doc2.Title = "Клон 2: Краткая памятка";
        doc2.Content = "Краткий конспект основных действий.";
        doc2.Images.Clear();

        Console.WriteLine("Клон 1 (изменённый):");
        Console.WriteLine(doc1.ToString());

        Console.WriteLine("Клон 2 (изменённый):");
        Console.WriteLine(doc2.ToString());

        Console.WriteLine("Повторно печатаем исходный прототип:");
        Console.WriteLine(proto.ToString());

        Console.WriteLine("Готово. Нажмите Enter для выхода.");
        Console.ReadLine();
    }
} */