using System.Collections.Generic;
using UniBazaarLite.Models;

namespace UniBazaarLite.Services
{
    public interface IItemRepository
    {
        IEnumerable<Item> GetAll();
        Item? GetById(int id);
        void Add(Item item);
        void Update(Item item);
        void Delete(int id);
        bool Exists(int id);
    }
}