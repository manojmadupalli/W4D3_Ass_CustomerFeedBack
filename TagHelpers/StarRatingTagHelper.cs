using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CustomerFeedbackPortal.TagHelpers
{
    [HtmlTargetElement("star-rating")]
    public class StarRatingTagHelper : TagHelper
    {
        public int Rating { get; set; }
        public string Name { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.Attributes.SetAttribute("class", "star-rating-widget");
            string stars = "";
            for (int i = 1; i <= 5; i++)
            {
                stars += $"<input type='radio' id='star{i}' name='{Name}' value='{i}' {(i == Rating ? "checked" : "")}/>";
                stars += $"<label for='star{i}'>★</label>";
            }
            output.Content.SetHtmlContent(stars);
        }
    }
}
