using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Mvc;
using PortalSystemProject.Services;
using System;

namespace PortalSystemProject.Controllers
{
    public class MessagesController : Controller
    {
        private readonly IMessageRepository _messageService;
        private readonly IUserService _userService;


        public MessagesController(IMessageRepository messageService, IUserService userService)
        {
            _messageService = messageService;
            _userService = userService;

        }

        [HttpGet]
        public IActionResult Conversation(Guid receiverId)
        {
            var senderId = _userService.GetLoggedInUser();

            // Fetch messages between sender and receiver
            var messages = _messageService.GetConversation(senderId, receiverId);

            var receiver = _userService.GetUserByIdAsync(receiverId.ToString()).Result; 

            ViewBag.ReceiverId = receiverId;
            ViewBag.ReceiverName = receiver?.UserName ?? "Unknown User";

            return View(messages);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send(Guid receiverId, string content)
        {
            var senderId = _userService.GetLoggedInUser();

            if (receiverId == Guid.Empty || string.IsNullOrWhiteSpace(content))
                return BadRequest("Missing receiver or message content.");

            var messageDto = new MessageDto
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                SentAt = DateTime.UtcNow
            };

            var success = _messageService.SendMessage(messageDto);

            if (!success)
                return StatusCode(500, "Failed to send message.");

            return RedirectToAction("Conversation", new { receiverId });
        }



        [HttpGet]
        public IActionResult Inbox()
        {
            var currentUserId = _userService.GetLoggedInUser();

            // Get all messages involving this user (sent or received)
            var allMessages = _messageService.GetAll()
                .Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId)
                .ToList();

            // Group messages by the "other" participant
            var conversations = allMessages
                .GroupBy(m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId)
                .Select(g => new
                {
                    OtherUserId = g.Key,
                    LastMessage = g.OrderByDescending(m => m.SentAt).First()
                })
                .OrderByDescending(c => c.LastMessage.SentAt)
                .ToList();

            // Map to DTOs for display
            var inboxItems = conversations.Select(c =>
            {
                var lastMsg = c.LastMessage;
                var senderUser = _userService.GetUserByIdAsync(lastMsg.SenderId.ToString()).Result;
                var receiverUser = _userService.GetUserByIdAsync(lastMsg.ReceiverId.ToString()).Result;

                return new MessageDto
                {
                    SenderId = lastMsg.SenderId,
                    ReceiverId = lastMsg.ReceiverId,
                    Content = lastMsg.Content,
                    SentAt = lastMsg.SentAt,
                    SenderName = senderUser?.UserName ?? "Unknown",
                    ReceiverName = receiverUser?.UserName ?? "Unknown"
                };
            }).ToList();


            return View(inboxItems);
        }




    }
}
