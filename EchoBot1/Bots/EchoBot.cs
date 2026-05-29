// Generated with Bot Builder V4 SDK Template for Visual Studio EchoBot v4.22.0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Schema;

namespace EchoBot1.Bots
{
    public class EchoBot : ActivityHandler
    {
        protected override async Task OnMessageActivityAsync(ITurnContext<IMessageActivity> turnContext, CancellationToken cancellationToken)
        {
            var replyText = turnContext.Activity.Text;
            ////await turnContext.SendActivityAsync(replyText);
            //var typing = new Activity { Type = ActivityTypes.Typing };
            //await turnContext.SendActivityAsync(typing, cancellationToken);
            //Thread.Sleep(10000);

            //if (string.Equals(replyText, "wait", StringComparison.InvariantCultureIgnoreCase))
            //{
            //    var typing = new Activity { Type = ActivityTypes.Typing };
            //    var delay = new Activity { Type = "delay" , Value = 10000 };
            //    var data = new Activity[] { typing, delay, MessageFactory.Text("finished typing") };
            //    await turnContext.SendActivitiesAsync(data,cancellationToken);
            //}


            Thread.Sleep(10000);
            await turnContext.SendActivityAsync(MessageFactory.Text(replyText, replyText), cancellationToken);



        }

        protected override async Task OnMembersAddedAsync(IList<ChannelAccount> membersAdded, ITurnContext<IConversationUpdateActivity> turnContext, CancellationToken cancellationToken)
        {
            var welcomeText = "Hello and welcome!";
            foreach (var member in membersAdded)
            {
                if (member.Id != turnContext.Activity.Recipient.Id)
                {
                    await turnContext.SendActivityAsync(MessageFactory.Text(welcomeText, "hello this is a speech message, welcome to echo bot"), cancellationToken);
                    //await turnContext.SendActivityAsync("say 'wait' to watch me type ");
                }
            }
        }
    }
}
