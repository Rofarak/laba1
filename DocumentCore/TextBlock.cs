using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentCore
{
    public class TextBlock : IBlock
    {
        private string _content = "";

        public string GetName()
        {
            string preview = string.IsNullOrEmpty(_content) ? "Текст" : _content;

            // Если текст длинный, показываем только начало
            if (preview.Length > 30)
                preview = preview.Substring(0, 30) + "...";

            return preview;
        }

        public void SetContent(string content)
        {
            _content = content;
        }

        public string Render()
        {
            return $"{_content}\r\n";
        }
    }
}
