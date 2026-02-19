using Microsoft.AspNetCore.Mvc.RazorPages;
using UniBazaarLite.Models;
using UniBazaarLite.Services;
using System.Collections.Generic;

namespace UniBazaarLite.Pages.Items
{
    public class IndexModel : PageModel
    {
        private readonly IItemRepository _itemRepository;

        public IndexModel(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public List<Item> Items { get; set; } = new();

        public void OnGet()
        {
            Items = _itemRepository.GetAll().ToList();
        }
    }
}