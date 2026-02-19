using System.Collections.Generic;
using UniBazaarLite.Models;

namespace UniBazaarLite.Services
{
    public interface IEventRepository
    {
        IEnumerable<Event> GetAll();
        Event? GetById(int id);
        void Add(Event ev);
        void Update(Event ev);
        void Delete(int id);
        bool Exists(int id);
    }
}