using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL.Services
{
    public class MessageService : BaseService<Message, MessageDto>, IMessageRepository
    {
        private readonly ITableRepository<Message> _repo;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public MessageService(
            ITableRepository<Message> repo,
            IMapper mapper,
            IUserService userService)
            : base(repo, mapper, userService)
        {
            _repo = repo;
            _mapper = mapper;
            _userService = userService;
        }

        public List<MessageDto> GetConversation(Guid user1Id, Guid user2Id)
        {
            var messages = _repo.GetFilteredQueryable(
                m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                     (m.SenderId == user2Id && m.ReceiverId == user1Id)
            )
            .OrderBy(m => m.SentAt)
            .ToList();

            return _mapper.Map<List<MessageDto>>(messages);
        }

        public List<MessageDto> GetMessagesForUser(Guid userId)
        {
            var messages = _repo.GetFilteredQueryable(
                m => m.SenderId == userId || m.ReceiverId == userId
            )
            .OrderByDescending(m => m.SentAt)
            .ToList();

            return _mapper.Map<List<MessageDto>>(messages);
        }

        public bool SendMessage(MessageDto dto)
        {
            if (dto == null || dto.SenderId == Guid.Empty || dto.ReceiverId == Guid.Empty)
                return false;

            var entity = _mapper.Map<Message>(dto);
            entity.Id = Guid.NewGuid();
            entity.SentAt = DateTime.UtcNow;
            entity.CreatedBy = _userService.GetLoggedInUser(); 
            entity.CurrentState = 1;

            return _repo.Add(entity);
        }
    }
}
