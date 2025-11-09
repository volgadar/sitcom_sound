using System.Diagnostics;

namespace sitcom_l;

class Program
{
    // dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
    private const int startTime = 9;
    private const int endTime = 19;
    
    static async Task Main(string[] args)
    {
        string mp3FilePath = "assets/sitcom-laugh.mp3";
        // string audioFilePath = args.Length > 0 
        //     ? args[0] 
        //     : "assets/sitcom-laugh.mp3"; // файл по умолчанию

        if (!File.Exists(mp3FilePath))
        {
            Console.WriteLine($"Файл {mp3FilePath} не найден.");
            return;
        }

        // Console.WriteLine($"Воспроизведение MP3: {mp3FilePath}");

        string ffplayPath = FindExecutable("ffplay") ?? "/usr/bin/ffplay";

        var playProcess = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = ffplayPath,
                Arguments = $"-nodisp -autoexit -loglevel quiet \"{mp3FilePath}\"",
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        while (true)
        {
            if (!IsWithinWorkingHours() && false)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Нерабочее время");
                // ждем 15 минут до следующей проверки
                await Task.Delay(TimeSpan.FromMinutes(15));
            }
            else
            {
                int delaySeconds = new Random().Next(27, 187);
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Следующее выполнение через {delaySeconds} секунд");
                
                // Ждем случайное время
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                playProcess.Start();
            }
        }
        
        playProcess.Kill();
        playProcess.WaitForExit();

        try
        {
            Console.WriteLine("Убиваем процесс.");
            playProcess.Kill();
            playProcess.WaitForExit();
        }
        catch { }

        Console.WriteLine("Остановлено.");
    }

    static string FindExecutable(string name)
    {
        string pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathEnv)) return null;

        string[] paths = pathEnv.Split(':');

        foreach (string path in paths)
        {
            string fullPath = Path.Combine(path, name);
            if (File.Exists(fullPath)) return fullPath;
        }

        return null;
    }
    
    static bool IsWithinWorkingHours()
    {
        TimeSpan currentTime = DateTime.Now.TimeOfDay;
        TimeSpan startTime = new TimeSpan(Program.startTime, 0, 0);
        TimeSpan endTime = new TimeSpan(Program.endTime, 0, 0);
        
        return currentTime >= startTime && currentTime <= endTime;
    }
}