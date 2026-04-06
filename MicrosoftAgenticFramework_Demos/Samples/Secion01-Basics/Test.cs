using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using Samples.Section00_Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samples.Secion01_Basics
{
    public static class Test
    {
        public static async Task RunTestAysnc()
        {

            string? apiKey = new CrendentialManager().ApiKey;
            
            OpenAIClient client = new OpenAIClient(apiKey);

            var agent = client.GetChatClient("gpt-4.1").AsAIAgent();
            var response = await agent.RunAsync("What is the capital of Australia?. Just give me a single word");

            Console.WriteLine(response);
        }

        
    }
}
