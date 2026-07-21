using Core.Networking;
using Mirror;
using VContainer;

namespace Core.Temp
{
    public class MessagingScenario : NetworkBehaviour
    {
        //Inject both services regardless for Host-mode support
        [Inject] private readonly MessageClientService messageClient;
        [Inject] private readonly MessageServerService messageServer;

        //Entry points
        //public override void OnStartServer()
        //{
        //    messageServer.SetupServer();
        //}

        //public override void OnStartClient()
        //{
        //    messageClient.SetupClient();
        //}
        
        //Host mode entry point
        public override void OnStartServer()
        {
            messageServer.SetupServer();
            messageClient.SetupClient();
        }

        //Exposed method for manually sending message using UI button
        [Server]
        public void CmdSendMessage()
        {
            messageServer.SendMessage("Hello Client!");
        }
    }
}