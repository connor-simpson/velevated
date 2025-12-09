using VampireCommandFramework;

namespace VElevated.Commands
{

    [CommandGroup("admin")]
    internal class AdministratorCommands
    {

        [Command("who", shortHand: "w", usage: "Shows the list of all online users and their current location on the server.", adminOnly: false)]
        public static void WhoCommand(ICommandContext ctx)
        {
            ctx.Reply("Executing who command...");
            
        }

    }

}