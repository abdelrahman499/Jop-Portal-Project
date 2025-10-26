using BL.Dtos;
using Domains;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IMessageRepository : IBaseServices<Message, MessageDto>
    {
        List<MessageDto> GetConversation(Guid user1Id, Guid user2Id);
        List<MessageDto> GetMessagesForUser(Guid userId);
        bool SendMessage(MessageDto message);
    }
}

