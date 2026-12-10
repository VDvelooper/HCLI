using HCLI.Program.Compiler;
using HCLI.Program.Core.Configuration;
using HCLI.Program.Core.ConsoleComm;
using HCLI.Program.Operations;
using ModuleContracts;
using ModuleContracts.Feedback.Error;
using ModuleContracts.Operations;
using System.Diagnostics;

namespace HCLI.Program
{
    internal sealed class Runtime
    {
        private static void Main(string[] args)
        {
            IsRunning = true;

            InstanciateCore();

            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;

            ConfigManager.LoadConfig();
            CommandLoop();
            ConfigManager.SaveConfig();
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            Debug.WriteLine("Saving config");
            ConfigManager.SaveConfig();
            Debug.WriteLine("Savinged config");
        }


        private static void CommandLoop()
        {
            if (!ConfigManager.ConfigData.SetupComplete)
                ConsoleView.Message($">>Welcome to HCLI!<< \n Made by Danikaz64 \n");
            else
                ConsoleView.Message($"Welcome back {ConfigManager.ConfigData.UserName}!\n");


            while (IsRunning)
            {
                string? rawInput = ConsoleView.ReadUserInput("HCLI");

                OperationChain? opChain = CommandParser.Parse(rawInput);

                SemanticValidator.Validate(opChain);

                CommandExecuter.ExecuteCommandChain(opChain);
            }
        }

        private static void InstanciateCore()
        {
            ConfigManager = new ConfigManager();
            ConsoleView = new ConsoleView();

            CommandParser = new Parser();
            SemanticValidator = new SemanticValidator();
            CommandExecuter = new CommandExecuter();

            CommandRegistry = new CommandRegistry();
            OperationsRegistry = new OperationRegistry();
            ModuleRegistry = new ModuleRegistry();




            ContractsForModules = new Contracts(ConsoleView, CommandExecuter, ConfigManager, CommandParser);
        }

        internal static void ValidateExitCommand(object sender) // weak ass validation. => bárki megadhat bármilyen object-et amihez hozzáfér
        {
            if (sender is not Commands.CMD_Exit)
            {
                var ex = new InternalValidationExeption("Exit command's sender was not Program.Core.Commands.CMD_Exit.", null, true);
                ConsoleView.PresentFeedback(ex);
                ConsoleView.FatalError(ex.Description!);

                return;
            }
            IsRunning = false;
        }



        internal static bool IsRunning = true;

        
        internal static ConsoleView ConsoleView { get; private set; } = new ConsoleView();


        internal static Parser CommandParser { get; private set; }
        internal static SemanticValidator SemanticValidator { get; private set; }
        internal static CommandExecuter CommandExecuter { get; private set; }


        internal static CommandRegistry CommandRegistry { get; private set; }
        internal static OperationRegistry OperationsRegistry { get; private set; }
        internal static ModuleRegistry ModuleRegistry { get; private set; }
        internal static ConfigManager ConfigManager { get; private set; } 


        internal static Contracts ContractsForModules { get; private set; } = null!;
    }
}