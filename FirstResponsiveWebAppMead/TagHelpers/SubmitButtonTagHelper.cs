using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FirstResponsiveWebAppMead.TagHelpers
{
    public class SubmitButtonTagHelper : TagHelper
    {
        public override void Process(
                    TagHelperContext context,
                    TagHelperOutput output)
        {
            output.TagName = "button";
            output.Attributes.SetAttribute("type", "submit");
            output.Attributes.SetAttribute("class", "btn btn-primary");
            output.Content.SetContent("Submit Ticket");
        }
    }
}
