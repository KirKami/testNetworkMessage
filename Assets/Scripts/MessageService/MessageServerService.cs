using Mirror;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Networking
{
    public class MessageServerService
    {
        //Set of connected clients who registered message handler
        private HashSet<NetworkConnectionToClient> connections = new HashSet<NetworkConnectionToClient>();

        //Constructor
        public MessageServerService()
        {

        }

        /// <summary>
        /// Send message to clients with registered handlers
        /// </summary>
        /// <param name="messageTxt"></param>
        [Server]
        public void SendMessage(string messageTxt)
        {
            var message = new HelloMessage { message = messageTxt };
            foreach (var connection in connections) 
            {
                Debug.Log($"Sending message: {message.message} to {connection.connectionId}");
                connection.Send(message);
            }
        }

        /// <summary>
        /// To be called from entry point after starting Server or Host.
        /// Registers handle for recieving messages of client registering message handle
        /// </summary>
        [Server]
        public void SetupServer()
        {
            NetworkServer.RegisterHandler<MessageClientSubscribeMessage>(SubscribeMessageHandler);
            Debug.Log("Server Started");
        }

        private void SubscribeMessageHandler(NetworkConnectionToClient client, MessageClientSubscribeMessage message)
        {
            connections.Add(client);
            Debug.Log("Client registered handle: " + client.connectionId);
        }
    }
}