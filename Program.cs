// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using Abc;
using Serilog;

Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File("File/log.txt",rollingInterval:RollingInterval.Hour)
            .CreateLogger();

StartUp st = new();
st.Run();