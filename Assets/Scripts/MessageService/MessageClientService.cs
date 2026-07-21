using Mirror;
using UnityEngine;

namespace Core.Networking
{
    public class MessageClientService
    {
        //Constructor
        public MessageClientService() 
        {
        }

        /// <summary>
        /// To be called from entry point after starting Client or Host.
        /// Registers handle for recieving server message and sends message about subscription to a server
        /// </summary>
        [Client]
        public void SetupClient()
        {
            NetworkClient.RegisterHandler<HelloMessage>(HelloMessageHandler);
            NetworkClient.Send(new MessageClientSubscribeMessage());
            Debug.Log("Client Started");
        }

        public void HelloMessageHandler(HelloMessage message)
        {
            Debug.Log("HelloMessage: " + message.message);
        }
    }
}