using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentCore
{
    public class DocumentBuilder
    {
        private List<IBlock> _blocks = new List<IBlock>();

        // Добавить блок
        public void AddBlock(IBlock block)
        {
            _blocks.Add(block);
        }

        // Удалить блок по индексу
        public void RemoveBlock(int index)
        {
            if (index >= 0 && index < _blocks.Count)
                _blocks.RemoveAt(index);
        }

        // Получить список блоков
        public List<IBlock> GetBlocks()
        {
            return _blocks;
        }

        // Собрать итоговый документ
        public string Build()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var block in _blocks)
            {
                sb.Append(block.Render());
            }
            return sb.ToString();
        }
    }
}
