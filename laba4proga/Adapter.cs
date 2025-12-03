using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba4proga
{
    public class ThirdPartyXmlLibrary
    {
        public string ProcessXml(string xml)
        {
            Console.WriteLine($"Обработка XML: {xml}");
            return $"Обработанный XML: {xml}";
        }
        public string XmlToJson(string xml)
        {
            return $"{{\"xml\": \"{xml}\", \"converted\": true}}";
        }
    }
    public class XmlToJsonAdapter : IJsonProcessor
    {
        private readonly ThirdPartyXmlLibrary _xmlLibrary;
        public XmlToJsonAdapter(ThirdPartyXmlLibrary xmlLibrary)
        {
            _xmlLibrary = xmlLibrary;
        }
        public string ProcessJson(string json)
        {
            string xml = json.Replace("{", "<").Replace("}", ">").Replace("\"", "");
            string processedXml = _xmlLibrary.ProcessXml(xml);
            return _xmlLibrary.XmlToJson(processedXml);
        }
    }
}
