using Microsoft.AspNetCore.Razor.TagHelpers;
using InternetShop.Models;

namespace InternetShop.TagHelpers
{
    [HtmlTargetElement("product-card")]
    public class ProductCardTagHelper : TagHelper
    {
        public Product Product { get; set; }

        public string Mode { get; set; } = "compact";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";   
            output.Attributes.SetAttribute("class", "col"); 

            if (Mode == "compact")
            {
                // Краткая карточка – используется в списке товаров и рекомендациях
                output.Content.SetHtmlContent($@"
                    <div class='card h-100 shadow-sm'>
                        <div class='text-center p-3 bg-light'>
                            <span style='font-size: 4rem;'>📦</span>
                        </div>
                        <div class='card-body'>
                            <h5 class='card-title'>{EscapeHtml(Product.Name)}</h5>
                            <p class='card-text'>{EscapeHtml(Product.Description)}</p>
                            <div class='d-flex justify-content-between align-items-center'>
                                <strong class='text-primary fs-5'>{Product.Price.ToString("N0")} ₽</strong>
                                <a href='/Home/Details/{Product.Id}' class='btn btn-sm btn-outline-primary'>Подробнее</a>
                            </div>
                        </div>
                    </div>
                ");
            }
            else if (Mode == "detailed")
            {
                // Полная карточка – для страницы деталей 
                output.Content.SetHtmlContent($@"
                    <div class='card h-100 shadow-sm'>
                        <div class='text-center p-3 bg-light'>
                            <span style='font-size: 4rem;'>📦</span>
                        </div>
                        <div class='card-body'>
                            <h5 class='card-title'>{EscapeHtml(Product.Name)}</h5>
                            <p class='card-text'>{EscapeHtml(Product.Description)}</p>
                            <p class='fw-bold'>Цена: {Product.Price.ToString("N0")} ₽</p>
                            <p class='small text-muted'>Категория: {EscapeHtml(Product.Category)}</p>
                            <a href='/Home/Details/{Product.Id}' class='btn btn-primary'>Подробнее</a>
                        </div>
                    </div>
                ");
            }

            output.TagMode = TagMode.StartTagAndEndTag;
        }

        private string EscapeHtml(string input) => string.IsNullOrEmpty(input) ? "" :
            System.Security.SecurityElement.Escape(input);
    }
}