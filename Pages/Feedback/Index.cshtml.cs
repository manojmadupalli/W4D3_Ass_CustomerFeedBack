using CustomerFeedbackPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CustomerFeedbackPortal.Pages.Feedback
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public FeedbackModel Feedback { get; set; }

        // Initialize Feedback on GET
        public void OnGet()
        {
            if (Feedback == null)
            {
                Feedback = new FeedbackModel();
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            // You can store feedback here, e.g. TempData or database

            TempData["FeedbackName"] = Feedback.Name;
            TempData["FeedbackEmail"] = Feedback.Email;
            TempData["FeedbackRating"] = Feedback.Rating;
            TempData["FeedbackComments"] = Feedback.Comments;

            return RedirectToPage("./Submitted");
        }
    }
}
