using fission;

class Program
{
    static void Main(string[] args)
    {
        var startTime = DateTime.Now;

        if (args.Length != 1)
        {
            Console.WriteLine("Incorrect use! Correct use is...");
            Console.WriteLine("fission <source file>");
        }

        if (File.Exists(args[0]))
        {
            string source = File.ReadAllText(args[0]);

            Tokenizer tokenizer = new Tokenizer(source);
            var tokens = tokenizer.Tokenize();

            var parser = new Parser(tokens);
            var nodes = parser.Parse();

            var generator = new Generator(nodes);
            string llvm = generator.Generate();

            File.WriteAllText("./output.ll", llvm);

            System.Diagnostics.Process process = new System.Diagnostics.Process();
            System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
            startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
            startInfo.FileName = "cmd.exe";
            startInfo.Arguments = "/C clang output.ll -o main.exe";
            process.StartInfo = startInfo;
            process.Start();

            process.WaitForExit();

            File.Delete("./output.ll");

            Console.WriteLine($"Finished {args[0]} in {((DateTime.Now - startTime).Milliseconds / 1000f).ToString("F2")}s");

        }
        else
        {
            Console.WriteLine($"File \"{args[0]}\" does not exist");
        }
    }
}