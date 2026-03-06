using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentCore
{
    public class ListBlock : IBlock
    {
        private List<string> _items = new List<string>();
        private string _title = "Список";

        public string GetName()
        {
            return $"Список ({_items.Count} эл.)";
        }

        public void SetContent(string content)
        {
            _items.Clear();

            if (!string.IsNullOrEmpty(content))
            {
                // Разделяем по разным типам переносов строк
                string[] lines = content.Split(
                    new[] { "\r\n", "\n", "\r" },
                    StringSplitOptions.RemoveEmptyEntries
                );

                foreach (var line in lines)
                {
                    string trimmed = line.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                    {
                        _items.Add(trimmed);
                    }
                }
            }
        }

        public string Render()
        {
            string result = "";
            foreach (var item in _items)
            {
                result += $"* {item}\r\n";
            }
            return result + "\r\n";
        }

        // Метод для добавления элемента в список
        public void AddItem(string item)
        {
            if (!string.IsNullOrWhiteSpace(item))
            {
                _items.Add(item.Trim());
            }
        }

        // Метод для получения всех элементов
        public List<string> GetItems()
        {
            return _items;
        }
    }
}
