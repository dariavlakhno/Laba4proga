using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba4proga
{
    public interface IMessage
    {
        string GetMessage();
        void Send(string recipient);
    }
    public interface ISensitiveData
    {
        string GetData(string userRole);
        void UpdateData(string newData, string userRole);
    }
    public interface IJsonProcessor
    {
        string ProcessJson(string json);
    }
}
