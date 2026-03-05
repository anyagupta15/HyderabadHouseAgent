using HyderabadHouseAgent.Agent;

namespace HyderabadHouseAgent;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Display welcome banner
        DisplayBanner();

        // Initialize the agent
        var agent = new HouseAgent();

        // Start with a greeting
        Console.WriteLine(agent.ProcessQuery("hello"));

        // Main conversation loop
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n🏠 You: ");
            Console.ResetColor();

            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            var response = agent.ProcessQuery(input);

            // Check for exit
            if (response == "exit")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n👋 Thank you for using Hyderabad House Finder! Goodbye!\n");
                Console.ResetColor();
                break;
            }

            // Display response
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("🤖 Agent: ");
            Console.ResetColor();
            Console.WriteLine(response);
        }
    }

    static void DisplayBanner()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════════════════════╗
║                                                                              ║
║   ██╗  ██╗██╗   ██╗██████╗ ███████╗██████╗  █████╗ ██████╗  █████╗ ██████╗   ║
║   ██║  ██║╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗  ║
║   ███████║ ╚████╔╝ ██║  ██║█████╗  ██████╔╝███████║██████╔╝███████║██║  ██║  ║
║   ██╔══██║  ╚██╔╝  ██║  ██║██╔══╝  ██╔══██╗██╔══██║██╔══██╗██╔══██║██║  ██║  ║
║   ██║  ██║   ██║   ██████╔╝███████╗██║  ██║██║  ██║██████╔╝██║  ██║██████╔╝  ║
║   ╚═╝  ╚═╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝╚═╝  ╚═╝╚═════╝ ╚═╝  ╚═╝╚═════╝   ║
║                                                                              ║
║              🏠  H O U S E   F I N D E R   A G E N T  🏠                     ║
║                                                                              ║
║          Your AI Assistant for Finding the Perfect Home in Hyderabad         ║
║                                                                              ║
╚══════════════════════════════════════════════════════════════════════════════╝
");
        Console.ResetColor();
    }
}
