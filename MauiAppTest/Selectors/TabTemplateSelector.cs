using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppTest.Selectors
{
    public class TabTemplateSelector : DataTemplateSelector
    {
        public DataTemplate HomeTemplate { get; set; }
        public  DataTemplate RecipesTemplate { get; set; }
        public  DataTemplate ChatbotTemplate { get; set; }
        public  DataTemplate NotificationsTemplate { get; set; }
        public  DataTemplate ProfileTemplate { get; set; }
        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
            => item switch
            {
                "Home" => HomeTemplate,
                "Recipes" => RecipesTemplate,
                "Chatbot" => ChatbotTemplate,
                "Notifications" => NotificationsTemplate,
                "Profile" => ProfileTemplate,
                _ => HomeTemplate
            };
    }
}
