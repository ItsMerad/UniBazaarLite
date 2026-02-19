using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UniBazaarLite.Models;
using UniBazaarLite.Services;

namespace UniBazaarLite.Pages.Events
{
    public class RegisterModel : PageModel
    {
        private readonly IEventRepository _eventRepository;

        public RegisterModel(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public Event? Event { get; set; }

        public IActionResult OnGet(int id)
        {
            Event = _eventRepository.GetById(id);
            if (Event == null)
                return NotFound();
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            var ev = _eventRepository.GetById(id);
            if (ev == null)
                return NotFound();

            // Burada gerçek kayıt işlemi simüle edilebilir (ör. kapasite azaltma, kullanıcı ekleme vs.)
            TempData["Success"] = "Etkinliğe başarıyla kayıt oldunuz!";
            return RedirectToPage(new { id });
        }
    }
}