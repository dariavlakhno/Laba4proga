using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace laba4proga
{
    public class EmailMessage : IMessage
    {
        private string _message;
        public EmailMessage(string message)
        {
            _message = message;
        }
        public string GetMessage() => _message;
        public void Send(string recipient)
        {
            Console.WriteLine($"Отправка email '{_message}' для {recipient}");
        }
    }
    public abstract class MessageDecorator : IMessage
    {
        protected IMessage _message;
        public MessageDecorator(IMessage message)
        {
            _message = message;
        }
        public virtual string GetMessage() => _message.GetMessage();
        public virtual void Send(string recipient) => _message.Send(recipient);
    }
    public class EncryptionDecorator : MessageDecorator
    {
        public EncryptionDecorator(IMessage message) : base(message) { }
        public override string GetMessage()
        {
            string original = base.GetMessage();
            return $"Зашифрованное({original})";
        }
        public override void Send(string recipient)
        {
            Console.WriteLine($"Шифрование сообщения: {_message.GetMessage()}");
            base.Send(recipient);
            Console.WriteLine("Сообщение зашифровано и отправлено");
        }
    }
    public class HtmlDecorator : MessageDecorator
    {
        public HtmlDecorator(IMessage message) : base(message) { }
        public override string GetMessage()
        {
            return $"<html><body>{base.GetMessage()}</body></html>";
        }
        public override void Send(string recipient)
        {
            Console.WriteLine($"Добавление HTML разметки к сообщению");
            base.Send(recipient);
            Console.WriteLine("HTML сообщение отправлено");
        }
    }
}
